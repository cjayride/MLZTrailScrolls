using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class HaldorOfferSell
    {
        internal static bool TrySell(StoreGui storeGui)
        {
            if (storeGui == null || Player.m_localPlayer == null || storeGui.m_trader == null)
            {
                return false;
            }

            if (!IsHaldor(storeGui.m_trader))
            {
                return false;
            }

            ItemDrop.ItemData item = FindTrailOffer(Player.m_localPlayer);
            if (item == null)
            {
                return false;
            }

            string prefab = PrefabName(item);
            MlzTrailKind kind = TrailItemMap.OfferToKind(prefab);
            if (kind == MlzTrailKind.None)
            {
                return false;
            }

            Player player = Player.m_localPlayer;
            if (!RemoveOneFromSellSlot(player, item))
            {
                return false;
            }

            string scrollPrefab = TrailItemMap.ScrollFor(kind);
            if (string.IsNullOrEmpty(scrollPrefab))
            {
                return false;
            }

            bool cheated = player.GetInventory().ItemCheated(item.m_shared.m_name);
            if (player.GetInventory().AddItem(scrollPrefab, 1, item.m_quality, item.m_variant, 0L, string.Empty, cheated) == null)
            {
                player.GetInventory().AddItem(prefab, 1, item.m_quality, item.m_variant, 0L, string.Empty, cheated);
                player.Message(MessageHud.MessageType.Center, "Make room in your inventory, then sell the offering again.");
                return true;
            }

            player.Message(MessageHud.MessageType.Center, "Haldor accepts your offering and hands you a trail scroll.");
            storeGui.m_sellEffects?.Create(storeGui.transform.position, Quaternion.identity);
            storeGui.m_trader?.OnSold();
            storeGui.FillList();

            return true;
        }

        internal static bool IsHaldor(Trader trader)
        {
            if (trader == null)
            {
                return false;
            }

            return trader.m_name.Contains("$haldor") || trader.name.IndexOf("haldor", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        internal static ItemDrop.ItemData FindTrailOffer(Player player)
        {
            if (player == null)
            {
                return null;
            }

            List<ItemDrop.ItemData> items = player.GetInventory().GetAllItems();
            for (int i = 0; i < items.Count; i++)
            {
                ItemDrop.ItemData item = items[i];
                if (item == null)
                {
                    continue;
                }

                if (TrailItemMap.OfferToKind(PrefabName(item)) != MlzTrailKind.None)
                {
                    return item;
                }
            }

            return null;
        }

        internal static string PrefabName(ItemDrop.ItemData item)
        {
            if (item.m_dropPrefab != null)
            {
                return item.m_dropPrefab.name;
            }

            return item.m_shared?.m_name ?? string.Empty;
        }

        private static bool RemoveOneFromSellSlot(Player player, ItemDrop.ItemData item)
        {
            if (item.m_stack > 1)
            {
                item.m_stack--;
                player.GetInventory().Changed();
                return true;
            }

            return player.GetInventory().RemoveItem(item);
        }
    }

    [HarmonyPatch(typeof(StoreGui), "GetSellableItem")]
    internal static class HaldorGetSellableItemPatch
    {
        static void Postfix(StoreGui __instance, ref ItemDrop.ItemData __result)
        {
            if (!HaldorOfferSell.IsHaldor(__instance?.m_trader))
            {
                return;
            }

            ItemDrop.ItemData offer = HaldorOfferSell.FindTrailOffer(Player.m_localPlayer);
            if (offer != null)
            {
                __result = offer;
            }
        }
    }

    [HarmonyPatch(typeof(StoreGui), "SellItem")]
    internal static class HaldorOfferSellPatch
    {
        static bool Prefix(StoreGui __instance)
        {
            return !HaldorOfferSell.TrySell(__instance);
        }
    }
}
