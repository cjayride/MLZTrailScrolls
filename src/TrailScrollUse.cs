using HarmonyLib;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailScrollUse
    {
        internal static bool TryUse(Inventory inventory, ItemDrop.ItemData item)
        {
            if (item == null || Player.m_localPlayer == null)
            {
                return false;
            }

            MlzTrailKind kind = TrailItemMap.KindFromScrollItem(item);
            if (kind == MlzTrailKind.None)
            {
                return false;
            }

            Inventory inv = inventory != null ? inventory : Player.m_localPlayer.GetInventory();
            if (inv == null || !inv.ContainsItem(item))
            {
                return false;
            }

            if (!TrailLocationPing.TryPing(Player.m_localPlayer, kind))
            {
                return true;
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

            return true;
        }
    }

    [HarmonyPatch(typeof(InventoryGui), "OnRightClickItem")]
    internal static class TrailScrollRightClickPatch
    {
        [HarmonyPriority(Priority.First)]
        static bool Prefix(InventoryGrid grid, ItemDrop.ItemData item)
        {
            Inventory inv = grid != null ? grid.GetInventory() : null;
            return !TrailScrollUse.TryUse(inv, item);
        }
    }

    [HarmonyPatch(typeof(Humanoid), "UseItem")]
    internal static class TrailScrollUsePatch
    {
        [HarmonyPriority(Priority.First)]
        static bool Prefix(Humanoid __instance, Inventory inventory, ItemDrop.ItemData item)
        {
            if (__instance != Player.m_localPlayer)
            {
                return true;
            }

            return !TrailScrollUse.TryUse(inventory, item);
        }
    }

    [HarmonyPatch(typeof(Humanoid), "EquipItem")]
    internal static class TrailScrollEquipPatch
    {
        [HarmonyPriority(Priority.First)]
        static bool Prefix(Humanoid __instance, ItemDrop.ItemData item, bool triggerEquipEffects)
        {
            if (__instance != Player.m_localPlayer)
            {
                return true;
            }

            return !TrailScrollUse.TryUse(__instance.GetInventory(), item);
        }
    }

    [HarmonyPatch(typeof(Player), "UseHotbarItem")]
    internal static class TrailScrollHotbarPatch
    {
        [HarmonyPriority(Priority.First)]
        static bool Prefix(Player __instance, int index)
        {
            if (__instance != Player.m_localPlayer)
            {
                return true;
            }

            ItemDrop.ItemData item = __instance.GetInventory().GetItemAt(index - 1, 0);
            return !TrailScrollUse.TryUse(__instance.GetInventory(), item);
        }
    }
}
