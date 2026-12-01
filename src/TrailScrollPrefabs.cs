using HarmonyLib;
using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailScrollPrefabs
    {
        internal static void Fix(ObjectDB db)
        {
            if (db == null)
            {
                return;
            }

            string[] ids =
            {
                TrailItemIds.ScrollFrigga, TrailItemIds.ScrollBalder, TrailItemIds.ScrollKraken,
                TrailItemIds.ScrollSurtr, TrailItemIds.ScrollAshQueen, TrailItemIds.ScrollEvaMist,
                TrailItemIds.ScrollEvaAsh, TrailItemIds.ScrollEvaDeep
            };

            for (int i = 0; i < ids.Length; i++)
            {
                GameObject go = db.GetItemPrefab(ids[i]);
                if (go == null)
                {
                    continue;
                }

                ItemDrop drop = go.GetComponent<ItemDrop>();
                if (drop == null || drop.m_itemData == null || drop.m_itemData.m_shared == null)
                {
                    continue;
                }

                ItemDrop.ItemData.SharedData shared = drop.m_itemData.m_shared;
                shared.m_itemType = ItemDrop.ItemData.ItemType.Consumable;
                shared.m_equipStatusEffect = null;
                shared.m_attachOverride = ItemDrop.ItemData.ItemType.None;
                if (string.IsNullOrEmpty(shared.m_name)
                    || shared.m_name.IndexOf("wishbone", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || shared.m_name == "$item_wishbone")
                {
                    shared.m_name = DisplayName(ids[i]);
                }
            }

            if (Player.m_localPlayer == null)
            {
                return;
            }

            foreach (ItemDrop.ItemData item in Player.m_localPlayer.GetInventory().GetAllItems())
            {
                if (TrailItemMap.KindFromScrollItem(item) == MlzTrailKind.None)
                {
                    continue;
                }

                if (item.m_shared != null)
                {
                    item.m_shared.m_itemType = ItemDrop.ItemData.ItemType.Consumable;
                    item.m_shared.m_equipStatusEffect = null;
                }
            }
        }

        private static string DisplayName(string prefab)
        {
            switch (TrailItemMap.ScrollToKind(prefab))
            {
                case MlzTrailKind.Frigga: return "Trail scroll (Frigga)";
                case MlzTrailKind.Balder: return "Trail scroll (Balder)";
                case MlzTrailKind.Kraken: return "Trail scroll (Kraken)";
                case MlzTrailKind.Surtr: return "Trail scroll (Surtr)";
                case MlzTrailKind.AshQueen: return "Trail scroll (Ash Queen)";
                case MlzTrailKind.EvaMist: return "Trail scroll (Svartalfar Queen)";
                case MlzTrailKind.EvaAsh: return "Trail scroll (Hel Demon)";
                case MlzTrailKind.EvaDeep: return "Trail scroll (Jotunn)";
                default: return "Trail scroll";
            }
        }
    }

    [HarmonyPatch(typeof(ObjectDB), "Awake")]
    internal static class TrailScrollObjectDbPatch
    {
        [HarmonyPriority(Priority.Last)]
        static void Postfix(ObjectDB __instance)
        {
            TrailScrollPrefabs.Fix(__instance);
        }
    }
}
