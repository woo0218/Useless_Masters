namespace UselessMasters.Common
{
    public interface IAchievementPlatformClient
    {
        bool IsReady { get; }
        string UserId { get; }
        void UnlockAchievement(string achievementId);
        void SetStat(string statId, int value);
        void Store();
    }
}
