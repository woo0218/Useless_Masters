using UnityEngine;
using UselessMasters.Common;

namespace UselessMasters.MiniGames.Cat
{
    public static class CatProgressStore
    {
        public static int GetPlayCount(string catId)
        {
            return PlayerPrefs.GetInt(GetPlayCountKey(catId), 0);
        }

        public static int IncrementPlayCount(string catId)
        {
            var next = GetPlayCount(catId) + 1;
            PlayerPrefs.SetInt(GetPlayCountKey(catId), next);
            PlayerPrefs.Save();
            return next;
        }

        public static bool IsReactionUnlocked(string catId, string reactionId)
        {
            return PlayerPrefs.GetInt(GetReactionKey(catId, reactionId), 0) == 1;
        }

        public static void UnlockReaction(string catId, string reactionId)
        {
            PlayerPrefs.SetInt(GetReactionKey(catId, reactionId), 1);
            PlayerPrefs.Save();
        }

        private static string GetPlayCountKey(string catId)
        {
            return "CatPetting." + GetProfileKey() + ".PlayCount." + catId;
        }

        private static string GetReactionKey(string catId, string reactionId)
        {
            return "CatPetting." + GetProfileKey() + ".Reaction." + catId + "." + reactionId;
        }

        private static string GetProfileKey()
        {
            return GameProfileService.ActiveProfileId;
        }
    }
}
