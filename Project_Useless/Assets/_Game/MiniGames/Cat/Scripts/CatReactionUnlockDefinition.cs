using System;
using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [Serializable]
    public sealed class CatReactionUnlockDefinition
    {
        [SerializeField] private string reactionId;
        [SerializeField] private string displayName;
        [SerializeField] private string catId;
        [SerializeField] private CatReactionUnlockType conditionType;
        [SerializeField] private CatBodyPart bodyPart;
        [SerializeField] private float threshold;
        [SerializeField] private CatReactionRewardType rewardType;
        [SerializeField] private string firstUnlockText;

        public string ReactionId => reactionId;
        public string DisplayName => displayName;
        public string CatId => catId;
        public CatReactionUnlockType ConditionType => conditionType;
        public CatBodyPart BodyPart => bodyPart;
        public float Threshold => threshold;
        public CatReactionRewardType RewardType => rewardType;
        public string FirstUnlockText => firstUnlockText;

        public bool AppliesTo(string targetCatId)
        {
            return string.IsNullOrEmpty(catId) || catId == "common" || catId == targetCatId;
        }
    }
}
