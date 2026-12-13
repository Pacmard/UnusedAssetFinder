using System.Collections.Generic;

namespace Pacmard.UnusedAssetFinder
{
    // Order of the translations: Russian, Japanese, Simplified Chinese, Korean, German, Spanish, Portuguese.
    internal static partial class Translations
    {
        private static void AddReports(Dictionary<string, string[]> t)
        {
            // ---- duplicate files
            Add(t, "Duplicate Files", "Дубликаты файлов", "重複ファイル", "重复文件", "중복 파일", "Doppelte Dateien", "Archivos duplicados", "Arquivos duplicados");

            Add(t, "Lists files under Assets with identical contents, such as the same texture shipped with several packages.",
                "Показывает файлы в Assets с одинаковым содержимым — например, одну и ту же текстуру из нескольких пакетов.",
                "Assets 内で内容がまったく同じファイルを一覧表示します（複数のパッケージに同梱された同じテクスチャなど）。",
                "列出 Assets 下内容完全相同的文件，例如多个包中附带的同一张纹理。",
                "Assets에서 내용이 완전히 같은 파일을 나열합니다(예: 여러 패키지에 함께 들어 있는 같은 텍스처).",
                "Listet Dateien unter Assets mit identischem Inhalt auf, etwa dieselbe Textur aus mehreren Paketen.",
                "Enumera los archivos de Assets con contenido idéntico, como la misma textura incluida en varios paquetes.",
                "Lista os arquivos em Assets com conteúdo idêntico, como a mesma textura incluída em vários pacotes.");

            Add(t, "This is a report: nothing is changed. Copies that nothing uses are listed by Unused Assets; to drop a copy that is in use, first point whatever uses it at another copy.",
                "Это отчёт: ничего не меняется. Копии, которые ничем не используются, показывает окно Unused Assets; чтобы убрать используемую копию, сначала переключите всё, что её использует, на другую копию.",
                "これはレポートであり、何も変更しません。どこからも使われていないコピーは Unused Assets に表示されます。使用中のコピーをなくすには、先にそれを使っているものを別のコピーに付け替えてください。",
                "这只是报告：不会更改任何内容。未被使用的副本会在 Unused Assets 中列出；若要去掉正在使用的副本，请先让使用它的内容改用另一份。",
                "보고서일 뿐이며 아무것도 변경하지 않습니다. 어디에서도 쓰이지 않는 사본은 Unused Assets에 표시됩니다. 사용 중인 사본을 없애려면 먼저 그것을 쓰는 대상을 다른 사본으로 바꾸세요.",
                "Dies ist ein Bericht: Es wird nichts geändert. Kopien, die nichts benutzt, listet Unused Assets auf; um eine benutzte Kopie loszuwerden, stelle zuerst alles, was sie benutzt, auf eine andere Kopie um.",
                "Esto es un informe: no se cambia nada. Las copias que nada usa aparecen en Unused Assets; para prescindir de una copia en uso, primero haz que lo que la usa apunte a otra copia.",
                "Isto é um relatório: nada é alterado. As cópias que nada usa aparecem em Unused Assets; para dispensar uma cópia em uso, primeiro aponte o que a usa para outra cópia.");

            Add(t, "Ignore files smaller than (KB)", "Не учитывать файлы меньше (КБ)", "これより小さいファイルを無視 (KB)", "忽略小于此大小的文件 (KB)", "이보다 작은 파일 무시 (KB)", "Dateien ignorieren, kleiner als (KB)", "Ignorar archivos de menos de (KB)", "Ignorar arquivos menores que (KB)");
            Add(t, "Find Duplicates", "Найти дубликаты", "重複を検索", "查找重复文件", "중복 찾기", "Duplikate suchen", "Buscar duplicados", "Procurar duplicados");

            Add(t, "Sets of identical files: {0}. Files in them: {1}. Space taken by the extra copies: {2}.",
                "Наборов одинаковых файлов: {0}. Файлов в них: {1}. Место, занятое лишними копиями: {2}.",
                "同一ファイルの組: {0}。含まれるファイル: {1}。余分なコピーが占める容量: {2}。",
                "相同文件组：{0}。其中文件数：{1}。多余副本占用空间：{2}。",
                "동일 파일 묶음: {0}. 포함된 파일: {1}. 여분 사본이 차지하는 공간: {2}.",
                "Gruppen identischer Dateien: {0}. Dateien darin: {1}. Platz der zusätzlichen Kopien: {2}.",
                "Conjuntos de archivos idénticos: {0}. Archivos en ellos: {1}. Espacio que ocupan las copias sobrantes: {2}.",
                "Conjuntos de arquivos idênticos: {0}. Arquivos neles: {1}. Espaço ocupado pelas cópias extras: {2}.");

            Add(t, "{0} copies × {1} — {2} extra",
                "копий: {0} × {1} — лишнего {2}",
                "{0} 個のコピー × {1} — 余分 {2}",
                "{0} 份 × {1} — 多余 {2}",
                "사본 {0}개 × {1} — 여분 {2}",
                "{0} Kopien × {1} — {2} überflüssig",
                "{0} copias × {1} — {2} de más",
                "{0} cópias × {1} — {2} a mais");

            Add(t, "⚠ import settings differ", "⚠ настройки импорта различаются", "⚠ インポート設定が異なります", "⚠ 导入设置不同", "⚠ 임포트 설정이 다름", "⚠ Importeinstellungen weichen ab", "⚠ los ajustes de importación difieren", "⚠ as configurações de importação diferem");

            // ---- texture report
            Add(t, "Texture Report", "Отчёт по текстурам", "テクスチャレポート", "纹理报告", "텍스처 보고서", "Texturbericht", "Informe de texturas", "Relatório de texturas");

            Add(t, "Shows which textures take the most video memory and disk space, as imported for the current build platform. The scan opens every scene to find out which textures are in use.",
                "Показывает, какие текстуры занимают больше всего видеопамяти и места на диске — в том виде, в каком они импортированы для текущей платформы сборки. Сканирование открывает каждую сцену, чтобы узнать, какие текстуры используются.",
                "現在のビルドプラットフォーム向けにインポートされた状態で、どのテクスチャがビデオメモリとディスク容量を多く使っているかを表示します。使用中のテクスチャを調べるため、スキャンではすべてのシーンを開きます。",
                "显示按当前构建平台导入后，哪些纹理占用的显存和磁盘空间最多。扫描会打开每个场景以确定哪些纹理正在使用。",
                "현재 빌드 플랫폼용으로 임포트된 상태에서 어떤 텍스처가 비디오 메모리와 디스크 공간을 가장 많이 차지하는지 보여 줍니다. 사용 중인 텍스처를 알아내기 위해 스캔 시 모든 씬을 엽니다.",
                "Zeigt, welche Texturen den meisten Grafikspeicher und Plattenplatz belegen, so wie sie für die aktuelle Build-Plattform importiert sind. Der Scan öffnet jede Szene, um herauszufinden, welche Texturen benutzt werden.",
                "Muestra qué texturas ocupan más memoria de vídeo y espacio en disco, tal como se importan para la plataforma de compilación actual. El análisis abre todas las escenas para saber qué texturas están en uso.",
                "Mostra quais texturas ocupam mais memória de vídeo e espaço em disco, como importadas para a plataforma de build atual. A análise abre todas as cenas para descobrir quais texturas estão em uso.");

            Add(t, "This is a report: nothing is changed. Video memory is an estimate from the imported size and format.",
                "Это отчёт: ничего не меняется. Видеопамять — оценка по размеру и формату после импорта.",
                "これはレポートであり、何も変更しません。ビデオメモリはインポート後のサイズと形式からの推定値です。",
                "这只是报告：不会更改任何内容。显存是根据导入后的尺寸和格式估算的。",
                "보고서일 뿐이며 아무것도 변경하지 않습니다. 비디오 메모리는 임포트된 크기와 포맷으로 추정한 값입니다.",
                "Dies ist ein Bericht: Es wird nichts geändert. Der Grafikspeicher ist eine Schätzung aus importierter Größe und Format.",
                "Esto es un informe: no se cambia nada. La memoria de vídeo es una estimación a partir del tamaño y formato importados.",
                "Isto é um relatório: nada é alterado. A memória de vídeo é uma estimativa a partir do tamanho e do formato importados.");

            Add(t, "Build Report", "Построить отчёт", "レポートを作成", "生成报告", "보고서 만들기", "Bericht erstellen", "Generar informe", "Gerar relatório");
            Add(t, "Only Used", "Только используемые", "使用中のみ", "仅已使用", "사용 중만", "Nur benutzte", "Solo usadas", "Só usadas");

            Add(t, "Hide textures that nothing uses; Unused Assets can remove those.",
                "Скрыть текстуры, которые ничем не используются; их можно убрать через Unused Assets.",
                "どこからも使われていないテクスチャを非表示にします。それらは Unused Assets で削除できます。",
                "隐藏没有被使用的纹理；这些纹理可以用 Unused Assets 移除。",
                "어디에서도 쓰이지 않는 텍스처를 숨깁니다. 그런 텍스처는 Unused Assets에서 제거할 수 있습니다.",
                "Texturen ausblenden, die nichts benutzt; die kann Unused Assets entfernen.",
                "Oculta las texturas que nada usa; Unused Assets puede quitarlas.",
                "Oculta as texturas que nada usa; o Unused Assets pode removê-las.");

            Add(t, "Sort: video memory", "Сортировка: видеопамять", "並べ替え: ビデオメモリ", "排序：显存", "정렬: 비디오 메모리", "Sortierung: Grafikspeicher", "Orden: memoria de vídeo", "Ordem: memória de vídeo");
            Add(t, "Sort: file size", "Сортировка: размер файла", "並べ替え: ファイルサイズ", "排序：文件大小", "정렬: 파일 크기", "Sortierung: Dateigröße", "Orden: tamaño de archivo", "Ordem: tamanho do arquivo");
            Add(t, "Sort: name", "Сортировка: имя", "並べ替え: 名前", "排序：名称", "정렬: 이름", "Sortierung: Name", "Orden: nombre", "Ordem: nome");

            Add(t, "Textures in use: {0}, video memory {1}, on disk {2}. Not used: {3}, on disk {4}.",
                "Используемых текстур: {0}, видеопамять {1}, на диске {2}. Не используется: {3}, на диске {4}.",
                "使用中のテクスチャ: {0}、ビデオメモリ {1}、ディスク {2}。未使用: {3}、ディスク {4}。",
                "使用中的纹理：{0}，显存 {1}，磁盘 {2}。未使用：{3}，磁盘 {4}。",
                "사용 중인 텍스처: {0}, 비디오 메모리 {1}, 디스크 {2}. 미사용: {3}, 디스크 {4}.",
                "Benutzte Texturen: {0}, Grafikspeicher {1}, auf der Platte {2}. Unbenutzt: {3}, auf der Platte {4}.",
                "Texturas en uso: {0}, memoria de vídeo {1}, en disco {2}. Sin usar: {3}, en disco {4}.",
                "Texturas em uso: {0}, memória de vídeo {1}, em disco {2}. Não usadas: {3}, em disco {4}.");

            Add(t, "mipmaps", "мип-уровни", "ミップマップ", "多级渐远纹理", "밉맵", "Mipmaps", "mipmaps", "mipmaps");
            Add(t, "(source {0}×{1})", "(исходник {0}×{1})", "（元画像 {0}×{1}）", "（源图 {0}×{1}）", "(원본 {0}×{1})", "(Quelle {0}×{1})", "(original {0}×{1})", "(original {0}×{1})");
            Add(t, "⚠ not compressed", "⚠ без сжатия", "⚠ 非圧縮", "⚠ 未压缩", "⚠ 압축 안 됨", "⚠ unkomprimiert", "⚠ sin comprimir", "⚠ sem compressão");
            Add(t, "⚠ not used", "⚠ не используется", "⚠ 未使用", "⚠ 未使用", "⚠ 미사용", "⚠ unbenutzt", "⚠ sin usar", "⚠ não usada");
            Add(t, "video memory {0}", "видеопамять {0}", "ビデオメモリ {0}", "显存 {0}", "비디오 메모리 {0}", "Grafikspeicher {0}", "memoria de vídeo {0}", "memória de vídeo {0}");
            Add(t, "file {0}", "файл {0}", "ファイル {0}", "文件 {0}", "파일 {0}", "Datei {0}", "archivo {0}", "arquivo {0}");
        }
    }
}
