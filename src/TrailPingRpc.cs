using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailPingRpc
    {
        internal const string Ask = "cjayride.MLZTrailAsk";
        internal const string Ans = "cjayride.MLZTrailAns";

        internal static void Register()
        {
            if (ZRoutedRpc.instance == null)
            {
                return;
            }

            ZRoutedRpc.instance.Register<int, float, float, float>(Ask, OnAsk);
            ZRoutedRpc.instance.Register<int, int, float, float, float, string>(Ans, OnAns);
        }

        internal static void AskServer(MlzTrailKind kind, Vector3 origin)
        {
            if (ZRoutedRpc.instance == null || ZNet.instance == null)
            {
                return;
            }

            ZNetPeer server = ZNet.instance.GetServerPeer();
            long uid = server != null ? server.m_uid : 0L;
            ZRoutedRpc.instance.InvokeRoutedRPC(uid, Ask, (int)kind, origin.x, origin.y, origin.z);
        }

        static void OnAsk(long sender, int kindInt, float x, float y, float z)
        {
            if (ZNet.instance == null || !ZNet.instance.IsServer())
            {
                return;
            }

            MlzTrailKind kind = (MlzTrailKind)kindInt;
            Vector3 origin = new Vector3(x, y, z);
            bool found = TrailLocationPing.TryFindForRpc(kind, origin, out Vector3 pos, out string locName);
            ZRoutedRpc.instance.InvokeRoutedRPC(sender, Ans, kindInt, found ? 1 : 0, pos.x, pos.y, pos.z, locName ?? string.Empty);
        }

        static void OnAns(long sender, int kindInt, int found, float x, float y, float z, string locName)
        {
            Player player = Player.m_localPlayer;
            if (player == null)
            {
                return;
            }

            MlzTrailKind kind = (MlzTrailKind)kindInt;
            if (found == 1)
            {
                TrailLocationPing.ShowFoundPublic(player, kind, new Vector3(x, y, z), locName, Vector3.Distance(player.transform.position, new Vector3(x, y, z)));
                ConsumeOneScroll(player, kind);
                return;
            }

            TrailLocationPing.AnnounceMiss(player, kind);
        }

        static void ConsumeOneScroll(Player player, MlzTrailKind kind)
        {
            Inventory inv = player.GetInventory();
            if (inv == null)
            {
                return;
            }

            foreach (ItemDrop.ItemData item in inv.GetAllItems())
            {
                if (TrailItemMap.KindFromScrollItem(item) != kind)
                {
                    continue;
                }

                if (item.m_stack > 1)
                {
                    item.m_stack--;
                    inv.Changed();
                }
                else
                {
                    inv.RemoveItem(item);
                }

                return;
            }
        }
    }

    [HarmonyPatch(typeof(Game), "Start")]
    internal static class TrailPingRpcGameStart
    {
        static void Postfix()
        {
            TrailPingRpc.Register();
        }
    }
}
