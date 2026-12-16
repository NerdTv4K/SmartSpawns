using System.IO;
using ColossalFramework.IO;
using NerdTVWspolne;

namespace Przyjazd
{
    // Wpis tego moda we WSPÓLNYM oknie modów NerdTV (_ModWspolne\WspolnePowitanie.cs).
    internal static class Powitanie
    {
        private static string Plik => Path.Combine(DataLocation.localApplicationData, "Przyjazd_powitanie.txt");
        private static string Zapisana { get { try { return File.Exists(Plik) ? File.ReadAllText(Plik).Trim() : null; } catch { return null; } } }

        // Lista zmian bieżącej wersji – podmieniać przy każdym wydaniu.
        private static string Zmiany => Mod.T("• Pierwsza wersja.", "• First version.");

        internal static void PokazWMenu()
        {
            var zapisana = Zapisana;
            if (zapisana == Mod.Wersja) return;
            WspolnePowitanie.Zglos(Mod.Nazwa, Mod.Wersja, zapisana != null, () => Zmiany, () => new[]
            {
                Mod.T("W grze każda nowa rodzina pojawia się na wjeździe na krawędzi mapy i jedzie przez całe miasto do domu – stąd tłumy i korki na wjazdach oraz dużo liczenia tras. Z tym modem rodzina pojawia się tam, gdzie nie patrzysz: od razu w domu albo kawałek od niego, poza ekranem.",
                      "In the game every new family appears at the entry on the map edge and drives across the whole city to its home – hence crowds and jams at entries and a lot of route calculation. With this mod the family appears where you're not looking: right at home or a short way from it, off screen."),
                Mod.T("• Turyści i ruch tranzytowy nadal przyjeżdżają, ale na krawędzi mapy ludzie i ciężarówki z dostawami mają osobne pasy.\n• Opcje → " + Mod.Nazwa + " – każdą część można włączyć i wyłączyć.",
                      "• Tourists and through traffic still arrive, but at the map edge people and delivery trucks use separate lanes.\n• Options → Smart Spawns – turn each part on or off."),
            }, () => File.WriteAllText(Plik, Mod.Wersja), Teksty);
        }

        internal static void Usun() => WspolnePowitanie.Usun();

        internal static TekstyOkna Teksty() => new TekstyOkna
        {
            Witaj = Mod.T("Witaj w {0}!", "Welcome to {0}!"),
            Zaktualizowano = Mod.T("{0} – zaktualizowano do {1}", "{0} – updated to {1}"),
            WitajWiele = Mod.T("Witaj w modach NerdTV!", "Welcome to NerdTV mods!"),
            AktualizacjeWiele = Mod.T("Mody NerdTV – co nowego", "NerdTV mods – what's new"),
            CoNowego = Mod.T("Co nowego:", "What's new:"),
            Nowy = Mod.T("nowy", "New"),
            Pozniej = Mod.T("Przypomnij później", "Remind me later"),
            NiePokazuj = Mod.T("Nie pokazuj więcej", "Don't show again"),
        };
    }
}
