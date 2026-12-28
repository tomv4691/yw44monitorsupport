<img src="docs/hero.png" width="100%" alt="Y44w Control, a Windows app for the Lenovo Legion Y44w monitor">

# Y44w Control

**Control your Lenovo Legion Y44w from Windows 11, without Lenovo Artery.**
One small EXE. Nothing to install, no internet connection.

**[Download](../../releases/latest)** · [Deutsch](README.de.md) · [Français](README.fr.md) · [Build it yourself](#build-it-yourself)

The app speaks English, German and French. It starts in your Windows language, and you can switch at any time.

<br>

## The panel is the slider

Click or drag on the lit area to set the brightness. The light follows your colour mode, so you see the change before you look up.

<img src="docs/brightness.gif" width="100%" alt="Brightness moves from 66 to 28 to 82 while the colour of the panel turns warm, then cool">

<br>

## Windows that fit 32:10

Pick one of ten layouts and arrange all open windows at once. Or hold **Shift** while you drag a window, then drop it on a zone. Undo puts everything back.

<img src="docs/windows.png" width="100%" alt="Ten window layouts with buttons to arrange windows and to undo">

<br>

## Picture, colour and gaming

<table>
<tr>
<td width="50%" valign="top"><img src="docs/colour.png" alt="Colour modes and sliders for red, green and blue"></td>
<td width="50%" valign="top"><img src="docs/gaming.png" alt="Overdrive, HDR, dynamic contrast and input selection"></td>
</tr>
<tr>
<td valign="top">sRGB, BT.709, DCI-P3, three white tones, or your own mix of red, green and blue.</td>
<td valign="top">Overdrive, HDR and dynamic contrast. Switch between DisplayPort, HDMI and USB-C.</td>
</tr>
</table>

**Profiles** save all picture settings under a name. One click loads them again, a right-click deletes them.

<details>
<summary>Show the whole app</summary>
<br>
<img src="docs/screenshot.png" width="100%" alt="All settings of the app on one page">
</details>

<br>

## Get started

1. Download `Y44wControl.exe` from the [latest release](../../releases/latest).
2. Start it. The EXE is not signed, so Windows SmartScreen may warn you.
3. If the app does not find your monitor, turn on **DDC/CI** in the monitor's own menu.

Profiles and settings are stored in two text files next to the EXE.

## What works

Developed and tested on one **Y44w-10** (EDID `LEN65EA`) with Windows 11, over DisplayPort.

| Function | State |
|---|---|
| Brightness, contrast, volume | Tested on the monitor |
| Colour mode, green gain | Tested on the monitor |
| Overdrive, dynamic contrast | Tested on the monitor |
| Window layouts | Tested with test windows. Shift and mouse were simulated |
| Red and blue gain | Included, not tested yet |
| HDR and input switching | Included, not tested yet |
| Game modes, blue light filter, USB charging, refresh rate overlay | Left out. The monitor showed no measurable reaction |
| Picture-in-picture | Not supported |

**Brightness is locked?** The monitor locks brightness and contrast while dynamic contrast is on. Turn it off to change them.

The app only talks to a monitor that identifies itself as a Y44w, and only sends the values you see in the interface. Use it at your own risk.

## Build it yourself

You need no SDK. The script uses the compiler that comes with Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

| File | Content |
|---|---|
| `src/Y44wControl.cs` | Monitor access over DDC/CI, profiles |
| `src/MainWindow.cs` | Interface |
| `src/Arrange.cs` | Window layouts and snapping |
| `src/Motion.cs` | Animations |
| `src/Lang.cs` | English and French texts |

## Credits

- Visual direction: [taste-skill](https://github.com/Leonxlnx/taste-skill)
- Four motion ideas: [React Bits](https://github.com/DavidHDev/react-bits) by David Haz. Written anew for WPF, no React Bits code is included.
- The command codes were identified from Artery's configuration files and the monitor's own capability list. No Lenovo files are included.

Released under the [MIT licence](LICENSE). This is an independent project, not affiliated with or endorsed by Lenovo. Lenovo and Legion are trademarks of Lenovo.
