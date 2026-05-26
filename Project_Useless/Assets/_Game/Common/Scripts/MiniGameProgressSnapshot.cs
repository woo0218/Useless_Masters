using UnityEngine;

namespace UselessMasters.Common
{
    public readonly struct MiniGameProgressSnapshot
    {
        public readonly bool IsVisible;
        public readonly float SessionProgress01;
        public readonly float MasteryProgress01;
        public readonly string SessionLabel;
        public readonly string MasteryLabel;
        public readonly string StatusLabel;

        public MiniGameProgressSnapshot(bool isVisible, float sessionProgress01, float masteryProgress01, string sessionLabel, string masteryLabel, string statusLabel)
        {
            IsVisible = isVisible;
            SessionProgress01 = Mathf.Clamp01(sessionProgress01);
            MasteryProgress01 = Mathf.Clamp01(masteryProgress01);
            SessionLabel = sessionLabel ?? string.Empty;
            MasteryLabel = masteryLabel ?? string.Empty;
            StatusLabel = statusLabel ?? string.Empty;
        }
    }
}
