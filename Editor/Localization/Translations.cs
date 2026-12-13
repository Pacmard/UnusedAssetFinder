using System.Collections.Generic;

namespace Pacmard.UnusedAssetFinder
{
    /// <summary>
    /// Translations of the interface text, keyed by the English text used in the code.
    /// Each entry lists, in this order: Russian, Japanese, Simplified Chinese, Korean,
    /// German, Spanish, Portuguese. Placeholders ({0}, {1}, ...) must be kept in every one.
    ///
    /// The test suite checks that every text passed to L.T / L.F has an entry here.
    /// </summary>
    internal static partial class Translations
    {
        private static Dictionary<string, string[]> _table;

        public static Dictionary<string, string[]> Table
        {
            get
            {
                if (_table == null)
                {
                    var table = new Dictionary<string, string[]>();
                    AddScanner(table);
                    AddCommon(table);
                    AddCacheCleaner(table);
                    AddMainWindow(table);
                    AddReports(table);
                    _table = table;
                }
                return _table;
            }
        }

        private static void Add(Dictionary<string, string[]> t, string en,
            string ru, string ja, string zh, string ko, string de, string es, string pt)
        {
            t[en] = new[] { ru, ja, zh, ko, de, es, pt };
        }

        private static void AddScanner(Dictionary<string, string[]> t)
        {
            Add(t, "Scenes cannot be opened in Play Mode. Exit Play Mode and scan again.",
                "В режиме Play сцены открыть нельзя. Выйдите из режима Play и запустите сканирование снова.",
                "再生モード中はシーンを開けません。再生モードを終了してからもう一度スキャンしてください。",
                "播放模式下无法打开场景。请退出播放模式后重新扫描。",
                "플레이 모드에서는 씬을 열 수 없습니다. 플레이 모드를 종료한 뒤 다시 스캔하세요.",
                "Im Play-Modus können keine Szenen geöffnet werden. Beende den Play-Modus und scanne erneut.",
                "No se pueden abrir escenas en el modo Play. Sal del modo Play y vuelve a analizar.",
                "Não é possível abrir cenas no modo Play. Saia do modo Play e analise novamente.");

            Add(t, "Collecting references from Resources folders, AssetBundles and prefabs…",
                "Сбор ссылок из папок Resources, AssetBundle и префабов…",
                "Resources フォルダー、AssetBundle、プレハブから参照を収集中…",
                "正在收集 Resources 文件夹、AssetBundle 和预制件中的引用…",
                "Resources 폴더, AssetBundle, 프리팹에서 참조를 수집하는 중…",
                "Referenzen aus Resources-Ordnern, AssetBundles und Prefabs werden gesammelt…",
                "Recopilando referencias de carpetas Resources, AssetBundles y prefabs…",
                "Coletando referências de pastas Resources, AssetBundles e prefabs…");

            Add(t, "it is in a Resources folder, which is always included in builds",
                "он находится в папке Resources, которая всегда попадает в сборку",
                "Resources フォルダー内にあり、ビルドに必ず含まれます",
                "它位于 Resources 文件夹中，该文件夹始终会被打包进构建",
                "Resources 폴더 안에 있으며, 이 폴더는 항상 빌드에 포함됩니다",
                "es liegt in einem Resources-Ordner, der immer in Builds enthalten ist",
                "está en una carpeta Resources, que siempre se incluye en las compilaciones",
                "está em uma pasta Resources, que sempre é incluída nas builds");

            Add(t, "it is assigned to the AssetBundle '{0}'",
                "он назначен в AssetBundle «{0}»",
                "AssetBundle「{0}」に割り当てられています",
                "它被分配到 AssetBundle“{0}”",
                "AssetBundle '{0}'에 할당되어 있습니다",
                "es ist dem AssetBundle '{0}' zugewiesen",
                "está asignado al AssetBundle '{0}'",
                "está atribuído ao AssetBundle '{0}'");

            Add(t, "it is a prefab, and the option to treat every prefab as used is on",
                "это префаб, а опция «считать все префабы используемыми» включена",
                "プレハブであり、「すべてのプレハブを使用中として扱う」オプションがオンです",
                "它是预制件，且已开启“将所有预制件视为已使用”选项",
                "프리팹이며, '모든 프리팹을 사용 중으로 취급' 옵션이 켜져 있습니다",
                "es ist ein Prefab, und die Option, jedes Prefab als benutzt zu behandeln, ist aktiv",
                "es un prefab y la opción de tratar todos los prefabs como usados está activada",
                "é um prefab e a opção de tratar todos os prefabs como usados está ativada");

            Add(t, "Failed to collect references from Resources folders, AssetBundles or prefabs: {0}",
                "Не удалось собрать ссылки из папок Resources, AssetBundle или префабов: {0}",
                "Resources フォルダー、AssetBundle、プレハブからの参照収集に失敗しました: {0}",
                "收集 Resources 文件夹、AssetBundle 或预制件中的引用失败：{0}",
                "Resources 폴더, AssetBundle 또는 프리팹에서 참조를 수집하지 못했습니다: {0}",
                "Referenzen aus Resources-Ordnern, AssetBundles oder Prefabs konnten nicht gesammelt werden: {0}",
                "No se pudieron recopilar las referencias de carpetas Resources, AssetBundles o prefabs: {0}",
                "Não foi possível coletar as referências de pastas Resources, AssetBundles ou prefabs: {0}");

            Add(t, "Failed to read project settings; icons, splash logos and render pipeline assets may be listed as unused: {0}",
                "Не удалось прочитать настройки проекта; иконки, логотипы заставки и ассеты конвейера рендеринга могут попасть в список неиспользуемых: {0}",
                "プロジェクト設定を読み込めませんでした。アイコン、スプラッシュロゴ、レンダーパイプラインアセットが未使用として表示される可能性があります: {0}",
                "读取项目设置失败；图标、启动画面徽标和渲染管线资源可能被列为未使用：{0}",
                "프로젝트 설정을 읽지 못했습니다. 아이콘, 스플래시 로고, 렌더 파이프라인 에셋이 미사용으로 표시될 수 있습니다: {0}",
                "Projekteinstellungen konnten nicht gelesen werden; Icons, Splash-Logos und Render-Pipeline-Assets werden möglicherweise als unbenutzt aufgeführt: {0}",
                "No se pudieron leer los ajustes del proyecto; los iconos, logotipos de inicio y assets del pipeline de render pueden aparecer como no usados: {0}",
                "Não foi possível ler as configurações do projeto; ícones, logotipos de abertura e assets do pipeline de renderização podem aparecer como não usados: {0}");

            Add(t, "Scanning scene {0}/{1}: {2}",
                "Сканирование сцены {0}/{1}: {2}",
                "シーンをスキャン中 {0}/{1}: {2}",
                "正在扫描场景 {0}/{1}：{2}",
                "씬 스캔 중 {0}/{1}: {2}",
                "Szene {0}/{1} wird gescannt: {2}",
                "Analizando escena {0}/{1}: {2}",
                "Analisando cena {0}/{1}: {2}");

            Add(t, "Unity could not load the scene.",
                "Unity не смог загрузить сцену.",
                "Unity がシーンを読み込めませんでした。",
                "Unity 无法加载该场景。",
                "Unity가 씬을 불러오지 못했습니다.",
                "Unity konnte die Szene nicht laden.",
                "Unity no pudo cargar la escena.",
                "O Unity não conseguiu carregar a cena.");

            Add(t, "Unity reported a problem while opening the scene file; it is probably truncated or corrupted.",
                "Unity сообщил о проблеме при открытии файла сцены; вероятно, файл обрезан или повреждён.",
                "シーンファイルを開く際に Unity が問題を報告しました。ファイルが途中で切れているか、破損している可能性があります。",
                "Unity 在打开场景文件时报告了问题；文件可能被截断或已损坏。",
                "씬 파일을 여는 중 Unity가 문제를 보고했습니다. 파일이 잘렸거나 손상되었을 수 있습니다.",
                "Unity hat beim Öffnen der Szenendatei ein Problem gemeldet; sie ist vermutlich abgeschnitten oder beschädigt.",
                "Unity informó de un problema al abrir el archivo de escena; probablemente esté truncado o dañado.",
                "O Unity relatou um problema ao abrir o arquivo de cena; ele provavelmente está truncado ou corrompido.");

            Add(t, "only {0} of the {1} objects in the file were loaded; the file is probably corrupted (an unresolved merge conflict, for example).",
                "загружено только {0} из {1} объектов файла; вероятно, файл повреждён (например, неразрешённый конфликт слияния).",
                "ファイル内の {1} 個のオブジェクトのうち {0} 個しか読み込まれませんでした。ファイルが破損している可能性があります（未解決のマージコンフリクトなど）。",
                "文件中的 {1} 个对象只加载了 {0} 个；文件可能已损坏（例如存在未解决的合并冲突）。",
                "파일의 오브젝트 {1}개 중 {0}개만 불러왔습니다. 파일이 손상되었을 수 있습니다(예: 해결되지 않은 병합 충돌).",
                "nur {0} von {1} Objekten der Datei wurden geladen; die Datei ist vermutlich beschädigt (zum Beispiel ein ungelöster Merge-Konflikt).",
                "solo se cargaron {0} de los {1} objetos del archivo; probablemente esté dañado (por ejemplo, un conflicto de fusión sin resolver).",
                "apenas {0} dos {1} objetos do arquivo foram carregados; ele provavelmente está corrompido (por exemplo, um conflito de merge não resolvido).");

            Add(t, "Failed to scan scene '{0}': {1}",
                "Не удалось просканировать сцену «{0}»: {1}",
                "シーン「{0}」をスキャンできませんでした: {1}",
                "扫描场景“{0}”失败：{1}",
                "씬 '{0}'을(를) 스캔하지 못했습니다: {1}",
                "Szene '{0}' konnte nicht gescannt werden: {1}",
                "No se pudo analizar la escena '{0}': {1}",
                "Não foi possível analisar a cena '{0}': {1}");

            Add(t, "The scan was cancelled before every scene was checked. Deletion is disabled.",
                "Сканирование отменено до проверки всех сцен. Удаление отключено.",
                "すべてのシーンを確認する前にスキャンがキャンセルされました。削除は無効です。",
                "扫描在检查完所有场景前被取消。已禁用删除。",
                "모든 씬을 확인하기 전에 스캔이 취소되었습니다. 삭제가 비활성화되었습니다.",
                "Der Scan wurde abgebrochen, bevor alle Szenen geprüft waren. Löschen ist deaktiviert.",
                "El análisis se canceló antes de revisar todas las escenas. La eliminación está desactivada.",
                "A análise foi cancelada antes de verificar todas as cenas. A exclusão está desativada.");

            Add(t, "No scenes were found in Assets, so nearly every asset looks unused. Deletion is disabled.",
                "В Assets не найдено ни одной сцены, поэтому почти все ассеты выглядят неиспользуемыми. Удаление отключено.",
                "Assets 内にシーンが見つからないため、ほぼすべてのアセットが未使用に見えます。削除は無効です。",
                "Assets 中未找到任何场景，因此几乎所有资源看起来都未使用。已禁用删除。",
                "Assets에서 씬을 찾지 못해 거의 모든 에셋이 미사용으로 보입니다. 삭제가 비활성화되었습니다.",
                "In Assets wurden keine Szenen gefunden, daher wirkt fast jedes Asset unbenutzt. Löschen ist deaktiviert.",
                "No se encontraron escenas en Assets, así que casi todos los assets parecen no usados. La eliminación está desactivada.",
                "Nenhuma cena foi encontrada em Assets, então quase todos os assets parecem não usados. A exclusão está desativada.");

            Add(t, "{0} scene(s) could not be scanned. Assets used only by them are listed as unused, so deletion is disabled. Fix or remove those scenes and rescan.",
                "Не удалось просканировать сцен: {0}. Ассеты, которые используются только в них, попали в список неиспользуемых, поэтому удаление отключено. Исправьте или удалите эти сцены и просканируйте снова.",
                "{0} 個のシーンをスキャンできませんでした。それらだけで使われているアセットが未使用として表示されるため、削除は無効です。該当シーンを修正または削除して再スキャンしてください。",
                "有 {0} 个场景无法扫描。仅被它们使用的资源会被列为未使用，因此已禁用删除。请修复或移除这些场景后重新扫描。",
                "씬 {0}개를 스캔하지 못했습니다. 해당 씬에서만 쓰이는 에셋이 미사용으로 표시되므로 삭제가 비활성화되었습니다. 씬을 수정하거나 제거한 뒤 다시 스캔하세요.",
                "{0} Szene(n) konnten nicht gescannt werden. Assets, die nur dort benutzt werden, erscheinen als unbenutzt, daher ist Löschen deaktiviert. Repariere oder entferne diese Szenen und scanne erneut.",
                "No se pudieron analizar {0} escena(s). Los assets que solo se usan en ellas aparecen como no usados, por lo que la eliminación está desactivada. Corrige o quita esas escenas y vuelve a analizar.",
                "Não foi possível analisar {0} cena(s). Os assets usados apenas por elas aparecem como não usados, por isso a exclusão está desativada. Corrija ou remova essas cenas e analise novamente.");

            Add(t, "{0} component(s) have a missing script (for example on '{1}'). Their data cannot be read, so assets referenced only by them are listed as unused. This usually means a package such as VRChat SDK, VRCFury or Modular Avatar is not installed. Install it and rescan before deleting anything.",
                "Компонентов с отсутствующим скриптом: {0} (например, на «{1}»). Их данные прочитать нельзя, поэтому ассеты, на которые ссылаются только они, попали в список неиспользуемых. Обычно это значит, что не установлен пакет вроде VRChat SDK, VRCFury или Modular Avatar. Установите его и просканируйте снова, прежде чем что-либо удалять.",
                "スクリプトが見つからないコンポーネントが {0} 個あります（例:「{1}」）。そのデータは読み取れないため、それらだけが参照しているアセットは未使用として表示されます。多くの場合、VRChat SDK、VRCFury、Modular Avatar などのパッケージが未導入です。導入して再スキャンしてから削除してください。",
                "有 {0} 个组件的脚本丢失（例如“{1}”上）。它们的数据无法读取，因此仅被它们引用的资源会被列为未使用。这通常表示未安装 VRChat SDK、VRCFury 或 Modular Avatar 等包。请先安装并重新扫描，再删除任何内容。",
                "스크립트가 누락된 컴포넌트가 {0}개 있습니다(예: '{1}'). 데이터를 읽을 수 없어 해당 컴포넌트만 참조하는 에셋이 미사용으로 표시됩니다. 보통 VRChat SDK, VRCFury, Modular Avatar 같은 패키지가 설치되지 않은 경우입니다. 설치 후 다시 스캔한 다음 삭제하세요.",
                "{0} Komponente(n) haben ein fehlendes Skript (zum Beispiel auf '{1}'). Ihre Daten können nicht gelesen werden, daher erscheinen Assets, die nur sie referenzieren, als unbenutzt. Meist ist ein Paket wie VRChat SDK, VRCFury oder Modular Avatar nicht installiert. Installiere es und scanne erneut, bevor du etwas löschst.",
                "{0} componente(s) tienen un script faltante (por ejemplo en '{1}'). Sus datos no se pueden leer, así que los assets que solo ellos referencian aparecen como no usados. Normalmente significa que falta un paquete como VRChat SDK, VRCFury o Modular Avatar. Instálalo y vuelve a analizar antes de eliminar nada.",
                "{0} componente(s) têm um script ausente (por exemplo em '{1}'). Os dados deles não podem ser lidos, então os assets referenciados apenas por eles aparecem como não usados. Normalmente isso significa que falta um pacote como VRChat SDK, VRCFury ou Modular Avatar. Instale-o e analise novamente antes de excluir qualquer coisa.");

            Add(t, "Failed to open a new empty scene after the scan: {0}",
                "Не удалось открыть новую пустую сцену после сканирования: {0}",
                "スキャン後に新しい空のシーンを開けませんでした: {0}",
                "扫描后无法打开新的空场景：{0}",
                "스캔 후 새 빈 씬을 열지 못했습니다: {0}",
                "Nach dem Scan konnte keine neue leere Szene geöffnet werden: {0}",
                "No se pudo abrir una escena vacía nueva tras el análisis: {0}",
                "Não foi possível abrir uma nova cena vazia após a análise: {0}");

            Add(t, "One or more of the originally open scenes were new/unsaved — the original scene setup could not be restored automatically. Please reopen your scenes manually.",
                "Одна или несколько открытых ранее сцен были новыми или несохранёнными — восстановить исходный набор сцен автоматически не удалось. Откройте сцены вручную.",
                "元々開いていたシーンの一部が新規または未保存だったため、元のシーン構成を自動で復元できませんでした。手動でシーンを開き直してください。",
                "原先打开的场景中有新建或未保存的场景，无法自动恢复原来的场景布局。请手动重新打开场景。",
                "원래 열려 있던 씬 중 일부가 새 씬이거나 저장되지 않아 원래 씬 구성을 자동으로 복원하지 못했습니다. 씬을 직접 다시 열어 주세요.",
                "Eine oder mehrere der ursprünglich geöffneten Szenen waren neu oder ungespeichert — die ursprüngliche Szenenanordnung konnte nicht automatisch wiederhergestellt werden. Bitte öffne deine Szenen manuell.",
                "Una o más de las escenas abiertas originalmente eran nuevas o no estaban guardadas; no se pudo restaurar automáticamente la disposición original. Vuelve a abrir tus escenas manualmente.",
                "Uma ou mais das cenas abertas originalmente eram novas ou não estavam salvas; não foi possível restaurar automaticamente a configuração original. Reabra suas cenas manualmente.");

            Add(t, "Failed to restore the originally open scenes: {0}",
                "Не удалось восстановить открытые ранее сцены: {0}",
                "元々開いていたシーンを復元できませんでした: {0}",
                "无法恢复原先打开的场景：{0}",
                "원래 열려 있던 씬을 복원하지 못했습니다: {0}",
                "Die ursprünglich geöffneten Szenen konnten nicht wiederhergestellt werden: {0}",
                "No se pudieron restaurar las escenas abiertas originalmente: {0}",
                "Não foi possível restaurar as cenas abertas originalmente: {0}");

            Add(t, "scene '{0}' uses it",
                "его использует сцена «{0}»",
                "シーン「{0}」で使用されています",
                "场景“{0}”使用了它",
                "씬 '{0}'에서 사용 중입니다",
                "Szene '{0}' benutzt es",
                "la escena '{0}' lo usa",
                "a cena '{0}' o usa");

            Add(t, "scene '{0}' references it from {1}",
                "на него ссылается сцена «{0}», объект {1}",
                "シーン「{0}」の {1} から参照されています",
                "场景“{0}”中的 {1} 引用了它",
                "씬 '{0}'의 {1}에서 참조합니다",
                "Szene '{0}' referenziert es von {1}",
                "la escena '{0}' lo referencia desde {1}",
                "a cena '{0}' o referencia a partir de {1}");

            Add(t, "it is part of the project settings",
                "он входит в настройки проекта",
                "プロジェクト設定の一部です",
                "它是项目设置的一部分",
                "프로젝트 설정의 일부입니다",
                "es gehört zu den Projekteinstellungen",
                "forma parte de los ajustes del proyecto",
                "faz parte das configurações do projeto");

            Add(t, "it is part of the Addressables settings",
                "он входит в настройки Addressables",
                "Addressables 設定の一部です",
                "它是 Addressables 设置的一部分",
                "Addressables 설정의 일부입니다",
                "es gehört zu den Addressables-Einstellungen",
                "forma parte de los ajustes de Addressables",
                "faz parte das configurações do Addressables");

            Add(t, "the lighting settings of scene '{0}' reference it",
                "на него ссылаются настройки освещения сцены «{0}»",
                "シーン「{0}」のライティング設定から参照されています",
                "场景“{0}”的光照设置引用了它",
                "씬 '{0}'의 라이팅 설정에서 참조합니다",
                "die Beleuchtungseinstellungen der Szene '{0}' referenzieren es",
                "los ajustes de iluminación de la escena '{0}' lo referencian",
                "as configurações de iluminação da cena '{0}' o referenciam");
        }

        private static void AddCommon(Dictionary<string, string[]> t)
        {
            Add(t, "OK", "ОК", "OK", "确定", "확인", "OK", "Aceptar", "OK");
            Add(t, "Cancel", "Отмена", "キャンセル", "取消", "취소", "Abbrechen", "Cancelar", "Cancelar");
            Add(t, "Show", "Показать", "表示", "定位", "보기", "Zeigen", "Mostrar", "Mostrar");
            Add(t, "Save as CSV…", "Сохранить как CSV…", "CSV として保存…", "另存为 CSV…", "CSV로 저장…", "Als CSV speichern…", "Guardar como CSV…", "Salvar como CSV…");

            Add(t, "The scan failed: {0} See the Console for details.",
                "Сканирование завершилось ошибкой: {0} Подробности в окне Console.",
                "スキャンに失敗しました: {0} 詳細はコンソールを確認してください。",
                "扫描失败：{0} 详情请查看控制台。",
                "스캔에 실패했습니다: {0} 자세한 내용은 콘솔을 확인하세요.",
                "Der Scan ist fehlgeschlagen: {0} Details stehen in der Konsole.",
                "El análisis falló: {0} Consulta la consola para más detalles.",
                "A análise falhou: {0} Veja o Console para mais detalhes.");

            Add(t, "Could not save the file: {0}",
                "Не удалось сохранить файл: {0}",
                "ファイルを保存できませんでした: {0}",
                "无法保存文件：{0}",
                "파일을 저장하지 못했습니다: {0}",
                "Die Datei konnte nicht gespeichert werden: {0}",
                "No se pudo guardar el archivo: {0}",
                "Não foi possível salvar o arquivo: {0}");

            Add(t, "The project changed after this report was made. Run it again.",
                "Проект изменился после создания отчёта. Запустите его заново.",
                "このレポートの作成後にプロジェクトが変更されました。もう一度実行してください。",
                "生成此报告后项目已发生变化。请重新运行。",
                "이 보고서를 만든 뒤 프로젝트가 변경되었습니다. 다시 실행하세요.",
                "Das Projekt hat sich nach diesem Bericht geändert. Führe ihn erneut aus.",
                "El proyecto cambió después de crear este informe. Ejecútalo de nuevo.",
                "O projeto mudou depois que este relatório foi gerado. Execute-o novamente.");

            Add(t, "Exit Play Mode before scanning: scenes cannot be opened in Play Mode.",
                "Перед сканированием выйдите из режима Play: в нём сцены открыть нельзя.",
                "スキャンの前に再生モードを終了してください。再生モード中はシーンを開けません。",
                "扫描前请退出播放模式：播放模式下无法打开场景。",
                "스캔하기 전에 플레이 모드를 종료하세요. 플레이 모드에서는 씬을 열 수 없습니다.",
                "Beende vor dem Scannen den Play-Modus: Im Play-Modus können keine Szenen geöffnet werden.",
                "Sal del modo Play antes de analizar: en el modo Play no se pueden abrir escenas.",
                "Saia do modo Play antes de analisar: não é possível abrir cenas no modo Play.");

            Add(t, "Exit Prefab Mode before scanning.",
                "Перед сканированием выйдите из режима префаба.",
                "スキャンの前にプレハブモードを終了してください。",
                "扫描前请退出预制件模式。",
                "스캔하기 전에 프리팹 모드를 종료하세요.",
                "Beende vor dem Scannen den Prefab-Modus.",
                "Sal del modo Prefab antes de analizar.",
                "Saia do modo Prefab antes de analisar.");
        }

        private static void AddCacheCleaner(Dictionary<string, string[]> t)
        {
            Add(t, "Clean Import Cache", "Очистка кэша импорта", "インポートキャッシュの削除", "清理导入缓存", "임포트 캐시 정리", "Import-Cache bereinigen", "Limpiar caché de importación", "Limpar cache de importação");

            Add(t, "Caches of deleted assets stay in Library/Artifacts until the editor restarts.",
                "Кэш удалённых ассетов остаётся в Library/Artifacts до перезапуска редактора.",
                "削除したアセットのキャッシュは、エディターを再起動するまで Library/Artifacts に残ります。",
                "已删除资源的缓存会保留在 Library/Artifacts 中，直到编辑器重启。",
                "삭제한 에셋의 캐시는 에디터를 다시 시작할 때까지 Library/Artifacts에 남습니다.",
                "Caches gelöschter Assets bleiben in Library/Artifacts, bis der Editor neu startet.",
                "Las cachés de los assets eliminados permanecen en Library/Artifacts hasta que se reinicia el editor.",
                "Os caches dos assets excluídos permanecem em Library/Artifacts até o editor ser reiniciado.");

            Add(t, "Restart Editor: Unity removes unused caches on startup.",
                "«Перезапустить редактор»: Unity удаляет неиспользуемый кэш при запуске.",
                "「エディターを再起動」: Unity は起動時に未使用のキャッシュを削除します。",
                "“重启编辑器”：Unity 会在启动时移除未使用的缓存。",
                "'에디터 다시 시작': Unity가 시작할 때 사용하지 않는 캐시를 제거합니다.",
                "„Editor neu starten“: Unity entfernt unbenutzte Caches beim Start.",
                "«Reiniciar editor»: Unity elimina las cachés no usadas al iniciar.",
                "“Reiniciar editor”: o Unity remove os caches não usados ao iniciar.");

            Add(t, "(Project Settings → Editor → Remove unused Artifacts on Restart is ON.)",
                "(Project Settings → Editor → Remove unused Artifacts on Restart включено.)",
                "（Project Settings → Editor → Remove unused Artifacts on Restart はオンです。）",
                "（Project Settings → Editor → Remove unused Artifacts on Restart 已开启。）",
                "(Project Settings → Editor → Remove unused Artifacts on Restart가 켜져 있습니다.)",
                "(Project Settings → Editor → Remove unused Artifacts on Restart ist AN.)",
                "(Project Settings → Editor → Remove unused Artifacts on Restart está ACTIVADO.)",
                "(Project Settings → Editor → Remove unused Artifacts on Restart está ATIVADO.)");

            Add(t, "This is currently OFF: enable Project Settings → Editor → Remove unused Artifacts on Restart first.",
                "Сейчас это ВЫКЛЮЧЕНО: сначала включите Project Settings → Editor → Remove unused Artifacts on Restart.",
                "現在はオフです。先に Project Settings → Editor → Remove unused Artifacts on Restart を有効にしてください。",
                "该功能当前已关闭：请先启用 Project Settings → Editor → Remove unused Artifacts on Restart。",
                "현재 꺼져 있습니다. 먼저 Project Settings → Editor → Remove unused Artifacts on Restart를 켜세요.",
                "Das ist derzeit AUS: Aktiviere zuerst Project Settings → Editor → Remove unused Artifacts on Restart.",
                "Ahora está DESACTIVADO: activa primero Project Settings → Editor → Remove unused Artifacts on Restart.",
                "No momento está DESATIVADO: ative primeiro Project Settings → Editor → Remove unused Artifacts on Restart.");

            Add(t, "Full Rebuild: deletes the entire import cache and reimports the whole project. Use it only if a restart did not free the space; on big projects it takes a long time.",
                "«Полная пересборка»: удаляет весь кэш импорта и заново импортирует проект. Используйте, только если перезапуск не освободил место; на больших проектах это долго.",
                "「完全再構築」: インポートキャッシュをすべて削除し、プロジェクト全体を再インポートします。再起動で容量が空かなかった場合のみ使用してください。大きなプロジェクトでは時間がかかります。",
                "“完全重建”：删除全部导入缓存并重新导入整个项目。仅在重启未释放空间时使用；大型项目会耗时很久。",
                "'전체 재구축': 임포트 캐시를 모두 삭제하고 프로젝트 전체를 다시 임포트합니다. 다시 시작해도 공간이 확보되지 않을 때만 사용하세요. 큰 프로젝트에서는 오래 걸립니다.",
                "„Vollständiger Neuaufbau“: löscht den gesamten Import-Cache und importiert das ganze Projekt neu. Nur verwenden, wenn ein Neustart keinen Platz freigegeben hat; bei großen Projekten dauert das lange.",
                "«Reconstrucción completa»: elimina toda la caché de importación y reimporta el proyecto entero. Úsala solo si reiniciar no liberó espacio; en proyectos grandes tarda mucho.",
                "“Reconstrução completa”: exclui todo o cache de importação e reimporta o projeto inteiro. Use apenas se reiniciar não liberou espaço; em projetos grandes demora bastante.");

            Add(t, "Restart Editor", "Перезапустить редактор", "エディターを再起動", "重启编辑器", "에디터 다시 시작", "Editor neu starten", "Reiniciar editor", "Reiniciar editor");
            Add(t, "Full Rebuild…", "Полная пересборка…", "完全再構築…", "完全重建…", "전체 재구축…", "Vollständiger Neuaufbau…", "Reconstrucción completa…", "Reconstrução completa…");
            Add(t, "Clean and Restart", "Очистить и перезапустить", "削除して再起動", "清理并重启", "정리 후 다시 시작", "Bereinigen und neu starten", "Limpiar y reiniciar", "Limpar e reiniciar");

            Add(t, "Exit Prefab Mode before restarting the editor.",
                "Перед перезапуском редактора выйдите из режима префаба.",
                "エディターを再起動する前にプレハブモードを終了してください。",
                "重启编辑器前请退出预制件模式。",
                "에디터를 다시 시작하기 전에 프리팹 모드를 종료하세요.",
                "Beende den Prefab-Modus, bevor der Editor neu gestartet wird.",
                "Sal del modo Prefab antes de reiniciar el editor.",
                "Saia do modo Prefab antes de reiniciar o editor.");

            Add(t, "The automatic full rebuild is Windows-only. To do it manually:\n1. Close the editor.\n2. In the project folder, delete Library/Artifacts, Library/ArtifactDB and Library/SourceAssetDB.\n3. Reopen the project — Unity will reimport it and rebuild a fresh cache.",
                "Автоматическая полная пересборка работает только в Windows. Чтобы сделать это вручную:\n1. Закройте редактор.\n2. В папке проекта удалите Library/Artifacts, Library/ArtifactDB и Library/SourceAssetDB.\n3. Откройте проект снова — Unity импортирует его заново и создаст свежий кэш.",
                "自動の完全再構築は Windows 専用です。手動で行う手順:\n1. エディターを閉じます。\n2. プロジェクトフォルダーで Library/Artifacts、Library/ArtifactDB、Library/SourceAssetDB を削除します。\n3. プロジェクトを開き直すと、Unity が再インポートして新しいキャッシュを作成します。",
                "自动完全重建仅支持 Windows。手动操作步骤：\n1. 关闭编辑器。\n2. 在项目文件夹中删除 Library/Artifacts、Library/ArtifactDB 和 Library/SourceAssetDB。\n3. 重新打开项目——Unity 会重新导入并生成新的缓存。",
                "자동 전체 재구축은 Windows에서만 지원됩니다. 수동으로 하려면:\n1. 에디터를 닫습니다.\n2. 프로젝트 폴더에서 Library/Artifacts, Library/ArtifactDB, Library/SourceAssetDB를 삭제합니다.\n3. 프로젝트를 다시 열면 Unity가 다시 임포트하여 새 캐시를 만듭니다.",
                "Der automatische vollständige Neuaufbau funktioniert nur unter Windows. Manuell geht es so:\n1. Schließe den Editor.\n2. Lösche im Projektordner Library/Artifacts, Library/ArtifactDB und Library/SourceAssetDB.\n3. Öffne das Projekt erneut — Unity importiert es neu und baut einen frischen Cache auf.",
                "La reconstrucción completa automática solo funciona en Windows. Para hacerlo manualmente:\n1. Cierra el editor.\n2. En la carpeta del proyecto, elimina Library/Artifacts, Library/ArtifactDB y Library/SourceAssetDB.\n3. Vuelve a abrir el proyecto: Unity lo reimportará y creará una caché nueva.",
                "A reconstrução completa automática só funciona no Windows. Para fazer manualmente:\n1. Feche o editor.\n2. Na pasta do projeto, exclua Library/Artifacts, Library/ArtifactDB e Library/SourceAssetDB.\n3. Reabra o projeto — o Unity vai reimportá-lo e criar um cache novo.");

            Add(t, "This will:\n1. Close the editor immediately (scenes are saved first).\n2. Delete Library/Artifacts, ArtifactDB and SourceAssetDB.\n3. Reopen the project — Unity will reimport everything.\n\nThe result is written to Logs/UnusedAssetFinder_CleanCache.log.\n\nContinue?",
                "Будет выполнено:\n1. Редактор сразу закроется (сцены сначала сохранятся).\n2. Удалятся Library/Artifacts, ArtifactDB и SourceAssetDB.\n3. Проект откроется снова — Unity импортирует всё заново.\n\nРезультат записывается в Logs/UnusedAssetFinder_CleanCache.log.\n\nПродолжить?",
                "次の処理を行います:\n1. エディターをすぐに閉じます（先にシーンを保存します）。\n2. Library/Artifacts、ArtifactDB、SourceAssetDB を削除します。\n3. プロジェクトを開き直し、Unity がすべてを再インポートします。\n\n結果は Logs/UnusedAssetFinder_CleanCache.log に書き込まれます。\n\n続行しますか？",
                "将执行以下操作：\n1. 立即关闭编辑器（会先保存场景）。\n2. 删除 Library/Artifacts、ArtifactDB 和 SourceAssetDB。\n3. 重新打开项目——Unity 会重新导入全部内容。\n\n结果会写入 Logs/UnusedAssetFinder_CleanCache.log。\n\n是否继续？",
                "다음 작업을 수행합니다:\n1. 에디터를 즉시 닫습니다(씬을 먼저 저장합니다).\n2. Library/Artifacts, ArtifactDB, SourceAssetDB를 삭제합니다.\n3. 프로젝트를 다시 열고 Unity가 모든 것을 다시 임포트합니다.\n\n결과는 Logs/UnusedAssetFinder_CleanCache.log에 기록됩니다.\n\n계속할까요?",
                "Folgendes passiert:\n1. Der Editor wird sofort geschlossen (Szenen werden vorher gespeichert).\n2. Library/Artifacts, ArtifactDB und SourceAssetDB werden gelöscht.\n3. Das Projekt wird wieder geöffnet — Unity importiert alles neu.\n\nDas Ergebnis steht in Logs/UnusedAssetFinder_CleanCache.log.\n\nFortfahren?",
                "Esto hará lo siguiente:\n1. Cerrar el editor de inmediato (antes se guardan las escenas).\n2. Eliminar Library/Artifacts, ArtifactDB y SourceAssetDB.\n3. Volver a abrir el proyecto: Unity lo reimportará todo.\n\nEl resultado se escribe en Logs/UnusedAssetFinder_CleanCache.log.\n\n¿Continuar?",
                "Isto vai:\n1. Fechar o editor imediatamente (as cenas são salvas antes).\n2. Excluir Library/Artifacts, ArtifactDB e SourceAssetDB.\n3. Reabrir o projeto — o Unity vai reimportar tudo.\n\nO resultado é gravado em Logs/UnusedAssetFinder_CleanCache.log.\n\nContinuar?");

            Add(t, "PowerShell could not run the cleanup script (it may be blocked by a system policy).",
                "PowerShell не смог запустить скрипт очистки (возможно, его блокирует системная политика).",
                "PowerShell でクリーンアップスクリプトを実行できませんでした（システムポリシーでブロックされている可能性があります）。",
                "PowerShell 无法运行清理脚本（可能被系统策略阻止）。",
                "PowerShell이 정리 스크립트를 실행하지 못했습니다(시스템 정책으로 차단되었을 수 있습니다).",
                "PowerShell konnte das Bereinigungsskript nicht ausführen (möglicherweise durch eine Systemrichtlinie blockiert).",
                "PowerShell no pudo ejecutar el script de limpieza (puede estar bloqueado por una directiva del sistema).",
                "O PowerShell não conseguiu executar o script de limpeza (pode estar bloqueado por uma política do sistema).");

            Add(t, "Nothing was deleted and the editor stays open.",
                "Ничего не удалено, редактор остаётся открытым.",
                "何も削除されておらず、エディターは開いたままです。",
                "未删除任何内容，编辑器保持打开。",
                "아무것도 삭제되지 않았으며 에디터는 열린 상태로 유지됩니다.",
                "Es wurde nichts gelöscht und der Editor bleibt geöffnet.",
                "No se eliminó nada y el editor sigue abierto.",
                "Nada foi excluído e o editor continua aberto.");
        }
    }
}
