using System.Collections.Generic;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailLocationPing
    {
        internal static bool TryPing(Player player, MlzTrailKind kind)
        {
            if (player == null)
            {
                return false;
            }

            if (ZoneSystem.instance == null || Minimap.instance == null)
            {
                Announce(player, "Trail scroll", "World map is not ready yet. Use the scroll again in a moment.", false);
                return false;
            }

            if (kind == MlzTrailKind.Kraken)
            {
                return TryPingKraken(player);
            }

            string[] patterns = PatternsFor(kind);
            string[] exact = ExactNamesFor(kind);
            if ((patterns == null || patterns.Length == 0) && (exact == null || exact.Length == 0))
            {
                Announce(player, "Trail scroll", "This scroll has no location list.", false);
                return false;
            }

            Vector3 origin = player.transform.position;
            if (TryFindInstance(origin, exact, patterns, out Vector3 pos, out string locName, out float dist))
            {
                ShowFound(player, kind, pos, locName, dist);
                return true;
            }

            if (ZNet.instance != null && !ZNet.instance.IsServer())
            {
                TrailPingRpc.AskServer(kind, origin);
                Announce(player, BossLabel(kind) + " trail", "Asking the server for the nearest site…", true);
                return false;
            }

            bool typeRegistered = LocationTypeRegistered(exact, patterns, out string registeredName);
            if (Game.instance != null)
            {
                string ask = !string.IsNullOrEmpty(registeredName) ? registeredName : (exact != null && exact.Length > 0 ? exact[0] : null);
                if (!string.IsNullOrEmpty(ask))
                {
                    Game.instance.DiscoverClosestLocation(ask, origin, BossLabel(kind) + " trail", (int)Minimap.PinType.Boss, false);
                }
            }

            string title = BossLabel(kind) + " trail";
            string body;
            if (typeRegistered)
            {
                body = "No " + BossLabel(kind) + " dungeon is placed on this world yet (looked for " + registeredName + "). Fog of war does not hide these — if MonsterLabZ had spawned it, the map would open and pin it. This world likely never generated that site.";
            }
            else
            {
                body = "MonsterLabZ did not register a " + BossLabel(kind) + " dungeon location on this world (expected names like SpiderCave01). The scroll cannot pin what was never spawned.";
            }

            Announce(player, title, body, false);
            return false;
        }

        private static bool TryPingKraken(Player player)
        {
            Vector3 origin = player.transform.position;
            if (TryFindInstance(origin, ExactNamesFor(MlzTrailKind.Kraken), PatternsFor(MlzTrailKind.Kraken), out Vector3 pos, out string locName, out float dist))
            {
                ShowFound(player, MlzTrailKind.Kraken, pos, locName, dist);
                return true;
            }

            Vector3 pingPos = origin + player.transform.forward * 800f;
            pingPos.y = 0f;
            Minimap.instance.DiscoverLocation(pingPos, Minimap.PinType.Icon2, "Kraken hunt", false);
            Chat.instance?.SendPing(pingPos);
            Announce(player, "Kraken trail", "No Kraken dungeon listed. A hunt ping was placed ahead — search open ocean in thunderstorms.", true);
            return true;
        }

        internal static bool TryFindForRpc(MlzTrailKind kind, Vector3 origin, out Vector3 pos, out string locName)
        {
            pos = Vector3.zero;
            locName = string.Empty;
            if (kind == MlzTrailKind.Kraken)
            {
                return false;
            }

            return TryFindInstance(origin, ExactNamesFor(kind), PatternsFor(kind), out pos, out locName, out _);
        }

        internal static void ShowFoundPublic(Player player, MlzTrailKind kind, Vector3 pos, string locName, float dist)
        {
            ShowFound(player, kind, pos, locName, dist);
        }

        internal static void AnnounceMiss(Player player, MlzTrailKind kind)
        {
            string[] exact = ExactNamesFor(kind);
            string[] patterns = PatternsFor(kind);
            bool typeRegistered = LocationTypeRegistered(exact, patterns, out string registeredName);
            string title = BossLabel(kind) + " trail";
            string body = typeRegistered
                ? "Server has no " + BossLabel(kind) + " dungeon instance (looked for " + registeredName + ")."
                : "MonsterLabZ did not register a " + BossLabel(kind) + " dungeon location (expected names like SpiderCave01).";
            Announce(player, title, body, false);
        }

        private static void ShowFound(Player player, MlzTrailKind kind, Vector3 pos, string locName, float dist)
        {
            string pin = BossLabel(kind) + " trail";
            Minimap.instance.DiscoverLocation(pos, Minimap.PinType.Boss, pin, false);
            Chat.instance?.SendPing(pos);
            player.SetLookDir(pos - player.transform.position, 3.5f);
            Announce(
                player,
                pin,
                "Pinned nearest " + BossLabel(kind) + " site (" + locName + ") at " + dist.ToString("0") + " m. Open the map when you want — it is not forced (SeneaL stays usable).",
                true);
        }

        private static void Announce(Player player, string title, string body, bool success)
        {
            player.Message(MessageHud.MessageType.Center, body);
            player.Message(MessageHud.MessageType.TopLeft, title + ": " + body);

            Plugin.Log?.LogInfo((success ? "Trail ping OK: " : "Trail ping miss: ") + title + " — " + body);
        }

        private static bool TryFindInstance(Vector3 origin, string[] exact, string[] patterns, out Vector3 pos, out string locName, out float dist)
        {
            pos = Vector3.zero;
            locName = string.Empty;
            dist = float.MaxValue;
            bool found = false;

            foreach (ZoneSystem.LocationInstance inst in ZoneSystem.instance.GetLocationList())
            {
                string name = InstanceName(inst);
                if (!MatchesExactOrPattern(name, exact, patterns))
                {
                    continue;
                }

                float d = Vector3.Distance(origin, inst.m_position);
                if (d < dist)
                {
                    dist = d;
                    pos = inst.m_position;
                    locName = name;
                    found = true;
                }
            }

            return found;
        }

        private static string InstanceName(ZoneSystem.LocationInstance inst)
        {
            if (inst.m_location == null)
            {
                return string.Empty;
            }

            return inst.m_location.m_prefabName ?? string.Empty;
        }

        private static bool LocationTypeRegistered(string[] exact, string[] patterns, out string registeredName)
        {
            registeredName = null;
            List<ZoneSystem.ZoneLocation> locs = ZoneSystem.instance.m_locations;
            if (locs == null)
            {
                return false;
            }

            for (int i = 0; i < locs.Count; i++)
            {
                ZoneSystem.ZoneLocation loc = locs[i];
                if (loc == null || !loc.m_enable)
                {
                    continue;
                }

                string name = loc.m_prefabName;
                if (MatchesExactOrPattern(name, exact, patterns))
                {
                    registeredName = name;
                    return true;
                }
            }

            return false;
        }

        private static bool MatchesExactOrPattern(string name, string[] exact, string[] patterns)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            if (exact != null)
            {
                for (int i = 0; i < exact.Length; i++)
                {
                    if (name.Equals(exact[i], System.StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return NameMatches(name, patterns);
        }

        private static bool NameMatches(string name, string[] patterns)
        {
            if (string.IsNullOrEmpty(name) || patterns == null)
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

        private static string[] ExactNamesFor(MlzTrailKind kind)
        {
            switch (kind)
            {
                case MlzTrailKind.Frigga:
                    return new[] { "SpiderCave01", "SpiderCave_Exterior" };
                case MlzTrailKind.Balder:
                    return new[] { "Balder_Altar" };
                case MlzTrailKind.Surtr:
                    return new[] { "LavaChamber" };
                case MlzTrailKind.AshQueen:
                    return new[] { "AshlandsCave_01", "AshlandsCave_02" };
                case MlzTrailKind.EvaMist:
                    return new[] { "SvartalfrQueenAltar" };
                case MlzTrailKind.EvaAsh:
                    return new[] { "BlazingDamnedOneAltar" };
                case MlzTrailKind.EvaDeep:
                    return new[] { "JotunnAltar" };
                case MlzTrailKind.Kraken:
                    return new[] { "Kraken" };
                default:
                    return null;
            }
        }

        private static string[] PatternsFor(MlzTrailKind kind)
        {
            switch (kind)
            {
                case MlzTrailKind.Frigga:
                    return new[] { "spidercave01", "spidercave_exterior" };
                case MlzTrailKind.Balder:
                    return new[] { "balder_altar" };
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
                case MlzTrailKind.Kraken:
                    return new[] { "kraken" };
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
