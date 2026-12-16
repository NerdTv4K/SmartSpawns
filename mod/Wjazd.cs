using System;
using ColossalFramework;
using ColossalFramework.Math;
using HarmonyLib;
using UnityEngine;

namespace Przyjazd
{
    // 16.12 (użytkownik): ludzie zza mapy zaczynają na losowym pasie dla aut (OutsideConnectionAI.GetRandomLanePos) – idą środkiem jezdni
    // i blokują dostawczaki, które startują na tych samych pasach. Podział pasów wjazdowych na drodze za mapą:
    //  - połowa od strony krawężnika → ludzie w autach (mieszkańcy, turyści, tranzyt osobowy),
    //  - pozostałe (przy nieparzystej liczbie o jeden więcej) → dostawy (CargoTruckAI),
    //  - gdy droga ma chodnik: wszyscy ludzie zaczynają na chodniku; trasa liczona od najbliższego pasa prowadzi wtedy chodnikiem,
    //    a auto pojawia się przy krawężniku, tak jak pod budynkiem w mieście, i rozjeżdża się na wszystkie pasy (zatwierdzone przez użytkownika w grze 16.12).
    //    Nie wolno pytać, czy ktoś „ma auto”: przy wjeździe drogowym gra daje BorrowCar prawie każdemu (ResidentAI.SetTarget),
    //    a i tak idzie on pieszo po pasie, na którym zaczął (CitizenAI.GetPathTargetPosition) – test 16.12: 0 z 1716 osób „bez auta”.
    // Jeden pas wjazdowy = bez podziału. Zmienia się tylko miejsce startu; trasę dalej wybiera gra / TM:PE.
    // Metody tylko czytają sieć i piszą do parametrów – bez wspólnego stanu (bezpieczne przy wielu wątkach).
    internal static class Wjazd
    {
        internal static bool Wlaczone = true;
        internal static int Piesi, Auta, Dostawy;   // liczniki do logu (przybliżone)

        internal static void Zastosuj(Harmony h)
        {
            var rnd = typeof(Randomizer).MakeByRefType(); var v3 = typeof(Vector3).MakeByRefType(); var bud = typeof(Building).MakeByRefType();
            var czl = AccessTools.Method(typeof(OutsideConnectionAI), "CalculateSpawnPosition", new[] { typeof(ushort), bud, rnd, typeof(CitizenInfo), v3, v3 });
            var poj = AccessTools.Method(typeof(OutsideConnectionAI), "CalculateSpawnPosition", new[] { typeof(ushort), bud, rnd, typeof(VehicleInfo), v3, v3 });
            var trasa = AccessTools.Method(typeof(CitizenAI), "StartPathFind", new[] { typeof(ushort), typeof(CitizenInstance).MakeByRefType(), typeof(Vector3), typeof(Vector3), typeof(VehicleInfo), typeof(bool), typeof(bool) });
            if (czl == null || poj == null || trasa == null) { Debug.LogWarning("[Przyjazd] podział pasów na wjeździe: brak metod gry"); return; }
            h.Patch(czl, postfix: new HarmonyMethod(typeof(Wjazd), nameof(PoCzlowieku)));
            h.Patch(poj, postfix: new HarmonyMethod(typeof(Wjazd), nameof(PoPojezdzie)));
            h.Patch(trasa, prefix: new HarmonyMethod(typeof(Wjazd), nameof(PrzedTrasa)) { priority = Priority.First });
        }

        static void PoCzlowieku(ushort buildingID, ref Building data, ref Randomizer randomizer, ref Vector3 position, ref Vector3 target)
        {
            if (!Wlaczone || !Mod.Wczytane) return;
            try { if (Pas(buildingID, ref data, ref randomizer, true, ref position, ref target)) Auta++; } catch (Exception e) { Blad(e); }
        }

        static void PoPojezdzie(ushort buildingID, ref Building data, ref Randomizer randomizer, VehicleInfo info, ref Vector3 position, ref Vector3 target)
        {
            if (!Wlaczone || !Mod.Wczytane || (object)info == null || !(info.m_vehicleAI is CargoTruckAI)) return;
            try { if (Pas(buildingID, ref data, ref randomizer, false, ref position, ref target)) Dostawy++; } catch (Exception e) { Blad(e); }
        }

        // Tuż przed wyborem trasy: start z chodnika. Reszta rodziny kopiuje miejsce i trasę pierwszej osoby (JoinTarget).
        static void PrzedTrasa(ushort instanceID, ref CitizenInstance citizenData, ref Vector3 startPos)
        {
            if (!Wlaczone || !Mod.Wczytane || citizenData.m_sourceBuilding == 0 || (citizenData.m_flags & CitizenInstance.Flags.Character) != 0) return;
            try
            {
                ref Building b = ref Singleton<BuildingManager>.instance.m_buildings.m_buffer[citizenData.m_sourceBuilding];
                if (!(b.Info?.m_buildingAI is OutsideConnectionAI)) return;
                if (Vector3.SqrMagnitude(startPos - b.m_position) > 100f * 100f) return;   // już dalej w trasie
                if (!Chodnik(citizenData.m_sourceBuilding, ref b, instanceID, out var p, out var kier)) return;
                var f = citizenData.m_frame0;
                f.m_velocity = Vector3.zero; f.m_position = p; f.m_rotation = Quaternion.LookRotation(kier);
                citizenData.m_frame0 = citizenData.m_frame1 = citizenData.m_frame2 = citizenData.m_frame3 = f;
                startPos = p + kier;
                citizenData.m_targetPos = new Vector4(startPos.x, startPos.y, startPos.z, 1f);
                citizenData.m_targetDir = new Vector2(kier.x, kier.z);
                Piesi++;
            }
            catch (Exception e) { Blad(e); }
        }

        static void Blad(Exception e) { Wlaczone = false; Debug.LogError("[Przyjazd] podział pasów na wjeździe wyłączony: " + e); }

        // Odcinek wjazdu z pasami dla aut do miasta; kierunek „do miasta” jak w OutsideConnectionAI.GetRandomLanePos (Forward).
        static bool Odcinek(ushort bud, ref Building data, out ushort wezel, out ushort seg, out bool odKonca, out NetInfo.Direction kier, out int ile)
        {
            seg = 0; odKonca = false; kier = NetInfo.Direction.Forward; ile = 0;
            wezel = data.FindParentNode(bud);
            if (wezel == 0) return false;
            var nm = Singleton<NetManager>.instance;
            for (int i = 0; i < 8; i++)
            {
                seg = nm.m_nodes.m_buffer[wezel].GetSegment(i);
                if (seg == 0) continue;
                ref NetSegment s = ref nm.m_segments.m_buffer[seg];
                var info = s.Info;
                if ((object)info == null || info.m_lanes == null || !(info.m_netAI is RoadBaseAI)) continue;
                odKonca = s.m_startNode != wezel;
                kier = ((s.m_flags & NetSegment.Flags.Invert) != 0) == odKonca ? NetInfo.Direction.Forward : NetInfo.InvertDirection(NetInfo.Direction.Forward);
                foreach (var l in info.m_lanes) if (DlaAut(l, kier)) ile++;
                if (ile > 0) return true;
            }
            return false;
        }

        static bool DlaAut(NetInfo.Lane l, NetInfo.Direction k) =>
            l.m_laneType == NetInfo.LaneType.Vehicle && (l.m_finalDirection & k) != 0 && (l.m_vehicleType & VehicleInfo.VehicleType.Car) != 0;

        static void Poczatek(uint pas, bool odKonca, out Vector3 p, out Vector3 kier)
        {
            var b = Singleton<NetManager>.instance.m_lanes.m_buffer[pas].m_bezier;
            p = odKonca ? b.d : b.a;
            kier = ((odKonca ? b.c : b.b) - p).normalized;
        }

        // Jak daleko pas leży w stronę krawężnika (prawa strona jazdy; lewa przy ruchu lewostronnym).
        static float DoKraweznika(Vector3 p, Vector3 kier, Vector3 srodek)
        {
            float w = Vector3.Dot(p - srodek, Vector3.Cross(Vector3.up, kier));
            return Singleton<SimulationManager>.instance.m_metaData.m_invertTraffic == SimulationMetaData.MetaBool.True ? -w : w;
        }

        static bool Pas(ushort bud, ref Building data, ref Randomizer los, bool ludzie, ref Vector3 position, ref Vector3 target)
        {
            if (!Odcinek(bud, ref data, out ushort wezel, out ushort seg, out bool odKonca, out var k, out int ile) || ile < 2) return false;
            var nm = Singleton<NetManager>.instance;
            var lanes = nm.m_segments.m_buffer[seg].Info.m_lanes;
            Vector3 srodek = nm.m_nodes.m_buffer[wezel].m_position;
            int dlaLudzi = ile / 2;
            // Miejsce w kolejności od krawężnika: ludzie 0..dlaLudzi−1, dostawy reszta.
            int chce = ludzie ? los.Int32((uint)dlaLudzi) : dlaLudzi + los.Int32((uint)(ile - dlaLudzi));
            uint pas = nm.m_segments.m_buffer[seg].m_lanes;
            for (int i = 0; i < lanes.Length && pas != 0; i++, pas = nm.m_lanes.m_buffer[pas].m_nextLane)
            {
                if (!DlaAut(lanes[i], k)) continue;
                Poczatek(pas, odKonca, out var p, out var kier);
                float moje = DoKraweznika(p, kier, srodek);
                int przede = 0; uint inny = nm.m_segments.m_buffer[seg].m_lanes;
                for (int j = 0; j < lanes.Length && inny != 0; j++, inny = nm.m_lanes.m_buffer[inny].m_nextLane)
                {
                    if (j == i || !DlaAut(lanes[j], k)) continue;
                    Poczatek(inny, odKonca, out var p2, out var kier2);
                    float o = DoKraweznika(p2, kier2, srodek);
                    if (o > moje || (o == moje && j < i)) przede++;
                }
                if (przede != chce) continue;
                position = p; target = p + kier;
                return true;
            }
            return false;
        }

        // Skrajny chodnik po stronie wjazdu; z boku rozrzut w granicach szerokości chodnika.
        static bool Chodnik(ushort bud, ref Building data, ushort ziarno, out Vector3 gdzie, out Vector3 kierunek)
        {
            gdzie = kierunek = Vector3.zero;
            if (!Odcinek(bud, ref data, out ushort wezel, out ushort seg, out bool odKonca, out _, out _)) return false;
            var nm = Singleton<NetManager>.instance;
            var lanes = nm.m_segments.m_buffer[seg].Info.m_lanes;
            Vector3 srodek = nm.m_nodes.m_buffer[wezel].m_position;
            float naj = float.MinValue, szer = 0f;
            uint pas = nm.m_segments.m_buffer[seg].m_lanes;
            for (int i = 0; i < lanes.Length && pas != 0; i++, pas = nm.m_lanes.m_buffer[pas].m_nextLane)
            {
                if (lanes[i].m_laneType != NetInfo.LaneType.Pedestrian) continue;
                Poczatek(pas, odKonca, out var p, out var kier);
                float o = DoKraweznika(p, kier, srodek);
                if (o <= naj) continue;
                naj = o; gdzie = p; kierunek = kier; szer = lanes[i].m_width;
            }
            if (naj == float.MinValue || kierunek.sqrMagnitude < .5f) return false;
            var los = new Randomizer(ziarno);
            gdzie += Vector3.Cross(Vector3.up, kierunek).normalized * (Mathf.Max(0f, szer * .5f - .6f) * (los.Int32(2001u) / 1000f - 1f));
            gdzie += kierunek * (los.Int32(1001u) / 100f);   // do 10 m w głąb, żeby nie stali w jednym punkcie
            return true;
        }
    }
}
