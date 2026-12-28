<img src="docs/hero.png" width="100%" alt="Y44w Control, eine Windows-App für den Monitor Lenovo Legion Y44w">

# Y44w Control

**Steuere deinen Lenovo Legion Y44w unter Windows 11, ohne Lenovo Artery.**
Eine kleine EXE. Keine Installation, keine Internetverbindung.

**[Herunterladen](../../releases/latest)** · [English](README.md) · [Français](README.fr.md) · [Selbst bauen](#selbst-bauen)

Die App gibt es auf Deutsch, Englisch und Französisch. Die Bilder zeigen die englische Fassung.

<br>

## Die Fläche ist der Regler

Klick auf die leuchtende Fläche oder zieh sie, um die Helligkeit einzustellen. Ihr Farbton folgt dem Farbmodus.

<img src="docs/brightness.gif" width="100%" alt="Die Helligkeit wechselt von 66 auf 28 und 82, die Fläche wird dabei erst warm, dann kühl">

<br>

## Fenster im Format 32:10

Wähle eine von zehn Aufteilungen und ordne alle offenen Fenster auf einmal an. Oder zieh ein Fenster mit gedrückter **Umschalttaste** und lass es über einem Bereich los. „Rückgängig machen“ stellt die alten Positionen wieder her.

<img src="docs/windows.png" width="100%" alt="Zehn Fensteraufteilungen mit Knöpfen zum Anordnen und Rückgängigmachen">

<br>

## Bild, Farbe und Spielen

<table>
<tr>
<td width="50%" valign="top"><img src="docs/colour.png" alt="Farbmodi und Regler für Rot, Grün und Blau"></td>
<td width="50%" valign="top"><img src="docs/gaming.png" alt="Overdrive, HDR, dynamischer Kontrast und Eingangswahl"></td>
</tr>
<tr>
<td valign="top">sRGB, BT.709, DCI-P3, drei Weißtöne oder deine eigene Mischung aus Rot, Grün und Blau.</td>
<td valign="top">Overdrive, HDR und dynamischer Kontrast. Wechsel zwischen DisplayPort, HDMI und USB-C.</td>
</tr>
</table>

**Profile** speichern alle Bildeinstellungen unter einem Namen. Ein Klick lädt sie wieder, ein Rechtsklick löscht sie.

<details>
<summary>Ganze App ansehen</summary>
<br>
<img src="docs/screenshot.png" width="100%" alt="Alle Einstellungen der App auf einer Seite">
</details>

<br>

## Loslegen

1. `Y44wControl.exe` aus der [neuesten Version](../../releases/latest) herunterladen.
2. Starten. Die EXE ist nicht signiert, daher kann Windows SmartScreen warnen.
3. Findet die App den Monitor nicht, schalte **DDC/CI** im Menü des Monitors ein.

Profile und Einstellungen liegen in zwei Textdateien neben der EXE.

## Was funktioniert

Entwickelt und getestet mit einem **Y44w-10** (EDID `LEN65EA`) unter Windows 11, über DisplayPort.

| Funktion | Stand |
|---|---|
| Helligkeit, Kontrast, Lautstärke | Am Monitor getestet |
| Farbmodus, Grün | Am Monitor getestet |
| Overdrive, dynamischer Kontrast | Am Monitor getestet |
| Fensteraufteilungen | Mit Testfenstern getestet. Umschalttaste und Maus waren simuliert |
| Rot und Blau | Enthalten, noch nicht getestet |
| HDR und Eingangswechsel | Enthalten, noch nicht getestet |
| Spielmodus, Blaulichtfilter, USB-Laden, Bildfrequenz-Anzeige | Weggelassen. Der Monitor reagierte nicht messbar |
| Bild-in-Bild | Nicht unterstützt |

**Helligkeit gesperrt?** Der Monitor sperrt Helligkeit und Kontrast, solange der dynamische Kontrast an ist. Schalte ihn aus, um sie zu ändern.

Die App spricht nur einen Monitor an, der sich als Y44w meldet, und sendet nur die Werte, die du in der Oberfläche siehst. Benutzung auf eigene Gefahr.

## Selbst bauen

Du brauchst kein SDK. Das Skript nutzt den Compiler, der in Windows enthalten ist.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

## Dank und Lizenz

- Gestaltung nach den Regeln von [taste-skill](https://github.com/Leonxlnx/taste-skill)
- Vier Bewegungsideen aus [React Bits](https://github.com/DavidHDev/react-bits) von David Haz. Für WPF neu geschrieben, es ist kein Code von React Bits enthalten.
- Die Steuercodes stammen aus den Konfigurationsdateien von Artery und der Funktionsliste des Monitors. Dateien von Lenovo sind nicht enthalten.

Veröffentlicht unter der [MIT-Lizenz](LICENSE). Dies ist ein unabhängiges Projekt und steht in keiner Verbindung zu Lenovo. Lenovo und Legion sind Marken von Lenovo.
