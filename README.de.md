# LWM's Deep Storage

**Ein Mehrfachstapel-Lagermod für RimWorld 1.7.** Kompatible Lagergebäude können mehrere Gegenstandsstapel pro Zelle aufnehmen. Für jedes Lager können eigene Regeln festgelegt werden.

## Voraussetzungen

- RimWorld 1.7
- Harmony 3.0 (Steam Workshop ID: 2009463077)
- Mod-Paket-ID: `LWM.DeepStorage`

HugsLib ist keine Laufzeitabhängigkeit für das Spiel. Es wird nur zum Kompilieren des Quellcodes in der Debug-Konfiguration verwendet.

## Funktionen

- Fügt Lagergebäude mit mehreren Stapeln hinzu, darunter Regale, Medikamentenschränke, Tablettgestelle, Körbe, Kleiderständer, Waffenschränke und Paletten.
- Ermöglicht es, kompatible Lagergebäude aus dem Basisspiel und anderen Mods als Deep Storage zu behandeln.
- Für einzelne Lagereinheiten lassen sich Bezeichnung, maximale Stapelanzahl, Gesamtgewichtsgrenze, maximales Einzelgewicht, Inhaltsanzeige, Overlay-Typ, Standardpriorität und Filter für erlaubte Gegenstände einstellen.
- Die globalen Einstellungen umfassen Einlagerungsverzögerung, Verzögerungsfaktor, Berücksichtigung der Stapelgröße, Gewichtsgrenzen, erforderliche Mindestintelligenz für Tiere oder Roboter sowie Inhaltsanzeige und zugehörige Benutzeroberfläche.
- Einstellungen einzelner Lagereinheiten werden in den Mod-Einstellungen gespeichert. Verweist ein gespeicherter Filter auf einen ThingDef, der in der aktiven Mod-Liste nicht vorhanden ist, wird nur dieser fehlende Verweis übersprungen. Alle gültigen Filtereinträge bleiben erhalten.

## Installation

1. Installiere den Mod über Steam Workshop oder lade dieses Repository herunter.
2. Lege den Mod-Ordner im RimWorld-Verzeichnis `Mods` ab.
3. Aktiviere Harmony und lade Deep Storage danach.

## Build

Führe unter Windows `Build.bat` im Stammverzeichnis des Mods aus.

- .NET SDK 10 oder neuer ist erforderlich.
- Das Projekt verwendet `Assembly-CSharp.dll` und `UnityStubs.dll` aus dem RimWorld-1.7-Hauptverzeichnis.
- Harmony 3.0 wird unter dem Workshop-Pfad `2009463077/1.7/Assemblies/0Harmony.dll` gesucht.
- Die Ausgabe ist `Assemblies/LWM.DeepStorage.dll`.
- Pfade werden relativ zum Projekt ermittelt; es sind keine fest codierten Laufwerksbuchstaben enthalten.

GitHub Actions erstellt denselben Build und committet die erzeugte Assembly nach erfolgreicher Kompilierung in das Repository.

## Übersetzungen im Spiel

Enthalten sind Englisch, traditionelles Chinesisch, Französisch, Deutsch und Russisch.

## Danksagungen und Lizenz

- Ursprünglicher Mod und Hauptcode: Little White Mouse
- Einige Lagergrafiken werden mit Genehmigung von Skullywag verwendet
- Grafiken der Waffen- und Waffenschränke: sumghai
- Harmony: Pardeike und das Harmony-Projekt
- Urheberrechts- und Lizenzangaben stehen in [LICENSE](LICENSE) und den Lizenzdateien der einzelnen Ressourcen.

## Bekannte Einschränkungen

Diese Migration stellt die Quellcode-Struktur und das Build-Ziel auf RimWorld 1.7 um und behebt das Laden gespeicherter Filter einzelner Lagereinheiten. Tests im laufenden Spiel sind weiterhin erforderlich.
