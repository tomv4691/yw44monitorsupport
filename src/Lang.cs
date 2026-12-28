using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Y44w
{
    public static class Lang
    {
        public static readonly string[] Codes = { "de", "en", "fr" };
        public static readonly string[] Names = { "Deutsch", "English", "Français" };

        static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            { "Helligkeit", new[] { "Brightness", "Luminosité" } },
            { "Helligkeit, gesperrt", new[] { "Brightness, locked", "Luminosité, verrouillée" } },
            { "Kontrast", new[] { "Contrast", "Contraste" } },
            { "Lautstärke", new[] { "Volume", "Volume" } },
            { "Farbmodus", new[] { "Colour mode", "Mode de couleur" } },
            { "Rötlich", new[] { "Warm", "Chaud" } },
            { "Neutral", new[] { "Neutral", "Neutre" } },
            { "Bläulich", new[] { "Cool", "Froid" } },
            { "Benutzer", new[] { "Custom", "Personnalisé" } },
            { "Rot", new[] { "Red", "Rouge" } },
            { "Grün", new[] { "Green", "Vert" } },
            { "Blau", new[] { "Blue", "Bleu" } },
            { "Aus", new[] { "Off", "Désactivé" } },
            { "Ein", new[] { "On", "Activé" } },
            { "Extrem", new[] { "Extreme", "Extrême" } },
            { "Dynamischer Kontrast", new[] { "Dynamic contrast", "Contraste dynamique" } },
            { "Eingang", new[] { "Input", "Entrée" } },
            { "Bild und Ton", new[] { "Picture and sound", "Image et son" } },
            { "Farbe", new[] { "Colour", "Couleur" } },
            { "Spielen", new[] { "Gaming", "Jeu" } },
            { "Sprache", new[] { "Language", "Langue" } },
            { "Profile", new[] { "Profiles", "Profils" } },
            { "Profil", new[] { "Profile", "Profil" } },
            { "Profilname", new[] { "Profile name", "Nom du profil" } },
            { "Werte speichern", new[] { "Save values", "Enregistrer" } },
            { "Werte neu einlesen", new[] { "Read values again", "Relire les valeurs" } },
            { "Lese Werte vom Monitor …", new[] { "Reading values from the monitor …", "Lecture des valeurs de l’écran…" } },
            { "Noch keine Profile. Gib einen Namen ein, um die Werte von jetzt zu sichern.", new[] { "No profiles yet. Enter a name to save the current values.", "Aucun profil. Saisissez un nom pour enregistrer les valeurs actuelles." } },
            { "Helligkeit und Kontrast sperrt der Monitor, solange der dynamische Kontrast an ist.", new[] { "The monitor locks brightness and contrast while dynamic contrast is on.", "L’écran verrouille la luminosité et le contraste tant que le contraste dynamique est activé." } },
            { "Rot, Grün und Blau lassen sich nur im Farbmodus „Benutzer“ ändern.", new[] { "Red, green and blue can only be changed in the “Custom” colour mode.", "Le rouge, le vert et le bleu ne sont réglables que dans le mode de couleur « Personnalisé »." } },

            { "Fenster anordnen", new[] { "Arrange windows", "Organiser les fenêtres" } },
            { "Fenster jetzt anordnen", new[] { "Arrange windows now", "Organiser maintenant" } },
            { "Rückgängig machen", new[] { "Undo", "Annuler" } },
            { "Beim Ziehen mit Umschalttaste einrasten", new[] { "Snap when dragging with Shift", "Ancrer en faisant glisser avec Maj" } },
            { "Aufteilung: {0}", new[] { "Layout: {0}", "Disposition : {0}" } },
            { "Zwei Hälften", new[] { "Two halves", "Deux moitiés" } },
            { "Schmal links, breit rechts", new[] { "Narrow left, wide right", "Étroit à gauche, large à droite" } },
            { "Breit links, schmal rechts", new[] { "Wide left, narrow right", "Large à gauche, étroit à droite" } },
            { "Breite Mitte", new[] { "Wide centre", "Centre large" } },
            { "Drei Spalten", new[] { "Three columns", "Trois colonnes" } },
            { "Vier Spalten", new[] { "Four columns", "Quatre colonnes" } },
            { "Links groß, rechts geteilt", new[] { "Large left, split right", "Grand à gauche, divisé à droite" } },
            { "Vier Viertel", new[] { "Four quarters", "Quatre quarts" } },
            { "Oben breit, unten geteilt", new[] { "Wide top, split bottom", "Large en haut, divisé en bas" } },
            { "Oben und unten", new[] { "Top and bottom", "Haut et bas" } },
            { "Keine passenden Fenster offen.", new[] { "No suitable windows are open.", "Aucune fenêtre compatible n’est ouverte." } },
            { "1 Fenster angeordnet.", new[] { "1 window arranged.", "1 fenêtre organisée." } },
            { "{0} Fenster angeordnet.", new[] { "{0} windows arranged.", "{0} fenêtres organisées." } },
            { "{0} ließen sich nicht verschieben (evtl. als Administrator gestartet).", new[] { "{0} could not be moved (possibly running as administrator).", "{0} n’ont pas pu être déplacées (peut-être lancées en tant qu’administrateur)." } },
            { "1 Fenster zurückgesetzt.", new[] { "1 window restored.", "1 fenêtre rétablie." } },
            { "{0} Fenster zurückgesetzt.", new[] { "{0} windows restored.", "{0} fenêtres rétablies." } },
            { "Fenster eingerastet.", new[] { "Window snapped.", "Fenêtre ancrée." } },
            { "Dieses Fenster lässt sich nicht verschieben (evtl. als Administrator gestartet).", new[] { "This window cannot be moved (possibly running as administrator).", "Cette fenêtre ne peut pas être déplacée (peut-être lancée en tant qu’administrateur)." } },

            { "Eingang wechseln", new[] { "Switch input", "Changer d’entrée" } },
            { "Auf „{0}“ umschalten?\n\nDas Bild dieses PCs verschwindet dann. Zurück geht es über die Tasten am Monitor.", new[] { "Switch to “{0}”?\n\nThe picture of this PC will disappear. Use the buttons on the monitor to switch back.", "Passer à « {0} » ?\n\nL’image de ce PC disparaîtra. Utilisez les boutons de l’écran pour revenir." } },
            { "Eingang umgeschaltet.", new[] { "Input switched.", "Entrée changée." } },
            { "{0}: sende …", new[] { "{0}: sending …", "{0} : envoi…" } },
            { "{0}: übernommen.", new[] { "{0}: applied.", "{0} : appliqué." } },
            { "{0}: gesendet, aber nicht bestätigt.", new[] { "{0}: sent, but not confirmed.", "{0} : envoyé, mais non confirmé." } },
            { "{0}: Der Monitor hat den Befehl nicht angenommen.", new[] { "{0}: the monitor did not accept the command.", "{0} : l’écran n’a pas accepté la commande." } },
            { "{0}: Der Monitor bleibt bei einem anderen Wert (im aktuellen Modus evtl. gesperrt).", new[] { "{0}: the monitor keeps a different value (possibly locked in the current mode).", "{0} : l’écran conserve une autre valeur (peut-être verrouillée dans le mode actuel)." } },
            { "Y44w nicht gefunden. Ist DDC/CI im Monitormenü eingeschaltet?", new[] { "Y44w not found. Is DDC/CI turned on in the monitor menu?", "Y44w introuvable. DDC/CI est-il activé dans le menu de l’écran ?" } },
            { "Verbunden mit Y44w-10.", new[] { "Connected to Y44w-10.", "Connecté au Y44w-10." } },
            { "{0} Werte konnten nicht gelesen werden.", new[] { "Values that could not be read: {0}.", "Valeurs impossibles à lire : {0}." } },
            { "Fehler: {0}", new[] { "Error: {0}", "Erreur : {0}" } },
            { "Einstellung konnte nicht gespeichert werden: {0}", new[] { "The setting could not be saved: {0}", "Impossible d’enregistrer le réglage : {0}" } },

            { "Gib zuerst einen Profilnamen ein.", new[] { "Enter a profile name first.", "Saisissez d’abord un nom de profil." } },
            { "Noch keine Werte vom Monitor gelesen.", new[] { "No values have been read from the monitor yet.", "Aucune valeur n’a encore été lue sur l’écran." } },
            { "Profil „{0}“ überschreiben?", new[] { "Overwrite profile “{0}”?", "Remplacer le profil « {0} » ?" } },
            { "Profil „{0}“ gespeichert.", new[] { "Profile “{0}” saved.", "Profil « {0} » enregistré." } },
            { "Profil konnte nicht gespeichert werden: {0}", new[] { "The profile could not be saved: {0}", "Impossible d’enregistrer le profil : {0}" } },
            { "Lade Profil „{0}“ …", new[] { "Loading profile “{0}” …", "Chargement du profil « {0} »…" } },
            { "Profil „{0}“ geladen.", new[] { "Profile “{0}” loaded.", "Profil « {0} » chargé." } },
            { "Profil „{0}“: nicht übernommen: {1}", new[] { "Profile “{0}”, not applied: {1}", "Profil « {0} », non appliqué : {1}" } },
            { "Profil löschen", new[] { "Delete profile", "Supprimer le profil" } },
            { "Profil „{0}“ löschen?", new[] { "Delete profile “{0}”?", "Supprimer le profil « {0} » ?" } },
            { "Löschen fehlgeschlagen: {0}", new[] { "Could not delete: {0}", "Échec de la suppression : {0}" } },
            { "Klicken lädt das Profil. Zum Löschen rechtsklicken.", new[] { "Click to load the profile. Right-click to delete it.", "Cliquez pour charger le profil. Clic droit pour le supprimer." } },
            { "Profile konnten nicht gelesen werden: {0}", new[] { "The profiles could not be read: {0}", "Impossible de lire les profils : {0}" } },
            { "Y44w Control läuft bereits.", new[] { "Y44w Control is already running.", "Y44w Control est déjà en cours d’exécution." } },
        };

        static readonly List<Action> bound = new List<Action>();
        static volatile int index = Start();
        public static string Current { get { return Codes[index]; } }

        static int Start()
        {
            int i = Array.IndexOf(Codes, Settings.Get("language", CultureInfo.CurrentUICulture.TwoLetterISOLanguageName));
            return i < 0 ? 1 : i;
        }

        public static bool Knows(string german) { return Table.ContainsKey(german); }

        public static string T(string german, params object[] args)
        {
            string[] t; string s = index > 0 && Table.TryGetValue(german, out t) ? t[index - 1] : german;
            return args.Length == 0 ? s : string.Format(s, args);
        }

        public static void Bind(Action show) { bound.Add(show); show(); }

        public static void Use(string code)
        {
            index = Math.Max(0, Array.IndexOf(Codes, code));
            foreach (var show in bound.ToList()) show();
        }
    }
}
