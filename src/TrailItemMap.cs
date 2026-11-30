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