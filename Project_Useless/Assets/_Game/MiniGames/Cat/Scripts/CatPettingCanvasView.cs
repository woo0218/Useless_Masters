using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatPettingCanvasView : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;

        private Canvas canvas;
        private Font uiFont;
        private GameObject timerPanel;
        private Text timerText;
        private GameObject feedbackPanel;
        private Text feedbackText;
        private GameObject phasePanel;
        private Text phaseTitleText;
        private Text phaseSubText;
        private GameObject resultPanel;
        private Text[] reactionCards;
        private Text titleText;
        private Text rankText;
        private Text factText;
        private Text judgementText;
        private Text adviceText;
        private GameObject notebookPanel;
        private Text notebookProgressText;
        private Text notebookListText;
        private GameObject sPlusPopup;
        private GameObject settingsPanel;
        private GameObject exitPopup;
        private Button retryButton;
        private Button notebookButton;
        private Button topNotebookButton;
        private Button topSettingsButton;
        private Button topExitButton;
        private Button soundToggleButton;
        private Text soundToggleText;
        private bool built;
        private bool sPlusPopupAcknowledged;
        private bool settingsOpen;
        private bool exitPopupOpen;
        private bool soundEnabled = true;
        private static Sprite panelSprite;
        private static Sprite buttonSprite;
        private static Sprite reactionBubbleSprite;

        private readonly List<string> notebookLines = new List<string>();

        public void Bind(CatPettingGameManager manager)
        {
            gameManager = manager;
            BuildIfNeeded();
        }

        public void Rebuild()
        {
            built = false;
            BuildIfNeeded();
        }

        public void RefreshNow()
        {
            if (gameManager == null)
            {
                return;
            }

            BuildIfNeeded();
            UpdatePlayHud();
            UpdatePhasePanel();
            UpdateResultPanel();
        }

        private void Awake()
        {
            BuildIfNeeded();
        }

        private void OnEnable()
        {
            BuildIfNeeded();
        }

        private void Update()
        {
            if (gameManager == null)
            {
                return;
            }

            BuildIfNeeded();
            UpdatePlayHud();
            UpdatePhasePanel();
            UpdateResultPanel();
        }

        private void BuildIfNeeded()
        {
            if (built && canvas != null)
            {
                return;
            }

            built = true;
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            EnsureUiSprites();
            ClearGeneratedChildren();

            canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = Camera.main;
            canvas.planeDistance = 1f;
            canvas.sortingOrder = 30;

            if (GetComponent<CanvasScaler>() == null)
            {
                var scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280f, 720f);
                scaler.matchWidthOrHeight = 0.5f;
            }

            if (GetComponent<GraphicRaycaster>() == null)
            {
                gameObject.AddComponent<GraphicRaycaster>();
            }

            timerPanel = CreatePanel("TimerPanel", transform, 0f, 312f, 112f, 46f, new Color(1f, 0.94f, 0.82f, 0.86f), true);
            timerText = CreateText("Timer", timerPanel.transform, 0, 0f, 96f, 38f, 30, TextAnchor.MiddleCenter, FontStyle.Bold);
            feedbackPanel = CreatePanel("ReactionBubble", transform, 0f, -248f, 190f, 46f, new Color(1f, 0.94f, 0.82f, 0.84f), true);
            feedbackText = CreateText("ReactionText", feedbackPanel.transform, 0, 0f, 160f, 34f, 22, TextAnchor.MiddleCenter, FontStyle.Bold);

            BuildTopButtons();
            BuildPhasePanel();
            BuildResultPanel();
            BuildNotebookPanel();
            BuildSettingsPanel();
            BuildExitPopup();
            BuildSPlusPopup();
        }

        private void ClearGeneratedChildren()
        {
            for (var i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }
        }

        private void BuildPhasePanel()
        {
            phasePanel = CreatePanel("PhasePanel", transform, 0f, 0f, 500f, 120f, new Color(1f, 0.94f, 0.82f, 0.90f), true);
            phaseTitleText = CreateText("Title", phasePanel.transform, 0f, 16f, 450f, 44f, 30, TextAnchor.MiddleCenter, FontStyle.Bold);
            phaseSubText = CreateText("Sub", phasePanel.transform, 0f, -30f, 450f, 34f, 18, TextAnchor.MiddleCenter, FontStyle.Normal);
        }

        private void BuildResultPanel()
        {
            resultPanel = CreatePanel("ResultPanel", transform, 0f, 0f, 760f, 560f, new Color(1f, 0.96f, 0.88f, 0.97f), true);

            CreateText("ReactionLabel", resultPanel.transform, -310f, 238f, 150f, 26f, 18, TextAnchor.MiddleLeft, FontStyle.Bold).text = "새 반응";
            reactionCards = new Text[3];
            for (var i = 0; i < reactionCards.Length; i++)
            {
                var card = CreatePanel("ReactionCard_" + i, resultPanel.transform, -230f + i * 230f, 196f, 210f, 58f, new Color(1f, 0.88f, 0.62f, 0.92f), true);
                reactionCards[i] = CreateText("Text", card.transform, 0f, 0f, 190f, 44f, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            }

            titleText = CreateText("Title", resultPanel.transform, 0f, 128f, 660f, 42f, 30, TextAnchor.MiddleCenter, FontStyle.Bold);
            var rankPanel = CreatePanel("RankPanel", resultPanel.transform, 0f, 78f, 150f, 52f, new Color(0.95f, 0.67f, 0.36f, 0.95f), true);
            rankText = CreateText("Rank", rankPanel.transform, 0f, 0f, 140f, 44f, 36, TextAnchor.MiddleCenter, FontStyle.Bold);
            factText = CreateResultLine("Record", "이번 판", 18f);
            judgementText = CreateResultLine("Judgement", "평가", -58f);
            adviceText = CreateResultLine("Advice", "다음엔", -134f);

            retryButton = CreateButton("RetryButton", resultPanel.transform, -180f, -238f, 150f, 44f, "다시 하기");
            retryButton.onClick.AddListener(OnRetryClicked);
            notebookButton = CreateButton("NotebookButton", resultPanel.transform, 0f, -238f, 150f, 44f, "집사 노트");
            notebookButton.onClick.AddListener(ToggleNotebook);
            var selectButton = CreateButton("CatSelectButton", resultPanel.transform, 180f, -238f, 150f, 44f, "다른 고양이");
            selectButton.interactable = false;
            resultPanel.SetActive(false);
        }

        private void BuildTopButtons()
        {
            topNotebookButton = CreateButton("TopNotebookButton", transform, 0f, 0f, 72f, 38f, "노트");
            AnchorTopRight(topNotebookButton.gameObject, 178f, 30f);
            topNotebookButton.onClick.AddListener(ToggleNotebookFromTop);
            topSettingsButton = CreateButton("TopSettingsButton", transform, 0f, 0f, 72f, 38f, "설정");
            AnchorTopRight(topSettingsButton.gameObject, 100f, 30f);
            topSettingsButton.onClick.AddListener(OpenSettings);
            topExitButton = CreateButton("TopExitButton", transform, 0f, 0f, 72f, 38f, "종료");
            AnchorTopRight(topExitButton.gameObject, 22f, 30f);
            topExitButton.onClick.AddListener(OpenExitPopup);
        }

        private Text CreateResultLine(string name, string label, float y)
        {
            CreateText(name + "Label", resultPanel.transform, -286f, y + 16f, 90f, 24f, 16, TextAnchor.MiddleLeft, FontStyle.Bold).text = label;
            return CreateText(name + "Body", resultPanel.transform, 66f, y, 560f, 54f, 20, TextAnchor.UpperLeft, FontStyle.Normal);
        }

        private void BuildNotebookPanel()
        {
            notebookPanel = CreatePanel("NotebookPanel", transform, 0f, -6f, 540f, 300f, new Color(1f, 0.95f, 0.84f, 0.98f), true);
            CreateText("Title", notebookPanel.transform, 0f, 92f, 450f, 34f, 24, TextAnchor.MiddleCenter, FontStyle.Bold).text = "집사 노트";
            notebookProgressText = CreateText("Progress", notebookPanel.transform, 0f, 54f, 450f, 26f, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            notebookListText = CreateText("List", notebookPanel.transform, 0f, -34f, 450f, 148f, 17, TextAnchor.UpperLeft, FontStyle.Normal);
            var closeButton = CreateButton("CloseButton", notebookPanel.transform, 0f, -122f, 118f, 38f, "닫기");
            closeButton.onClick.AddListener(CloseNotebook);
            notebookPanel.SetActive(false);
        }

        private void BuildSettingsPanel()
        {
            settingsPanel = CreatePanel("SettingsPanel", transform, 0f, 0f, 430f, 300f, new Color(1f, 0.95f, 0.84f, 0.98f), true);
            CreateText("Title", settingsPanel.transform, 0f, 104f, 360f, 38f, 27, TextAnchor.MiddleCenter, FontStyle.Bold).text = "잠깐 멈춤";
            CreateText("Sub", settingsPanel.transform, 0f, 70f, 360f, 28f, 17, TextAnchor.MiddleCenter, FontStyle.Normal).text = "고양이는 기다리는 중";
            var continueButton = CreateButton("ContinueButton", settingsPanel.transform, -112f, 22f, 132f, 42f, "계속하기");
            continueButton.onClick.AddListener(CloseSettings);
            var restartButton = CreateButton("RestartButton", settingsPanel.transform, 112f, 22f, 132f, 42f, "처음부터");
            restartButton.onClick.AddListener(RestartFromSettings);
            soundToggleButton = CreateButton("SoundToggleButton", settingsPanel.transform, 0f, -34f, 190f, 40f, "소리 끄기");
            soundToggleButton.onClick.AddListener(ToggleSound);
            soundToggleText = soundToggleButton.GetComponentInChildren<Text>();
            var exitButton = CreateButton("ExitButton", settingsPanel.transform, 0f, -94f, 190f, 40f, "그만하기");
            exitButton.onClick.AddListener(OpenExitPopup);
            settingsPanel.SetActive(false);
        }

        private void BuildExitPopup()
        {
            exitPopup = CreatePanel("ExitPopup", transform, 0f, 0f, 440f, 210f, new Color(1f, 0.95f, 0.84f, 0.99f), true);
            CreateText("Title", exitPopup.transform, 0f, 52f, 360f, 34f, 26, TextAnchor.MiddleCenter, FontStyle.Bold).text = "그만 쓰다듬을까요?";
            CreateText("Body", exitPopup.transform, 0f, 10f, 360f, 40f, 18, TextAnchor.MiddleCenter, FontStyle.Normal).text = "지금 판은 결과에 남지 않습니다.";
            var keepButton = CreateButton("KeepButton", exitPopup.transform, -92f, -62f, 132f, 40f, "돌아가기");
            keepButton.onClick.AddListener(CloseExitPopup);
            var leaveButton = CreateButton("LeaveButton", exitPopup.transform, 92f, -62f, 132f, 40f, "끝내기");
            leaveButton.onClick.AddListener(ExitSession);
            exitPopup.SetActive(false);
        }

        private void BuildSPlusPopup()
        {
            sPlusPopup = CreatePanel("SPlusPopup", transform, 0f, 0f, 560f, 210f, new Color(1f, 0.95f, 0.82f, 0.98f), true);
            CreateText("Title", sPlusPopup.transform, 0f, 52f, 480f, 42f, 30, TextAnchor.MiddleCenter, FontStyle.Bold).text = "S+가 열렸습니다";
            CreateText("Body", sPlusPopup.transform, 0f, 8f, 480f, 50f, 20, TextAnchor.MiddleCenter, FontStyle.Normal).text = "해피가 손길을 기억했어요.\n다음 판부터 최고 랭크를 노릴 수 있습니다.";
            var confirmButton = CreateButton("ConfirmButton", sPlusPopup.transform, 0f, -64f, 140f, 38f, "확인");
            confirmButton.onClick.AddListener(() => sPlusPopupAcknowledged = true);
            sPlusPopup.SetActive(false);
        }

        private void UpdatePlayHud()
        {
            var hasResult = gameManager.HasResult;
            timerPanel.SetActive(!hasResult);
            var showReactionBubble = !hasResult &&
                                     gameManager.SessionPhase != CatSessionPhase.Playing &&
                                     !settingsOpen &&
                                     !exitPopupOpen &&
                                     !notebookPanel.activeSelf &&
                                     !string.IsNullOrEmpty(gameManager.FeedbackText);
            feedbackPanel.SetActive(showReactionBubble);
            topNotebookButton.gameObject.SetActive(!hasResult);
            topSettingsButton.gameObject.SetActive(!hasResult);
            topExitButton.gameObject.SetActive(!hasResult);
            if (!hasResult)
            {
                timerText.text = Mathf.CeilToInt(gameManager.TimeRemaining).ToString();
                feedbackText.text = ToReactionBubbleText(gameManager.FeedbackText);
                var pulse = 1f + Mathf.Sin(Time.unscaledTime * 18f) * 0.025f;
                feedbackPanel.transform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void UpdatePhasePanel()
        {
            var show = !gameManager.HasResult &&
                       gameManager.SessionPhase != CatSessionPhase.Playing &&
                       gameManager.SessionPhase != CatSessionPhase.Result;
            phasePanel.SetActive(show);
            if (!show)
            {
                return;
            }

            phaseTitleText.text = gameManager.PhaseMessage;
            phaseSubText.text = gameManager.SessionPhase == CatSessionPhase.Intro ? "표정, 귀, 꼬리를 보고 천천히" : "곧 시작";
        }

        private void UpdateResultPanel()
        {
            resultPanel.SetActive(gameManager.HasResult);
            if (!gameManager.HasResult)
            {
                if (!settingsOpen && !exitPopupOpen)
                {
                    notebookPanel.SetActive(false);
                }

                sPlusPopup.SetActive(false);
                return;
            }

            var result = gameManager.Result;
            for (var i = 0; i < reactionCards.Length; i++)
            {
                reactionCards[i].text = i < result.newlyUnlockedReactionNames.Count ? result.newlyUnlockedReactionNames[i] : "미발견";
            }

            titleText.text = result.title;
            rankText.text = result.rank == CatRank.SPlus ? "S+" : result.rank.ToString();
            factText.text = result.fact;
            judgementText.text = result.judgement;
            adviceText.text = result.advice;
            sPlusPopup.SetActive(result.sPlusWasLocked && !sPlusPopupAcknowledged);
            UpdateNotebook();
        }

        private void OnRetryClicked()
        {
            sPlusPopupAcknowledged = false;
            settingsOpen = false;
            exitPopupOpen = false;
            Time.timeScale = 1f;
            notebookPanel.SetActive(false);
            settingsPanel.SetActive(false);
            exitPopup.SetActive(false);
            gameManager.RestartSession();
        }

        private void ToggleNotebook()
        {
            notebookPanel.SetActive(!notebookPanel.activeSelf);
            UpdateNotebook();
        }

        private void ToggleNotebookFromTop()
        {
            if (settingsOpen || exitPopupOpen)
            {
                return;
            }

            ToggleNotebook();
        }

        private void CloseNotebook()
        {
            notebookPanel.SetActive(false);
        }

        private void OpenSettings()
        {
            settingsOpen = true;
            settingsPanel.SetActive(true);
            notebookPanel.SetActive(false);
            Time.timeScale = 0f;
        }

        private void CloseSettings()
        {
            settingsOpen = false;
            settingsPanel.SetActive(false);
            if (!exitPopupOpen)
            {
                Time.timeScale = 1f;
            }
        }

        private void RestartFromSettings()
        {
            settingsOpen = false;
            exitPopupOpen = false;
            Time.timeScale = 1f;
            settingsPanel.SetActive(false);
            exitPopup.SetActive(false);
            notebookPanel.SetActive(false);
            gameManager.RestartSession();
        }

        private void ToggleSound()
        {
            soundEnabled = !soundEnabled;
            AudioListener.volume = soundEnabled ? 1f : 0f;
            if (soundToggleText != null)
            {
                soundToggleText.text = soundEnabled ? "소리 끄기" : "소리 켜기";
            }
        }

        private void OpenExitPopup()
        {
            exitPopupOpen = true;
            exitPopup.SetActive(true);
            settingsPanel.SetActive(false);
            notebookPanel.SetActive(false);
            Time.timeScale = 0f;
        }

        private void CloseExitPopup()
        {
            exitPopupOpen = false;
            exitPopup.SetActive(false);
            if (settingsOpen)
            {
                settingsPanel.SetActive(true);
                return;
            }

            Time.timeScale = 1f;
        }

        private void ExitSession()
        {
            settingsOpen = false;
            exitPopupOpen = false;
            Time.timeScale = 1f;
            settingsPanel.SetActive(false);
            exitPopup.SetActive(false);
            notebookPanel.SetActive(false);
            gameManager.RestartSession();
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }

        private void UpdateNotebook()
        {
            if (!notebookPanel.activeSelf)
            {
                return;
            }

            var catalog = gameManager.ReactionCatalog;
            if (catalog == null || catalog.Reactions == null)
            {
                notebookProgressText.text = "0 / 0";
                notebookListText.text = "아직 기록된 반응이 없습니다.";
                return;
            }

            var total = 0;
            var unlocked = 0;
            notebookLines.Clear();
            for (var i = 0; i < catalog.Reactions.Length; i++)
            {
                var reaction = catalog.Reactions[i];
                if (reaction == null || !reaction.AppliesTo(gameManager.CatId))
                {
                    continue;
                }

                total++;
                var isUnlocked = gameManager.IsReactionUnlocked(reaction.ReactionId);
                if (isUnlocked)
                {
                    unlocked++;
                }

                notebookLines.Add(isUnlocked ? reaction.DisplayName : "???");
            }

            notebookProgressText.text = unlocked + " / " + total;
            notebookListText.text = string.Join("\n", notebookLines);
        }

        private GameObject CreatePanel(string name, Transform parent, float x, float y, float width, float height, Color color, bool decorated = false)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = (RectTransform)panel.transform;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            var image = panel.GetComponent<Image>();
            image.color = color;
            image.sprite = name == "ReactionBubble" ? reactionBubbleSprite : decorated ? panelSprite : null;
            image.type = decorated && panelSprite != null ? Image.Type.Sliced : Image.Type.Simple;
            if (decorated)
            {
                var shadow = panel.AddComponent<Shadow>();
                shadow.effectColor = new Color(0.22f, 0.13f, 0.06f, 0.22f);
                shadow.effectDistance = new Vector2(0f, -4f);
                var outline = panel.AddComponent<Outline>();
                outline.effectColor = new Color(0.55f, 0.34f, 0.16f, 0.28f);
                outline.effectDistance = new Vector2(1.5f, -1.5f);
            }
            return panel;
        }

        private Text CreateText(string name, Transform parent, float x, float y, float width, float height, int fontSize, TextAnchor alignment, FontStyle fontStyle)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            var rect = (RectTransform)textObject.transform;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, y);
            var text = textObject.GetComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.fontStyle = fontStyle;
            text.color = new Color(0.18f, 0.11f, 0.06f);
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }

        private Button CreateButton(string name, Transform parent, float x, float y, float width, float height, string label)
        {
            var buttonObject = CreatePanel(name, parent, x, y, width, height, Color.white, true);
            var image = buttonObject.GetComponent<Image>();
            image.sprite = buttonSprite;
            image.type = Image.Type.Sliced;
            var button = buttonObject.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = new Color(0.98f, 0.78f, 0.48f, 1f);
            colors.highlightedColor = new Color(1f, 0.86f, 0.61f, 1f);
            colors.pressedColor = new Color(0.86f, 0.57f, 0.34f, 1f);
            colors.disabledColor = new Color(0.66f, 0.58f, 0.48f, 0.72f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            button.transition = Selectable.Transition.ColorTint;
            buttonObject.AddComponent<CatUiPressScale>();
            var labelText = CreateText("Label", buttonObject.transform, 0f, 0f, width - 18f, height - 8f, 18, TextAnchor.MiddleCenter, FontStyle.Bold);
            labelText.text = label;
            return button;
        }

        private static void EnsureUiSprites()
        {
            if (panelSprite != null && buttonSprite != null && reactionBubbleSprite != null)
            {
                return;
            }

            panelSprite = CreateRoundedSprite("CatUiPanel", 64, 18, new Color(1f, 0.95f, 0.82f, 1f), new Color(0.76f, 0.56f, 0.34f, 1f));
            buttonSprite = CreateRoundedSprite("CatUiButton", 64, 16, new Color(0.98f, 0.78f, 0.48f, 1f), new Color(0.58f, 0.35f, 0.20f, 1f));
            reactionBubbleSprite = CreateRoundedSprite("CatUiBubble", 64, 18, new Color(1f, 0.96f, 0.84f, 1f), new Color(0.70f, 0.52f, 0.32f, 1f));
        }

        private static Sprite CreateRoundedSprite(string name, int size, int radius, Color fill, Color edge)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = name + "Texture",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            var pixels = new Color[size * size];
            for (var y = 0; y < size; y++)
            {
                for (var x = 0; x < size; x++)
                {
                    var alpha = RoundedAlpha(x, y, size, radius);
                    if (alpha <= 0f)
                    {
                        pixels[y * size + x] = Color.clear;
                        continue;
                    }

                    var vertical = y / (float)(size - 1);
                    var color = Color.Lerp(fill * 0.88f, fill * 1.08f, vertical);
                    if (x < 3 || y < 3 || x >= size - 3 || y >= size - 3)
                    {
                        color = Color.Lerp(color, edge, 0.45f);
                    }

                    if (y > size - 9)
                    {
                        color = Color.Lerp(color, Color.white, 0.18f);
                    }

                    color.a = alpha;
                    pixels[y * size + x] = color;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        private static float RoundedAlpha(int x, int y, int size, int radius)
        {
            var left = radius;
            var right = size - radius - 1;
            var bottom = radius;
            var top = size - radius - 1;
            var cx = x < left ? left : x > right ? right : x;
            var cy = y < bottom ? bottom : y > top ? top : y;
            var distance = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
            return distance <= radius ? 1f : 0f;
        }

        private static void AnchorTopRight(GameObject target, float rightOffset, float topOffset)
        {
            var rect = (RectTransform)target.transform;
            rect.anchorMin = Vector2.one;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(1f, 0.5f);
            rect.anchoredPosition = new Vector2(-rightOffset, -topOffset);
        }

        private static string ToReactionBubbleText(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return string.Empty;
            }

            switch (source)
            {
                case "GO":
                    return "시작!";
                case "?":
                    return "먀?";
                case "휙":
                    return "휙!";
                case "앗...":
                    return "앗!";
                case "새 반응 발견!":
                    return "반짝!";
                case "손이 사라졌습니다":
                    return "팡!";
                case "천천히 깜빡":
                    return "냥...";
                case "살짝...":
                    return "톡";
                default:
                    return source.Length > 6 ? "냥?" : source;
            }
        }
    }
}
