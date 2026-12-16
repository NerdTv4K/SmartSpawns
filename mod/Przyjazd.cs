using System;
using ColossalFramework;
using ColossalFramework.Math;
using HarmonyLib;
using ICities;
using UnityEngine;

namespace Przyjazd
{
    // 15.12 (użytkownik): nowi mieszkańcy pojawiają się wszyscy na wjeździe na krawędzi mapy (OutsideConnectionAI
    // .StartConnectionTransferImpl → ResidentAI.SetSource(wjazd)) i jadą przez całą mapę. Tłum na wjeździe i długie trasy
    // obciążają procesor (liczenie tras, korki, szukanie parkingu).
    // „Niewidoczny przyjazd”: nowa rodzina (MovingIn, bez DummyTraffic, z domem) pojawia się tam, gdzie gracz nie patrzy:
    //  - dom poza ekranem → rodzina od razu w domu (bez trasy, jak dziecko po urodzeniu),
    //  - dom na ekranie → startuje z budynku w pobliżu (do ~600 m), który jest poza ekranem, i dojeżdża krótką trasą,
    //  - w pobliżu nic poza ekranem (kamera z daleka) → od razu w domu.
    // Turyści i tranzyt bez zmian. Gra nadal liczy przyjezdnych na wjeździe (statystyki wjazdu) i „przeprowadzki” (MoveRate).
    internal static class Przybycie
    {
        internal static bool Wlaczone = true;
        internal static int WDomu, ZPobliza;   // licznik od wczytania (do „Stanu miasta” i logu)

        const float Promien = 600f;      // szukanie budynku startowego wokół domu
        const float MinOdl = 120f;       // nie tuż pod domem
        const float Margines = 40f;      // budynek „widoczny”, gdy jego środek jest w kadrze z tym zapasem

        internal static void Zastosuj(Harmony h)
        {
            var src = AccessTools.Method(typeof(ResidentAI), "SetSource", new[] { typeof(ushort), typeof(CitizenInstance).MakeByRefType(), typeof(ushort) });
            var tgt = AccessTools.Method(typeof(ResidentAI), "SetTarget", new[] { typeof(ushort), typeof(CitizenInstance).MakeByRefType(), typeof(ushort), typeof(bool) });
            var join = AccessTools.Method(typeof(ResidentAI), "JoinTarget", new[] { typeof(ushort), typeof(CitizenInstance).MakeByRefType(), typeof(ushort) });
            if (src == null || tgt == null || join == null) { Debug.LogWarning("[Przyjazd] niewidoczny przyjazd: brak metod gry"); return; }
            h.Patch(src, prefix: new HarmonyMethod(typeof(Przybycie), nameof(PrzedSetSource)));
            h.Patch(tgt, prefix: new HarmonyMethod(typeof(Przybycie), nameof(PrzedSetTarget)));
            h.Patch(join, prefix: new HarmonyMethod(typeof(Przybycie), nameof(PrzedJoinTarget)));
        }

        // ---------- kamera (wątek główny → odczyt na wątku symulacji) ----------
        // 6 płaszczyzn × (nx, ny, nz, d); punkt w kadrze, gdy dla każdej n·p + d > −margines. null = brak danych → „nic nie widać”.
        static volatile float[] kadr;

        internal static void OdswiezKadr()
        {
            try
            {
                var c = Camera.main;
                if (c == null || !c.enabled) { kadr = null; return; }
                var pl = GeometryUtility.CalculateFrustumPlanes(c);
                var k = new float[24];
                for (int i = 0; i < 6; i++)
                {
                    k[i * 4] = pl[i].normal.x; k[i * 4 + 1] = pl[i].normal.y; k[i * 4 + 2] = pl[i].normal.z; k[i * 4 + 3] = pl[i].distance;
                }
                kadr = k;
            }
            catch { kadr = null; }
        }

        static bool Widoczny(float[] k, Vector3 p)
        {
            if (k == null) return false;
            for (int i = 0; i < 24; i += 4)
                if (k[i] * p.x + k[i + 1] * p.y + k[i + 2] * p.z + k[i + 3] < -Margines) return false;
            return true;
        }

        // ---------- wybór miejsca (jedna decyzja na rodzinę: ten sam dom w tej samej klatce) ----------
        static readonly object blokada = new object();
        static ushort ostDom;
        static uint ostKlatka;
        static ushort ostWybor;

        static ushort Wybierz(ushort dom)
        {
            uint klatka = Singleton<SimulationManager>.instance.m_currentFrameIndex;
            lock (blokada)
            {
                if (dom == ostDom && klatka == ostKlatka) return ostWybor;
                ushort w = Szukaj(dom);
                ostDom = dom; ostKlatka = klatka; ostWybor = w;
                if (w == dom) WDomu++; else ZPobliza++;
                return w;
            }
        }

        static ushort Szukaj(ushort dom)
        {
            var bm = Singleton<BuildingManager>.instance;
            var buf = bm.m_buildings.m_buffer;
            var k = kadr;
            Vector3 pd = buf[dom].m_position;
            if (!Widoczny(k, pd)) return dom;

            var siatka = bm.m_buildingGrid;
            int res = (int)Math.Sqrt(siatka.Length);
            const float kom = 64f;
            float pol = res * kom * 0.5f;
            int x0 = Mathf.Max((int)((pd.x - Promien + pol) / kom), 0), x1 = Mathf.Min((int)((pd.x + Promien + pol) / kom), res - 1);
            int z0 = Mathf.Max((int)((pd.z - Promien + pol) / kom), 0), z1 = Mathf.Min((int)((pd.z + Promien + pol) / kom), res - 1);

            var los = new Randomizer(dom * 7919u + Singleton<SimulationManager>.instance.m_currentFrameIndex);
            ushort wybor = 0; int ile = 0;
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    ushort b = siatka[z * res + x];
                    int straz = 0;
                    while (b != 0 && straz++ < 65536)
                    {
                        if (b != dom && Nadaje(ref buf[b]))
                        {
                            float d = Vector3.Distance(buf[b].m_position, pd);
                            if (d >= MinOdl && d <= Promien && !Widoczny(k, buf[b].m_position))
                            {
                                ile++;                                   // losowy wybór z równym prawdopodobieństwem
                                if (los.Int32((uint)ile) == 0) wybor = b;
                            }
                        }
                        b = buf[b].m_nextGridBuilding;
                    }
                }
            return wybor != 0 ? wybor : dom;
        }

        static bool Nadaje(ref Building b)
        {
            const Building.Flags zle = Building.Flags.Abandoned | Building.Flags.Collapsed | Building.Flags.Deleted
                                     | Building.Flags.BurnedDown | Building.Flags.Evacuating | Building.Flags.Untouchable;
            if ((b.m_flags & (Building.Flags.Created | Building.Flags.Completed)) != (Building.Flags.Created | Building.Flags.Completed)) return false;
            if ((b.m_flags & zle) != 0 || b.m_parentBuilding != 0) return false;
            var info = b.Info;
            if (info == null || info.m_buildingAI == null || info.m_buildingAI is OutsideConnectionAI) return false;
            var s = info.m_class.m_service;
            return s == ItemClass.Service.Residential || s == ItemClass.Service.Commercial || s == ItemClass.Service.Office;
        }

        // ---------- łatki ----------
        static bool NowyMieszkaniec(uint obywatel, out ushort dom)
        {
            dom = 0;
            if (obywatel == 0) return false;
            ref Citizen c = ref Singleton<CitizenManager>.instance.m_citizens.m_buffer[obywatel];
            if ((c.m_flags & (Citizen.Flags.MovingIn | Citizen.Flags.DummyTraffic | Citizen.Flags.Tourist)) != Citizen.Flags.MovingIn) return false;
            dom = c.m_homeBuilding;
            return dom != 0 && !c.Dead;
        }

        // Start z wjazdu → start z miejsca poza ekranem (albo z domu, co kończy podróż w SetTarget/JoinTarget).
        static void PrzedSetSource(ref CitizenInstance data, ref ushort sourceBuilding)
        {
            try
            {
                if (!Wlaczone || !Mod.Wczytane || sourceBuilding == 0) return;
                var info = Singleton<BuildingManager>.instance.m_buildings.m_buffer[sourceBuilding].Info;
                if (info == null || !(info.m_buildingAI is OutsideConnectionAI)) return;
                if (!NowyMieszkaniec(data.m_citizen, out ushort dom)) return;
                sourceBuilding = Wybierz(dom);
            }
            catch (Exception e) { Debug.LogError("[Przyjazd] niewidoczny przyjazd: " + e); Wlaczone = false; }
        }

        // Start z domu = rodzina już na miejscu: bez trasy. Gra po SetTarget ustawia „w drodze”; bez postaci i pojazdu
        // następny krok mieszkańca zmienia to na „w domu” (ResidentAI.UpdateLocation). MovingIn zdejmujemy tak jak gra
        // przy udanej trasie (HumanAI.PathfindSuccess) – inaczej gra usunęłaby mieszkańca.
        static bool PrzedSetTarget(ushort instanceID, ref CitizenInstance data) => !DoDomu(instanceID, ref data);
        static bool PrzedJoinTarget(ushort instanceID, ref CitizenInstance data) => !DoDomu(instanceID, ref data);

        static bool DoDomu(ushort instanceID, ref CitizenInstance data)
        {
            try
            {
                if (data.m_sourceBuilding == 0) return false;
                if (!NowyMieszkaniec(data.m_citizen, out ushort dom) || data.m_sourceBuilding != dom) return false;
                var cm = Singleton<CitizenManager>.instance;
                cm.m_citizens.m_buffer[data.m_citizen].m_flags &= ~Citizen.Flags.MovingIn;
                Singleton<StatisticsManager>.instance.Acquire<StatisticInt32>(StatisticType.MoveRate).Add(1);
                cm.ReleaseCitizenInstance(instanceID);
                return true;
            }
            catch (Exception e) { Debug.LogError("[Przyjazd] niewidoczny przyjazd (dom): " + e); return false; }
        }
    }

    // Kadr kamery co ~0,25 s na wątku głównym.
    public sealed class PrzyjazdKamera : ThreadingExtensionBase
    {
        float czas;
        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
        {
            czas += realTimeDelta;
            if (czas < 0.25f) return;
            czas = 0f;
            if (Przybycie.Wlaczone && Mod.Wczytane) Przybycie.OdswiezKadr();
            if (++odLogu >= 240) // ~60 s
            {
                odLogu = 0;
                int s = Przybycie.WDomu + Przybycie.ZPobliza + Wjazd.Piesi + Wjazd.Auta + Wjazd.Dostawy;
                if (s != ostatnio) { ostatnio = s; Debug.Log("[Przyjazd] od razu w domu " + Przybycie.WDomu + ", z pobliża " + Przybycie.ZPobliza + "; na wjeździe: piesi na chodnik " + Wjazd.Piesi + ", auta " + Wjazd.Auta + ", dostawy " + Wjazd.Dostawy); }
            }
        }
        int odLogu, ostatnio;
    }
}
