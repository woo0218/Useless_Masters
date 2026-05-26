using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UselessMasters.Common;

namespace UselessMasters.MiniGames.Cat.Editor
{
    public static class CatPettingMvpSetup
    {
        private const string DataFolder = "Assets/_Game/MiniGames/Cat/Data";

        [MenuItem("Useless Masters/Cat/Setup MVP Scene")]
        public static void SetupFromMenu()
        {
            Setup();
        }

        public static string Setup()
        {
            EnsureFolder(DataFolder);

            var balance = LoadOrCreate<CatPettingBalanceDataSO>(DataFolder + "/CatPettingBalance_Happy.asset");
            balance.sessionDurationSeconds = 45f;
            balance.introGuideSeconds = 2.0f;
            balance.countdownSeconds = 3.0f;
            balance.dangerPhase1Time = 0.6f;
            balance.bellyWarningTime = 1.5f;
            balance.bellyCounterTime = 2.5f;
            balance.tailWarningTime = 1.0f;
            balance.frontPawTrustTime = 0.8f;
            balance.backPawShortTouchMaxTime = 0.8f;
            balance.backStrokeMinScreenDelta = 0.08f;
            balance.earShortTouchMaxTime = 0.35f;
            balance.tailShortTouchMaxTime = 0.45f;
            balance.sensitivePartWarningTime = 0.7f;
            balance.fastPettingWarningSpeed = 3.8f;
            balance.safeReactionHoldSeconds = 0.7f;
            balance.warningHoldSeconds = 1.0f;
            balance.feedbackHoldSeconds = 1.2f;
            balance.purrSatisfactionThreshold = 5.0f;
            balance.safeSatisfactionPerSecond = 1.0f;
            balance.likedSatisfactionMultiplier = 1.35f;
            balance.warningSatisfactionPenalty = 1.2f;
            balance.purrIntroResultTime = 8.0f;
            balance.pointerSpeedScale = 100.0f;
            balance.cursorBonusHoldSeconds = 0.45f;
            balance.cursorBounceHoldSeconds = 0.75f;
            balance.counterShakeSeconds = 0.28f;
            balance.counterShakeMagnitude = 0.08f;
            EditorUtility.SetDirty(balance);

            var personality = LoadOrCreate<CatPersonalityDataSO>(DataFolder + "/CatPersonality_Happy.asset");
            SetPrivate(personality, "catId", "happy");
            SetPrivate(personality, "displayName", "해피");
            SetPrivate(personality, "preferredSpeedMin", 0.2f);
            SetPrivate(personality, "preferredSpeedMax", 3.2f);
            SetPrivate(personality, "dangerPhase1Time", 0.7f);
            SetPrivate(personality, "likedBodyParts", new[] { CatBodyPart.Chin, CatBodyPart.Head });
            SetPrivate(personality, "dislikedBodyParts", new[] { CatBodyPart.Tail });
            EditorUtility.SetDirty(personality);

            var score = LoadOrCreate<CatScoreTuningSO>(DataFolder + "/CatScoreTuning_MVP.asset");
            score.reactionUnlockScore = 80f;
            score.purrSecondScore = 6f;
            score.riskSuccessScore = 90f;
            score.riskFailurePenalty = 45f;
            score.likedPartSecondScore = 5f;
            score.repeatedPartPenalty = 60f;
            score.rankB = 180f;
            score.rankA = 360f;
            score.rankS = 560f;
            score.rankSPlus = 760f;
            EditorUtility.SetDirty(score);

            var catalog = LoadOrCreate<CatReactionCatalogSO>(DataFolder + "/CatReactionCatalog_MVP.asset");
            SetPrivate(catalog, "reactions", CreateMvpReactions());
            EditorUtility.SetDirty(catalog);

            var spriteSet = LoadOrCreate<CatReactionSpriteSetSO>(DataFolder + "/HappyReactionSpriteSet.asset");
            var happyV4Pose = LoadSprite("Assets/_Game/MiniGames/Cat/Art/Sprites/Happy/Live2DPrep/V4/PoseCrops/Happy_v4_idle_lie_full.png");
            var animationFolder = "Assets/_Game/MiniGames/Cat/Art/Sprites/Happy/Generated/V4Animations/Normalized";
            var chinFrames = LoadSpriteArray(animationFolder + "/chin_pet_success", "chin_pet_success", 5);
            var headFrames = LoadSpriteArray(animationFolder + "/head_pet_success", "head_pet_success", 5);
            var backFrames = LoadSpriteArray(animationFolder + "/back_pet_success", "back_pet_success", 5);
            var earFrames = LoadSpriteArray(animationFolder + "/ear_warning", "ear_warning", 5);
            var tailFrames = LoadSpriteArray(animationFolder + "/tail_warning", "tail_warning", 5);
            var bellySuccessFrames = LoadSpriteArray(animationFolder + "/belly_short_success", "belly_short_success", 5);
            var bellyWarningFrames = LoadSpriteArray(animationFolder + "/belly_warning_tremble", "belly_warning_tremble", 6);
            var bellyCounterFrames = LoadSpriteArray(animationFolder + "/belly_counterattack", "belly_counterattack", 6);
            var frontPawFrames = LoadSpriteArray(animationFolder + "/front_paw_touch", "front_paw_touch", 4);
            var backPawFrames = LoadSpriteArray(animationFolder + "/back_paw_twitch", "back_paw_twitch", 4);
            spriteSet.idle = happyV4Pose;
            spriteSet.chinSuccess = FirstOrFallback(chinFrames, happyV4Pose);
            spriteSet.headSuccess = FirstOrFallback(headFrames, happyV4Pose);
            spriteSet.backSuccess = FirstOrFallback(backFrames, happyV4Pose);
            spriteSet.purr = FirstOrFallback(chinFrames, happyV4Pose);
            spriteSet.earWarning = FirstOrFallback(earFrames, happyV4Pose);
            spriteSet.bellySuccess = FirstOrFallback(bellySuccessFrames, happyV4Pose);
            spriteSet.bellyWarning = FirstOrFallback(bellyWarningFrames, spriteSet.bellySuccess);
            spriteSet.bellyCounter = FirstOrFallback(bellyCounterFrames, spriteSet.bellyWarning);
            spriteSet.tailWarning = FirstOrFallback(tailFrames, happyV4Pose);
            spriteSet.frontPawTouch = FirstOrFallback(frontPawFrames, happyV4Pose);
            spriteSet.backPawTwitch = FirstOrFallback(backPawFrames, spriteSet.bellyWarning);
            spriteSet.idleFrames = OneFrame(happyV4Pose);
            spriteSet.chinSuccessFrames = chinFrames;
            spriteSet.headSuccessFrames = headFrames;
            spriteSet.backSuccessFrames = backFrames;
            spriteSet.purrFrames = chinFrames;
            spriteSet.earWarningFrames = earFrames;
            spriteSet.bellySuccessFrames = bellySuccessFrames;
            spriteSet.bellyWarningFrames = bellyWarningFrames;
            spriteSet.bellyCounterFrames = bellyCounterFrames;
            spriteSet.tailWarningFrames = tailFrames;
            spriteSet.frontPawTouchFrames = frontPawFrames;
            spriteSet.backPawTwitchFrames = backPawFrames;
            EditorUtility.SetDirty(spriteSet);

            var manager = UnityEngine.Object.FindAnyObjectByType<CatPettingGameManager>();
            var presenter = UnityEngine.Object.FindAnyObjectByType<CatReactionPresenter>();
            var cameraShake = UnityEngine.Object.FindAnyObjectByType<CatCameraShake>();
            var audioFeedback = UnityEngine.Object.FindAnyObjectByType<CatAudioFeedback>();
            var debugView = UnityEngine.Object.FindAnyObjectByType<CatDebugViewController>();
            var touchFeedback = UnityEngine.Object.FindAnyObjectByType<CatTouchFeedbackView>();
            var progressSource = UnityEngine.Object.FindAnyObjectByType<CatPettingProgressSource>();
            var progressHud = UnityEngine.Object.FindAnyObjectByType<MiniGameProgressHudView>();
            if (manager == null)
            {
                throw new InvalidOperationException("CatPettingGameManager not found in the active scene.");
            }

            if (Camera.main != null && Camera.main.GetComponent<AudioListener>() == null)
            {
                Camera.main.gameObject.AddComponent<AudioListener>();
                EditorUtility.SetDirty(Camera.main.gameObject);
            }

            if (cameraShake == null)
            {
                var shakeObject = new GameObject("CatCameraShake");
                cameraShake = shakeObject.AddComponent<CatCameraShake>();
            }

            if (audioFeedback == null)
            {
                var audioObject = new GameObject("CatAudioFeedback");
                audioFeedback = audioObject.AddComponent<CatAudioFeedback>();
            }

            if (debugView == null)
            {
                var debugObject = new GameObject("CatDebugViewController");
                debugView = debugObject.AddComponent<CatDebugViewController>();
            }

            if (touchFeedback == null)
            {
                var touchFeedbackObject = new GameObject("CatTouchFeedbackView");
                touchFeedback = touchFeedbackObject.AddComponent<CatTouchFeedbackView>();
            }

            if (progressSource == null)
            {
                var progressSourceObject = new GameObject("CatPettingProgressSource");
                progressSource = progressSourceObject.AddComponent<CatPettingProgressSource>();
            }

            if (progressHud == null)
            {
                var progressHudObject = new GameObject("MiniGameProgressHudView");
                progressHud = progressHudObject.AddComponent<MiniGameProgressHudView>();
            }

            var managerObject = new SerializedObject(manager);
            managerObject.FindProperty("inputCamera").objectReferenceValue = Camera.main;
            managerObject.FindProperty("balanceData").objectReferenceValue = balance;
            managerObject.FindProperty("personalityData").objectReferenceValue = personality;
            managerObject.FindProperty("reactionCatalog").objectReferenceValue = catalog;
            managerObject.FindProperty("scoreTuning").objectReferenceValue = score;
            managerObject.FindProperty("reactionPresenter").objectReferenceValue = presenter;
            managerObject.FindProperty("cameraShake").objectReferenceValue = cameraShake;
            managerObject.FindProperty("audioFeedback").objectReferenceValue = audioFeedback;
            managerObject.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(manager);
            EditorUtility.SetDirty(cameraShake);
            EditorUtility.SetDirty(audioFeedback);

            if (presenter != null)
            {
                var presenterObject = new SerializedObject(presenter);
                presenterObject.FindProperty("spriteSet").objectReferenceValue = spriteSet;
                presenterObject.FindProperty("transitionSeconds").floatValue = 0.08f;
                presenterObject.FindProperty("poseEaseSpeed").floatValue = 16f;
                presenterObject.FindProperty("purrBobAmount").floatValue = 0.026f;
                presenterObject.FindProperty("warningShakeAmount").floatValue = 0.045f;
                presenterObject.FindProperty("headRubAmount").floatValue = 0.095f;
                presenterObject.FindProperty("bellyTrembleAmount").floatValue = 0.075f;
                presenterObject.FindProperty("startledJumpAmount").floatValue = 0.14f;
                presenterObject.FindProperty("animationFramesPerSecond").floatValue = 11f;
                presenterObject.FindProperty("entryImpulseSeconds").floatValue = 0.22f;
                presenterObject.FindProperty("relaxedBreathAmount").floatValue = 0.012f;
                presenterObject.FindProperty("counterHoldSeconds").floatValue = 0.85f;
                presenterObject.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(presenter);
            }

            var debugSerialized = new SerializedObject(debugView);
            debugSerialized.FindProperty("gameManager").objectReferenceValue = manager;
            debugSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(debugView);

            var touchFeedbackSerialized = new SerializedObject(touchFeedback);
            touchFeedbackSerialized.FindProperty("gameManager").objectReferenceValue = manager;
            touchFeedbackSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(touchFeedback);

            progressSource.Bind(manager);
            progressHud.Bind(progressSource, Camera.main);
            EditorUtility.SetDirty(progressSource);
            EditorUtility.SetDirty(progressHud);

            var hud = UnityEngine.Object.FindAnyObjectByType<CatPettingHudView>();
            if (hud == null)
            {
                var hudObject = new GameObject("CatPettingHudView");
                hud = hudObject.AddComponent<CatPettingHudView>();
            }

            hud.enabled = false;

            var hudObjectSerialized = new SerializedObject(hud);
            hudObjectSerialized.FindProperty("gameManager").objectReferenceValue = manager;
            hudObjectSerialized.FindProperty("fontSize").intValue = 24;
            hudObjectSerialized.FindProperty("useLegacyHud").boolValue = false;
            hudObjectSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(hud);

            var canvasView = UnityEngine.Object.FindAnyObjectByType<CatPettingCanvasView>();
            if (canvasView == null)
            {
                var canvasObject = new GameObject("CatPettingCanvasView");
                canvasView = canvasObject.AddComponent<CatPettingCanvasView>();
            }

            canvasView.Bind(manager);
            canvasView.Rebuild();
            canvasView.enabled = true;
            EditorUtility.SetDirty(canvasView);
            EnsureEventSystem();

            var handCursor = UnityEngine.Object.FindAnyObjectByType<CatHandCursorView>();
            if (handCursor == null)
            {
                var handCursorObject = new GameObject("CatHandCursorView");
                handCursor = handCursorObject.AddComponent<CatHandCursorView>();
            }

            var handCursorSerialized = new SerializedObject(handCursor);
            handCursorSerialized.FindProperty("gameManager").objectReferenceValue = manager;
            handCursorSerialized.FindProperty("defaultCursor").objectReferenceValue = LoadTexture("Assets/_Game/MiniGames/Cat/Art/Sprites/HandCursor/Extracted/open_hand_default.png");
            handCursorSerialized.FindProperty("pettingCursor").objectReferenceValue = LoadTexture("Assets/_Game/MiniGames/Cat/Art/Sprites/HandCursor/Extracted/petting_hand_pressed.png");
            handCursorSerialized.FindProperty("warningCursor").objectReferenceValue = LoadTexture("Assets/_Game/MiniGames/Cat/Art/Sprites/HandCursor/Extracted/warning_hand_tremble.png");
            handCursorSerialized.FindProperty("bouncedCursor").objectReferenceValue = LoadTexture("Assets/_Game/MiniGames/Cat/Art/Sprites/HandCursor/Extracted/bounced_hand_recoiling.png");
            handCursorSerialized.FindProperty("bonusCursor").objectReferenceValue = LoadTexture("Assets/_Game/MiniGames/Cat/Art/Sprites/HandCursor/Extracted/bonus_hand_sparkle.png");
            handCursorSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(handCursor);

            var purrVfx = UnityEngine.Object.FindAnyObjectByType<CatPurrVfxView>();
            if (purrVfx == null)
            {
                var purrVfxObject = new GameObject("CatPurrVfxView");
                purrVfx = purrVfxObject.AddComponent<CatPurrVfxView>();
            }

            var catObject = GameObject.Find("HappyCat_Prototype");
            ConfigureTouchZones(catObject);

            var purrVfxSerialized = new SerializedObject(purrVfx);
            purrVfxSerialized.FindProperty("gameManager").objectReferenceValue = manager;
            purrVfxSerialized.FindProperty("target").objectReferenceValue = catObject != null ? catObject.transform : null;
            purrVfxSerialized.FindProperty("targetCamera").objectReferenceValue = Camera.main;
            AssignTextureArray(purrVfxSerialized.FindProperty("leftLineFrames"), new[]
            {
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_01.png",
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_05.png",
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_09.png"
            });
            AssignTextureArray(purrVfxSerialized.FindProperty("rightLineFrames"), new[]
            {
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_03.png",
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_07.png",
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_10.png"
            });
            AssignTextureArray(purrVfxSerialized.FindProperty("sparkleFrames"), new[]
            {
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_11.png",
                "Assets/_Game/MiniGames/Cat/Art/Sprites/VFX/Extracted/Purr/purr_vfx_12.png"
            });
            purrVfxSerialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(purrVfx);

            ConfigureCozyBackground();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();

            return "Cat petting MVP data assets and HUD connected.";
        }

        private static CatReactionUnlockDefinition[] CreateMvpReactions()
        {
            return new[]
            {
                Def("first_purr", "첫 골골송", "common", CatReactionUnlockType.FirstPurr, CatBodyPart.None, 0f, CatReactionRewardType.RegisterOnly, "골골..."),
                Def("chin_smile", "턱밑 미소", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.Chin, 3f, CatReactionRewardType.RegisterOnly, "새 반응 발견!"),
                Def("head_nod", "머리 꾸벅", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.Head, 2f, CatReactionRewardType.RegisterOnly, "새 반응 발견!"),
                Def("back_stretch", "등 쭉 펴기", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.Back, 2f, CatReactionRewardType.RegisterOnly, "새 반응 발견!"),
                Def("perfect_grain", "완벽한 결 방향", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.Back, 4f, CatReactionRewardType.Bonus, "새 반응 발견!"),
                Def("belly_allow_06", "배 허락 0.6초", "common", CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Belly, 0f, CatReactionRewardType.Bonus, "새 반응 발견!"),
                Def("belly_ticklish", "간지러운 배", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.Belly, 0.6f, CatReactionRewardType.RegisterOnly, "앗..."),
                Def("belly_kick", "뒷발 팡팡", "common", CatReactionUnlockType.BellyCounter, CatBodyPart.Belly, 2.5f, CatReactionRewardType.ComicFail, "손이 사라졌습니다"),
                Def("ear_twitch", "귀 움찔", "common", CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Ear, 0.2f, CatReactionRewardType.RegisterOnly, "?"),
                Def("tail_flick", "꼬리 휙", "common", CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.Tail, 0.2f, CatReactionRewardType.RegisterOnly, "새 반응 발견!"),
                Def("tail_lookback", "뒤돌아보기", "common", CatReactionUnlockType.TailWarning, CatBodyPart.Tail, 1.0f, CatReactionRewardType.RegisterOnly, "꼬리는 협상 대상이 아닙니다"),
                Def("front_paw_touch", "발 살짝 맡기기", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.FrontPaw, 0.8f, CatReactionRewardType.RegisterOnly, "새 반응 발견!"),
                Def("back_paw_twitch", "발끝 움찔", "common", CatReactionUnlockType.BodyPartShortRelease, CatBodyPart.BackPaw, 0.3f, CatReactionRewardType.RegisterOnly, "앗..."),
                Def("back_paw_ticklish", "간지러운 뒷발", "common", CatReactionUnlockType.BodyPartTime, CatBodyPart.BackPaw, 0.8f, CatReactionRewardType.RegisterOnly, "앗..."),
                Def("happy_welcome", "해피의 환영", "happy", CatReactionUnlockType.FirstPurr, CatBodyPart.None, 0f, CatReactionRewardType.RegisterOnly, "새 반응 발견!")
            };
        }

        private static CatReactionUnlockDefinition Def(
            string id,
            string displayName,
            string catId,
            CatReactionUnlockType type,
            CatBodyPart bodyPart,
            float threshold,
            CatReactionRewardType rewardType,
            string firstUnlockText)
        {
            var definition = new CatReactionUnlockDefinition();
            SetPrivate(definition, "reactionId", id);
            SetPrivate(definition, "displayName", displayName);
            SetPrivate(definition, "catId", catId);
            SetPrivate(definition, "conditionType", type);
            SetPrivate(definition, "bodyPart", bodyPart);
            SetPrivate(definition, "threshold", threshold);
            SetPrivate(definition, "rewardType", rewardType);
            SetPrivate(definition, "firstUnlockText", firstUnlockText);
            return definition;
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void SetPrivate(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.NonPublic | BindingFlags.Instance);
            if (field == null)
            {
                throw new MissingFieldException(target.GetType().FullName, fieldName);
            }

            field.SetValue(target, value);
        }

        private static void ConfigureTouchZones(GameObject catObject)
        {
            if (catObject == null)
            {
                return;
            }

            RemoveExistingTouchZones(catObject);

            SetTouchZone(catObject, "Zone_Body_Cover", CatBodyPart.Back, new Vector3(0.30f, -0.08f, -0.05f), new Vector2(2.65f, 1.16f));
            SetTouchZone(catObject, "Zone_Ear_Left", CatBodyPart.Ear, new Vector3(-1.58f, 1.00f, -0.05f), new Vector2(0.56f, 0.62f));
            SetTouchZone(catObject, "Zone_Ear_Right", CatBodyPart.Ear, new Vector3(-0.82f, 1.00f, -0.05f), new Vector2(0.56f, 0.62f));
            SetTouchZone(catObject, "Zone_Head_Forehead", CatBodyPart.Head, new Vector3(-1.22f, 0.56f, -0.05f), new Vector2(1.20f, 0.66f));
            SetTouchZone(catObject, "Zone_Head_Cheeks", CatBodyPart.Head, new Vector3(-1.28f, 0.16f, -0.05f), new Vector2(1.20f, 0.58f));
            SetTouchZone(catObject, "Zone_Chin", CatBodyPart.Chin, new Vector3(-1.30f, -0.20f, -0.05f), new Vector2(0.92f, 0.38f));
            SetTouchZone(catObject, "Zone_Back_Shoulder", CatBodyPart.Back, new Vector3(-0.30f, 0.28f, -0.05f), new Vector2(0.96f, 0.72f));
            SetTouchZone(catObject, "Zone_Back_Mid", CatBodyPart.Back, new Vector3(0.56f, 0.22f, -0.05f), new Vector2(1.08f, 0.72f));
            SetTouchZone(catObject, "Zone_Back_Rump", CatBodyPart.Back, new Vector3(1.12f, -0.08f, -0.05f), new Vector2(0.78f, 0.68f));
            SetTouchZone(catObject, "Zone_Belly_Chest", CatBodyPart.Belly, new Vector3(-0.34f, -0.54f, -0.05f), new Vector2(1.02f, 0.54f));
            SetTouchZone(catObject, "Zone_Belly_Lower", CatBodyPart.Belly, new Vector3(0.52f, -0.62f, -0.05f), new Vector2(1.08f, 0.48f));
            SetTouchZone(catObject, "Zone_FrontPaw_Left", CatBodyPart.FrontPaw, new Vector3(-1.58f, -0.94f, -0.05f), new Vector2(0.70f, 0.46f));
            SetTouchZone(catObject, "Zone_FrontPaw_Right", CatBodyPart.FrontPaw, new Vector3(-0.98f, -0.94f, -0.05f), new Vector2(0.72f, 0.46f));
            SetTouchZone(catObject, "Zone_BackPaw_Left", CatBodyPart.BackPaw, new Vector3(0.78f, -0.84f, -0.05f), new Vector2(0.64f, 0.50f));
            SetTouchZone(catObject, "Zone_BackPaw_Right", CatBodyPart.BackPaw, new Vector3(1.62f, -0.76f, -0.05f), new Vector2(0.58f, 0.64f));
            SetTouchZone(catObject, "Zone_Tail_Base", CatBodyPart.Tail, new Vector3(1.36f, 0.16f, -0.05f), new Vector2(0.52f, 0.70f));
            SetTouchZone(catObject, "Zone_Tail_Mid", CatBodyPart.Tail, new Vector3(1.76f, 0.66f, -0.05f), new Vector2(0.70f, 0.98f));
            SetTouchZone(catObject, "Zone_Tail_Tip", CatBodyPart.Tail, new Vector3(1.76f, 1.12f, -0.05f), new Vector2(0.74f, 0.58f));
        }

        private static void RemoveExistingTouchZones(GameObject catObject)
        {
            for (var i = catObject.transform.childCount - 1; i >= 0; i--)
            {
                var child = catObject.transform.GetChild(i);
                if (!child.name.StartsWith("Zone_", StringComparison.Ordinal))
                {
                    continue;
                }

                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
        }

        private static void SetTouchZone(GameObject catObject, string zoneName, CatBodyPart bodyPart, Vector3 localPosition, Vector2 size)
        {
            var zoneTransform = catObject.transform.Find(zoneName);
            GameObject zoneObject;
            if (zoneTransform == null)
            {
                zoneObject = new GameObject(zoneName);
                zoneObject.transform.SetParent(catObject.transform, false);
            }
            else
            {
                zoneObject = zoneTransform.gameObject;
            }

            zoneObject.transform.localPosition = localPosition;
            zoneObject.transform.localRotation = Quaternion.identity;
            zoneObject.transform.localScale = Vector3.one;

            var collider = zoneObject.GetComponent<BoxCollider2D>();
            if (collider == null)
            {
                collider = zoneObject.AddComponent<BoxCollider2D>();
            }

            collider.isTrigger = true;
            collider.offset = Vector2.zero;
            collider.size = size;

            var zone = zoneObject.GetComponent<CatBodyPartZone>();
            if (zone == null)
            {
                zone = zoneObject.AddComponent<CatBodyPartZone>();
            }

            SetPrivate(zone, "bodyPart", bodyPart);
            EditorUtility.SetDirty(zoneObject);
            EditorUtility.SetDirty(collider);
            EditorUtility.SetDirty(zone);
        }

        private static Texture2D LoadTexture(string path)
        {
            ConfigureTextureImporter(path);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Sprite[] OneFrame(Sprite sprite)
        {
            return sprite != null ? new[] { sprite } : Array.Empty<Sprite>();
        }

        private static Sprite FirstOrFallback(Sprite[] sprites, Sprite fallback)
        {
            return sprites != null && sprites.Length > 0 && sprites[0] != null ? sprites[0] : fallback;
        }

        private static Sprite[] LoadSpriteArray(string folderPath, string filePrefix, int count)
        {
            var sprites = new Sprite[count];
            for (var i = 0; i < count; i++)
            {
                sprites[i] = LoadSprite(folderPath + "/" + filePrefix + "_" + (i + 1).ToString("00") + ".png");
            }

            return sprites;
        }

        private static Sprite LoadSprite(string path)
        {
            ConfigureSpriteImporter(path);
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void AssignTextureArray(SerializedProperty property, string[] paths)
        {
            property.arraySize = paths.Length;
            for (var i = 0; i < paths.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = LoadTexture(paths[i]);
            }
        }

        private static void ConfigureTextureImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Default;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static void ConfigureSpriteImporter(string path)
        {
            ConfigureSpriteImporter(path, 300f, FilterMode.Bilinear);
        }

        private static void ConfigureSpriteImporter(string path, float pixelsPerUnit, FilterMode filterMode)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = pixelsPerUnit;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = filterMode;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static void ConfigureCozyBackground()
        {
            const string folder = "Assets/_Game/MiniGames/Cat/Art/Backgrounds";
            const string path = folder + "/CatRoom_CozySoftBackground.png";
            EnsureFolder(folder);
            WriteCozyBackgroundPng(path);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            ConfigureSpriteImporter(path, 100f, FilterMode.Bilinear);

            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            var background = GameObject.Find("PixelRoom_Background");
            if (background == null)
            {
                background = new GameObject("PixelRoom_Background");
            }

            var renderer = background.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = background.AddComponent<SpriteRenderer>();
            }

            renderer.sprite = sprite;
            renderer.sortingOrder = -40;
            renderer.color = Color.white;
            background.transform.position = new Vector3(0f, 0f, 2f);
            background.transform.localRotation = Quaternion.identity;
            background.transform.localScale = Vector3.one;
            EditorUtility.SetDirty(background);
            EditorUtility.SetDirty(renderer);
        }

        private static void WriteCozyBackgroundPng(string assetPath)
        {
            const int width = 1280;
            const int height = 720;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];

            for (var y = 0; y < height; y++)
            {
                for (var x = 0; x < width; x++)
                {
                    var t = y / (float)(height - 1);
                    var wall = Color.Lerp(new Color(0.78f, 0.69f, 0.60f), new Color(0.96f, 0.88f, 0.75f), t);
                    var floor = Color.Lerp(new Color(0.66f, 0.48f, 0.34f), new Color(0.82f, 0.62f, 0.44f), t);
                    var color = y < 225 ? floor : wall;

                    if (y < 225)
                    {
                        var plank = ((x / 160) + (y / 70)) % 2 == 0 ? 0.012f : -0.008f;
                        color = Adjust(color, plank);
                    }

                    var vignetteX = Mathf.Abs((x / (float)(width - 1)) - 0.5f);
                    var vignetteY = Mathf.Abs((y / (float)(height - 1)) - 0.48f);
                    var vignette = Mathf.Clamp01((vignetteX * 0.58f + vignetteY * 0.36f) - 0.12f);
                    color = Color.Lerp(color, new Color(0.56f, 0.42f, 0.31f, 1f), vignette * 0.20f);
                    pixels[y * width + x] = color;
                }
            }

            FillRect(pixels, width, height, 0, 222, width, 7, new Color(0.59f, 0.41f, 0.29f, 1f));

            for (var i = 0; i < 9; i++)
            {
                DrawRay(pixels, width, height, 1000, 586 - i * 22, 665, 266 - i * 12, new Color(1f, 0.87f, 0.58f, 0.045f), 22);
            }

            FillEllipse(pixels, width, height, 640, 156, 535, 142, new Color(0.72f, 0.52f, 0.37f, 1f));
            FillEllipse(pixels, width, height, 640, 168, 475, 112, new Color(0.86f, 0.68f, 0.48f, 1f));
            FillEllipse(pixels, width, height, 640, 176, 390, 84, new Color(0.94f, 0.79f, 0.56f, 1f));

            texture.SetPixels(pixels);
            texture.Apply();
            var fullPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), assetPath);
            System.IO.File.WriteAllBytes(fullPath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
        }

        private static Color Adjust(Color color, float amount)
        {
            return new Color(Mathf.Clamp01(color.r + amount), Mathf.Clamp01(color.g + amount), Mathf.Clamp01(color.b + amount), color.a);
        }

        private static void FillRect(Color[] pixels, int width, int height, int x, int y, int rectWidth, int rectHeight, Color color)
        {
            for (var py = Mathf.Max(0, y); py < Mathf.Min(height, y + rectHeight); py++)
            {
                for (var px = Mathf.Max(0, x); px < Mathf.Min(width, x + rectWidth); px++)
                {
                    pixels[py * width + px] = color;
                }
            }
        }

        private static void FillEllipse(Color[] pixels, int width, int height, int cx, int cy, int rx, int ry, Color color)
        {
            for (var y = Mathf.Max(0, cy - ry); y < Mathf.Min(height, cy + ry); y++)
            {
                for (var x = Mathf.Max(0, cx - rx); x < Mathf.Min(width, cx + rx); x++)
                {
                    var dx = (x - cx) / (float)rx;
                    var dy = (y - cy) / (float)ry;
                    if (dx * dx + dy * dy <= 1f)
                    {
                        pixels[y * width + x] = Color.Lerp(pixels[y * width + x], color, color.a);
                    }
                }
            }
        }

        private static void DrawRay(Color[] pixels, int width, int height, int x0, int y0, int x1, int y1, Color color, int thickness)
        {
            var steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (var i = 0; i <= steps; i++)
            {
                var t = i / (float)steps;
                var x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                var y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                FillEllipse(pixels, width, height, x, y, thickness, Mathf.Max(1, thickness / 5), color);
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = System.IO.Path.GetDirectoryName(path);
            var name = System.IO.Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent))
            {
                EnsureFolder(parent.Replace("\\", "/"));
            }

            AssetDatabase.CreateFolder(parent, name);
        }

        private static void EnsureEventSystem()
        {
            var eventSystem = UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem == null)
            {
                var newEventSystemObject = new GameObject("EventSystem");
                eventSystem = newEventSystemObject.AddComponent<UnityEngine.EventSystems.EventSystem>();
            }

            var eventSystemObject = eventSystem.gameObject;
            var standaloneModules = eventSystemObject.GetComponents<UnityEngine.EventSystems.StandaloneInputModule>();
            for (var i = 0; i < standaloneModules.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(standaloneModules[i]);
            }

            var inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModuleType != null)
            {
                if (eventSystemObject.GetComponent(inputSystemModuleType) == null)
                {
                    eventSystemObject.AddComponent(inputSystemModuleType);
                }
            }
            else if (eventSystemObject.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>() == null)
            {
                eventSystemObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            EditorUtility.SetDirty(eventSystemObject);
        }
    }
}
