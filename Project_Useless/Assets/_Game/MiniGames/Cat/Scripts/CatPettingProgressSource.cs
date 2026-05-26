using UselessMasters.Common;
using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatPettingProgressSource : MonoBehaviour, IMiniGameProgressSource
    {
        [SerializeField] private CatPettingGameManager gameManager;

        public void Bind(CatPettingGameManager manager)
        {
            gameManager = manager;
        }

        public MiniGameProgressSnapshot GetProgressSnapshot()
        {
            if (gameManager == null)
            {
                return new MiniGameProgressSnapshot(false, 0f, 0f, string.Empty, string.Empty, string.Empty);
            }

            var sessionDuration = Mathf.Max(0.01f, gameManager.SessionDuration);
            var elapsed = Mathf.Clamp01((sessionDuration - gameManager.TimeRemaining) / sessionDuration);
            var mastery = GetReactionMastery(out var unlocked, out var total);
            var visible = !gameManager.HasResult;
            var sessionLabel = gameManager.SessionPhase == CatSessionPhase.Playing
                ? "이번 판 " + Mathf.CeilToInt(gameManager.TimeRemaining) + "초"
                : "준비 중";
            var masteryLabel = total > 0 ? "집사 노트 " + unlocked + "/" + total : "집사 노트";

            return new MiniGameProgressSnapshot(visible, elapsed, mastery, sessionLabel, masteryLabel, "진행 상황");
        }

        private float GetReactionMastery(out int unlocked, out int total)
        {
            unlocked = 0;
            total = 0;
            var catalog = gameManager.ReactionCatalog;
            if (catalog == null || catalog.Reactions == null)
            {
                return 0f;
            }

            for (var i = 0; i < catalog.Reactions.Length; i++)
            {
                var reaction = catalog.Reactions[i];
                if (reaction == null || !reaction.AppliesTo(gameManager.CatId))
                {
                    continue;
                }

                total++;
                if (gameManager.IsReactionUnlocked(reaction.ReactionId))
                {
                    unlocked++;
                }
            }

            return total > 0 ? unlocked / (float)total : 0f;
        }
    }
}
