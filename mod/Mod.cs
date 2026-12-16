using System;
using CitiesHarmony.API;
using ColossalFramework;
using ColossalFramework.UI;
using HarmonyLib;
using ICities;
using UnityEngine;

namespace Przyjazd
{
    // Smart Spawns: nowi mieszkańcy nie pojawiają się wszyscy na wjeździe na krawędzi mapy, tylko poza kadrem kamery
    // blisko domu albo od razu w domu. Szczegóły i uzasadnienie z kodu gry: Przyjazd.cs, ..\RAPORT.md.
    public sealed class Mod : IUserMod
    {
        internal const string Nazwa = "Smart Spawns";
        internal const string Wersja = "1.0.0";
        public string Name => Nazwa + " " + Wersja;
        public string Description => T("Nowi mieszkańcy pojawiają się poza ekranem blisko domu, a nie wszyscy na wjeździe na krawędzi mapy.",
                                       "New residents appear off screen near their home instead of all at the entry on the map edge.");

        // Język ustawiony w grze (2 litery) – tylko odczyt, mod nigdy go nie zmienia.
        internal static string Jezyk
        {
            get
            {
                try
                {
                    var j = ColossalFramework.Globalization.LocaleManager.instance.language;
                    return string.IsNullOrEmpty(j) ? "en" : j.Substring(0, Math.Min(2, j.Length)).ToLowerInvariant();
                }
                catch { return "en"; }
            }
        }
        // PL i EN w kodzie; pozostałe języki gry z Tlumaczenia.cs (klucz = tekst angielski), brak → angielski.
        internal static string T(string pl, string en) { var j = Jezyk; return j == "pl" ? pl : j == "en" ? en : Tlumaczenia.Daj(en, j); }
        internal static volatile bool Wczytane;

        public Mod() { Ustawienia.Przygotuj(); }

        public void OnEnabled()
        {
            Ustawienia.Przygotuj();
            Przybycie.Wlaczone = Ustawienia.Wlaczone.value;
            Wjazd.Wlaczone = Ustawienia.Pasy.value;
            HarmonyHelper.DoOnHarmonyReady(Latki.Zastosuj);
            try { Powitanie.PokazWMenu(); } catch (Exception e) { Debug.LogError("[Przyjazd] powitanie: " + e); }
        }

        public void OnDisabled()
        {
            try { Powitanie.Usun(); } catch { }
            if (HarmonyHelper.IsHarmonyInstalled) Latki.Cofnij();
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            try { OpcjeNerdTV(helper); return; }
            catch (Exception e) { Debug.LogError("[Przyjazd] opcje NerdTV – zwykłe opcje gry: " + e); }
            OpcjeGry(helper);
        }

        static string Napis => T("Niewidoczny przyjazd nowych mieszkańców", "Hidden arrival of new residents");
        static string OpisTekst => T(
            "Nowe rodziny nie pojawiają się wszystkie na wjeździe na krawędzi mapy i nie jadą przez całe miasto. Gdy dom jest poza ekranem, rodzina od razu w nim mieszka; gdy dom widać, przyjeżdża z miejsca w pobliżu, którego nie widać. Mniej korków na wjazdach i mniej liczenia tras.",
            "New families don't all appear at the entry on the map edge and drive across the whole city. If the home is off screen, the family simply lives there; if the home is visible, they arrive from a nearby spot you can't see. Less congestion at entries and less route calculation.");

        static string NapisPasy => T("Osobne pasy na krawędzi mapy", "Separate lanes at the map edge");
        static string OpisPasy => T(
            "Ludzie i dostawy nie startują już na tych samych pasach drogi wjazdowej. Ludzie zaczynają na chodniku, a ich auta wyjeżdżają od krawężnika. Ciężarówki z dostawami ruszają z drugiej połowy pasów, więc nie blokują się nawzajem. Gdy jest tylko jeden pas, nic się nie zmienia.",
            "People and deliveries no longer start on the same lanes of the entry road. People start on the pavement and their cars pull out from the side of the road. Delivery trucks start on the other half of the lanes, so they don't block each other. If there is only one lane, nothing changes.");
        static void ZmienPasy(bool v) { Ustawienia.Pasy.value = v; Wjazd.Wlaczone = v; }

        static void Zmien(bool v) { Ustawienia.Wlaczone.value = v; Przybycie.Wlaczone = v; }

        static void OpcjeNerdTV(UIHelperBase helper)
        {
            var s = new NerdTVWspolne.StronaOpcji(helper);
            s.Grupa(T("Przyjazd nowych mieszkańców", "Arrival of new residents"));
            s.Checkbox(Napis, Ustawienia.Wlaczone.value, Zmien);
            s.Opis(OpisTekst);
            s.Checkbox(NapisPasy, Ustawienia.Pasy.value, ZmienPasy);
            s.Opis(OpisPasy);
            s.Zakoncz();
        }

        static void OpcjeGry(UIHelperBase helper)
        {
            try
            {
                var g = helper.AddGroup(T("Przyjazd nowych mieszkańców", "Arrival of new residents"));
                g.AddCheckbox(Napis, Ustawienia.Wlaczone.value, Zmien);
                OpisGry(g, OpisTekst);
                g.AddCheckbox(NapisPasy, Ustawienia.Pasy.value, ZmienPasy);
                OpisGry(g, OpisPasy);
            }
            catch (Exception e) { Debug.LogError("[Przyjazd] opcje: " + e); }
        }

        static void OpisGry(UIHelperBase g, string tekst)
        {
            var panel = (g as UIHelper)?.self as UIComponent;
            if (panel == null) return;
            var l = panel.AddUIComponent<UILabel>();
            l.autoSize = false; l.wordWrap = true; l.autoHeight = true;
            l.width = 680f; l.textScale = .8f; l.padding = new RectOffset(26, 0, 0, 8);
            l.text = tekst;
        }
    }

    // Ustawienia w pliku ustawień gry (mechanizm Colossal Order).
    internal static class Ustawienia
    {
        const string Plik = "NerdTVPrzyjazd";
        internal static SavedBool Wlaczone, Pasy;

        internal static void Przygotuj()
        {
            if (Wlaczone != null) return;
            try
            {
                if (GameSettings.FindSettingsFileByName(Plik) == null)
                    GameSettings.AddSettingsFile(new SettingsFile { fileName = Plik });
            }
            catch (Exception e) { Debug.LogError("[Przyjazd] plik ustawień: " + e); }
            Wlaczone = new SavedBool("wlaczone", Plik, true, true);
            Pasy = new SavedBool("osobnePasy", Plik, true, true);
        }
    }

    public sealed class Wczytanie : LoadingExtensionBase
    {
        public override void OnLevelLoaded(LoadMode mode)
        {
            Przybycie.WDomu = Przybycie.ZPobliza = 0;
            Mod.Wczytane = mode == LoadMode.LoadGame || mode == LoadMode.NewGame || mode == LoadMode.NewGameFromScenario
                        || mode == LoadMode.LoadScenario;
            try
            {
                var inni = new System.Collections.Generic.List<string>();
                foreach (var m in new[] { AccessTools.Method(typeof(ResidentAI), "SetSource"), AccessTools.Method(typeof(ResidentAI), "SetTarget"), AccessTools.Method(typeof(ResidentAI), "JoinTarget") })
                {
                    var p = m == null ? null : Harmony.GetPatchInfo(m);
                    if (p == null) continue;
                    foreach (var o in p.Owners) if (o != Latki.ID && !inni.Contains(o)) inni.Add(o);
                }
                Debug.Log("[Przyjazd] " + Mod.Nazwa + " " + Mod.Wersja + " aktywny; te same metody łatają też: " + (inni.Count == 0 ? "nikt" : string.Join(", ", inni.ToArray())));
            }
            catch { }
        }

        public override void OnLevelUnloading() { Mod.Wczytane = false; }
    }

    internal static class Latki
    {
        internal const string ID = "pl.nerdtv.przyjazd";
        static Harmony harmony;

        internal static void Zastosuj()
        {
            if (harmony != null) return;
            harmony = new Harmony(ID);
            try { Przybycie.Zastosuj(harmony); }
            catch (Exception e) { Debug.LogError("[Przyjazd] łatki nieaktywne: " + e); }
            try { Wjazd.Zastosuj(harmony); }
            catch (Exception e) { Debug.LogError("[Przyjazd] podział pasów nieaktywny: " + e); }
        }

        internal static void Cofnij()
        {
            harmony?.UnpatchAll(ID);
            harmony = null;
        }
    }
}
