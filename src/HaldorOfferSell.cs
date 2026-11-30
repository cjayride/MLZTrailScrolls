using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class HaldorOfferSell
    {
        private static FieldInfo _teSelectedItem;
        private static FieldInfo _teItemField;
        internal static bool TradersExtendedPatched;

        internal static void PatchTradersExtended(Harmony harmony)
        {
            System.Type panel = AccessTools.TypeByName("TradersExtended.StorePanel");
            if (panel == null)
            {
                Plugin.Log?.LogInfo("TradersExtended not found; using vanilla Haldor sell only.");
                return;
            }

            MethodInfo sell = AccessTools.Method(panel, "SellSelectedItem", new[] { typeof(StoreGui) });
            if (sell == null)
            {
                Plugin.Log?.LogWarning("TradersExtended StorePanel.SellSelectedItem not found.");
                return;
            }

            _teSelectedItem = AccessTools.Field(panel, "selectedItem");
            harmony.Patch(sell, prefix: new HarmonyMethod(typeof(HaldorOfferSell), nameof(TeSellPrefix)));
            TradersExtendedPatched = true;
            Plugin.Log?.LogInfo("Patched TradersExtended Haldor sell for trail offerings.");
        }

        private static bool TeSellPrefix(StoreGui storeGui)
        {
            ItemDrop.ItemData selected = GetTeSelectedItem();
            if (selected == null)
            {
                return true;
            }

            return !TryGiveScrollFor(storeGui, selected);
        }

        private static ItemDrop.ItemData GetTeSelectedItem()
        {
            if (_teSelectedItem == null)
            {
                return null;
            }

            object selected = _teSelectedItem.GetValue(null);
            if (selected == null)
            {
                return null;
            }

            if (_teItemField == null)
            {
                _teItemField = AccessTools.Field(selected.GetType(), "item");
            }

            return _teItemField?.GetValue(selected) as ItemDrop.ItemData;
        }

        internal static bool TryGiveScrollFor(StoreGui storeGui, ItemDrop.ItemData item)
        {
            if (storeGui == null || Player.m_localPlayer == null || item == null)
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
            if (!RemoveOne(player, item))
            {
                return false;
            }

            string scrollPrefab = TrailItemMap.ScrollFor(kind);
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

        internal static string PrefabName(ItemDrop.ItemData item)
        {
            if (item.m_dropPrefab != null)
            {
                return item.m_dropPrefab.name;
            }

            return item.m_shared?.m_name ?? string.Empty;
        }

        private static bool RemoveOne(Player player, ItemDrop.ItemData item)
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
            if (__result != null && TrailItemMap.OfferToKind(HaldorOfferSell.PrefabName(__result)) != MlzTrailKind.None)
            {
                return;
            }

            if (Player.m_localPlayer == null)
            {
                return;
            }

            List<ItemDrop.ItemData> items = Player.m_localPlayer.GetInventory().GetAllItems();
            for (int i = 0; i < items.Count; i++)
            {
                ItemDrop.ItemData item = items[i];
                if (item != null && TrailItemMap.OfferToKind(HaldorOfferSell.PrefabName(item)) != MlzTrailKind.None)
                {
                    __result = item;
                    return;
                }
            }
        }
    }

    [HarmonyPatch(typeof(StoreGui), "SellItem")]
    internal static class HaldorOfferSellPatch
    {
        [HarmonyPriority(Priority.First)]
        static bool Prefix(StoreGui __instance)
        {
            if (HaldorOfferSell.TradersExtendedPatched)
            {
                return true;
            }

            ItemDrop.ItemData item = AccessTools.Method(typeof(StoreGui), "GetSellableItem")?.Invoke(__instance, null) as ItemDrop.ItemData;
            if (item == null)
            {
                return true;
            }

            return !HaldorOfferSell.TryGiveScrollFor(__instance, item);
        }
    }
}
