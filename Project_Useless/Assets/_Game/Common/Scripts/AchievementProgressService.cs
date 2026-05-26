namespace UselessMasters.Common
{
    using System.Collections.Generic;

    public static class AchievementProgressService
    {
        private static IAchievementPlatformClient client = new NullAchievementPlatformClient();
        private static readonly HashSet<string> reportedAchievements = new HashSet<string>();
        private static readonly HashSet<string> pendingAchievements = new HashSet<string>();
        private static readonly Dictionary<string, int> pendingStats = new Dictionary<string, int>();

        public static string CurrentUserId => client.UserId;
        public static bool IsPlatformReady => client.IsReady;

        public static void SetClient(IAchievementPlatformClient platformClient)
        {
            client = platformClient ?? new NullAchievementPlatformClient();
            reportedAchievements.Clear();
            if (client.IsReady)
            {
                GameProfileService.SetActiveProfile(client.UserId);
                FlushPending();
            }
        }

        public static void NotifyClientReady()
        {
            if (!client.IsReady)
            {
                return;
            }

            GameProfileService.SetActiveProfile(client.UserId);
            FlushPending();
        }

        public static void Unlock(string achievementId)
        {
            if (string.IsNullOrEmpty(achievementId))
            {
                return;
            }

            if (reportedAchievements.Contains(achievementId))
            {
                return;
            }

            reportedAchievements.Add(achievementId);
            if (!client.IsReady)
            {
                pendingAchievements.Add(achievementId);
                return;
            }

            client.UnlockAchievement(achievementId);
            client.Store();
        }

        public static void SetStat(string statId, int value)
        {
            if (string.IsNullOrEmpty(statId))
            {
                return;
            }

            if (!client.IsReady)
            {
                pendingStats[statId] = value;
                return;
            }

            client.SetStat(statId, value);
            client.Store();
        }

        public static void FlushPending()
        {
            if (!client.IsReady)
            {
                return;
            }

            foreach (var achievementId in pendingAchievements)
            {
                client.UnlockAchievement(achievementId);
                reportedAchievements.Add(achievementId);
            }

            foreach (var stat in pendingStats)
            {
                client.SetStat(stat.Key, stat.Value);
            }

            if (pendingAchievements.Count > 0 || pendingStats.Count > 0)
            {
                client.Store();
            }

            pendingAchievements.Clear();
            pendingStats.Clear();
        }
    }
}
