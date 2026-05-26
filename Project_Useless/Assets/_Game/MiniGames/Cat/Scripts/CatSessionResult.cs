using System.Collections.Generic;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatSessionResult
    {
        public string catId;
        public string catName;
        public CatRank rank;
        public float score;
        public bool sPlusWasLocked;
        public int playCountBeforeSession;
        public int playCountAfterSession;
        public int riskSuccessCount;
        public int riskFailureCount;
        public float purrDuration;
        public string title;
        public string fact;
        public string judgement;
        public string advice;
        public readonly List<string> newlyUnlockedReactionNames = new List<string>();
    }
}
