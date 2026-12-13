#!/usr/bin/env bash
# Builds the package zip (for VRChat Creator Companion) and a .unitypackage (for installing by
# hand) and puts them, with package.json, on the GitHub release of the version.
#
# The release may already exist (made by hand on the Releases page, tagged with the version,
# "0.3.0" or "v0.3.0"): then the files are built from its tag and attached to it. Otherwise a new
# release is created from the current commit.
#
# RELEASE_TAG  tag of the release whose publication started the run; empty when run by hand.
# GH_TOKEN     token for the gh command.
set -euo pipefail

PYTHON="${PYTHON:-python3}"

# field <git object> <name>: a top-level field of package.json in that commit.
field() {
  git show "$1:package.json" | "$PYTHON" -c 'import json, sys; print(json.load(sys.stdin)[sys.argv[1]])' "$2"
}

fail() {
  echo "::error::$1"
  exit 1
}

version=$(field HEAD version)

tag="${RELEASE_TAG:-}"
if [ -z "$tag" ]; then
  for candidate in "$version" "v$version"; do
    if gh release view "$candidate" > /dev/null 2>&1; then tag="$candidate"; fi
  done
fi

if [ -n "$tag" ]; then
  git fetch --quiet --force --depth 1 origin "refs/tags/$tag:refs/tags/$tag"
  ref="refs/tags/$tag"
  version=$(field "$ref" version)

  if [ "$version" != "${tag#v}" ]; then
    fail "Release $tag is tagged on a commit whose package.json says version $version. Name the release after the version in package.json."
  fi
  if gh release view "$tag" --json assets --jq '.assets[].name' | grep -q '\.zip$'; then
    fail "Release $tag already has a package zip. Raise \"version\" in package.json to publish a new one."
  fi
else
  ref=HEAD
fi

name=$(field "$ref" name)
out="${RUNNER_TEMP:-$(mktemp -d)}/release"
mkdir -p "$out"
zip="$out/$name-$version.zip"

# .gitattributes keeps tests and repository files out of the zip.
git archive --format=zip --output "$zip" "$ref"
git show "$ref:package.json" > "$out/package.json"

unitypackage="$out/$name-$version.unitypackage"
"$PYTHON" "$(dirname "$0")/build_unitypackage.py" --ref "$ref" --out "$unitypackage"

if [ -n "$tag" ]; then
  echo "Attaching the files to the existing release $tag"
  gh release upload "$tag" "$zip" "$unitypackage" "$out/package.json" --clobber
else
  echo "Creating release $version"
  gh release create "$version" "$zip" "$unitypackage" "$out/package.json" --title "$version" --generate-notes --target "${GITHUB_SHA:-HEAD}"
fi
