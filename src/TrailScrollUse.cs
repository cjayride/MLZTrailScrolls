using HarmonyLib;

namespace Cjayride.MLZTrailScrolls
{
    [HarmonyPatch(typeof(Humanoid), "UseItem")]
    internal static class TrailScrollUsePatch
    {
        static bool Prefix(Humanoid __instance, Inventory inventory, ItemDrop.ItemData item, bool fromInventoryGui)
        {
            if (__instance == null || item == null || __instance != Player.m_localPlayer)
            {
                return true;
            }

            MlzTrailKind kind = TrailItemMap.KindFromScrollItem(item);
            if (kind == MlzTrailKind.None)
            {
                return true;
            }

            Inventory inv = inventory != null ? inventory : Player.m_localPlayer.GetInventory();
            if (inv == null || !inv.ContainsItem(item))
            {
                return true;
            }

            if (!TrailLocationPing.TryPing(Player.m_localPlayer, kind))
            {
                return false;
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

            return false;
        }
    }
}
