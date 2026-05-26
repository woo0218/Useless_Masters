using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatPettingHudView : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;
        [SerializeField] private int fontSize = 24;
        [SerializeField] private bool useLegacyHud;

        private GUIStyle timerStyle;
        private GUIStyle feedbackStyle;
        private GUIStyle resultTitleStyle;
        private GUIStyle resultBodyStyle;
        private GUIStyle resultCaptionStyle;
        private GUIStyle rankBadgeStyle;
        private GUIStyle reactionCardStyle;
        private GUIStyle notebookBodyStyle;
        private GUIStyle buttonStyle;
        private bool showNotebook;
        private bool sPlusPopupAcknowledged;
        private Vector2 notebookScroll;

        private void OnGUI()
        {
            if (!useLegacyHud)
            {
                return;
            }

            EnsureStyles();

            if (gameManager == null)
            {
                return;
            }

            if (gameManager.HasResult)
            {
                DrawResult(gameManager.Result);
                return;
            }

            showNotebook = false;
            DrawPlayHud();
            DrawPhaseOverlay();
        }

        private void DrawPlayHud()
        {
            var timerRect = new Rect(0f, 18f, Screen.width, 42f);
            GUI.Label(timerRect, Mathf.CeilToInt(gameManager.TimeRemaining).ToString(), timerStyle);

            var feedback = gameManager.FeedbackText;
            if (!string.IsNullOrEmpty(feedback))
            {
                var feedbackRect = new Rect(0f, Screen.height - 78f, Screen.width, 48f);
                GUI.Label(feedbackRect, feedback, feedbackStyle);
            }
        }

        private void DrawPhaseOverlay()
        {
            if (gameManager.SessionPhase == CatSessionPhase.Playing || gameManager.SessionPhase == CatSessionPhase.Result)
            {
                return;
            }

            var text = gameManager.PhaseMessage;
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            var overlayRect = new Rect(0f, Screen.height * 0.36f, Screen.width, 96f);
            var previous = GUI.color;
            GUI.color = new Color(1f, 0.96f, 0.84f, 0.82f);
            GUI.Box(new Rect(Screen.width * 0.5f - 220f, overlayRect.y + 10f, 440f, 76f), GUIContent.none);
            GUI.color = previous;
            GUI.Label(overlayRect, text, gameManager.SessionPhase == CatSessionPhase.Countdown ? resultTitleStyle : feedbackStyle);

            if (gameManager.SessionPhase == CatSessionPhase.Intro)
            {
                GUI.Label(new Rect(0f, overlayRect.y + 54f, Screen.width, 34f), "귀와 꼬리 움직임을 보세요", resultCaptionStyle);
            }
        }

        private void DrawResult(CatSessionResult result)
        {
            var panelWidth = Mathf.Min(760f, Screen.width - 48f);
            var panelHeight = Mathf.Min(560f, Screen.height - 48f);
            var panelRect = new Rect((Screen.width - panelWidth) * 0.5f, (Screen.height - panelHeight) * 0.5f, panelWidth, panelHeight);

            GUI.Box(panelRect, GUIContent.none);

            var y = panelRect.y + 24f;
            DrawReactionSummary(panelRect, result, ref y);

            GUI.Label(new Rect(panelRect.x + 24f, y, panelRect.width - 48f, 42f), result.title, resultTitleStyle);
            y += 48f;

            var rankRect = new Rect(panelRect.center.x - 72f, y, 144f, 44f);
            GUI.Label(rankRect, FormatRank(result.rank), rankBadgeStyle);
            y += 56f;

            DrawResultLine(panelRect, ref y, "기록", result.fact);
            DrawResultLine(panelRect, ref y, "평가", result.judgement);
            DrawResultLine(panelRect, ref y, "힌트", result.advice);

            var buttonY = panelRect.yMax - 64f;
            var retryRect = new Rect(panelRect.center.x - 250f, buttonY, 150f, 44f);
            var noteRect = new Rect(panelRect.center.x - 75f, buttonY, 150f, 44f);
            var selectRect = new Rect(panelRect.center.x + 100f, buttonY, 150f, 44f);

            if (GUI.Button(retryRect, "다시하기", buttonStyle))
            {
                showNotebook = false;
                sPlusPopupAcknowledged = false;
                gameManager.RestartSession();
            }

            if (GUI.Button(noteRect, "집사 노트", buttonStyle))
            {
                showNotebook = !showNotebook;
            }

            GUI.enabled = false;
            GUI.Button(selectRect, "고양이 선택", buttonStyle);
            GUI.enabled = true;

            if (showNotebook)
            {
                DrawNotebook(panelRect);
            }

            if (result.sPlusWasLocked && !sPlusPopupAcknowledged)
            {
                DrawSPlusUnlockPopup(panelRect);
            }
        }

        private void DrawReactionSummary(Rect panelRect, CatSessionResult result, ref float y)
        {
            GUI.Label(new Rect(panelRect.x + 24f, y, panelRect.width - 48f, 28f), "새 반응", resultCaptionStyle);
            y += 32f;

            var cardCount = Mathf.Clamp(result.newlyUnlockedReactionNames.Count, 0, 3);
            var cardWidth = (panelRect.width - 72f) / 3f;
            for (var i = 0; i < 3; i++)
            {
                var cardRect = new Rect(panelRect.x + 24f + i * (cardWidth + 12f), y, cardWidth, 46f);
                var text = i < cardCount ? result.newlyUnlockedReactionNames[i] : "발견 대기";
                GUI.Box(cardRect, text, reactionCardStyle);
            }

            if (result.newlyUnlockedReactionNames.Count > 3)
            {
                GUI.Label(new Rect(panelRect.x + 24f, y + 50f, panelRect.width - 48f, 24f), "+" + (result.newlyUnlockedReactionNames.Count - 3) + "개 더 발견", resultCaptionStyle);
            }

            y += result.newlyUnlockedReactionNames.Count > 3 ? 82f : 64f;
        }

        private void DrawResultLine(Rect panelRect, ref float y, string label, string body)
        {
            GUI.Label(new Rect(panelRect.x + 48f, y, 120f, 26f), label, resultCaptionStyle);
            GUI.Label(new Rect(panelRect.x + 160f, y, panelRect.width - 208f, 54f), body, resultBodyStyle);
            y += 60f;
        }

        private void DrawSPlusUnlockPopup(Rect panelRect)
        {
            var previousColor = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.35f);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previousColor;

            var popupRect = new Rect(panelRect.center.x - 250f, panelRect.center.y - 90f, 500f, 180f);
            GUI.Box(popupRect, GUIContent.none);
            GUI.Label(new Rect(popupRect.x + 24f, popupRect.y + 28f, popupRect.width - 48f, 40f), "S+ 랭크 도전 가능!", resultTitleStyle);
            GUI.Label(new Rect(popupRect.x + 34f, popupRect.y + 76f, popupRect.width - 68f, 46f), "다음 플레이부터 최고 랭크에 도전할 수 있습니다.", resultBodyStyle);

            if (GUI.Button(new Rect(popupRect.center.x - 70f, popupRect.yMax - 52f, 140f, 36f), "확인", buttonStyle))
            {
                sPlusPopupAcknowledged = true;
            }
        }

        private void DrawNotebook(Rect panelRect)
        {
            var noteWidth = Mathf.Min(520f, panelRect.width - 64f);
            var noteHeight = 220f;
            var noteRect = new Rect(panelRect.center.x - noteWidth * 0.5f, panelRect.yMax - noteHeight - 84f, noteWidth, noteHeight);

            GUI.Box(noteRect, GUIContent.none);
            GUI.Label(new Rect(noteRect.x + 16f, noteRect.y + 14f, noteRect.width - 32f, 32f), "집사 노트", resultTitleStyle);

            var catalog = gameManager.ReactionCatalog;
            if (catalog == null || catalog.Reactions == null)
            {
                GUI.Label(new Rect(noteRect.x + 18f, noteRect.y + 56f, noteRect.width - 36f, noteRect.height - 70f), "아직 등록된 반응 목록이 없습니다.", resultBodyStyle);
                return;
            }

            var total = 0;
            var unlocked = 0;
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

            GUI.Label(new Rect(noteRect.x + 18f, noteRect.y + 48f, noteRect.width - 36f, 28f), unlocked + " / " + total, resultBodyStyle);

            var viewRect = new Rect(noteRect.x + 18f, noteRect.y + 82f, noteRect.width - 36f, noteRect.height - 98f);
            var contentRect = new Rect(0f, 0f, viewRect.width - 20f, Mathf.Max(viewRect.height, total * 28f));
            notebookScroll = GUI.BeginScrollView(viewRect, notebookScroll, contentRect);

            var y = 0f;
            for (var i = 0; i < catalog.Reactions.Length; i++)
            {
                var reaction = catalog.Reactions[i];
                if (reaction == null || !reaction.AppliesTo(gameManager.CatId))
                {
                    continue;
                }

                var isUnlocked = gameManager.IsReactionUnlocked(reaction.ReactionId);
                GUI.Label(new Rect(0f, y, contentRect.width, 26f), isUnlocked ? reaction.DisplayName : "???", notebookBodyStyle);
                y += 28f;
            }

            GUI.EndScrollView();
        }

        private void EnsureStyles()
        {
            if (timerStyle != null)
            {
                return;
            }

            BuildStyles();
        }

        private void BuildStyles()
        {
            timerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize + 8,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            feedbackStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            resultTitleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize + 4,
                wordWrap = true,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            resultBodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontSize = fontSize - 2,
                wordWrap = true,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            resultCaptionStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = fontSize - 7,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.45f, 0.27f, 0.12f) }
            };

            rankBadgeStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize + 10,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.22f, 0.11f, 0.05f) }
            };

            reactionCardStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize - 4,
                wordWrap = true,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            notebookBodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontSize = fontSize - 4,
                wordWrap = false,
                normal = { textColor = new Color(0.18f, 0.12f, 0.08f) }
            };

            buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = fontSize - 2
            };
        }

        private static string FormatRank(CatRank rank)
        {
            return rank == CatRank.SPlus ? "S+" : rank.ToString();
        }
    }
}
