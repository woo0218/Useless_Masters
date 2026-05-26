using UnityEngine;
using System.Collections.Generic;
using UselessMasters.Common;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatPettingGameManager : MonoBehaviour
    {
        [SerializeField] private Camera inputCamera;
        [SerializeField] private CatPettingBalanceDataSO balanceData;
        [SerializeField] private CatPersonalityDataSO personalityData;
        [SerializeField] private CatReactionCatalogSO reactionCatalog;
        [SerializeField] private CatScoreTuningSO scoreTuning;
        [SerializeField] private CatReactionPresenter reactionPresenter;
        [SerializeField] private CatCameraShake cameraShake;
        [SerializeField] private CatAudioFeedback audioFeedback;

        private CatBodyPart activePart;
        private float activePartTime;
        private float reactionHoldTime;
        private float handCursorStateHoldTime;
        private float timeRemaining;
        private float satisfaction;
        private float purrDuration;
        private float phaseTimer;
        private float feedbackTimeRemaining;
        private float previousBellyContactTime;
        private float previousEarContactTime;
        private float previousTailContactTime;
        private float previousFrontPawContactTime;
        private float previousBackPawContactTime;
        private float longestBellyContactTime;
        private Vector3 previousPointerScreenPosition;
        private Vector3 currentPointerScreenPosition;
        private Vector3 pointerScreenDelta;
        private string feedbackText;
        private string phaseMessage;
        private CatSessionPhase sessionPhase;
        private bool isRunning;
        private bool isPurrActive;
        private bool hasPreviousPointerPosition;
        private bool bellyCounterRegistered;
        private bool tailWarningRegistered;

        private readonly float[] bodyPartContactTimes = new float[(int)CatBodyPart.BackPaw + 1];
        private readonly int[] bodyPartContactEntries = new int[(int)CatBodyPart.BackPaw + 1];
        private readonly List<string> newlyUnlockedReactionNames = new List<string>();
        private readonly HashSet<string> sessionUnlockedReactionIds = new HashSet<string>();

        private int riskSuccessCount;
        private int riskFailureCount;
        private int playCountBeforeSession;
        private CatSessionResult result;
        private CatHandCursorState handCursorState;
        private CatReactionState lastAudioState;
        private bool hasLastAudioState;

        public float TimeRemaining => timeRemaining;
        public string FeedbackText => feedbackTimeRemaining > 0f ? feedbackText : string.Empty;
        public bool HasResult => result != null;
        public CatSessionResult Result => result;
        public CatHandCursorState HandCursorState => handCursorState;
        public CatReactionCatalogSO ReactionCatalog => reactionCatalog;
        public string CatId => GetCatId();
        public bool IsPurrActive => isPurrActive;
        public bool IsRunning => isRunning;
        public CatBodyPart ActivePart => activePart;
        public float ActivePartTime => activePartTime;
        public float Satisfaction => satisfaction;
        public CatHandCursorState CurrentHandCursorState => handCursorState;
        public Vector3 CurrentPointerScreenPosition => currentPointerScreenPosition;
        public CatSessionPhase SessionPhase => sessionPhase;
        public string PhaseMessage => phaseMessage;
        public bool AcceptsInput => isRunning && sessionPhase == CatSessionPhase.Playing;
        public float SessionDuration => balanceData != null ? balanceData.sessionDurationSeconds : 0f;

        private void Start()
        {
            EnsureCanvasView();
            RestartSession();
        }

        private void EnsureCanvasView()
        {
            var canvasViews = Object.FindObjectsByType<CatPettingCanvasView>(FindObjectsInactive.Include);
            for (var i = 0; i < canvasViews.Length; i++)
            {
                canvasViews[i].Bind(this);
                canvasViews[i].enabled = true;
            }
        }

        private void Update()
        {
            if (feedbackTimeRemaining > 0f)
            {
                feedbackTimeRemaining = Mathf.Max(0f, feedbackTimeRemaining - Time.deltaTime);
            }

            if (handCursorStateHoldTime > 0f)
            {
                handCursorStateHoldTime = Mathf.Max(0f, handCursorStateHoldTime - Time.deltaTime);
            }

            if (!isRunning)
            {
                SetHandCursorState(CatHandCursorState.Default);
                return;
            }

            if (sessionPhase != CatSessionPhase.Playing)
            {
                UpdatePrePlayPhase();
                return;
            }

            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            if (timeRemaining <= 0f)
            {
                FinishSession();
                return;
            }

            if (IsPrimaryPointerPressed())
            {
                UpdatePetting();
                return;
            }

            SetHandCursorState(CatHandCursorState.Default);
            EvaluateReleaseConditions();
            activePart = CatBodyPart.None;
            activePartTime = 0f;
            hasPreviousPointerPosition = false;
            TickReactionHold();
        }

        public void RestartSession()
        {
            if (inputCamera == null)
            {
                inputCamera = Camera.main;
            }

            result = null;
            sessionPhase = CatSessionPhase.Intro;
            phaseTimer = balanceData != null ? balanceData.introGuideSeconds : 0f;
            phaseMessage = "살살 쓰다듬기";
            activePart = CatBodyPart.None;
            activePartTime = 0f;
            reactionHoldTime = 0f;
            handCursorStateHoldTime = 0f;
            satisfaction = 0f;
            purrDuration = 0f;
            feedbackTimeRemaining = 0f;
            previousBellyContactTime = 0f;
            previousEarContactTime = 0f;
            previousTailContactTime = 0f;
            previousFrontPawContactTime = 0f;
            previousBackPawContactTime = 0f;
            longestBellyContactTime = 0f;
            riskSuccessCount = 0;
            riskFailureCount = 0;
            isPurrActive = false;
            hasPreviousPointerPosition = false;
            bellyCounterRegistered = false;
            tailWarningRegistered = false;
            feedbackText = string.Empty;
            handCursorState = CatHandCursorState.Default;
            hasLastAudioState = false;
            newlyUnlockedReactionNames.Clear();
            sessionUnlockedReactionIds.Clear();
            ClearArray(bodyPartContactTimes);
            ClearArray(bodyPartContactEntries);

            var catId = GetCatId();
            playCountBeforeSession = CatProgressStore.GetPlayCount(catId);
            timeRemaining = balanceData != null ? balanceData.sessionDurationSeconds : 0f;
            isRunning = balanceData != null && reactionPresenter != null;
            if (isRunning && phaseTimer <= 0f)
            {
                BeginCountdown();
            }

            if (reactionPresenter != null)
            {
                reactionPresenter.Show(CatReactionState.Idle);
            }

            RefreshCanvasViews();
        }

        private void UpdatePrePlayPhase()
        {
            SetHandCursorState(CatHandCursorState.Default);
            phaseTimer = Mathf.Max(0f, phaseTimer - Time.deltaTime);

            if (sessionPhase == CatSessionPhase.Intro)
            {
                if (phaseTimer <= 0f)
                {
                    BeginCountdown();
                }

                return;
            }

            if (sessionPhase == CatSessionPhase.Countdown)
            {
                phaseMessage = Mathf.CeilToInt(Mathf.Max(phaseTimer, 0.01f)).ToString();
                if (phaseTimer <= 0f)
                {
                    sessionPhase = CatSessionPhase.Playing;
                    phaseMessage = string.Empty;
                    ShowFeedback("GO");
                }
            }
        }

        private void BeginCountdown()
        {
            sessionPhase = CatSessionPhase.Countdown;
            phaseTimer = balanceData != null ? balanceData.countdownSeconds : 0f;
            phaseMessage = Mathf.CeilToInt(Mathf.Max(phaseTimer, 0.01f)).ToString();
        }

        private void UpdatePetting()
        {
            var part = GetBodyPartUnderPointer();
            if (part == CatBodyPart.None)
            {
                SetHandCursorState(CatHandCursorState.Petting);
                EvaluateReleaseConditions();
                activePart = CatBodyPart.None;
                activePartTime = 0f;
                hasPreviousPointerPosition = false;
                TickReactionHold();
                return;
            }

            var pointerSpeed = GetPointerSpeed();
            if (part != activePart)
            {
                EvaluateReleaseConditions();
                activePart = part;
                activePartTime = 0f;
                bodyPartContactEntries[(int)part]++;
                ShowPartEntryFeedback(part);
            }

            activePartTime += Time.deltaTime;
            bodyPartContactTimes[(int)part] += Time.deltaTime;
            ApplyReaction(part, activePartTime, pointerSpeed);
            CheckBodyPartTimeUnlocks(part);
        }

        private CatBodyPart GetBodyPartUnderPointer()
        {
            if (inputCamera == null)
            {
                return CatBodyPart.None;
            }

            var world = inputCamera.ScreenToWorldPoint(GetPointerScreenPosition());
            var hits = Physics2D.OverlapPointAll(world);
            if (hits == null || hits.Length == 0)
            {
                return CatBodyPart.None;
            }

            var selectedPart = CatBodyPart.None;
            var selectedPriority = int.MinValue;
            for (var i = 0; i < hits.Length; i++)
            {
                var zone = hits[i].GetComponent<CatBodyPartZone>();
                if (zone == null)
                {
                    continue;
                }

                var priority = GetBodyPartPriority(zone.BodyPart);
                if (priority > selectedPriority)
                {
                    selectedPriority = priority;
                    selectedPart = zone.BodyPart;
                }
            }

            return selectedPart;
        }

        private static int GetBodyPartPriority(CatBodyPart part)
        {
            switch (part)
            {
                case CatBodyPart.Ear:
                    return 95;
                case CatBodyPart.Tail:
                    return 90;
                case CatBodyPart.Chin:
                    return 85;
                case CatBodyPart.BackPaw:
                    return 82;
                case CatBodyPart.FrontPaw:
                    return 80;
                case CatBodyPart.Belly:
                    return 75;
                case CatBodyPart.Head:
                    return 65;
                case CatBodyPart.Back:
                    return 50;
                default:
                    return 0;
            }
        }

        private void ApplyReaction(CatBodyPart part, float contactTime, float pettingSpeed)
        {
            reactionHoldTime = balanceData.safeReactionHoldSeconds;

            switch (part)
            {
                case CatBodyPart.Chin:
                    SetHandCursorState(CatHandCursorState.Petting);
                    reactionPresenter.Show(CatReactionState.ChinSuccess);
                    PlaySafeReactionAudio(CatReactionState.ChinSuccess);
                    AddGentleSatisfaction(part, pettingSpeed, 1.15f);
                    break;
                case CatBodyPart.Head:
                    ApplyHeadReaction(part, pettingSpeed);
                    break;
                case CatBodyPart.Back:
                    ApplyBackReaction(part, pettingSpeed);
                    break;
                case CatBodyPart.Belly:
                    ApplyBellyReaction(contactTime);
                    break;
                case CatBodyPart.Ear:
                    ApplyEarReaction(contactTime);
                    break;
                case CatBodyPart.Tail:
                    ApplyTailReaction(contactTime);
                    break;
                case CatBodyPart.FrontPaw:
                    ApplyFrontPawReaction(part, contactTime, pettingSpeed);
                    break;
                case CatBodyPart.BackPaw:
                    ApplyBackPawReaction(part, contactTime, pettingSpeed);
                    break;
            }

            UpdatePurr();
        }

        private void ApplyHeadReaction(CatBodyPart part, float pettingSpeed)
        {
            if (pettingSpeed > balanceData.fastPettingWarningSpeed)
            {
                SetHandCursorState(CatHandCursorState.Warning);
                reactionPresenter.Show(CatReactionState.EarWarning);
                PlayReactionAudio(CatReactionState.EarWarning);
                reactionHoldTime = balanceData.warningHoldSeconds;
                satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
                ShowFeedback("먀?");
                return;
            }

            SetHandCursorState(CatHandCursorState.Petting);
            reactionPresenter.Show(CatReactionState.HeadSuccess);
            PlaySafeReactionAudio(CatReactionState.HeadSuccess);
            AddGentleSatisfaction(part, pettingSpeed, 1f);
        }

        private void ApplyBackReaction(CatBodyPart part, float pettingSpeed)
        {
            var forwardStroke = pointerScreenDelta.x >= balanceData.backStrokeMinScreenDelta;
            var notMovingYet = pointerScreenDelta.sqrMagnitude <= 0f;
            SetHandCursorState(forwardStroke || notMovingYet ? CatHandCursorState.Petting : CatHandCursorState.Warning);
            reactionPresenter.Show(forwardStroke || notMovingYet ? CatReactionState.BackSuccess : CatReactionState.TailWarning);
            PlaySafeReactionAudio(forwardStroke || notMovingYet ? CatReactionState.BackSuccess : CatReactionState.TailWarning);

            if (forwardStroke || notMovingYet)
            {
                AddSafeSatisfaction(part, pettingSpeed);
                return;
            }

            reactionHoldTime = balanceData.warningHoldSeconds;
            satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
        }

        private void ApplyEarReaction(float contactTime)
        {
            previousEarContactTime = contactTime;
            var shortTouch = contactTime <= balanceData.earShortTouchMaxTime;
            var warned = contactTime >= balanceData.sensitivePartWarningTime;
            SetHandCursorState(warned ? CatHandCursorState.Warning : CatHandCursorState.Petting);
            reactionPresenter.Show(CatReactionState.EarWarning);
            PlayReactionAudio(CatReactionState.EarWarning);
            reactionHoldTime = warned ? balanceData.warningHoldSeconds : balanceData.safeReactionHoldSeconds;

            if (shortTouch)
            {
                return;
            }

            if (warned)
            {
                satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
                ShowFeedback("먀?");
            }
        }

        private void ApplyTailReaction(float contactTime)
        {
            previousTailContactTime = contactTime;
            var shortTouch = contactTime <= balanceData.tailShortTouchMaxTime;
            var warned = contactTime >= balanceData.tailWarningTime;
            SetHandCursorState(warned ? CatHandCursorState.Warning : CatHandCursorState.Petting);
            reactionPresenter.Show(CatReactionState.TailWarning);
            PlayReactionAudio(CatReactionState.TailWarning);
            reactionHoldTime = warned ? balanceData.warningHoldSeconds : balanceData.safeReactionHoldSeconds;

            if (shortTouch)
            {
                return;
            }

            if (warned)
            {
                satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
                ShowFeedback("휙!");
                if (!tailWarningRegistered)
                {
                    tailWarningRegistered = true;
                    TryUnlock(CatReactionUnlockType.TailWarning, CatBodyPart.Tail, contactTime);
                }
            }
        }

        private void ApplyFrontPawReaction(CatBodyPart part, float contactTime, float pettingSpeed)
        {
            previousFrontPawContactTime = contactTime;
            SetHandCursorState(CatHandCursorState.Petting);
            reactionPresenter.Show(CatReactionState.FrontPawTouch);
            PlaySafeReactionAudio(CatReactionState.FrontPawTouch);
            AddGentleSatisfaction(part, pettingSpeed, contactTime >= balanceData.frontPawTrustTime ? 1.1f : 0.55f);
        }

        private void ApplyBackPawReaction(CatBodyPart part, float contactTime, float pettingSpeed)
        {
            previousBackPawContactTime = contactTime;
            var warned = contactTime >= balanceData.backPawShortTouchMaxTime;
            SetHandCursorState(warned ? CatHandCursorState.Warning : CatHandCursorState.Petting);
            reactionPresenter.Show(CatReactionState.BackPawTwitch);
            PlayReactionAudio(CatReactionState.BackPawTwitch);
            reactionHoldTime = warned ? balanceData.warningHoldSeconds : balanceData.safeReactionHoldSeconds;

            if (!warned)
            {
                AddGentleSatisfaction(part, pettingSpeed, 0.65f);
                return;
            }

            satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
            ShowFeedback("움찔");
        }

        private void ApplyBellyReaction(float contactTime)
        {
            previousBellyContactTime = contactTime;
            longestBellyContactTime = Mathf.Max(longestBellyContactTime, contactTime);
            var dangerPhase1Time = personalityData != null ? personalityData.DangerPhase1Time : balanceData.dangerPhase1Time;

            if (contactTime <= dangerPhase1Time)
            {
                SetHandCursorState(CatHandCursorState.Petting);
                reactionPresenter.Show(CatReactionState.BellySuccess);
                PlayReactionAudio(CatReactionState.BellySuccess);
                return;
            }

            if (contactTime >= balanceData.bellyCounterTime)
            {
                reactionPresenter.Show(CatReactionState.BellyCounter);
                PlayReactionAudio(CatReactionState.BellyCounter);
                reactionHoldTime = balanceData.warningHoldSeconds;
                if (!bellyCounterRegistered)
                {
                    bellyCounterRegistered = true;
                    riskFailureCount++;
                    SetHandCursorState(CatHandCursorState.Bounced, balanceData.cursorBounceHoldSeconds);
                    if (cameraShake != null)
                    {
                        cameraShake.Shake(balanceData.counterShakeSeconds, balanceData.counterShakeMagnitude);
                    }
                    ShowFeedback("팡!");
                    TryUnlock(CatReactionUnlockType.BellyCounter, CatBodyPart.Belly, contactTime);
                }
                return;
            }

            SetHandCursorState(CatHandCursorState.Warning);
            reactionPresenter.Show(CatReactionState.BellyWarning);
            PlayReactionAudio(CatReactionState.BellyWarning);
            reactionHoldTime = balanceData.warningHoldSeconds;
            satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
            ShowFeedback("앗!");
        }

        private void TickReactionHold()
        {
            if (reactionHoldTime > 0f)
            {
                reactionHoldTime -= Time.deltaTime;
                return;
            }

            reactionPresenter.Show(CatReactionState.Idle);
        }

        private void AddSafeSatisfaction(CatBodyPart part, float pettingSpeed)
        {
            var speedFits = personalityData == null ||
                            (pettingSpeed >= personalityData.PreferredSpeedMin && pettingSpeed <= personalityData.PreferredSpeedMax);
            var multiplier = personalityData != null && personalityData.Likes(part) ? balanceData.likedSatisfactionMultiplier : 1f;
            satisfaction += balanceData.safeSatisfactionPerSecond * multiplier * Time.deltaTime;

            if (!speedFits)
            {
                satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * Time.deltaTime);
            }
        }

        private void AddGentleSatisfaction(CatBodyPart part, float pettingSpeed, float reactionMultiplier)
        {
            var speedFits = personalityData == null ||
                            pettingSpeed <= 0f ||
                            (pettingSpeed >= personalityData.PreferredSpeedMin && pettingSpeed <= personalityData.PreferredSpeedMax);
            var likeMultiplier = personalityData != null && personalityData.Likes(part) ? balanceData.likedSatisfactionMultiplier : 1f;
            satisfaction += balanceData.safeSatisfactionPerSecond * likeMultiplier * reactionMultiplier * Time.deltaTime;

            if (!speedFits)
            {
                satisfaction = Mathf.Max(0f, satisfaction - balanceData.warningSatisfactionPenalty * 0.5f * Time.deltaTime);
            }
        }

        private void UpdatePurr()
        {
            if (!isPurrActive && satisfaction >= balanceData.purrSatisfactionThreshold)
            {
                isPurrActive = true;
                ShowFeedback("골골...");
                PlayReactionAudio(CatReactionState.Purr);
                TryUnlock(CatReactionUnlockType.FirstPurr, CatBodyPart.None, purrDuration);
            }

            if (isPurrActive)
            {
                purrDuration += Time.deltaTime;
                if (activePart == CatBodyPart.Chin || activePart == CatBodyPart.Head || activePart == CatBodyPart.Back)
                {
                    reactionPresenter.Show(CatReactionState.Purr);
                }
            }
        }

        private void EvaluateReleaseConditions()
        {
            if (activePart == CatBodyPart.Belly && previousBellyContactTime > 0f)
            {
                var dangerPhase1Time = personalityData != null ? personalityData.DangerPhase1Time : balanceData.dangerPhase1Time;
                if (previousBellyContactTime <= dangerPhase1Time)
                {
                    riskSuccessCount++;
                    SetHandCursorState(CatHandCursorState.Bonus, balanceData.cursorBonusHoldSeconds);
                ShowFeedback("반짝!");
                    TryUnlock(CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Belly, previousBellyContactTime);
                    TryUnlock(CatReactionUnlockType.RiskSuccessCount, CatBodyPart.None, riskSuccessCount);
                }

                previousBellyContactTime = 0f;
            }

            if (activePart == CatBodyPart.Ear && previousEarContactTime > 0f)
            {
                if (previousEarContactTime <= balanceData.earShortTouchMaxTime)
                {
                    SetHandCursorState(CatHandCursorState.Bonus, balanceData.cursorBonusHoldSeconds);
                    TryUnlock(CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Ear, previousEarContactTime);
                }

                previousEarContactTime = 0f;
            }

            if (activePart == CatBodyPart.Tail && previousTailContactTime > 0f)
            {
                if (previousTailContactTime <= balanceData.tailShortTouchMaxTime)
                {
                    SetHandCursorState(CatHandCursorState.Bonus, balanceData.cursorBonusHoldSeconds);
                    TryUnlock(CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Tail, previousTailContactTime);
                }

                previousTailContactTime = 0f;
            }

            if (activePart == CatBodyPart.FrontPaw && previousFrontPawContactTime > 0f)
            {
                TryUnlock(CatReactionUnlockType.BodyPartTime, CatBodyPart.FrontPaw, bodyPartContactTimes[(int)CatBodyPart.FrontPaw]);
                previousFrontPawContactTime = 0f;
            }

            if (activePart == CatBodyPart.BackPaw && previousBackPawContactTime > 0f)
            {
                if (previousBackPawContactTime <= balanceData.backPawShortTouchMaxTime)
                {
                    TryUnlock(CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.BackPaw, previousBackPawContactTime);
                }

                previousBackPawContactTime = 0f;
            }
        }

        private void CheckBodyPartTimeUnlocks(CatBodyPart part)
        {
            TryUnlock(CatReactionUnlockType.BodyPartTime, part, bodyPartContactTimes[(int)part]);
        }

        private void TryUnlock(CatReactionUnlockType type, CatBodyPart part, float value)
        {
            if (reactionCatalog == null || reactionCatalog.Reactions == null)
            {
                return;
            }

            var catId = GetCatId();
            for (var i = 0; i < reactionCatalog.Reactions.Length; i++)
            {
                var definition = reactionCatalog.Reactions[i];
                if (definition == null ||
                    definition.ConditionType != type ||
                    !definition.AppliesTo(catId) ||
                    sessionUnlockedReactionIds.Contains(definition.ReactionId))
                {
                    continue;
                }

                if (definition.BodyPart != CatBodyPart.None && definition.BodyPart != part)
                {
                    continue;
                }

                if (value < definition.Threshold)
                {
                    continue;
                }

                sessionUnlockedReactionIds.Add(definition.ReactionId);
                if (!CatProgressStore.IsReactionUnlocked(catId, definition.ReactionId))
                {
                    CatProgressStore.UnlockReaction(catId, definition.ReactionId);
                    newlyUnlockedReactionNames.Add(definition.DisplayName);
                    if (audioFeedback != null)
                    {
                        audioFeedback.PlayUnlock();
                    }

                    ShowFeedback("반짝!");
                    ReportReactionAchievement(definition.ReactionId);
                }
            }
        }

        private void ReportReactionAchievement(string reactionId)
        {
            switch (reactionId)
            {
                case "first_purr":
                    AchievementProgressService.Unlock("CAT_FIRST_PURR");
                    break;
                case "belly_allow_06":
                    AchievementProgressService.Unlock("CAT_BELLY_SURVIVOR");
                    break;
            }

            var unlockedCount = CountUnlockedReactions(GetCatId());
            AchievementProgressService.SetStat("CAT_REACTIONS_UNLOCKED", unlockedCount);
            if (unlockedCount >= 10)
            {
                AchievementProgressService.Unlock("CAT_REACTION_COLLECTOR_10");
            }
        }

        private void FinishSession()
        {
            EvaluateReleaseConditions();
            isRunning = false;
            sessionPhase = CatSessionPhase.Result;
            phaseMessage = string.Empty;
            reactionPresenter.Show(CatReactionState.Purr);
            PlayReactionAudio(CatReactionState.Purr);

            var catId = GetCatId();
            var playCountAfterSession = CatProgressStore.IncrementPlayCount(catId);
            var sPlusUnlocked = playCountBeforeSession >= 1;
            var rawScore = CalculateScore();
            var rank = scoreTuning != null ? scoreTuning.GetRank(rawScore, sPlusUnlocked) : CatRank.C;
            var sPlusWasLocked = !sPlusUnlocked && scoreTuning != null && rawScore >= scoreTuning.rankSPlus;
            ReportRankAchievement(rank);

            result = new CatSessionResult
            {
                catId = catId,
                catName = personalityData != null ? personalityData.DisplayName : "해피",
                rank = rank,
                score = rawScore,
                sPlusWasLocked = sPlusWasLocked,
                playCountBeforeSession = playCountBeforeSession,
                playCountAfterSession = playCountAfterSession,
                riskSuccessCount = riskSuccessCount,
                riskFailureCount = riskFailureCount,
                purrDuration = purrDuration
            };

            result.newlyUnlockedReactionNames.AddRange(newlyUnlockedReactionNames);
            SelectResultText(result);
            RefreshCanvasViews();
        }

        private void ReportRankAchievement(CatRank rank)
        {
            if (rank >= CatRank.S)
            {
                AchievementProgressService.Unlock("CAT_FIRST_S_RANK");
            }

            if (rank == CatRank.SPlus)
            {
                AchievementProgressService.Unlock("CAT_FIRST_S_PLUS");
            }
        }

        private int CountUnlockedReactions(string catId)
        {
            if (reactionCatalog == null || reactionCatalog.Reactions == null)
            {
                return 0;
            }

            var count = 0;
            for (var i = 0; i < reactionCatalog.Reactions.Length; i++)
            {
                var reaction = reactionCatalog.Reactions[i];
                if (reaction != null &&
                    reaction.AppliesTo(catId) &&
                    CatProgressStore.IsReactionUnlocked(catId, reaction.ReactionId))
                {
                    count++;
                }
            }

            return count;
        }

        private void RefreshCanvasViews()
        {
            var canvasViews = Object.FindObjectsByType<CatPettingCanvasView>(FindObjectsInactive.Include);
            for (var i = 0; i < canvasViews.Length; i++)
            {
                canvasViews[i].Bind(this);
                canvasViews[i].enabled = true;
                canvasViews[i].RefreshNow();
            }
        }

        private float CalculateScore()
        {
            if (scoreTuning == null)
            {
                return 0f;
            }

            var score = sessionUnlockedReactionIds.Count * scoreTuning.reactionUnlockScore;
            score += purrDuration * scoreTuning.purrSecondScore;
            score += riskSuccessCount * scoreTuning.riskSuccessScore;
            score -= riskFailureCount * scoreTuning.riskFailurePenalty;

            if (personalityData != null)
            {
                for (var i = 1; i < bodyPartContactTimes.Length; i++)
                {
                    var part = (CatBodyPart)i;
                    if (personalityData.Likes(part))
                    {
                        score += bodyPartContactTimes[i] * scoreTuning.likedPartSecondScore;
                    }
                }
            }

            score -= GetRepeatRatio() * scoreTuning.repeatedPartPenalty;
            return Mathf.Max(0f, score);
        }

        private void SelectResultText(CatSessionResult sessionResult)
        {
            var dominantPart = GetDominantBodyPart();

            if (sessionResult.sPlusWasLocked)
            {
                sessionResult.title = "아직 첫 만남";
                sessionResult.fact = "첫 판부터 S+급 손길을 보여줬습니다.";
                sessionResult.judgement = "해피가 얼굴은 기억해뒀습니다.";
                sessionResult.advice = "다음 판부터 S+를 받을 수 있습니다.";
                return;
            }

            if (sessionResult.newlyUnlockedReactionNames.Count >= 5)
            {
                sessionResult.title = "반응 수집가";
                sessionResult.fact = "새 반응을 " + sessionResult.newlyUnlockedReactionNames.Count + "개 봤습니다.";
                sessionResult.judgement = "손이 바빴고, 해피도 꽤 협조적이었습니다.";
                sessionResult.advice = "아직 못 본 반응도 노려보세요.";
                return;
            }

            if (riskFailureCount > 0)
            {
                sessionResult.title = "손 실종 사건";
                sessionResult.fact = "배를 " + longestBellyContactTime.ToString("0.0") + "초 이상 만지다 손을 빼앗겼습니다.";
                sessionResult.judgement = "해피는 장난이었고, 손은 잠깐 당황했습니다.";
                sessionResult.advice = "배는 정말 짧게만 건드리세요.";
                return;
            }

            if (riskSuccessCount > 0)
            {
                sessionResult.title = "배 허락 0.6초";
                sessionResult.fact = "배 접촉을 0.6초 안에 끝냈습니다.";
                sessionResult.judgement = "아슬아슬했지만 해피가 봐줬습니다.";
                sessionResult.advice = "골골송이 나올 때 다시 시도해보세요.";
                return;
            }

            if (purrDuration >= balanceData.purrIntroResultTime)
            {
                sessionResult.title = "골골송 입문자";
                sessionResult.fact = "골골송이 " + purrDuration.ToString("0.0") + "초 유지됐습니다.";
                sessionResult.judgement = "해피가 손길을 꽤 마음에 들어 했습니다.";
                sessionResult.advice = "귀와 꼬리를 보면서 리듬을 유지해보세요.";
                return;
            }

            if (dominantPart == CatBodyPart.Chin)
            {
                sessionResult.title = "턱밑 전문가";
                sessionResult.fact = "턱밑을 " + bodyPartContactTimes[(int)CatBodyPart.Chin].ToString("0.0") + "초 쓰다듬었습니다.";
                sessionResult.judgement = "해피가 턱을 맡긴 건 확실합니다.";
                sessionResult.advice = "등이나 머리도 섞어보면 반응이 더 늘어납니다.";
                return;
            }

            switch (sessionResult.rank)
            {
                case CatRank.SPlus:
                    sessionResult.title = "성격 파악 완료";
                    sessionResult.fact = "이 고양이가 좋아하는 방식으로 내내 쓰다듬었습니다.";
                    sessionResult.judgement = "해피가 거의 몸을 맡겼습니다.";
                    sessionResult.advice = "위험 부위 특수 반응도 모아보세요.";
                    break;
                case CatRank.S:
                    sessionResult.title = playCountBeforeSession == 0 ? "첫 만남의 집사" : "좋은 집사";
                    sessionResult.fact = playCountBeforeSession == 0 ? "첫 판에서 S랭크를 받았습니다." : "좋은 반응을 안정적으로 이어갔습니다.";
                    sessionResult.judgement = playCountBeforeSession == 0 ? "해피가 손길을 기억하기 시작했습니다." : "해피가 편하게 기대고 있었습니다.";
                    sessionResult.advice = playCountBeforeSession == 0 ? "다음 판부터 S+가 열립니다." : "짧은 위험 접촉을 노려보세요.";
                    break;
                case CatRank.A:
                    sessionResult.title = "꽤 괜찮은 집사";
                    sessionResult.fact = "만족 반응이 여러 번 나왔습니다.";
                    sessionResult.judgement = "해피가 크게 불편해하지 않았습니다.";
                    sessionResult.advice = "좋아하는 부위를 조금 더 오래 이어가보세요.";
                    break;
                case CatRank.B:
                    sessionResult.title = "조심스러운 손";
                    sessionResult.fact = "기본 쓰다듬기는 성공했습니다.";
                    sessionResult.judgement = "해피가 아직 손길을 살피는 중입니다.";
                    sessionResult.advice = "턱밑과 머리부터 천천히 이어가보세요.";
                    break;
                default:
                    sessionResult.title = "아직 서먹함";
                    sessionResult.fact = "골골송이 거의 유지되지 않았습니다.";
                    sessionResult.judgement = "해피가 손길을 조금 더 지켜보고 있습니다.";
                    sessionResult.advice = "턱밑부터 천천히 시작하세요.";
                    break;
            }
        }

        private float GetPointerSpeed()
        {
            currentPointerScreenPosition = GetPointerScreenPosition();
            if (!hasPreviousPointerPosition)
            {
                previousPointerScreenPosition = currentPointerScreenPosition;
                pointerScreenDelta = Vector3.zero;
                hasPreviousPointerPosition = true;
                return 0f;
            }

            pointerScreenDelta = (currentPointerScreenPosition - previousPointerScreenPosition) / Mathf.Max(1f, balanceData.pointerSpeedScale);
            var distance = Vector3.Distance(currentPointerScreenPosition, previousPointerScreenPosition);
            previousPointerScreenPosition = currentPointerScreenPosition;
            return Time.deltaTime > 0f ? distance / Time.deltaTime / balanceData.pointerSpeedScale : 0f;
        }

        private void ShowPartEntryFeedback(CatBodyPart part)
        {
            switch (part)
            {
                case CatBodyPart.Chin:
                    ShowFeedback("골골...");
                    break;
                case CatBodyPart.Head:
                    ShowFeedback("냥...");
                    break;
                case CatBodyPart.Back:
                    ShowFeedback("쭉...");
                    break;
                case CatBodyPart.Belly:
                    ShowFeedback("앗!");
                    break;
                case CatBodyPart.Ear:
                    ShowFeedback("먀?");
                    break;
                case CatBodyPart.Tail:
                    ShowFeedback("휙!");
                    break;
                case CatBodyPart.FrontPaw:
                    ShowFeedback("톡");
                    break;
                case CatBodyPart.BackPaw:
                    ShowFeedback("움찔");
                    break;
            }
        }

        private CatBodyPart GetDominantBodyPart()
        {
            var dominant = CatBodyPart.None;
            var bestTime = 0f;
            for (var i = 1; i < bodyPartContactTimes.Length; i++)
            {
                if (bodyPartContactTimes[i] > bestTime)
                {
                    dominant = (CatBodyPart)i;
                    bestTime = bodyPartContactTimes[i];
                }
            }

            return dominant;
        }

        private float GetRepeatRatio()
        {
            var total = 0f;
            var highest = 0f;
            for (var i = 1; i < bodyPartContactTimes.Length; i++)
            {
                total += bodyPartContactTimes[i];
                highest = Mathf.Max(highest, bodyPartContactTimes[i]);
            }

            return total > 0f ? highest / total : 0f;
        }

        private string GetCatId()
        {
            return personalityData != null ? personalityData.CatId : "happy";
        }

        private void ShowFeedback(string message)
        {
            feedbackText = message;
            feedbackTimeRemaining = balanceData != null ? balanceData.feedbackHoldSeconds : 0f;
        }

        public bool IsReactionUnlocked(string reactionId)
        {
            return CatProgressStore.IsReactionUnlocked(GetCatId(), reactionId);
        }

        private void PlayReactionAudio(CatReactionState state)
        {
            if (hasLastAudioState && lastAudioState == state)
            {
                return;
            }

            lastAudioState = state;
            hasLastAudioState = true;

            if (audioFeedback != null)
            {
                audioFeedback.PlayReaction(state);
            }
        }

        private void PlaySafeReactionAudio(CatReactionState state)
        {
            if (!isPurrActive)
            {
                PlayReactionAudio(state);
            }
        }

        private void SetHandCursorState(CatHandCursorState state, float holdSeconds = 0f)
        {
            if (handCursorStateHoldTime > 0f && holdSeconds <= 0f)
            {
                return;
            }

            handCursorState = state;
            handCursorStateHoldTime = Mathf.Max(handCursorStateHoldTime, holdSeconds);
        }

        private static void ClearArray(float[] values)
        {
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = 0f;
            }
        }

        private static void ClearArray(int[] values)
        {
            for (var i = 0; i < values.Length; i++)
            {
                values[i] = 0;
            }
        }

        private static bool IsPrimaryPointerPressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                return Mouse.current.leftButton.isPressed;
            }

            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                return true;
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetMouseButton(0);
#else
            return false;
#endif
        }

        private static Vector3 GetPointerScreenPosition()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                var position = Mouse.current.position.ReadValue();
                return new Vector3(position.x, position.y, 0f);
            }

            if (Touchscreen.current != null)
            {
                var position = Touchscreen.current.primaryTouch.position.ReadValue();
                return new Vector3(position.x, position.y, 0f);
            }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.mousePosition;
#else
            return Vector3.zero;
#endif
        }
    }
}
