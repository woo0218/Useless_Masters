using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [CreateAssetMenu(menuName = "Useless Masters/Cat/Score Tuning")]
    public sealed class CatScoreTuningSO : ScriptableObject
    {
        [Header("Weights")]
        [Min(0f)] public float reactionUnlockScore = 80f;
        [Min(0f)] public float purrSecondScore = 6f;
        [Min(0f)] public float riskSuccessScore = 90f;
        [Min(0f)] public float riskFailurePenalty = 45f;
        [Min(0f)] public float likedPartSecondScore = 5f;
        [Min(0f)] public float repeatedPartPenalty = 60f;

        [Header("Rank Thresholds")]
        [Min(0f)] public float rankB = 180f;
        [Min(0f)] public float rankA = 360f;
        [Min(0f)] public float rankS = 560f;
        [Min(0f)] public float rankSPlus = 760f;

        public CatRank GetRank(float score, bool sPlusUnlocked)
        {
            if (score >= rankSPlus)
            {
                return sPlusUnlocked ? CatRank.SPlus : CatRank.S;
            }

            if (score >= rankS)
            {
                return CatRank.S;
            }

            if (score >= rankA)
            {
                return CatRank.A;
            }

            if (score >= rankB)
            {
                return CatRank.B;
            }

            return CatRank.C;
        }
    }
}
