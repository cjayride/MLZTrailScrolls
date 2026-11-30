using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    [HarmonyPatch(typeof(Humanoid), "UseItem")]
    internal static class TrailScrollUsePatch
    {
        static bool Prefix(Humanoid __instance, Inventory inventory, ItemDrop.ItemData item, bool fromInventoryGui)
        {
            if (__instance == null || item == null || item.m_dropPrefab == null)
            {
                return true;
            }

            if (__instance != Player.m_localPlayer)
            {
                return true;
            }

            MlzTrailKind kind = TrailItemMap.ScrollToKind(item.m_dropPrefab.name);
            if (kind == MlzTrailKind.None)
            {
                return true;
            }

            Player player = Player.m_localPlayer;
            if (!inventory.ContainsItem(item))
            {
                return true;
            }

            if (!TrailLocationPing.TryPing(player, kind))
            {
                return false;
            }

            if (item.m_stack > 1)
            {
                item.m_stack--;
                inventory.Changed();
            }
            else
            {
                inventory.RemoveItem(item);
            }

            return false;
        }
    }
}