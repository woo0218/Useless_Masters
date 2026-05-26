using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatHandCursorView : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;
        [SerializeField] private Vector2 cursorSize = new Vector2(42f, 34f);
        [SerializeField] private Vector2 hotSpotOffset = new Vector2(8f, 8f);
        [SerializeField] private int fontSize = 20;
        [SerializeField] private Texture2D defaultCursor;
        [SerializeField] private Texture2D pettingCursor;
        [SerializeField] private Texture2D warningCursor;
        [SerializeField] private Texture2D bouncedCursor;
        [SerializeField] private Texture2D bonusCursor;

        private GUIStyle cursorStyle;

        private void OnEnable()
        {
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.visible = true;
        }

        private void OnGUI()
        {
            if (gameManager == null)
            {
                Cursor.visible = true;
                return;
            }

            Cursor.visible = false;
            EnsureStyle();

            var mouse = Event.current.mousePosition;
            var state = gameManager.HandCursorState;
            var offset = GetStateOffset(state, Time.unscaledTime);
            var rect = new Rect(
                mouse.x - hotSpotOffset.x + offset.x,
                mouse.y - hotSpotOffset.y + offset.y,
                cursorSize.x,
                cursorSize.y);

            var texture = GetStateTexture(state);
            if (texture != null)
            {
                var textureRect = FitTexture(rect, texture);
                GUI.DrawTexture(textureRect, texture, ScaleMode.ScaleToFit, true);
                return;
            }

            cursorStyle.normal.textColor = GetStateColor(state);
            GUI.Label(rect, GetStateGlyph(state), cursorStyle);
        }

        private Texture2D GetStateTexture(CatHandCursorState state)
        {
            switch (state)
            {
                case CatHandCursorState.Warning:
                    return warningCursor != null ? warningCursor : defaultCursor;
                case CatHandCursorState.Bounced:
                    return bouncedCursor != null ? bouncedCursor : defaultCursor;
                case CatHandCursorState.Bonus:
                    return bonusCursor != null ? bonusCursor : defaultCursor;
                case CatHandCursorState.Petting:
                    return pettingCursor != null ? pettingCursor : defaultCursor;
                default:
                    return defaultCursor;
            }
        }

        private static Rect FitTexture(Rect target, Texture2D texture)
        {
            var aspect = texture.width / (float)texture.height;
            var width = target.width;
            var height = width / aspect;
            if (height > target.height)
            {
                height = target.height;
                width = height * aspect;
            }

            return new Rect(
                target.x + (target.width - width) * 0.5f,
                target.y + (target.height - height) * 0.5f,
                width,
                height);
        }

        private void EnsureStyle()
        {
            if (cursorStyle != null)
            {
                return;
            }

            cursorStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize
            };
        }

        private static Vector2 GetStateOffset(CatHandCursorState state, float time)
        {
            switch (state)
            {
                case CatHandCursorState.Warning:
                    return new Vector2(Mathf.Sin(time * 80f) * 3f, 0f);
                case CatHandCursorState.Bounced:
                    return new Vector2(-28f, -22f);
                case CatHandCursorState.Bonus:
                    return new Vector2(0f, Mathf.Sin(time * 18f) * 3f);
                default:
                    return Vector2.zero;
            }
        }

        private static Color GetStateColor(CatHandCursorState state)
        {
            switch (state)
            {
                case CatHandCursorState.Warning:
                    return new Color(0.95f, 0.72f, 0.2f, 1f);
                case CatHandCursorState.Bounced:
                    return new Color(0.95f, 0.38f, 0.28f, 1f);
                case CatHandCursorState.Bonus:
                    return new Color(1f, 0.86f, 0.3f, 1f);
                case CatHandCursorState.Petting:
                    return new Color(0.55f, 0.34f, 0.22f, 1f);
                default:
                    return new Color(0.25f, 0.18f, 0.14f, 1f);
            }
        }

        private static string GetStateGlyph(CatHandCursorState state)
        {
            switch (state)
            {
                case CatHandCursorState.Warning:
                    return "!";
                case CatHandCursorState.Bounced:
                    return "X";
                case CatHandCursorState.Bonus:
                    return "*";
                case CatHandCursorState.Petting:
                    return "+";
                default:
                    return "o";
            }
        }
    }
}
