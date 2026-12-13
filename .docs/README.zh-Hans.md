# Unused Asset Finder

[English](../README.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · **简体中文** · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Español](README.es.md) · [Português](README.pt.md)

*这是机器翻译。如与[英文版](../README.md)有出入，以英文版为准。*

> [!CAUTION]
> # ⚠️ 使用前请备份你的项目 ⚠️
>
> 本工具会把文件移出你的项目。在用它移除任何东西**之前**，请把整个项目文件夹复制到安全的地方（或提交到版本控制）。

> [!WARNING]
> **本项目是在 AI（Claude）的大量协助下编写的。** 作者不对代码质量作任何担保，并且制作这个工具纯粹是为了满足自己的需要，因此不保证提供支持。
>
> - **AI 只写了代码和文字，没有别的。** 本项目中没有任何模型、纹理、图片或其他生成的资源。
> - **工具本身不使用 AI，也不向任何地方发送任何内容。** 它完全在你的电脑上运行，不发起任何网络请求；你的资源不会离开你的电脑。
> - **界面翻译是机器翻译**，未经母语者校对。欢迎指正。
> - **你的文件不会被直接删除。** 默认情况下，被移除的内容会移到 `Assets` 旁边的备份文件夹，并可通过 *备份…* 菜单放回；两个报告不会改动任何东西。尽管如此，使用风险仍由你自行承担，请保留项目的备份。
> - **它是免费的，并将一直免费。** 作者永远不会为这个工具收费，许可证也不允许其他人把它闭源后出售：参见[许可证](#许可证)。
> - 这条声明特意放在最上面：如果你回避用 AI 制作的项目，可以在这里决定不使用它。

用于清理 Unity 项目的编辑器工具，适用于堆积了大量导入资源（Booth 资源包、着色器库、旧版本头像）的项目：

- **Unused Assets** — 找出没有被任何东西使用的资源文件，并把它们移出项目，放进可以从中恢复的备份文件夹；
- **Duplicate Files** — 列出内容完全相同的文件；
- **Texture Report** — 显示哪些纹理占用的显存和磁盘空间最多。

可在 Unity **2022.3**（VRChat）和 **Unity 6** 中使用。不依赖 VRChat SDK、VRCFury 或 Modular Avatar：它们的组件与其他组件一样被读取。

界面语言：English、Русский、日本語、简体中文、한국어、Deutsch、Español、Português。语言跟随系统；每个窗口顶部的下拉框可以更改它。

## 安装

**VRChat Creator Companion。** 打开 <https://pacmard.github.io/UnusedAssetFinder/> 并点击 *Add to VRChat Creator Companion*，或者在 VCC 中手动添加仓库（Settings → Packages → Add Repository）：

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

然后在 *Manage Project* 中把 **Unused Asset Finder** 添加到项目。

**Package Manager，git URL。** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage。** 从[最新发布](https://github.com/Pacmard/UnusedAssetFinder/releases/latest)下载 `com.pacmard.unused-asset-finder-<版本>.unitypackage` 并打开它（或 Assets → Import Package → Custom Package…）。它会安装到 `Assets/UnusedAssetFinder`；导入较新的版本会替换旧版本。

**手动。** 把 `Editor` 文件夹复制到 `Assets` 下的任意位置。

请只使用一种安装方式，不要同时用两种：项目里有两份工具会发生冲突。

三个工具都在 `Tools → Unused Asset Finder` 下。

## Unused Assets — 未使用的资源

`Tools → Unused Asset Finder → Unused Assets`

列出项目中没有被任何东西使用的资源文件，并把你选中的文件移出项目。

如果能从以下任何一处到达某个资源，它就算作**已使用**：

- `Assets` 下的任何场景 — 对象、组件（包括隐藏字段和第三方组件）、材质以及它们从以前用过的着色器保留下来的纹理、着色器的默认纹理、动画控制器、同步层、覆盖控制器、替换材质的动画片段、ScriptableObject、预制件实例及其来源预制件、烘焙光照；
- 项目设置 — 图标、启动画面标志、光标、渲染管线资源、预加载资源；
- `Resources` 文件夹中的资源，或分配给 AssetBundle 的资源；
- 任何预制件，无论是否放在场景中（选项，默认开启）；
- 文本：保存着资源 GUID 或路径（`Assets/…`）的字段，也包括 JSON 这类较长文本中的内容。Addressables 和许多工具就是这样引用资源的；
- Addressables 设置（`Assets/AddressableAssetsData`）：每个组的每个条目，包括整个文件夹。

默认检查材质和纹理；模型、网格、动画（片段、控制器、头像遮罩）、音频和预制件可以在设置中开启。

**不跟踪：** 来自代码的引用（`Resources.Load("name")`、运行时拼出的路径）。请把这类文件夹加入排除列表。

### 使用方法

1. 把绝不能动的文件夹（例如着色器库）添加到 *排除的文件夹*。
2. **扫描项目**。如果有未保存的场景，会先询问是否保存；扫描会打开每个场景，结束后恢复原先打开的场景。
3. 查看列表 — 按类型，或 **按文件夹**，后者会显示每个文件夹有多少未被使用（“已检查的文件全部未使用（214）”是被弃用的 Booth 资源包的典型情况）。**从大到小** 按文件大小排序。

   导入的服装会附带预制件，即使这套服装没有穿在任何头像上，这些预制件也会让服装的材质和纹理保持“已使用”。扫描之后，窗口会告诉你有多少文件、多少磁盘空间**仅被未放入任何场景的预制件使用**。**也列出它们** 会在不重新扫描的情况下把它们加入列表（这会关闭预制件选项）。预制件本身会保留；删除它们使用的内容会让它们丢失材质，所以请只对你不再需要的服装这样做。
4. 勾选要移除的内容。*全选* 会跳过 **可能被脚本使用** 这一组（`Resources`、`Editor`、`Gizmos`、`Editor Default Resources` 中的资源）；如果你确定，可以手动勾选它们。
5. **将所选项移到备份文件夹**。

想知道某个东西为什么*不在*列表里？把它拖到 **为什么被使用？** 中，就能看到让它保持已使用的引用链。

**导出** 会把列表复制到剪贴板或保存为 CSV。

### 安全性

- 被删除的文件会连同文件夹结构和 `.meta` 文件一起移到 `Assets` 旁边的 `UnusedAssets_Backup/<日期>/`。**备份…** 会列出各个备份及其大小；*恢复* 会把其中一个移回去 — GUID 保持不变，因此所有引用都会重新生效。如果项目使用版本控制，请把该文件夹加入 `.gitignore`。（也可以改用回收站。）
- 备份在你删除之前会一直占用磁盘空间：**备份… → 永久删除…**，或 *删除全部备份*。当备份达到 1 GB 时窗口会提醒你。
- 在以下情况下删除功能会被禁用：有场景无法扫描（文件损坏、未解决的合并冲突）、扫描被取消，或扫描之后项目发生了变化。
- **脚本缺失**的组件无法读取，所以只被它们引用的内容看起来是未使用的。这通常意味着项目中没有安装 VRChat SDK / VRCFury / Modular Avatar。工具会发出警告，并在删除前要求明确确认。

### 取回磁盘空间

在编辑器重启之前，Unity 会把已删除资源的导入缓存保留在 `Library/Artifacts` 中。**清理导入缓存…** 会重启编辑器以丢弃这些缓存，或者（Windows）删除整个缓存并让 Unity 重新导入项目。

## Duplicate Files — 重复文件

`Tools → Unused Asset Finder → Duplicate Files`

列出 `Assets` 下内容逐字节完全相同的文件（例如随多个资源包附带的同一张纹理），以及多余副本占用的空间。副本的导入设置不一致的组会被标出。

这是一个报告，不会改动任何东西。没有被任何东西使用的副本会出现在 *Unused Assets* 中，可以在那里移除。要去掉一个正在使用的副本，请先把使用它的对象改为指向另一个副本。

## Texture Report — 纹理报告

`Tools → Unused Asset Finder → Texture Report`

按纹理在当前构建平台的导入结果所占用的显存列出纹理，并显示尺寸、格式、mipmap 和源图像的大小；未压缩的纹理会被标出。*仅已使用* 会隐藏没有被任何东西使用的纹理（这些交给 *Unused Assets* 移除）。

这是一个报告，不会改动任何东西。显存是根据导入后的尺寸和格式估算的。

## 已知问题

- 当窗口用非拉丁文字绘制文本时，Unity 6 偶尔会在控制台输出 `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'`。它来自编辑器自身的字体缓存，没有危害。

## 开发

EditMode 测试位于 `Tests/Editor`。要运行它们，请把包添加到项目中，并在 `Packages/manifest.json` 的 `testables` 中列出它：

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

测试会在 `Assets/__UnusedAssetFinderTests*` 中创建临时数据，并在结束后删除。

界面文本在代码中用英文编写（`L.T("…")`）；其他语言位于 `Editor/Localization/Translations*.cs`。如果某条文本没有翻译，测试会失败。

本 README 的翻译位于 `.docs`（Unity 不会导入的文件夹）。它们是机器翻译；英文 README 有改动时，需要手动更新。

**发布。** 提高 `package.json` 中的 `version` 并推送，然后运行 *Release* 工作流（Actions → Release → Run workflow），或者在 Releases 页面发布一个以版本号为标签（`0.3.1` 或 `v0.3.1`）的发布。无论哪种方式，工作流都会构建包的 zip 和 `.unitypackage`，把它们附加到发布上，并重新发布 GitHub Pages 上的 VCC 列表。Pages 需要设置一次：Settings → Pages → Source: *GitHub Actions*（不是 *Deploy from a branch*）。

## 许可证

Copyright (C) 2026 Pacmard

本程序是自由软件：你可以依据 Free Software Foundation 发布的 [GNU General Public License](../LICENSE.txt) 的条款重新分发和/或修改它，可以选择该许可证的第 3 版，或（由你选择）任何更新的版本。

**依据 GNU GPL 第 3 版第 7 条的附加许可。** 只有这项许可的英文原文具有效力：

> **Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with the libraries and packages that Unity Technologies distributes with them (or modified versions of those), containing parts covered by the terms of their own licenses, the licensors of this Program grant you additional permission to convey the resulting work. This permission covers only those parts: the Program itself and every work based on it stay under the GNU General Public License.

大意：允许把本程序与 Unity Editor、Unity Engine 以及 Unity Technologies 随它们分发的库和包组合在一起，并分发由此得到的成果。这项许可只涉及这些部分：程序本身以及基于它的一切作品仍然受 GNU General Public License 约束。

同一 Unity 项目中既不包含本程序代码、也不被本程序使用的其他软件（VRChat SDK、其他工具、你的资源）是独立的作品，本许可证不适用于它们。

简而言之：你可以使用、修改和分享它，但任何分发它或其衍生版本的人，无论免费还是收费，都必须以同一许可证提供完整的源代码。

**为什么用 GPL，而不是像 Unlicense 这样的公有领域许可证。** 公有领域许可证会允许任何人拿走这些代码、闭源，并把成果当作自己的产品出售。GPL 排除了这种做法：每一个公开发布的分支都必须以相同的条款保持开源，因此基于本工具构建的一切都会继续对所有人开放。

**作者永远不会为这个工具收费。** 它在这里是免费的，并将一直免费。如果你看到它在某处被出售，那不是作者，而且卖家仍然有义务依据 GPL 向你提供完整的源代码。

分发本程序是希望它有用，但不提供任何担保；甚至没有适销性或适用于特定用途的默示担保。详情请参阅 GNU General Public License。
