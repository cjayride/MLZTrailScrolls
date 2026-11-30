using System.Collections.Generic;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailLocationPing
    {
        internal static bool TryPing(Player player, MlzTrailKind kind)
        {
            if (player == null || ZoneSystem.instance == null || Minimap.instance == null)
            {
                return false;
            }

            if (kind == MlzTrailKind.Kraken)
            {
                return TryPingKraken(player);
            }

            string[] patterns = PatternsFor(kind);
            if (patterns == null || patterns.Length == 0)
            {
                return false;
            }

            Vector3 origin = player.transform.position;
            bool found = false;
            ZoneSystem.LocationInstance best = default;
            float bestDist = float.MaxValue;

            foreach (ZoneSystem.LocationInstance inst in ZoneSystem.instance.GetLocationList())
            {
                string name = inst.m_location.m_prefabName;
                if (!NameMatches(name, patterns))
                {
                    continue;
                }

                float dist = Vector3.Distance(origin, inst.m_position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = inst;
                    found = true;
                }
            }

            if (!found)
            {
                player.Message(MessageHud.MessageType.Center, "No " + BossLabel(kind) + " site found on this world yet. Explore new zones.");
                return false;
            }

            Vector3 pos = best.m_position;
            Minimap.instance.AddPin(pos, Minimap.PinType.Icon1, BossLabel(kind) + " trail", true, false, player.GetPlayerID());
            Chat.instance.SendPing(pos);
            player.Message(MessageHud.MessageType.Center, "Marked nearest " + BossLabel(kind) + " site (" + bestDist.ToString("0") + "m).");
            return true;
        }

        private static bool TryPingKraken(Player player)
        {
            Vector3 origin = player.transform.position;
            bool found = false;
            ZoneSystem.LocationInstance best = default;
            float bestDist = float.MaxValue;

            foreach (ZoneSystem.LocationInstance inst in ZoneSystem.instance.GetLocationList())
            {
                string name = inst.m_location.m_prefabName.ToLowerInvariant();
                if (name.Contains("kraken"))
                {
                    float dist = Vector3.Distance(origin, inst.m_position);
                    if (dist < bestDist)
                    {
                        bestDist = dist;
                        best = inst;
                        found = true;
                    }

                    continue;
                }

                if (WorldGenerator.instance == null)
                {
                    continue;
                }

                if (WorldGenerator.instance.GetBiome(inst.m_position) != Heightmap.Biome.Ocean)
                {
                    continue;
                }

                float oceanDist = Vector3.Distance(origin, inst.m_position);
                if (oceanDist < bestDist)
                {
                    bestDist = oceanDist;
                    best = inst;
                    found = true;
                }
            }

            Vector3 pingPos;
            if (found)
            {
                pingPos = best.m_position;
            }
            else
            {
                pingPos = origin + player.transform.forward * 800f;
                pingPos.y = 0f;
                player.Message(MessageHud.MessageType.Center, "No ocean POI listed — ping placed ahead. Hunt in open water during thunderstorms.");
            }

            Minimap.instance.AddPin(pingPos, Minimap.PinType.Icon2, "Kraken hunt", true, false, player.GetPlayerID());
            Chat.instance.SendPing(pingPos);
            return true;
        }

        private static bool NameMatches(string name, string[] patterns)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            string lower = name.ToLowerInvariant();
            for (int i = 0; i < patterns.Length; i++)
            {
                if (lower.Contains(patterns[i]))
                {
                    return true;
                }
            }

            return false;
        }

        private static string[] PatternsFor(MlzTrailKind kind)
        {
            switch (kind)
            {
                case MlzTrailKind.Frigga:
                    return new[] { "spiderlair", "spidercave", "offerbowl_frigga" };
                case MlzTrailKind.Balder:
                    return new[] { "balder_altar", "balder" };
                case MlzTrailKind.Surtr:
                    return new[] { "lavachamber", "deposit_surtr" };
                case MlzTrailKind.AshQueen:
                    return new[] { "ashlandscave", "ashhuldraqueen" };
                case MlzTrailKind.EvaMist:
                    return new[] { "svartalfrqueenaltar", "vegvisir_svartalfr" };
                case MlzTrailKind.EvaAsh:
                    return new[] { "blazingdamnedonealtar", "vegvisir_blazingdamned" };
                case MlzTrailKind.EvaDeep:
                    return new[] { "jotunnaltar", "vegvisir_jotunn" };
                default:
                    return null;
            }
        }

        private static string BossLabel(MlzTrailKind kind)
        {
            switch (kind)
            {
                case MlzTrailKind.Frigga: return "Frigga";
                case MlzTrailKind.Balder: return "Balder";
                case MlzTrailKind.Kraken: return "Kraken";
                case MlzTrailKind.Surtr: return "Surtr";
                case MlzTrailKind.AshQueen: return "Ash Huldra Queen";
                case MlzTrailKind.EvaMist: return "Svartalfar Queen";
                case MlzTrailKind.EvaAsh: return "Hel Demon";
                case MlzTrailKind.EvaDeep: return "Jotunn";
                default: return "boss";
            }
        }
    }
}