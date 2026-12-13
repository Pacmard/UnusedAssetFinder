#!/usr/bin/env python3
"""Builds the VPM package listing that VRChat Creator Companion reads.

Every release of the repository that carries a package zip and its package.json becomes one
version in the listing. Writes index.json and a small index.html with an "Add to VCC" link.

    python3 build_listing.py --repo Owner/Name --out _site

The releases come from the GitHub API (GH_TOKEN is used when set). --releases reads them from
a JSON file instead, which is how the script is tried out without publishing anything.
"""

import argparse
import hashlib
import html
import json
import os
import re
import sys
import urllib.parse
import urllib.request


def fetch(url, accept=None):
    request = urllib.request.Request(url)
    if url.startswith("https://"):
        request.add_header("User-Agent", "vpm-listing-builder")
        if accept:
            request.add_header("Accept", accept)
        token = os.environ.get("GH_TOKEN")
        if token and urllib.parse.urlparse(url).hostname == "api.github.com":
            request.add_header("Authorization", "Bearer " + token)
    with urllib.request.urlopen(request) as response:
        return response.read()


def all_releases(repo):
    releases, page = [], 1
    while True:
        batch = json.loads(fetch(
            "https://api.github.com/repos/%s/releases?per_page=100&page=%d" % (repo, page),
            "application/vnd.github+json"))
        releases += batch
        if len(batch) < 100:
            return releases
        page += 1


def version_key(version):
    """Orders versions the way semantic versioning does, closely enough for a listing."""
    core, _, pre = version.partition("-")
    numbers = [int(part) if part.isdigit() else 0 for part in core.split(".")]
    return (numbers, pre == "", pre)


def build(repo, releases):
    owner, name = repo.split("/", 1)
    listing_url = "https://%s.github.io/%s/index.json" % (owner.lower(), name)
    packages = {}

    for release in releases:
        if release.get("draft"):
            continue

        assets = {asset["name"]: asset["browser_download_url"] for asset in release.get("assets", [])}
        zips = [asset for asset in assets if asset.endswith(".zip")]
        if "package.json" not in assets or len(zips) != 1:
            print("skipped release %s: it needs package.json and exactly one zip" % release.get("tag_name"),
                  file=sys.stderr)
            continue

        package = json.loads(fetch(assets["package.json"]))
        for field in ("name", "displayName", "version"):
            if not package.get(field):
                raise SystemExit("release %s: package.json has no \"%s\"" % (release.get("tag_name"), field))

        package["url"] = assets[zips[0]]
        package["zipSHA256"] = hashlib.sha256(fetch(assets[zips[0]])).hexdigest()
        package.setdefault("vpmDependencies", {})

        versions = packages.setdefault(package["name"], {"versions": {}})["versions"]
        if package["version"] in versions:
            raise SystemExit("version %s of %s is in two releases" % (package["version"], package["name"]))
        versions[package["version"]] = package

    for package in packages.values():
        package["versions"] = dict(sorted(
            package["versions"].items(), key=lambda item: version_key(item[0]), reverse=True))

    return {
        "name": "%s packages" % owner,
        "id": "io.github.%s.%s" % (owner.lower(), re.sub(r"[^a-z0-9]+", "-", name.lower()).strip("-")),
        "url": listing_url,
        "author": owner,
        "packages": packages,
    }


PAGE = """<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>{title}</title>
<style>
  body {{ font: 16px/1.5 system-ui, sans-serif; max-width: 42rem; margin: 3rem auto; padding: 0 1rem; }}
  a.button {{ display: inline-block; padding: .6rem 1.2rem; border-radius: .4rem; background: #1f6feb;
             color: #fff; text-decoration: none; font-weight: 600; }}
  code {{ background: rgba(127,127,127,.2); padding: .1rem .3rem; border-radius: .2rem; word-break: break-all; }}
  @media (prefers-color-scheme: dark) {{ body {{ background: #111; color: #eee; }} a {{ color: #79b8ff; }} }}
</style>
</head>
<body>
<h1>{title}</h1>
<p><a class="button" href="{vcc}">Add to VRChat Creator Companion</a></p>
<p>Or add this address by hand in VCC: Settings → Packages → Add Repository.</p>
<p><code>{url}</code></p>
<h2>Packages</h2>
<ul>
{packages}
</ul>
<p><a href="https://github.com/{repo}">Source and documentation</a></p>
</body>
</html>
"""


def page(repo, listing):
    rows = []
    for package in listing["packages"].values():
        latest = next(iter(package["versions"].values()))
        rows.append("<li><b>%s</b> %s — %s</li>" % (
            html.escape(latest["displayName"]), html.escape(latest["version"]),
            html.escape(latest.get("description", ""))))
    return PAGE.format(
        title=html.escape(listing["name"]),
        vcc=html.escape("vcc://vpm/addRepo?url=" + urllib.parse.quote(listing["url"], safe="")),
        url=html.escape(listing["url"]),
        packages="\n".join(rows) or "<li>No releases yet.</li>",
        repo=html.escape(repo))


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument("--repo", required=True, help="Owner/Name of the GitHub repository")
    parser.add_argument("--out", required=True, help="folder to write index.json and index.html to")
    parser.add_argument("--releases", help="read the releases from this JSON file instead of GitHub")
    args = parser.parse_args()

    if args.releases:
        with open(args.releases, encoding="utf-8") as file:
            releases = json.load(file)
    else:
        releases = all_releases(args.repo)

    listing = build(args.repo, releases)

    os.makedirs(args.out, exist_ok=True)
    with open(os.path.join(args.out, "index.json"), "w", encoding="utf-8", newline="\n") as file:
        json.dump(listing, file, indent=2, ensure_ascii=False)
        file.write("\n")
    with open(os.path.join(args.out, "index.html"), "w", encoding="utf-8", newline="\n") as file:
        file.write(page(args.repo, listing))

    print("%d package(s), %d version(s) -> %s" % (
        len(listing["packages"]),
        sum(len(package["versions"]) for package in listing["packages"].values()),
        os.path.join(args.out, "index.json")))


if __name__ == "__main__":
    main()
