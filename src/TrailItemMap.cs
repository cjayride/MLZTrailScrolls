using UnityEngine;

namespace Cjayride.MLZTrailScrolls
{
    internal static class TrailItemMap
    {
        internal static MlzTrailKind OfferToKind(string prefab)
        {
            if (prefab == TrailItemIds.OfferFrigga) return MlzTrailKind.Frigga;
            if (prefab == TrailItemIds.OfferBalder) return MlzTrailKind.Balder;
            if (prefab == TrailItemIds.OfferKraken) return MlzTrailKind.Kraken;
            if (prefab == TrailItemIds.OfferSurtr) return MlzTrailKind.Surtr;
            if (prefab == TrailItemIds.OfferAshQueen) return MlzTrailKind.AshQueen;
            if (prefab == TrailItemIds.OfferEvaMist) return MlzTrailKind.EvaMist;
            if (prefab == TrailItemIds.OfferEvaAsh) return MlzTrailKind.EvaAsh;
            if (prefab == TrailItemIds.OfferEvaDeep) return MlzTrailKind.EvaDeep;
            return MlzTrailKind.None;
        }

        internal static MlzTrailKind KindFromScrollItem(ItemDrop.ItemData item)
        {
            if (item == null)
            {
                return MlzTrailKind.None;
            }

            MlzTrailKind kind = ScrollToKind(CleanName(item.m_dropPrefab != null ? item.m_dropPrefab.name : null));
            if (kind != MlzTrailKind.None)
            {
                return kind;
            }

            string shared = item.m_shared != null ? item.m_shared.m_name : null;
            kind = ScrollToKind(CleanName(shared));
            if (kind != MlzTrailKind.None)
            {
                return kind;
            }

            kind = KindFromDisplayName(shared);
            if (kind != MlzTrailKind.None)
            {
                return kind;
            }

            if (ObjectDB.instance == null)
            {
                return MlzTrailKind.None;
            }

            string[] ids =
            {
                TrailItemIds.ScrollFrigga, TrailItemIds.ScrollBalder, TrailItemIds.ScrollKraken,
                TrailItemIds.ScrollSurtr, TrailItemIds.ScrollAshQueen, TrailItemIds.ScrollEvaMist,
                TrailItemIds.ScrollEvaAsh, TrailItemIds.ScrollEvaDeep
            };
            for (int i = 0; i < ids.Length; i++)
            {
                GameObject prefab = ObjectDB.instance.GetItemPrefab(ids[i]);
                if (prefab == null)
                {
                    continue;
                }

                ItemDrop drop = prefab.GetComponent<ItemDrop>();
                if (drop != null && drop.m_itemData != null && drop.m_itemData.m_shared != null
                    && drop.m_itemData.m_shared.m_name == shared)
                {
                    return ScrollToKind(ids[i]);
                }
            }

            return MlzTrailKind.None;
        }

        internal static string CleanName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }

            return name.Replace("(Clone)", string.Empty).Trim();
        }

        private static MlzTrailKind KindFromDisplayName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return MlzTrailKind.None;
            }

            if (name.IndexOf("Trail scroll (Frigga)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.Frigga;
            if (name.IndexOf("Trail scroll (Balder)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.Balder;
            if (name.IndexOf("Trail scroll (Kraken)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.Kraken;
            if (name.IndexOf("Trail scroll (Surtr)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.Surtr;
            if (name.IndexOf("Trail scroll (Ash Queen)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.AshQueen;
            if (name.IndexOf("Trail scroll (Svartalfar Queen)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.EvaMist;
            if (name.IndexOf("Trail scroll (Hel Demon)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.EvaAsh;
            if (name.IndexOf("Trail scroll (Jotunn)", System.StringComparison.OrdinalIgnoreCase) >= 0) return MlzTrailKind.EvaDeep;
            return MlzTrailKind.None;
        }

        internal static MlzTrailKind ScrollToKind(string prefab)
        {
            if (prefab == TrailItemIds.ScrollFrigga) return MlzTrailKind.Frigga;
            if (prefab == TrailItemIds.ScrollBalder) return MlzTrailKind.Balder;
            if (prefab == TrailItemIds.ScrollKraken) return MlzTrailKind.Kraken;
            if (prefab == TrailItemIds.ScrollSurtr) return MlzTrailKind.Surtr;
            if (prefab == TrailItemIds.ScrollAshQueen) return MlzTrailKind.AshQueen;
            if (prefab == TrailItemIds.ScrollEvaMist) return MlzTrailKind.EvaMist;
            if (prefab == TrailItemIds.ScrollEvaAsh) return MlzTrailKind.EvaAsh;
            if (prefab == TrailItemIds.ScrollEvaDeep) return MlzTrailKind.EvaDeep;
            return MlzTrailKind.None;
        }

        internal static string ScrollFor(MlzTrailKind kind)
        {
            switch (kind)
            {
                case MlzTrailKind.Frigga: return TrailItemIds.ScrollFrigga;
                case MlzTrailKind.Balder: return TrailItemIds.ScrollBalder;
                case MlzTrailKind.Kraken: return TrailItemIds.ScrollKraken;
                case MlzTrailKind.Surtr: return TrailItemIds.ScrollSurtr;
                case MlzTrailKind.AshQueen: return TrailItemIds.ScrollAshQueen;
                case MlzTrailKind.EvaMist: return TrailItemIds.ScrollEvaMist;
                case MlzTrailKind.EvaAsh: return TrailItemIds.ScrollEvaAsh;
                case MlzTrailKind.EvaDeep: return TrailItemIds.ScrollEvaDeep;
                default: return null;
            }
        }
    }
}