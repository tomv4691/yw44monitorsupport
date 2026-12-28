<img src="docs/hero.png" width="100%" alt="Y44w Control, une application Windows pour l’écran Lenovo Legion Y44w">

# Y44w Control

**Contrôlez votre Lenovo Legion Y44w sous Windows 11, sans Lenovo Artery.**
Un seul petit fichier EXE. Aucune installation, aucune connexion Internet.

**[Télécharger](../../releases/latest)** · [English](README.md) · [Deutsch](README.de.md) · [Compiler soi-même](#compiler-soi-même)

L’application est disponible en français, en anglais et en allemand. Les images montrent la version anglaise.

<br>

## La dalle est le curseur

Cliquez sur la zone éclairée ou faites-la glisser pour régler la luminosité. Sa teinte suit le mode de couleur.

<img src="docs/brightness.gif" width="100%" alt="La luminosité passe de 66 à 28 puis à 82, et la zone éclairée devient chaude puis froide">

<br>

## Des fenêtres adaptées au 32:10

Choisissez l’une des dix dispositions et organisez toutes les fenêtres ouvertes en une fois. Ou maintenez la touche **Maj** en faisant glisser une fenêtre, puis déposez-la sur une zone. « Annuler » rétablit les positions précédentes.

<img src="docs/windows.png" width="100%" alt="Dix dispositions de fenêtres, avec des boutons pour organiser et annuler">

<br>

## Image, couleur et jeu

<table>
<tr>
<td width="50%" valign="top"><img src="docs/colour.png" alt="Modes de couleur et curseurs pour le rouge, le vert et le bleu"></td>
<td width="50%" valign="top"><img src="docs/gaming.png" alt="Overdrive, HDR, contraste dynamique et choix de l’entrée"></td>
</tr>
<tr>
<td valign="top">sRGB, BT.709, DCI-P3, trois tons de blanc ou votre propre mélange de rouge, de vert et de bleu.</td>
<td valign="top">Overdrive, HDR et contraste dynamique. Passage entre DisplayPort, HDMI et USB-C.</td>
</tr>
</table>

Les **profils** enregistrent tous les réglages d’image sous un nom. Un clic les recharge, un clic droit permet de les supprimer.

<details>
<summary>Voir toute l’application</summary>
<br>
<img src="docs/screenshot.png" width="100%" alt="Tous les réglages de l’application sur une page">
</details>

<br>

## Premiers pas

1. Téléchargez `Y44wControl.exe` depuis la [dernière version](../../releases/latest).
2. Lancez-le. Le fichier n’est pas signé, Windows SmartScreen peut donc afficher un avertissement.
3. Si l’application ne trouve pas l’écran, activez **DDC/CI** dans le menu de l’écran.

Les profils et les réglages sont stockés dans deux fichiers texte à côté de l’EXE.

## Ce qui fonctionne

Développé et testé avec un seul **Y44w-10** (EDID `LEN65EA`) sous Windows 11, en DisplayPort.

| Fonction | État |
|---|---|
| Luminosité, contraste, volume | Testé sur l’écran |
| Mode de couleur, vert | Testé sur l’écran |
| Overdrive, contraste dynamique | Testé sur l’écran |
| Dispositions de fenêtres | Testé avec des fenêtres de test. La touche Maj et la souris étaient simulées |
| Rouge et bleu | Inclus, pas encore testé |
| HDR et changement d’entrée | Inclus, pas encore testé |
| Modes de jeu, filtre de lumière bleue, charge USB, affichage de la fréquence | Omis. L’écran n’a montré aucune réaction mesurable |
| Image dans l’image | Non pris en charge |

**Luminosité verrouillée ?** L’écran verrouille la luminosité et le contraste tant que le contraste dynamique est activé. Désactivez-le pour les modifier.

L’application ne communique qu’avec un écran qui s’identifie comme un Y44w et n’envoie que les valeurs visibles dans l’interface. Utilisation à vos propres risques.

## Compiler soi-même

Aucun SDK n’est nécessaire. Le script utilise le compilateur fourni avec Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

## Remerciements et licence

- Direction visuelle : [taste-skill](https://github.com/Leonxlnx/taste-skill)
- Quatre idées d’animation : [React Bits](https://github.com/DavidHDev/react-bits) de David Haz. Réécrites pour WPF, sans code de React Bits.
- Les codes de commande proviennent des fichiers de configuration d’Artery et de la liste de fonctions de l’écran. Aucun fichier de Lenovo n’est inclus.

Publié sous [licence MIT](LICENSE). Projet indépendant, sans lien avec Lenovo ni approbation de sa part. Lenovo et Legion sont des marques de Lenovo.
