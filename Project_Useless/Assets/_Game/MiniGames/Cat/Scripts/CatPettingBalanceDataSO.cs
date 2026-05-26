using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [CreateAssetMenu(menuName = "Useless Masters/Cat/Petting Balance Data")]
    public sealed class CatPettingBalanceDataSO : ScriptableObject
    {
        [Header("Session")]
        [Min(1f)] public float sessionDurationSeconds;
        [Min(0f)] public float introGuideSeconds;
        [Min(0f)] public float countdownSeconds;

        [Header("Belly Risk")]
        [Min(0f)] public float dangerPhase1Time;
        [Min(0f)] public float bellyWarningTime;
        [Min(0f)] public float bellyCounterTime;
        [Min(0f)] public float tailWarningTime;

        [Header("Part Timing")]
        [Min(0f)] public float frontPawTrustTime;
        [Min(0f)] public float backPawShortTouchMaxTime;
        [Min(0f)] public float backStrokeMinScreenDelta;
        [Min(0f)] public float earShortTouchMaxTime;
        [Min(0f)] public float tailShortTouchMaxTime;
        [Min(0f)] public float sensitivePartWarningTime;
        [Min(0f)] public float fastPettingWarningSpeed;

        [Header("Reaction")]
        [Min(0f)] public float safeReactionHoldSeconds;
        [Min(0f)] public float warningHoldSeconds;
        [Min(0f)] public float feedbackHoldSeconds;

        [Header("Purr")]
        [Min(0f)] public float purrSatisfactionThreshold;
        [Min(0f)] public float safeSatisfactionPerSecond;
        [Min(0f)] public float likedSatisfactionMultiplier;
        [Min(0f)] public float warningSatisfactionPenalty;

        [Header("Result Conditions")]
        [Min(0f)] public float purrIntroResultTime;

        [Header("Input")]
        [Min(0.001f)] public float pointerSpeedScale;

        [Header("Cursor Feedback")]
        [Min(0f)] public float cursorBonusHoldSeconds;
        [Min(0f)] public float cursorBounceHoldSeconds;

        [Header("Camera Feedback")]
        [Min(0f)] public float counterShakeSeconds;
        [Min(0f)] public float counterShakeMagnitude;
    }
}
