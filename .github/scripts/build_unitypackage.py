#!/usr/bin/env python3
"""Builds a .unitypackage of the package for people who install by double-clicking a file.

    python3 build_unitypackage.py --ref HEAD --out UnusedAssetFinder.unitypackage

Takes the same files as the release zip (git archive, so .gitattributes export-ignore applies)
and places them under Assets/<folder>. Every file and folder keeps the GUID from its .meta, so
importing a newer version replaces the older one in place.

A .unitypackage is a gzipped tar with one folder per asset, named by the asset's GUID:
    <guid>/asset        the file itself (absent for folders)
    <guid>/asset.meta   its .meta file
    <guid>/pathname     where it goes in the project
"""

import argparse
import gzip
import hashlib
import io
import json
import re
import subprocess
import sys
import tarfile

FOLDER_META = """fileFormatVersion: 2
guid: %s
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData:
  assetBundleName:
  assetBundleVariant:
"""


def archived_files(ref):
    """Path -> bytes for files, path -> None for folders, as git archive exports the commit."""
    data = subprocess.run(["git", "archive", "--format=tar", ref], check=True, capture_output=True).stdout
    entries = {}
    with tarfile.open(fileobj=io.BytesIO(data)) as tar:
        for member in tar:
            path = member.name.rstrip("/")
            if member.isdir():
                entries[path] = None
            elif member.isfile():
                entries[path] = tar.extractfile(member).read()
    return entries


def build(ref, folder):
    entries = archived_files(ref)
    package = json.loads(entries["package.json"])
    root = "Assets/" + folder

    # The folder everything goes into has no .meta in the repository; give it a GUID that
    # stays the same from version to version.
    root_guid = hashlib.md5(package["name"].encode("utf-8")).hexdigest()
    assets = [(root_guid, root, None, (FOLDER_META % root_guid).encode("utf-8"))]

    for path in sorted(entries):
        if path.endswith(".meta"):
            continue
        # Unity ignores files and folders whose name starts with "." or ends in "~" (.docs
        # holds the translated readmes), so they have no .meta and do not belong in the package.
        if any(part.startswith(".") or part.endswith("~") for part in path.split("/")):
            continue
        meta = entries.get(path + ".meta")
        if meta is None:
            raise SystemExit("%s has no .meta file; open the package in Unity once to create it" % path)
        guid = re.search(rb"^guid: ([0-9a-f]{32})\s*$", meta, re.MULTILINE)
        if not guid:
            raise SystemExit("%s.meta has no guid" % path)
        assets.append((guid.group(1).decode("ascii"), root + "/" + path, entries[path], meta))

    guids = [asset[0] for asset in assets]
    if len(set(guids)) != len(guids):
        raise SystemExit("two assets share a GUID")

    return package, assets


def write(assets, out, time):
    def add(tar, name, content):
        info = tarfile.TarInfo(name)
        info.size = len(content)
        info.mode = 0o777
        info.mtime = time
        tar.addfile(info, io.BytesIO(content))

    # Same layout as the packages Unity exports: GNU tar, the commit's time on every entry (so
    # the same commit always gives the same file).
    data = io.BytesIO()
    with tarfile.open(fileobj=data, mode="w", format=tarfile.GNU_FORMAT) as tar:
        for guid, pathname, content, meta in assets:
            folder = tarfile.TarInfo(guid)
            folder.type = tarfile.DIRTYPE
            folder.mode = 0o777
            folder.mtime = time
            tar.addfile(folder)

            if content is not None:
                add(tar, guid + "/asset", content)
            add(tar, guid + "/asset.meta", meta)
            add(tar, guid + "/pathname", pathname.encode("utf-8"))

    # tarfile pads the archive with zeros to a multiple of 10240 bytes. Unity then imports
    # nothing, without any message; it wants exactly the two empty blocks that end a tar.
    entries = data.getvalue().rstrip(b"\0")
    entries += b"\0" * (-len(entries) % 512 + 1024)

    with open(out, "wb") as file, gzip.GzipFile(filename="", fileobj=file, mode="wb", mtime=time) as zipped:
        zipped.write(entries)


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--ref", default="HEAD", help="commit or tag to build from")
    parser.add_argument("--out", required=True, help="the .unitypackage file to write")
    parser.add_argument("--folder", default="UnusedAssetFinder", help="folder under Assets to install into")
    args = parser.parse_args()

    package, assets = build(args.ref, args.folder)
    # The commit's time; a bare tree (no commit) has none.
    stamp = subprocess.run(["git", "log", "-1", "--format=%ct", args.ref], capture_output=True).stdout.strip()
    time = int(stamp) if stamp.isdigit() else 0
    write(assets, args.out, time)

    files = sum(1 for asset in assets if asset[2] is not None)
    print("%s %s: %d files, %d folders -> %s" % (
        package["name"], package["version"], files, len(assets) - files, args.out), file=sys.stderr)


if __name__ == "__main__":
    main()
