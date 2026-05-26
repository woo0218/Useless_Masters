using UnityEngine;
using UnityEngine.UI;

namespace UselessMasters.Common
{
    public sealed class MiniGameProgressHudView : MonoBehaviour
    {
        [SerializeField] private MonoBehaviour progressSourceBehaviour;
        [SerializeField] private Camera targetCamera;

        private IMiniGameProgressSource progressSource;
        private Canvas canvas;
        private Font uiFont;
        private GameObject rootPanel;
        private Image sessionFill;
        private Image masteryFill;
        private Text sessionText;
        private Text masteryText;
        private Text statusText;
        private bool built;

        public void Bind(MonoBehaviour source, Camera camera)
        {
            progressSourceBehaviour = source;
            targetCamera = camera;
            progressSource = source as IMiniGameProgressSource;
            Rebuild();
        }

        public void Rebuild()
        {
            built = false;
            BuildIfNeeded();
        }

        private void Awake()
        {
            BuildIfNeeded();
        }

        private void Update()
        {
            if (progressSource == null)
            {
                progressSource = progressSourceBehaviour as IMiniGameProgressSource;
            }

            BuildIfNeeded();
            Refresh();
        }

        private void BuildIfNeeded()
        {
            if (built && canvas != null)
            {
                return;
            }

            built = true;
            uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ClearGeneratedChildren();
            canvas = GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
            }

            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = targetCamera != null ? targetCamera : Camera.main;
            canvas.planeDistance = 1f;
            canvas.sortingOrder = 28;

            var scaler = GetComponent<CanvasScaler>();
            if (scaler == null)
            {
                scaler = gameObject.AddComponent<CanvasScaler>();
            }

            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            if (GetComponent<GraphicRaycaster>() == null)
            {
                gameObject.AddComponent<GraphicRaycaster>();
            }

            rootPanel = CreatePanel("ProgressRoot", transform, 18f, -24f, 250f, 92f, new Color(1f, 0.92f, 0.72f, 0.72f));
            AnchorTopLeft(rootPanel);
            statusText = CreateText("Status", rootPanel.transform, 0f, 26f, 218f, 22f, 15, TextAnchor.MiddleLeft, FontStyle.Bold);
            sessionText = CreateText("SessionLabel", rootPanel.transform, 0f, 4f, 218f, 20f, 13, TextAnchor.MiddleLeft, FontStyle.Normal);
            masteryText = CreateText("MasteryLabel", rootPanel.transform, 0f, -32f, 218f, 20f, 13, TextAnchor.MiddleLeft, FontStyle.Normal);
            sessionFill = CreateBar("SessionBar", rootPanel.transform, 0f, -14f);
            masteryFill = CreateBar("MasteryBar", rootPanel.transform, 0f, -50f);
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

        private void Refresh()
        {
            if (progressSource == null)
            {
                rootPanel.SetActive(false);
                return;
            }

            var snapshot = progressSource.GetProgressSnapshot();
            rootPanel.SetActive(snapshot.IsVisible);
            if (!snapshot.IsVisible)
            {
                return;
            }

            sessionFill.fillAmount = snapshot.SessionProgress01;
            masteryFill.fillAmount = snapshot.MasteryProgress01;
            statusText.text = snapshot.StatusLabel;
            sessionText.text = snapshot.SessionLabel;
            masteryText.text = snapshot.MasteryLabel;
        }

        private GameObject CreatePanel(string name, Transform parent, float x, float y, float width, float height, Color color)
        {
            var panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            panel.transform.SetParent(parent, false);
            var rect = (RectTransform)panel.transform;
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            panel.GetComponent<Image>().color = color;
            var shadow = panel.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.2f, 0.12f, 0.06f, 0.18f);
            shadow.effectDistance = new Vector2(0f, -3f);
            return panel;
        }

        private Image CreateBar(string name, Transform parent, float x, float y)
        {
            var back = CreatePanel(name + "Back", parent, x, y, 218f, 10f, new Color(0.64f, 0.42f, 0.24f, 0.38f));
            var fillObject = new GameObject(name + "Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fillObject.transform.SetParent(back.transform, false);
            var rect = (RectTransform)fillObject.transform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
            var fill = fillObject.GetComponent<Image>();
            fill.color = new Color(1f, 0.66f, 0.34f, 0.9f);
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = (int)Image.OriginHorizontal.Left;
            fill.fillAmount = 0f;
            return fill;
        }

        private Text CreateText(string name, Transform parent, float x, float y, float width, float height, int fontSize, TextAnchor alignment, FontStyle style)
        {
            var textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            textObject.transform.SetParent(parent, false);
            var rect = (RectTransform)textObject.transform;
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            var text = textObject.GetComponent<Text>();
            text.font = uiFont;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.fontStyle = style;
            text.color = new Color(0.18f, 0.11f, 0.06f);
            return text;
        }

        private static void AnchorTopLeft(GameObject target)
        {
            var rect = (RectTransform)target.transform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
        }
    }
}
