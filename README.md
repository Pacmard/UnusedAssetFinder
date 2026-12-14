# Unused Asset Finder

**English** · [Русский](.docs/README.ru.md) · [日本語](.docs/README.ja.md) · [简体中文](.docs/README.zh-Hans.md) · [한국어](.docs/README.ko.md) · [Deutsch](.docs/README.de.md) · [Español](.docs/README.es.md) · [Português](.docs/README.pt.md)

> [!CAUTION]
> # ⚠️ BACKUP YOUR PROJECT BEFORE USE ⚠️
>
> This tool moves files out of your project. Copy the whole project folder somewhere safe (or
> commit it to version control) **before** you remove anything with it.

> [!WARNING]
> **This project was written with very heavy AI assistance** (Claude). The author
> does not vouch for the quality of the code and made the tool based off their own needs, so
> support is not guaranteed.
>
> - **AI wrote code and text, nothing else.** There are no models, textures, images or any
>   other generated assets in this project.
> - **The tool itself does not use AI and sends nothing anywhere.** It runs entirely on your
>   computer and makes no network requests; your assets never leave it.
> - **The interface translations are machine-made** and have not been checked by native
>   speakers. Corrections are welcome.
> - **Your files are not deleted outright.** By default, what you remove is moved to a backup
>   folder next to `Assets` and can be put back from the *Backups…* menu; the two reports change
>   nothing. Still, use it at your own risk and keep a backup of your project.
> - **It is free and will stay free.** The author will never charge money for this tool, and the
>   license keeps anyone else from closing it up and selling it: see [License](#license).
> - This notice is at the top on purpose: if you avoid AI-made projects, this is the place to
>   decide that this one is not for you.

Editor tools for cleaning up Unity projects that have piled up imported assets
(Booth packages, shader libraries, old avatar versions):

- **Unused Assets** — finds asset files that nothing uses and moves them out of the project,
  into a backup folder they can be restored or deleted from;
- **Duplicate Files** — lists files with identical contents;
- **Texture Report** — shows which textures take the most video memory and disk space.

Works in Unity **2022.3** and **Unity 6**. No dependency on VRChat SDK, VRCFury or
Modular Avatar: their components are read like any other.

Interface languages: English, Русский, 日本語, 简体中文, 한국어, Deutsch, Español, Português.
The language follows the system; the popup at the top of each window overrides it.

## Install

**VRChat Creator Companion.** Open <https://pacmard.github.io/UnusedAssetFinder/> and press
*Add to VRChat Creator Companion*, or add the listing by hand in VCC
(Settings → Packages → Add Repository):

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

Then add **Unused Asset Finder** to the project in *Manage Project*.

**Package Manager, git URL.** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage.** Download `com.pacmard.unused-asset-finder-<version>.unitypackage` from the
[latest release](https://github.com/Pacmard/UnusedAssetFinder/releases/latest) and open it (or
Assets → Import Package → Custom Package…). It installs into `Assets/UnusedAssetFinder`;
importing a newer version replaces the older one.

**Manual.** Copy the `Editor` folder anywhere under `Assets`.

Use one way of installing, not two at once: two copies of the tool in a project collide.

All three tools are under `Tools → Unused Asset Finder`.

## Unused Assets

`Tools → Unused Asset Finder → Unused Assets`

Lists asset files that nothing in the project uses, and moves the ones you select out of the
project.

An asset counts as **used** when it is reachable from:

- any scene under `Assets` — objects, components (including hidden fields and third-party
  components), materials and the textures they keep from previously used shaders, shader
  default textures, animator controllers, synced layers, override controllers, clips that swap
  materials, ScriptableObjects, prefab instances and the prefabs they come from, baked lighting;
- project settings — icons, splash logos, cursor, render pipeline assets, preloaded assets;
- an asset in a `Resources` folder or one assigned to an AssetBundle;
- any prefab, placed in a scene or not (option, on by default);
- text: a field that holds an asset's GUID or its path (`Assets/…`), also inside longer text
  such as JSON. This is how Addressables and many tools refer to assets;
- the Addressables settings (`Assets/AddressableAssetsData`): every entry of every group,
  including whole folders.

It checks materials and textures by default; models, meshes, animations (clips, controllers,
avatar masks), audio and prefabs can be switched on in the settings.

**Not tracked:** references made from code (`Resources.Load("name")`, paths built at run time).
Put such folders on the exclusion list.

### Using it

1. Add folders that must never be touched to *Excluded folders* (shader libraries, for example).
2. **Scan Project**. Unsaved scenes are offered for saving first; the scan opens every scene
   and puts the open ones back afterwards.
3. Review the list — by type or **By Folder**, which shows how much of each folder is unused
   ("every checked file unused (214)" is typical for an abandoned Booth package). **Largest First**
   sorts by file size.

   Imported outfits ship with prefabs, and those prefabs keep the outfit's materials and
   textures "used" even when the outfit is on no avatar. After a scan the window says how many
   files, and how much disk space, are needed **only by prefabs that are not placed in any
   scene**. **List them too** adds them to the list without scanning again (this turns the
   prefab option off). The prefabs themselves stay; deleting what they use leaves them with
   missing materials, so do this for outfits you no longer want.
4. Tick what should go. *Select All* skips the group **May be used by scripts** (assets in
   `Resources`, `Editor`, `Gizmos`, `Editor Default Resources`); tick those by hand if you are sure.
5. **Move Selected to Backup Folder**.

Wondering why something is *not* in the list? Drop it into **Why is it used?** to see the chain
of references that keeps it.

**Export** copies the list to the clipboard or saves it as CSV.

### Safety

- Deleted files are moved to `UnusedAssets_Backup/<date>/` next to `Assets`, with their folder
  layout and `.meta` files. **Backups…** lists the backups with their sizes; *Restore* moves one
  back — GUIDs are preserved, so every reference works again. Add the folder to `.gitignore` if
  the project is under version control. (The Recycle Bin can be used instead.)
- Backups take disk space until you delete them: **Backups… → Delete permanently…**, or
  *Delete all backups*. The window reminds you when they reach 1 GB.
- Deletion is disabled when a scene could not be scanned (damaged file, unresolved merge
  conflict), when the scan was cancelled, and after the project changed since the scan.
- Components with a **missing script** cannot be read, so whatever only they reference looks
  unused. This usually means VRChat SDK / VRCFury / Modular Avatar is not installed in the
  project. The tool warns and asks for an explicit confirmation before deleting.

### Getting the disk space back

Unity keeps import caches of deleted assets in `Library/Artifacts` until the editor restarts.
**Clean Import Cache…** restarts the editor so it drops them, or (Windows) deletes the whole
cache and lets Unity reimport the project.

## Duplicate Files

`Tools → Unused Asset Finder → Duplicate Files`

Lists files under `Assets` whose contents are byte-for-byte identical — the same texture
shipped with several packages, for example — with the space the extra copies take. Sets whose
copies are imported with different settings are marked.

It is a report and changes nothing. Copies that nothing uses show up in *Unused Assets* and can
be removed there. To drop a copy that is in use, first point whatever uses it at another copy.

## Texture Report

`Tools → Unused Asset Finder → Texture Report`

Lists textures by the video memory they take as imported for the current build platform, with
size, format, mipmaps and the size of the source image; uncompressed textures are marked.
*Only Used* hides textures that nothing uses (those are for *Unused Assets* to remove).

It is a report and changes nothing. Video memory is an estimate from the imported size and
format.

## Known issues

- Unity 6 may log `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'`
  now and then while a window draws text in a non-Latin language. It comes from the editor's
  own font cache and is harmless.

## Development

EditMode tests live in `Tests/Editor`. To run them, add the package to a project and list it
under `testables` in `Packages/manifest.json`:

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

They build temporary fixtures in `Assets/__UnusedAssetFinderTests*` and remove them afterwards.

Interface text is written in English in the code (`L.T("…")`); the other languages are in
`Editor/Localization/Translations*.cs`. A test fails when a text has no translation.

This readme is translated into the same languages in `.docs` (a folder Unity does not
import). The translations are machine-made; when this file changes, they have to be updated by
hand.

**Releasing.** Raise `version` in `package.json`, push, then either run the *Release* workflow
(Actions → Release → Run workflow) or publish a release on the Releases page with the version
as its tag (`0.3.1` or `v0.3.1`). Either way the workflow builds the package zip and the
`.unitypackage`, puts them on the release and republishes the VCC listing on GitHub Pages. Pages has to be set up once:
Settings → Pages → Source: *GitHub Actions* (not *Deploy from a branch*).

## License

Copyright (C) 2026 Pacmard

This program is free software: you can redistribute it and/or modify it under the terms of the
[GNU General Public License](LICENSE.txt) as published by the Free Software Foundation, either
version 3 of the License, or (at your option) any later version.

**Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any
covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with
the libraries and packages that Unity Technologies distributes with them (or modified versions
of those), containing parts covered by the terms of their own licenses, the licensors of this
Program grant you additional permission to convey the resulting work. This permission covers
only those parts: the Program itself and every work based on it stay under the GNU General
Public License.

Other software in the same Unity project that neither contains this Program's code nor is used
by it — the VRChat SDK, other tools, your assets — is a separate work, and this license does
not apply to it.

In short: you may use, change and share it, but whoever distributes it or a version based on
it — for free or for money — has to pass on the complete source code under this same license.

**Why the GPL and not a public-domain license such as the Unlicense.** A public-domain license
would let anyone take this code, close the source and sell the result as their own product.
The GPL rules that out: every fork that gets published has to stay open source under the same
terms, so whatever is built on this tool remains available to everyone.

**The author will never charge money for this tool.** It is free here and will stay free. If
you see it being sold somewhere, that is not the author — and the seller still owes you the
full source code under the GPL.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY;
without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See
the GNU General Public License for more details.
