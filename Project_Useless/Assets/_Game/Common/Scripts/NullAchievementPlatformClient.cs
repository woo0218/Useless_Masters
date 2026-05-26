using UnityEngine;

namespace UselessMasters.Common
{
    public sealed class NullAchievementPlatformClient : IAchievementPlatformClient
    {
        public bool IsReady => true;
        public string UserId => "local";

        public void UnlockAchievement(string achievementId)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log("[Achievement:Local] Unlock queued: " + achievementId);
#endif
        }

        public void SetStat(string statId, int value)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log("[Achievement:Local] Stat queued: " + statId + "=" + value);
#endif
        }

        public void Store()
        {
        }
    }
}
