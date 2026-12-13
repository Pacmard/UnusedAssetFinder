using System.Collections.Generic;

namespace Pacmard.UnusedAssetFinder
{
    // Order of the translations: Russian, Japanese, Simplified Chinese, Korean, German, Spanish, Portuguese.
    internal static partial class Translations
    {
        private static void AddMainWindow(Dictionary<string, string[]> t)
        {
            // ---- asset kinds
            Add(t, "Materials", "Материалы", "マテリアル", "材质", "머티리얼", "Materialien", "Materiales", "Materiais");
            Add(t, "Textures", "Текстуры", "テクスチャ", "纹理", "텍스처", "Texturen", "Texturas", "Texturas");
            Add(t, "Models", "Модели", "モデル", "模型", "모델", "Modelle", "Modelos", "Modelos");
            Add(t, "Meshes", "Меши", "メッシュ", "网格", "메시", "Meshes", "Mallas", "Malhas");
            Add(t, "Animations", "Анимации", "アニメーション", "动画", "애니메이션", "Animationen", "Animaciones", "Animações");
            Add(t, "Audio", "Звук", "オーディオ", "音频", "오디오", "Audio", "Audio", "Áudio");
            Add(t, "Prefabs", "Префабы", "プレハブ", "预制件", "프리팹", "Prefabs", "Prefabs", "Prefabs");

            // ---- top of the window
            Add(t, "Finds asset files that nothing uses: no scene in Assets, no prefab (option below), no project setting, no asset in a Resources folder, no AssetBundle or Addressables entry. References are followed through materials, animations and components of any package (VRChat SDK, VRCFury, Modular Avatar), including asset GUIDs and paths stored as text.",
                "Находит файлы ассетов, которые ничем не используются: ни сценами в Assets, ни префабами (опция ниже), ни настройками проекта, ни ассетами в папках Resources, ни записями AssetBundle или Addressables. Ссылки отслеживаются через материалы, анимации и компоненты любых пакетов (VRChat SDK, VRCFury, Modular Avatar), включая GUID и пути ассетов, записанные текстом.",
                "どこからも使われていないアセットファイルを探します。Assets 内のシーン、プレハブ（下のオプション）、プロジェクト設定、Resources フォルダー内のアセット、AssetBundle や Addressables の登録のいずれからも参照されていないものです。参照はマテリアル、アニメーション、あらゆるパッケージ（VRChat SDK、VRCFury、Modular Avatar）のコンポーネントをたどり、テキストとして保存されたアセットの GUID やパスも対象になります。",
                "查找没有被任何内容使用的资源文件：Assets 中的场景、预制件（见下方选项）、项目设置、Resources 文件夹中的资源、AssetBundle 或 Addressables 条目都未使用它们。引用会沿着材质、动画以及任意包（VRChat SDK、VRCFury、Modular Avatar）的组件追踪，也包括以文本保存的资源 GUID 和路径。",
                "어디에서도 쓰이지 않는 에셋 파일을 찾습니다. Assets의 씬, 프리팹(아래 옵션), 프로젝트 설정, Resources 폴더의 에셋, AssetBundle 또는 Addressables 항목 어디에서도 사용하지 않는 파일입니다. 참조는 머티리얼, 애니메이션, 모든 패키지(VRChat SDK, VRCFury, Modular Avatar)의 컴포넌트를 따라 추적하며, 텍스트로 저장된 에셋 GUID와 경로도 포함합니다.",
                "Findet Asset-Dateien, die nichts benutzt: keine Szene in Assets, kein Prefab (Option unten), keine Projekteinstellung, kein Asset in einem Resources-Ordner, kein AssetBundle- oder Addressables-Eintrag. Referenzen werden über Materialien, Animationen und Komponenten beliebiger Pakete (VRChat SDK, VRCFury, Modular Avatar) verfolgt, einschließlich als Text gespeicherter Asset-GUIDs und -Pfade.",
                "Encuentra archivos de assets que nada usa: ninguna escena de Assets, ningún prefab (opción de abajo), ningún ajuste del proyecto, ningún asset de una carpeta Resources ni ninguna entrada de AssetBundle o Addressables. Las referencias se siguen a través de materiales, animaciones y componentes de cualquier paquete (VRChat SDK, VRCFury, Modular Avatar), incluidos los GUID y rutas de assets guardados como texto.",
                "Encontra arquivos de assets que nada usa: nenhuma cena em Assets, nenhum prefab (opção abaixo), nenhuma configuração do projeto, nenhum asset em uma pasta Resources, nenhuma entrada de AssetBundle ou Addressables. As referências são seguidas por materiais, animações e componentes de qualquer pacote (VRChat SDK, VRCFury, Modular Avatar), incluindo GUIDs e caminhos de assets guardados como texto.");

            Add(t, "Not tracked: assets that only code refers to. Add such folders to the exclusion list.",
                "Не отслеживаются ассеты, на которые ссылается только код. Добавьте такие папки в список исключений.",
                "追跡されないもの: コードからのみ参照されるアセット。そのようなフォルダーは除外リストに追加してください。",
                "无法追踪：仅由代码引用的资源。请将此类文件夹加入排除列表。",
                "추적되지 않는 항목: 코드에서만 참조하는 에셋. 그런 폴더는 제외 목록에 추가하세요.",
                "Nicht erfasst: Assets, auf die nur Code verweist. Füge solche Ordner zur Ausschlussliste hinzu.",
                "No se rastrean los assets a los que solo hace referencia el código. Añade esas carpetas a la lista de exclusión.",
                "Não rastreado: assets referenciados apenas por código. Adicione essas pastas à lista de exclusão.");

            Add(t, "Settings", "Настройки", "設定", "设置", "설정", "Einstellungen", "Ajustes", "Configurações");
            Add(t, "Rescan Project", "Сканировать заново", "プロジェクトを再スキャン", "重新扫描项目", "프로젝트 다시 스캔", "Projekt erneut scannen", "Volver a analizar el proyecto", "Analisar o projeto novamente");
            Add(t, "Scan Project", "Сканировать проект", "プロジェクトをスキャン", "扫描项目", "프로젝트 스캔", "Projekt scannen", "Analizar proyecto", "Analisar projeto");
            Add(t, "Backups…", "Резервные копии…", "バックアップ…", "备份…", "백업…", "Backups…", "Copias de seguridad…", "Backups…");
            Add(t, "Clean Import Cache…", "Очистить кэш импорта…", "インポートキャッシュを削除…", "清理导入缓存…", "임포트 캐시 정리…", "Import-Cache bereinigen…", "Limpiar caché de importación…", "Limpar cache de importação…");

            Add(t, "The backup folder holds {0} in {1} backup(s). Delete the ones you no longer need via 'Backups…'.",
                "Папка резервных копий занимает {0} (копий: {1}). Удалите ненужные через «Резервные копии…».",
                "バックアップフォルダーには {1} 件のバックアップで {0} あります。不要なものは「バックアップ…」から削除してください。",
                "备份文件夹中有 {1} 个备份，共占用 {0}。请通过“备份…”删除不再需要的备份。",
                "백업 폴더에 백업 {1}개, 총 {0}가 있습니다. 필요 없는 백업은 '백업…'에서 삭제하세요.",
                "Der Backup-Ordner enthält {0} in {1} Backup(s). Lösche nicht mehr benötigte über „Backups…“.",
                "La carpeta de copias de seguridad ocupa {0} en {1} copia(s). Elimina las que ya no necesites desde «Copias de seguridad…».",
                "A pasta de backups ocupa {0} em {1} backup(s). Exclua os que não precisa mais em “Backups…”.");

            Add(t, "The project or a scene changed after this scan, so the list may name assets that are in use now. Rescan before deleting.",
                "После сканирования проект или сцена изменились, поэтому в списке могут быть ассеты, которые теперь используются. Просканируйте заново перед удалением.",
                "このスキャンの後にプロジェクトまたはシーンが変更されたため、現在使用中のアセットがリストに含まれている可能性があります。削除する前に再スキャンしてください。",
                "此次扫描之后项目或场景发生了变化，列表中可能包含现在已被使用的资源。请在删除前重新扫描。",
                "이 스캔 이후 프로젝트나 씬이 변경되어 목록에 현재 사용 중인 에셋이 포함될 수 있습니다. 삭제하기 전에 다시 스캔하세요.",
                "Das Projekt oder eine Szene hat sich nach diesem Scan geändert, daher kann die Liste Assets enthalten, die jetzt benutzt werden. Scanne vor dem Löschen erneut.",
                "El proyecto o una escena cambió después de este análisis, así que la lista puede incluir assets que ahora están en uso. Vuelve a analizar antes de eliminar.",
                "O projeto ou uma cena mudou depois desta análise, então a lista pode conter assets que agora estão em uso. Analise novamente antes de excluir.");

            Add(t, "The settings changed after this scan. Rescan to apply them.",
                "Настройки изменились после сканирования. Просканируйте заново, чтобы применить их.",
                "このスキャンの後に設定が変更されました。反映するには再スキャンしてください。",
                "此次扫描之后设置已更改。请重新扫描以应用。",
                "이 스캔 이후 설정이 변경되었습니다. 적용하려면 다시 스캔하세요.",
                "Die Einstellungen wurden nach diesem Scan geändert. Scanne erneut, um sie anzuwenden.",
                "Los ajustes cambiaron después de este análisis. Vuelve a analizar para aplicarlos.",
                "As configurações mudaram depois desta análise. Analise novamente para aplicá-las.");

            // ---- settings
            Add(t, "Asset types to check", "Проверяемые типы ассетов", "確認するアセットの種類", "要检查的资源类型", "확인할 에셋 종류", "Zu prüfende Asset-Typen", "Tipos de assets a revisar", "Tipos de assets a verificar");

            Add(t, "Which kinds of files may be listed as unused.",
                "Какие виды файлов могут попасть в список неиспользуемых.",
                "未使用として表示する対象のファイルの種類です。",
                "哪些类型的文件可以被列为未使用。",
                "미사용으로 표시할 수 있는 파일 종류입니다.",
                "Welche Dateiarten als unbenutzt aufgeführt werden dürfen.",
                "Qué tipos de archivos pueden aparecer como no usados.",
                "Quais tipos de arquivos podem aparecer como não usados.");

            Add(t, "Treat every prefab, and everything it references, as used (recommended)",
                "Считать все префабы и всё, на что они ссылаются, используемыми (рекомендуется)",
                "すべてのプレハブとその参照先を使用中として扱う（推奨）",
                "将所有预制件及其引用的内容视为已使用（推荐）",
                "모든 프리팹과 그 참조 대상을 사용 중으로 취급(권장)",
                "Jedes Prefab und alles, was es referenziert, als benutzt behandeln (empfohlen)",
                "Tratar todos los prefabs, y todo lo que referencian, como usados (recomendado)",
                "Tratar todos os prefabs, e tudo o que referenciam, como usados (recomendado)");

            Add(t, "When off, assets used only by prefabs that are not placed in any scene are listed as unused.",
                "Если выключено, ассеты, которые используются только префабами, не размещёнными ни в одной сцене, попадают в список неиспользуемых.",
                "オフの場合、どのシーンにも配置されていないプレハブだけが使うアセットは未使用として表示されます。",
                "关闭后，仅被未放入任何场景的预制件使用的资源会被列为未使用。",
                "끄면 어떤 씬에도 배치되지 않은 프리팹에서만 쓰이는 에셋이 미사용으로 표시됩니다.",
                "Wenn aus, erscheinen Assets als unbenutzt, die nur von Prefabs benutzt werden, die in keiner Szene platziert sind.",
                "Si está desactivado, los assets que solo usan prefabs no colocados en ninguna escena aparecen como no usados.",
                "Quando desativado, os assets usados apenas por prefabs que não estão em nenhuma cena aparecem como não usados.");

            Add(t, "When deleting", "При удалении", "削除時の動作", "删除时", "삭제할 때", "Beim Löschen", "Al eliminar", "Ao excluir");

            Add(t, "The backup folder keeps .meta files, so restored assets keep their GUIDs and references.",
                "В папке резервных копий сохраняются файлы .meta, поэтому у восстановленных ассетов остаются прежние GUID и ссылки.",
                "バックアップフォルダーには .meta ファイルも保存されるため、復元したアセットの GUID と参照は維持されます。",
                "备份文件夹会保留 .meta 文件，因此恢复后的资源仍保有原来的 GUID 和引用。",
                "백업 폴더에 .meta 파일도 보관되므로 복원한 에셋의 GUID와 참조가 그대로 유지됩니다.",
                "Der Backup-Ordner behält die .meta-Dateien, daher behalten wiederhergestellte Assets ihre GUIDs und Referenzen.",
                "La carpeta de copias de seguridad conserva los archivos .meta, así que los assets restaurados mantienen sus GUID y referencias.",
                "A pasta de backups mantém os arquivos .meta, então os assets restaurados conservam seus GUIDs e referências.");

            Add(t, "Move to {0} (restorable)", "Переместить в {0} (можно восстановить)", "{0} に移動（復元可能）", "移动到 {0}（可恢复）", "{0}(으)로 이동(복원 가능)", "Nach {0} verschieben (wiederherstellbar)", "Mover a {0} (recuperable)", "Mover para {0} (recuperável)");
            Add(t, "Move to Recycle Bin", "Переместить в корзину", "ごみ箱に移動", "移到回收站", "휴지통으로 이동", "In den Papierkorb verschieben", "Mover a la papelera", "Mover para a lixeira");
            Add(t, "Remove folders left empty", "Удалять опустевшие папки", "空になったフォルダーを削除", "移除变空的文件夹", "비게 된 폴더 제거", "Leer gewordene Ordner entfernen", "Quitar las carpetas que queden vacías", "Remover pastas que ficarem vazias");

            Add(t, "Excluded folders (e.g. shader libraries with bundled default textures)",
                "Исключённые папки (например, библиотеки шейдеров со встроенными текстурами)",
                "除外フォルダー（例: 既定テクスチャを同梱したシェーダーライブラリ）",
                "排除的文件夹（例如自带默认纹理的着色器库）",
                "제외 폴더(예: 기본 텍스처가 포함된 셰이더 라이브러리)",
                "Ausgeschlossene Ordner (z. B. Shader-Bibliotheken mit mitgelieferten Standardtexturen)",
                "Carpetas excluidas (p. ej., bibliotecas de shaders con texturas incluidas)",
                "Pastas excluídas (p. ex., bibliotecas de shaders com texturas padrão incluídas)");

            Add(t, "⚠ not found", "⚠ не найдена", "⚠ 見つかりません", "⚠ 未找到", "⚠ 찾을 수 없음", "⚠ nicht gefunden", "⚠ no existe", "⚠ não encontrada");

            Add(t, "No such folder in this project (expected e.g. Assets/Shaders). It excludes nothing.",
                "В проекте нет такой папки (ожидается, например, Assets/Shaders). Она ничего не исключает.",
                "このプロジェクトにそのフォルダーはありません（例: Assets/Shaders）。何も除外されません。",
                "项目中没有这个文件夹（应类似 Assets/Shaders）。它不会排除任何内容。",
                "이 프로젝트에 해당 폴더가 없습니다(예: Assets/Shaders). 아무것도 제외하지 않습니다.",
                "Diesen Ordner gibt es im Projekt nicht (erwartet z. B. Assets/Shaders). Er schließt nichts aus.",
                "No existe esa carpeta en el proyecto (se espera, p. ej., Assets/Shaders). No excluye nada.",
                "Essa pasta não existe no projeto (esperado, p. ex., Assets/Shaders). Ela não exclui nada.");

            Add(t, "+ Add Folder", "+ Добавить папку", "+ フォルダーを追加", "+ 添加文件夹", "+ 폴더 추가", "+ Ordner hinzufügen", "+ Añadir carpeta", "+ Adicionar pasta");
            Add(t, "Select folder to exclude", "Выберите папку для исключения", "除外するフォルダーを選択", "选择要排除的文件夹", "제외할 폴더 선택", "Auszuschließenden Ordner wählen", "Selecciona la carpeta que quieres excluir", "Selecione a pasta a excluir da análise");

            Add(t, "The folder must be inside the current project.",
                "Папка должна находиться внутри текущего проекта.",
                "フォルダーは現在のプロジェクト内にある必要があります。",
                "文件夹必须位于当前项目内。",
                "폴더는 현재 프로젝트 안에 있어야 합니다.",
                "Der Ordner muss im aktuellen Projekt liegen.",
                "La carpeta debe estar dentro del proyecto actual.",
                "A pasta deve estar dentro do projeto atual.");

            Add(t, "These excluded folders do not exist and excluded nothing: {0}",
                "Этих исключённых папок не существует, они ничего не исключили: {0}",
                "次の除外フォルダーは存在せず、何も除外されませんでした: {0}",
                "以下排除文件夹不存在，未排除任何内容：{0}",
                "다음 제외 폴더는 존재하지 않아 아무것도 제외하지 않았습니다: {0}",
                "Diese ausgeschlossenen Ordner existieren nicht und haben nichts ausgeschlossen: {0}",
                "Estas carpetas excluidas no existen y no excluyeron nada: {0}",
                "Estas pastas excluídas não existem e não excluíram nada: {0}");

            // ---- results
            Add(t, "⚠ may be used by scripts", "⚠ может использоваться скриптами", "⚠ スクリプトから使われる可能性あり", "⚠ 可能被脚本使用", "⚠ 스크립트에서 사용할 수 있음", "⚠ wird evtl. von Skripten benutzt", "⚠ puede que lo usen scripts", "⚠ pode ser usado por scripts");

            Add(t, "Scenes scanned: {0}. Files checked: {1}. Used: {2}. Unused: {3} ({4}).",
                "Сцен просканировано: {0}. Файлов проверено: {1}. Используется: {2}. Не используется: {3} ({4}).",
                "スキャンしたシーン: {0}。確認したファイル: {1}。使用中: {2}。未使用: {3}（{4}）。",
                "已扫描场景：{0}。已检查文件：{1}。已使用：{2}。未使用：{3}（{4}）。",
                "스캔한 씬: {0}. 확인한 파일: {1}. 사용 중: {2}. 미사용: {3} ({4}).",
                "Gescannte Szenen: {0}. Geprüfte Dateien: {1}. Benutzt: {2}. Unbenutzt: {3} ({4}).",
                "Escenas analizadas: {0}. Archivos revisados: {1}. Usados: {2}. No usados: {3} ({4}).",
                "Cenas analisadas: {0}. Arquivos verificados: {1}. Usados: {2}. Não usados: {3} ({4}).");

            Add(t, "{0} more file(s), {1}, are needed only by prefabs that are not placed in any scene. They are not listed because every prefab is treated as used.",
                "Ещё файлов: {0} ({1}) — они нужны только префабам, которых нет ни в одной сцене. Их нет в списке, потому что все префабы считаются используемыми.",
                "さらに {0} 個のファイル（{1}）が、どのシーンにも配置されていないプレハブからのみ使われています。すべてのプレハブを使用中として扱っているため、リストには表示されていません。",
                "另有 {0} 个文件（{1}）仅被未放入任何场景的预制件使用。由于所有预制件都被视为已使用，它们未被列出。",
                "파일 {0}개({1})가 어떤 씬에도 배치되지 않은 프리팹에서만 쓰입니다. 모든 프리팹을 사용 중으로 취급하고 있어 목록에 표시되지 않았습니다.",
                "{0} weitere Datei(en), {1}, werden nur von Prefabs gebraucht, die in keiner Szene platziert sind. Sie sind nicht aufgeführt, weil jedes Prefab als benutzt gilt.",
                "{0} archivo(s) más, {1}, solo los necesitan prefabs que no están colocados en ninguna escena. No aparecen en la lista porque todos los prefabs se tratan como usados.",
                "Mais {0} arquivo(s), {1}, são necessários apenas para prefabs que não estão em nenhuma cena. Eles não aparecem na lista porque todos os prefabs são tratados como usados.");

            Add(t, "List them too", "Показать и их", "それらも表示", "也列出它们", "이것도 표시", "Auch auflisten", "Mostrarlos también", "Listar também");

            Add(t, "Why is it used?", "Почему используется?", "なぜ使用中？", "为什么被使用？", "왜 사용 중인가요?", "Warum wird es benutzt?", "¿Por qué se usa?", "Por que é usado?");

            Add(t, "Drop any asset here to see what keeps it out of the list.",
                "Перетащите сюда любой ассет, чтобы увидеть, из-за чего его нет в списке.",
                "アセットをここにドロップすると、リストに出ない理由を確認できます。",
                "将任意资源拖到这里，查看它为何不在列表中。",
                "에셋을 여기에 놓으면 목록에 나오지 않는 이유를 볼 수 있습니다.",
                "Ziehe ein Asset hierher, um zu sehen, was es aus der Liste heraushält.",
                "Suelta aquí cualquier asset para ver qué lo mantiene fuera de la lista.",
                "Solte aqui qualquer asset para ver o que o mantém fora da lista.");

            Add(t, "Nothing uses it: it is in the list below.",
                "Его ничто не использует: он есть в списке ниже.",
                "どこからも使われていません。下のリストに含まれています。",
                "没有任何内容使用它：它在下方列表中。",
                "아무 데서도 사용하지 않습니다. 아래 목록에 있습니다.",
                "Nichts benutzt es: Es steht in der Liste unten.",
                "Nada lo usa: está en la lista de abajo.",
                "Nada o usa: ele está na lista abaixo.");

            Add(t, "The last scan found nothing that uses it.",
                "Последнее сканирование не нашло ничего, что его использует.",
                "前回のスキャンでは、これを使用しているものは見つかりませんでした。",
                "上次扫描未发现任何内容使用它。",
                "마지막 스캔에서 이것을 사용하는 항목을 찾지 못했습니다.",
                "Der letzte Scan hat nichts gefunden, das es benutzt.",
                "El último análisis no encontró nada que lo use.",
                "A última análise não encontrou nada que o use.");

            Add(t, "← used by {0}", "← используется в {0}", "← {0} が使用", "← 被 {0} 使用", "← {0}에서 사용", "← benutzt von {0}", "← usado por {0}", "← usado por {0}");
            Add(t, "Reason: {0}", "Причина: {0}", "理由: {0}", "原因：{0}", "이유: {0}", "Grund: {0}", "Motivo: {0}", "Motivo: {0}");

            Add(t, "a reference the scan did not record",
                "ссылка, которую сканирование не записало",
                "スキャンで記録されなかった参照",
                "扫描未记录的引用",
                "스캔이 기록하지 않은 참조",
                "eine Referenz, die der Scan nicht aufgezeichnet hat",
                "una referencia que el análisis no registró",
                "uma referência que a análise não registrou");

            Add(t, "⚠ May be used by scripts — not included in Select All ({0}, {1})",
                "⚠ Может использоваться скриптами — «Выбрать все» их не отмечает ({0}, {1})",
                "⚠ スクリプトから使われる可能性あり —「すべて選択」の対象外（{0}、{1}）",
                "⚠ 可能被脚本使用 — 不包含在“全选”中（{0}，{1}）",
                "⚠ 스크립트에서 사용할 수 있음 — '모두 선택'에 포함되지 않음 ({0}, {1})",
                "⚠ Wird evtl. von Skripten benutzt — nicht in „Alle auswählen“ enthalten ({0}, {1})",
                "⚠ Puede que los usen scripts — no se incluyen en «Seleccionar todo» ({0}, {1})",
                "⚠ Podem ser usados por scripts — não incluídos em “Selecionar tudo” ({0}, {1})");

            Add(t, "{0} — {1} unused", "{0} — не используется: {1}", "{0} — 未使用 {1} 件", "{0} — {1} 个未使用", "{0} — 미사용 {1}개", "{0} — {1} unbenutzt", "{0} — {1} sin usar", "{0} — {1} não usados");

            Add(t, "{0} — every checked file unused ({1})",
                "{0} — не используется ни один проверенный файл ({1})",
                "{0} — 確認したファイルはすべて未使用（{1}）",
                "{0} — 已检查的文件全部未使用（{1}）",
                "{0} — 확인한 파일 전부 미사용 ({1})",
                "{0} — alle geprüften Dateien unbenutzt ({1})",
                "{0} — ningún archivo revisado está en uso ({1})",
                "{0} — nenhum arquivo verificado está em uso ({1})");

            Add(t, "{0} — {1} of {2} unused ({3}%)",
                "{0} — не используется {1} из {2} ({3}%)",
                "{0} — {2} 件中 {1} 件が未使用（{3}%）",
                "{0} — {2} 个中有 {1} 个未使用（{3}%）",
                "{0} — {2}개 중 {1}개 미사용 ({3}%)",
                "{0} — {1} von {2} unbenutzt ({3}%)",
                "{0} — {1} de {2} sin usar ({3}%)",
                "{0} — {1} de {2} não usados ({3}%)");

            // ---- list toolbar
            Add(t, "By Folder", "По папкам", "フォルダー別", "按文件夹", "폴더별", "Nach Ordner", "Por carpeta", "Por pasta");

            Add(t, "Group the list by folder instead of by asset type.",
                "Группировать список по папкам, а не по типу ассета.",
                "アセットの種類ではなくフォルダーごとにまとめます。",
                "按文件夹而不是资源类型对列表分组。",
                "에셋 종류 대신 폴더별로 목록을 묶습니다.",
                "Liste nach Ordnern statt nach Asset-Typ gruppieren.",
                "Agrupa la lista por carpeta en lugar de por tipo de asset.",
                "Agrupa a lista por pasta em vez de por tipo de asset.");

            Add(t, "Largest First", "Сначала большие", "大きい順", "从大到小", "큰 것부터", "Größte zuerst", "Más grandes primero", "Maiores primeiro");

            Add(t, "Sort by file size instead of by name.",
                "Сортировать по размеру файла, а не по имени.",
                "名前ではなくファイルサイズで並べ替えます。",
                "按文件大小而不是名称排序。",
                "이름 대신 파일 크기로 정렬합니다.",
                "Nach Dateigröße statt nach Namen sortieren.",
                "Ordena por tamaño de archivo en lugar de por nombre.",
                "Ordena por tamanho de arquivo em vez de por nome.");

            Add(t, "Select All", "Выбрать все", "すべて選択", "全选", "모두 선택", "Alle auswählen", "Seleccionar todo", "Selecionar tudo");

            Add(t, "Selects everything shown except assets that may be used by scripts.",
                "Отмечает всё показанное, кроме ассетов, которые могут использоваться скриптами.",
                "スクリプトから使われる可能性のあるアセットを除き、表示中のものをすべて選択します。",
                "选中当前显示的全部内容，但不包括可能被脚本使用的资源。",
                "스크립트에서 사용할 수 있는 에셋을 제외하고 표시된 항목을 모두 선택합니다.",
                "Wählt alles Angezeigte aus, außer Assets, die evtl. von Skripten benutzt werden.",
                "Selecciona todo lo mostrado excepto los assets que quizá usen scripts.",
                "Seleciona tudo o que é mostrado, exceto assets que podem ser usados por scripts.");

            Add(t, "Deselect All", "Снять выбор", "選択を解除", "取消全选", "선택 해제", "Auswahl aufheben", "Deseleccionar todo", "Desmarcar tudo");
            Add(t, "Export", "Экспорт", "エクスポート", "导出", "내보내기", "Exportieren", "Exportar", "Exportar");
            Add(t, "Copy list to clipboard", "Скопировать список в буфер обмена", "リストをクリップボードにコピー", "将列表复制到剪贴板", "목록을 클립보드에 복사", "Liste in die Zwischenablage kopieren", "Copiar la lista al portapapeles", "Copiar a lista para a área de transferência");
            Add(t, "{0}  [{1} selected]", "{0}  [выбрано: {1}]", "{0}  [{1} 件選択]", "{0}  [已选 {1} 个]", "{0}  [{1}개 선택]", "{0}  [{1} ausgewählt]", "{0}  [{1} seleccionados]", "{0}  [{1} selecionados]");
            Add(t, "Copied {0} rows", "Скопировано строк: {0}", "{0} 行をコピーしました", "已复制 {0} 行", "{0}행 복사됨", "{0} Zeilen kopiert", "{0} filas copiadas", "{0} linhas copiadas");

            // ---- deleting
            Add(t, "{0} component(s) have missing scripts and could not be read. I have checked that they do not need the assets I am deleting.",
                "Компонентов с отсутствующими скриптами, которые не удалось прочитать: {0}. Я проверил, что им не нужны удаляемые ассеты.",
                "スクリプトが見つからず読み取れなかったコンポーネントが {0} 個あります。削除するアセットがそれらに不要であることを確認しました。",
                "有 {0} 个组件脚本丢失而无法读取。我已确认它们不需要我要删除的资源。",
                "스크립트가 누락되어 읽지 못한 컴포넌트가 {0}개 있습니다. 삭제할 에셋이 해당 컴포넌트에 필요하지 않음을 확인했습니다.",
                "{0} Komponente(n) haben fehlende Skripte und konnten nicht gelesen werden. Ich habe geprüft, dass sie die zu löschenden Assets nicht brauchen.",
                "{0} componente(s) tienen scripts faltantes y no se pudieron leer. He comprobado que no necesitan los assets que voy a eliminar.",
                "{0} componente(s) têm scripts ausentes e não puderam ser lidos. Verifiquei que eles não precisam dos assets que vou excluir.");

            Add(t, "Move Selected to Recycle Bin ({0}, {1})",
                "Переместить выбранное в корзину ({0}, {1})",
                "選択したものをごみ箱に移動（{0}、{1}）",
                "将所选项移到回收站（{0}，{1}）",
                "선택 항목을 휴지통으로 이동 ({0}, {1})",
                "Auswahl in den Papierkorb verschieben ({0}, {1})",
                "Mover lo seleccionado a la papelera ({0}, {1})",
                "Mover os selecionados para a lixeira ({0}, {1})");

            Add(t, "Move Selected to Backup Folder ({0}, {1})",
                "Переместить выбранное в резервную папку ({0}, {1})",
                "選択したものをバックアップフォルダーに移動（{0}、{1}）",
                "将所选项移到备份文件夹（{0}，{1}）",
                "선택 항목을 백업 폴더로 이동 ({0}, {1})",
                "Auswahl in den Backup-Ordner verschieben ({0}, {1})",
                "Mover lo seleccionado a la carpeta de copias ({0}, {1})",
                "Mover os selecionados para a pasta de backup ({0}, {1})");

            Add(t, "Move {0} asset(s), {1}, to the Recycle Bin?",
                "Переместить ассеты ({0} шт., {1}) в корзину?",
                "{0} 個のアセット（{1}）をごみ箱に移動しますか？",
                "要将 {0} 个资源（{1}）移到回收站吗？",
                "에셋 {0}개({1})를 휴지통으로 이동할까요?",
                "{0} Asset(s), {1}, in den Papierkorb verschieben?",
                "¿Mover {0} asset(s), {1}, a la papelera?",
                "Mover {0} asset(s), {1}, para a lixeira?");

            Add(t, "Move {0} asset(s), {1}, to the {2} folder?",
                "Переместить ассеты ({0} шт., {1}) в папку {2}?",
                "{0} 個のアセット（{1}）を {2} フォルダーに移動しますか？",
                "要将 {0} 个资源（{1}）移到 {2} 文件夹吗？",
                "에셋 {0}개({1})를 {2} 폴더로 이동할까요?",
                "{0} Asset(s), {1}, in den Ordner {2} verschieben?",
                "¿Mover {0} asset(s), {1}, a la carpeta {2}?",
                "Mover {0} asset(s), {1}, para a pasta {2}?");

            Add(t, "⚠ {0} of them may be used by scripts.",
                "⚠ Из них могут использоваться скриптами: {0}.",
                "⚠ そのうち {0} 個はスクリプトから使われる可能性があります。",
                "⚠ 其中 {0} 个可能被脚本使用。",
                "⚠ 그중 {0}개는 스크립트에서 사용할 수 있습니다.",
                "⚠ {0} davon werden evtl. von Skripten benutzt.",
                "⚠ Puede que {0} de ellos los usen scripts.",
                "⚠ {0} deles podem ser usados por scripts.");

            Add(t, "This can only be undone manually via the Recycle Bin.",
                "Отменить это можно только вручную через корзину.",
                "元に戻すには、ごみ箱から手動で復元する必要があります。",
                "只能通过回收站手动撤销。",
                "휴지통에서 직접 복원해야만 되돌릴 수 있습니다.",
                "Das lässt sich nur manuell über den Papierkorb rückgängig machen.",
                "Solo se puede deshacer manualmente desde la papelera.",
                "Isso só pode ser desfeito manualmente pela lixeira.");

            Add(t, "'Backups…' brings them back with their references intact.",
                "«Резервные копии…» возвращает их обратно с сохранением ссылок.",
                "「バックアップ…」から、参照を保ったまま元に戻せます。",
                "可通过“备份…”将它们恢复，引用保持不变。",
                "'백업…'에서 참조를 유지한 채 되돌릴 수 있습니다.",
                "Über „Backups…“ kommen sie mit intakten Referenzen zurück.",
                "«Copias de seguridad…» los devuelve con sus referencias intactas.",
                "“Backups…” os traz de volta com as referências intactas.");

            Add(t, "Move", "Переместить", "移動", "移动", "이동", "Verschieben", "Mover", "Mover");
            Add(t, "Moving assets…", "Перемещение ассетов…", "アセットを移動中…", "正在移动资源…", "에셋 이동 중…", "Assets werden verschoben…", "Moviendo assets…", "Movendo assets…");

            Add(t, "Moved {0} file(s) to {1}. 'Backups…' brings them back.",
                "Перемещено файлов: {0}, в {1}. «Резервные копии…» возвращает их обратно.",
                "{0} 個のファイルを {1} に移動しました。「バックアップ…」から元に戻せます。",
                "已将 {0} 个文件移到 {1}。可通过“备份…”恢复。",
                "파일 {0}개를 {1}(으)로 이동했습니다. '백업…'에서 되돌릴 수 있습니다.",
                "{0} Datei(en) nach {1} verschoben. Über „Backups…“ kommen sie zurück.",
                "Se movieron {0} archivo(s) a {1}. «Copias de seguridad…» los devuelve.",
                "{0} arquivo(s) movido(s) para {1}. “Backups…” os traz de volta.");

            Add(t, "Moved {0} file(s) to the Recycle Bin.",
                "Перемещено файлов в корзину: {0}.",
                "{0} 個のファイルをごみ箱に移動しました。",
                "已将 {0} 个文件移到回收站。",
                "파일 {0}개를 휴지통으로 이동했습니다.",
                "{0} Datei(en) in den Papierkorb verschoben.",
                "Se movieron {0} archivo(s) a la papelera.",
                "{0} arquivo(s) movido(s) para a lixeira.");

            Add(t, "Their import caches stay in Library/Artifacts until 'Clean Import Cache'.",
                "Их кэш импорта остаётся в Library/Artifacts до «Очистить кэш импорта».",
                "それらのインポートキャッシュは「インポートキャッシュを削除」を行うまで Library/Artifacts に残ります。",
                "它们的导入缓存会保留在 Library/Artifacts 中，直到执行“清理导入缓存”。",
                "해당 임포트 캐시는 '임포트 캐시 정리'를 실행할 때까지 Library/Artifacts에 남습니다.",
                "Ihre Import-Caches bleiben in Library/Artifacts bis zu „Import-Cache bereinigen“.",
                "Sus cachés de importación permanecen en Library/Artifacts hasta «Limpiar caché de importación».",
                "Os caches de importação deles permanecem em Library/Artifacts até “Limpar cache de importação”.");

            Add(t, "{0} file(s) could not be moved:",
                "Не удалось переместить файлов: {0}:",
                "{0} 個のファイルを移動できませんでした:",
                "有 {0} 个文件无法移动：",
                "파일 {0}개를 이동하지 못했습니다:",
                "{0} Datei(en) konnten nicht verschoben werden:",
                "No se pudieron mover {0} archivo(s):",
                "Não foi possível mover {0} arquivo(s):");

            // ---- backups
            Add(t, "No backups yet", "Резервных копий пока нет", "バックアップはまだありません", "尚无备份", "아직 백업이 없습니다", "Noch keine Backups", "Aún no hay copias de seguridad", "Ainda não há backups");
            Add(t, "{0}  ({1} file(s), {2})", "{0}  (файлов: {1}, {2})", "{0}  （{1} ファイル、{2}）", "{0}  （{1} 个文件，{2}）", "{0}  (파일 {1}개, {2})", "{0}  ({1} Datei(en), {2})", "{0}  ({1} archivo(s), {2})", "{0}  ({1} arquivo(s), {2})");
            Add(t, "Restore", "Восстановить", "復元", "恢复", "복원", "Wiederherstellen", "Restaurar", "Restaurar");
            Add(t, "Delete permanently…", "Удалить навсегда…", "完全に削除…", "永久删除…", "영구 삭제…", "Endgültig löschen…", "Eliminar definitivamente…", "Excluir permanentemente…");
            Add(t, "Show backup folder", "Показать папку резервных копий", "バックアップフォルダーを表示", "显示备份文件夹", "백업 폴더 보기", "Backup-Ordner anzeigen", "Mostrar la carpeta de copias de seguridad", "Mostrar a pasta de backups");
            Add(t, "Delete all backups ({0})…", "Удалить все резервные копии ({0})…", "すべてのバックアップを削除（{0}）…", "删除全部备份（{0}）…", "모든 백업 삭제 ({0})…", "Alle Backups löschen ({0})…", "Eliminar todas las copias de seguridad ({0})…", "Excluir todos os backups ({0})…");
            Add(t, "{0} backups", "резервные копии ({0} шт.)", "{0} 件のバックアップ", "{0} 个备份", "백업 {0}개", "{0} Backups", "{0} copias de seguridad", "{0} backups");

            Add(t, "Permanently delete {0} ({1} file(s), {2})?",
                "Удалить навсегда: {0} (файлов: {1}, {2})?",
                "{0}（{1} ファイル、{2}）を完全に削除しますか？",
                "要永久删除 {0}（{1} 个文件，{2}）吗？",
                "{0}(파일 {1}개, {2})을(를) 영구 삭제할까요?",
                "{0} ({1} Datei(en), {2}) endgültig löschen?",
                "¿Eliminar definitivamente {0} ({1} archivo(s), {2})?",
                "Excluir permanentemente {0} ({1} arquivo(s), {2})?");

            Add(t, "The files will not go to the Recycle Bin. This cannot be undone.",
                "Файлы не попадут в корзину. Это действие нельзя отменить.",
                "ファイルはごみ箱に移動されません。この操作は元に戻せません。",
                "文件不会进入回收站。此操作无法撤销。",
                "파일은 휴지통으로 가지 않습니다. 이 작업은 되돌릴 수 없습니다.",
                "Die Dateien landen nicht im Papierkorb. Das lässt sich nicht rückgängig machen.",
                "Los archivos no irán a la papelera. Esto no se puede deshacer.",
                "Os arquivos não irão para a lixeira. Isso não pode ser desfeito.");

            Add(t, "Delete", "Удалить", "削除", "删除", "삭제", "Löschen", "Eliminar", "Excluir");
            Add(t, "Deleted {0} backup(s).", "Удалено резервных копий: {0}.", "{0} 件のバックアップを削除しました。", "已删除 {0} 个备份。", "백업 {0}개를 삭제했습니다.", "{0} Backup(s) gelöscht.", "Se eliminaron {0} copia(s) de seguridad.", "{0} backup(s) excluído(s).");

            Add(t, "Move {0} file(s) from {1} back into the project?",
                "Вернуть файлы ({0} шт.) из {1} обратно в проект?",
                "{1} から {0} 個のファイルをプロジェクトに戻しますか？",
                "要将 {1} 中的 {0} 个文件移回项目吗？",
                "{1}의 파일 {0}개를 프로젝트로 되돌릴까요?",
                "{0} Datei(en) aus {1} zurück ins Projekt verschieben?",
                "¿Devolver {0} archivo(s) de {1} al proyecto?",
                "Mover {0} arquivo(s) de {1} de volta para o projeto?");

            Add(t, "Restoring assets…", "Восстановление ассетов…", "アセットを復元中…", "正在恢复资源…", "에셋 복원 중…", "Assets werden wiederhergestellt…", "Restaurando assets…", "Restaurando assets…");

            Add(t, "Restored {0} file(s) from {1}.",
                "Восстановлено файлов: {0}, из {1}.",
                "{1} から {0} 個のファイルを復元しました。",
                "已从 {1} 恢复 {0} 个文件。",
                "{1}에서 파일 {0}개를 복원했습니다.",
                "{0} Datei(en) aus {1} wiederhergestellt.",
                "Se restauraron {0} archivo(s) de {1}.",
                "{0} arquivo(s) restaurado(s) de {1}.");

            Add(t, "{0} file(s) stayed in the backup because something already exists at their path:",
                "Файлов осталось в резервной копии, потому что по их пути уже что-то есть: {0}:",
                "{0} 個のファイルは、同じパスに既に何かが存在するためバックアップに残りました:",
                "有 {0} 个文件因原路径已存在内容而留在备份中：",
                "파일 {0}개는 해당 경로에 이미 무언가 있어 백업에 남았습니다:",
                "{0} Datei(en) blieben im Backup, weil an ihrem Pfad bereits etwas existiert:",
                "{0} archivo(s) se quedaron en la copia porque ya existe algo en su ruta:",
                "{0} arquivo(s) ficaram no backup porque já existe algo no caminho deles:");

            Add(t, "{0} file(s) failed:",
                "Файлов с ошибкой: {0}:",
                "{0} 個のファイルで失敗しました:",
                "有 {0} 个文件失败：",
                "파일 {0}개에서 실패했습니다:",
                "{0} Datei(en) fehlgeschlagen:",
                "{0} archivo(s) fallaron:",
                "{0} arquivo(s) falharam:");
        }
    }
}
