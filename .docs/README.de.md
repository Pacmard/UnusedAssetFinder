# Unused Asset Finder

[English](../README.md) · [Русский](README.ru.md) · [日本語](README.ja.md) · [简体中文](README.zh-Hans.md) · [한국어](README.ko.md) · **Deutsch** · [Español](README.es.md) · [Português](README.pt.md)

*Dies ist eine maschinelle Übersetzung. Weicht sie von der [englischen Fassung](../README.md) ab, gilt die englische.*

> [!CAUTION]
> # ⚠️ SICHERE DEIN PROJEKT VOR DER BENUTZUNG ⚠️
>
> Dieses Werkzeug verschiebt Dateien aus deinem Projekt. Kopiere den gesamten Projektordner an einen sicheren Ort (oder committe ihn in die Versionsverwaltung), **bevor** du damit etwas entfernst.

> [!WARNING]
> **Dieses Projekt wurde mit sehr starker KI-Unterstützung geschrieben** (Claude). Der Autor bürgt nicht für die Qualität des Codes und hat das Werkzeug ausschließlich für den eigenen Bedarf gebaut; Support ist daher nicht garantiert.
>
> - **Die KI hat Code und Text geschrieben, sonst nichts.** In diesem Projekt gibt es keine Modelle, Texturen, Bilder oder andere generierte Assets.
> - **Das Werkzeug selbst benutzt keine KI und sendet nichts irgendwohin.** Es läuft vollständig auf deinem Computer und stellt keine Netzwerkanfragen; deine Assets verlassen ihn nie.
> - **Die Übersetzungen der Oberfläche sind maschinell erstellt** und nicht von Muttersprachlern geprüft. Korrekturen sind willkommen.
> - **Deine Dateien werden nicht einfach gelöscht.** Standardmäßig wird Entferntes in einen Backup-Ordner neben `Assets` verschoben und lässt sich über das Menü *Backups…* zurückholen; die beiden Berichte ändern nichts. Benutze es trotzdem auf eigene Gefahr und halte eine Sicherung deines Projekts bereit.
> - **Es ist kostenlos und bleibt kostenlos.** Der Autor wird für dieses Werkzeug niemals Geld verlangen, und die Lizenz verhindert, dass jemand anderes es verschließt und verkauft: siehe [Lizenz](#lizenz).
> - Dieser Hinweis steht absichtlich ganz oben: Wer KI-gemachte Projekte meidet, kann hier entscheiden, dass dieses nichts für ihn ist.

Editor-Werkzeuge zum Aufräumen von Unity-Projekten, in denen sich importierte Assets angesammelt haben (Booth-Pakete, Shader-Bibliotheken, alte Avatar-Versionen):

- **Unused Assets** — findet Asset-Dateien, die nichts benutzt, und verschiebt sie aus dem Projekt in einen Backup-Ordner, aus dem sie wiederhergestellt werden können;
- **Duplicate Files** — listet Dateien mit identischem Inhalt auf;
- **Texture Report** — zeigt, welche Texturen am meisten Videospeicher und Festplattenplatz belegen.

Läuft in Unity **2022.3** (VRChat) und **Unity 6**. Keine Abhängigkeit von VRChat SDK, VRCFury oder Modular Avatar: Deren Komponenten werden wie alle anderen gelesen.

Sprachen der Oberfläche: English, Русский, 日本語, 简体中文, 한국어, Deutsch, Español, Português. Die Sprache folgt dem System; die Auswahl oben in jedem Fenster überschreibt sie.

## Installation

**VRChat Creator Companion.** Öffne <https://pacmard.github.io/UnusedAssetFinder/> und klicke auf *Add to VRChat Creator Companion*, oder füge das Repository in VCC von Hand hinzu (Settings → Packages → Add Repository):

```
https://pacmard.github.io/UnusedAssetFinder/index.json
```

Füge danach **Unused Asset Finder** unter *Manage Project* zum Projekt hinzu.

**Package Manager, Git-URL.** Window → Package Manager → **+** → *Add package from git URL…*

```
https://github.com/Pacmard/UnusedAssetFinder.git
```

**Unitypackage.** Lade `com.pacmard.unused-asset-finder-<Version>.unitypackage` aus dem [neuesten Release](https://github.com/Pacmard/UnusedAssetFinder/releases/latest) herunter und öffne es (oder Assets → Import Package → Custom Package…). Es wird nach `Assets/UnusedAssetFinder` installiert; der Import einer neueren Version ersetzt die ältere.

**Manuell.** Kopiere den Ordner `Editor` an eine beliebige Stelle unter `Assets`.

Benutze einen Installationsweg, nicht zwei gleichzeitig: Zwei Kopien des Werkzeugs in einem Projekt kollidieren.

Alle drei Werkzeuge liegen unter `Tools → Unused Asset Finder`.

## Unused Assets — unbenutzte Assets

`Tools → Unused Asset Finder → Unused Assets`

Listet Asset-Dateien auf, die nichts im Projekt benutzt, und verschiebt die ausgewählten aus dem Projekt.

Ein Asset gilt als **benutzt**, wenn es erreichbar ist von:

- einer beliebigen Szene unter `Assets` — Objekte, Komponenten (auch versteckte Felder und Komponenten von Drittanbietern), Materialien und die Texturen, die sie von früher benutzten Shadern behalten, Standardtexturen von Shadern, Animator-Controller, synchronisierte Layer, Override-Controller, Clips, die Materialien austauschen, ScriptableObjects, Prefab-Instanzen und die Prefabs, von denen sie stammen, gebackene Beleuchtung;
- den Projekteinstellungen — Icons, Splash-Logos, Cursor, Render-Pipeline-Assets, vorab geladene Assets;
- einem Asset in einem `Resources`-Ordner oder einem, das einem AssetBundle zugewiesen ist;
- einem beliebigen Prefab, ob in einer Szene platziert oder nicht (Option, standardmäßig an);
- Text: einem Feld, das die GUID eines Assets oder seinen Pfad (`Assets/…`) enthält, auch innerhalb von längerem Text wie JSON. So verweisen Addressables und viele Werkzeuge auf Assets;
- den Addressables-Einstellungen (`Assets/AddressableAssetsData`): jedem Eintrag jeder Gruppe, einschließlich ganzer Ordner.

Standardmäßig werden Materialien und Texturen geprüft; Modelle, Meshes, Animationen (Clips, Controller, Avatar-Masken), Audio und Prefabs lassen sich in den Einstellungen zuschalten.

**Nicht erfasst:** Verweise aus Code (`Resources.Load("name")`, zur Laufzeit zusammengesetzte Pfade). Setze solche Ordner auf die Ausschlussliste.

### Benutzung

1. Füge Ordner, die nie angerührt werden dürfen, zu *Ausgeschlossene Ordner* hinzu (zum Beispiel Shader-Bibliotheken).
2. **Projekt scannen**. Ungespeicherte Szenen werden zuerst zum Speichern angeboten; der Scan öffnet jede Szene und stellt danach die zuvor geöffneten wieder her.
3. Sieh die Liste durch — nach Typ oder **Nach Ordner**; Letzteres zeigt, wie viel von jedem Ordner unbenutzt ist („alle geprüften Dateien unbenutzt (214)“ ist typisch für ein verwaistes Booth-Paket). **Größte zuerst** sortiert nach Dateigröße.

   Importierte Outfits bringen Prefabs mit, und diese Prefabs halten die Materialien und Texturen des Outfits „benutzt“, selbst wenn das Outfit an keinem Avatar hängt. Nach einem Scan sagt das Fenster, wie viele Dateien und wie viel Festplattenplatz **nur von Prefabs gebraucht werden, die in keiner Szene platziert sind**. **Auch auflisten** nimmt sie ohne erneuten Scan in die Liste auf (dabei wird die Prefab-Option ausgeschaltet). Die Prefabs selbst bleiben; löschst du, was sie benutzen, fehlen ihnen Materialien — tu das also bei Outfits, die du nicht mehr willst.
4. Hake an, was weg soll. *Alle auswählen* überspringt die Gruppe **Wird evtl. von Skripten benutzt** (Assets in `Resources`, `Editor`, `Gizmos`, `Editor Default Resources`); hake diese von Hand an, wenn du sicher bist.
5. **Auswahl in den Backup-Ordner verschieben**.

Du fragst dich, warum etwas *nicht* in der Liste steht? Zieh es in **Warum wird es benutzt?**, um die Kette von Verweisen zu sehen, die es hält.

**Exportieren** kopiert die Liste in die Zwischenablage oder speichert sie als CSV.

### Sicherheit

- Gelöschte Dateien werden nach `UnusedAssets_Backup/<Datum>/` neben `Assets` verschoben, samt Ordnerstruktur und `.meta`-Dateien. **Backups…** listet die Backups mit ihrer Größe auf; *Wiederherstellen* holt eines zurück — die GUIDs bleiben erhalten, also funktioniert jeder Verweis wieder. Trage den Ordner in `.gitignore` ein, wenn das Projekt unter Versionsverwaltung steht. (Stattdessen kann auch der Papierkorb benutzt werden.)
- Backups belegen Festplattenplatz, bis du sie löschst: **Backups… → Endgültig löschen…** oder *Alle Backups löschen*. Das Fenster erinnert dich, wenn sie 1 GB erreichen.
- Das Löschen ist gesperrt, wenn eine Szene nicht gescannt werden konnte (beschädigte Datei, ungelöster Merge-Konflikt), wenn der Scan abgebrochen wurde und wenn sich das Projekt seit dem Scan geändert hat.
- Komponenten mit **fehlendem Skript** können nicht gelesen werden; was nur sie referenzieren, sieht daher unbenutzt aus. Meist heißt das, dass VRChat SDK / VRCFury / Modular Avatar nicht im Projekt installiert ist. Das Werkzeug warnt und verlangt vor dem Löschen eine ausdrückliche Bestätigung.

### Den Festplattenplatz zurückbekommen

Unity behält die Import-Caches gelöschter Assets in `Library/Artifacts`, bis der Editor neu startet. **Import-Cache bereinigen…** startet den Editor neu, damit er sie verwirft, oder löscht (Windows) den ganzen Cache und lässt Unity das Projekt neu importieren.

## Duplicate Files — doppelte Dateien

`Tools → Unused Asset Finder → Duplicate Files`

Listet Dateien unter `Assets` auf, deren Inhalt Byte für Byte identisch ist — etwa dieselbe Textur, die mit mehreren Paketen geliefert wurde —, samt dem Platz, den die überzähligen Kopien belegen. Gruppen, deren Kopien mit unterschiedlichen Einstellungen importiert werden, sind markiert.

Es ist ein Bericht und ändert nichts. Kopien, die nichts benutzt, tauchen in *Unused Assets* auf und können dort entfernt werden. Um eine benutzte Kopie loszuwerden, richte zuerst alles, was sie benutzt, auf eine andere Kopie aus.

## Texture Report — Texturbericht

`Tools → Unused Asset Finder → Texture Report`

Listet Texturen nach dem Videospeicher auf, den sie so belegen, wie sie für die aktuelle Build-Plattform importiert sind, mit Größe, Format, Mipmaps und der Größe des Quellbilds; unkomprimierte Texturen sind markiert. *Nur benutzte* blendet Texturen aus, die nichts benutzt (die entfernt *Unused Assets*).

Es ist ein Bericht und ändert nichts. Der Videospeicher ist eine Schätzung aus importierter Größe und Format.

## Bekannte Probleme

- Unity 6 schreibt gelegentlich `Assertion failed on expression: '!(o->TestHideFlag(Object::kDontSaveInEditor) …'` in die Konsole, während ein Fenster Text in einer nicht lateinischen Sprache zeichnet. Das kommt aus dem Font-Cache des Editors selbst und ist harmlos.

## Entwicklung

Die EditMode-Tests liegen in `Tests/Editor`. Um sie auszuführen, füge das Paket einem Projekt hinzu und trage es in `Packages/manifest.json` unter `testables` ein:

```json
{
  "dependencies": { "com.unity.test-framework": "1.1.33" },
  "testables": ["com.pacmard.unused-asset-finder"]
}
```

Sie bauen temporäre Testdaten in `Assets/__UnusedAssetFinderTests*` und entfernen sie danach wieder.

Der Text der Oberfläche steht im Code auf Englisch (`L.T("…")`); die anderen Sprachen liegen in `Editor/Localization/Translations*.cs`. Ein Test schlägt fehl, wenn ein Text keine Übersetzung hat.

Die Übersetzungen dieser README liegen in `.docs` (einem Ordner, den Unity nicht importiert). Sie sind maschinell erstellt; ändert sich die englische README, müssen sie von Hand nachgezogen werden.

**Release.** Erhöhe `version` in `package.json`, pushe und starte dann entweder den Workflow *Release* (Actions → Release → Run workflow) oder veröffentliche auf der Releases-Seite ein Release mit der Version als Tag (`0.3.1` oder `v0.3.1`). In beiden Fällen baut der Workflow das Paket-Zip und das `.unitypackage`, hängt sie an das Release und veröffentlicht das VCC-Listing auf GitHub Pages neu. Pages muss einmal eingerichtet werden: Settings → Pages → Source: *GitHub Actions* (nicht *Deploy from a branch*).

## Lizenz

Copyright (C) 2026 Pacmard

Dieses Programm ist freie Software: Du kannst es unter den Bedingungen der [GNU General Public License](../LICENSE.txt), wie von der Free Software Foundation veröffentlicht, weitergeben und/oder verändern — entweder Version 3 der Lizenz oder (nach deiner Wahl) jede spätere Version.

**Zusätzliche Erlaubnis nach Abschnitt 7 der GNU GPL Version 3.** Verbindlich ist allein der englische Text dieser Erlaubnis:

> **Additional permission under GNU GPL version 3 section 7.** If you modify this Program, or any covered work, by linking or combining it with the Unity Editor or the Unity Engine, or with the libraries and packages that Unity Technologies distributes with them (or modified versions of those), containing parts covered by the terms of their own licenses, the licensors of this Program grant you additional permission to convey the resulting work. This permission covers only those parts: the Program itself and every work based on it stay under the GNU General Public License.

Sinngemäß: Das Programm darf mit dem Unity Editor, der Unity Engine und den Bibliotheken und Paketen, die Unity Technologies mit ihnen ausliefert, verbunden und das Ergebnis weitergegeben werden. Die Erlaubnis betrifft nur diese Teile: Das Programm selbst und jedes darauf beruhende Werk bleiben unter der GNU General Public License.

Andere Software im selben Unity-Projekt, die weder Code dieses Programms enthält noch von ihm benutzt wird — das VRChat SDK, andere Werkzeuge, deine Assets —, ist ein eigenständiges Werk, und diese Lizenz gilt dafür nicht.

Kurz gesagt: Du darfst es benutzen, verändern und weitergeben, aber wer es oder eine darauf beruhende Version verbreitet — kostenlos oder gegen Geld —, muss den vollständigen Quellcode unter derselben Lizenz mitgeben.

**Warum die GPL und keine Public-Domain-Lizenz wie die Unlicense.** Eine Public-Domain-Lizenz würde jedem erlauben, diesen Code zu nehmen, den Quelltext zu verschließen und das Ergebnis als eigenes Produkt zu verkaufen. Die GPL schließt das aus: Jeder veröffentlichte Fork muss zu denselben Bedingungen Open Source bleiben, sodass alles, was auf diesem Werkzeug aufbaut, für alle verfügbar bleibt.

**Der Autor wird für dieses Werkzeug niemals Geld verlangen.** Es ist hier kostenlos und bleibt kostenlos. Wenn du siehst, dass es irgendwo verkauft wird, ist das nicht der Autor — und der Verkäufer schuldet dir trotzdem den vollständigen Quellcode nach der GPL.

Dieses Programm wird in der Hoffnung verbreitet, dass es nützlich ist, aber OHNE JEDE GEWÄHRLEISTUNG; sogar ohne die implizite Gewährleistung der MARKTGÄNGIGKEIT oder der EIGNUNG FÜR EINEN BESTIMMTEN ZWECK. Einzelheiten stehen in der GNU General Public License.
