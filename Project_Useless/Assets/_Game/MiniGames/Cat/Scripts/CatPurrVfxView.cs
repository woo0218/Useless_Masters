using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatPurrVfxView : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;
        [SerializeField] private Transform target;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private int fontSize = 24;
        [SerializeField] private Texture2D[] leftLineFrames;
        [SerializeField] private Texture2D[] rightLineFrames;
        [SerializeField] private Texture2D[] sparkleFrames;
        [SerializeField] private Vector2 lineSize = new Vector2(80f, 96f);
        [SerializeField] private Vector2 sparkleSize = new Vector2(42f, 42f);

        private GUIStyle purrStyle;

        private void OnGUI()
        {
            if (gameManager == null || target == null || !gameManager.IsPurrActive)
            {
                return;
            }

            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (targetCamera == null)
            {
                return;
            }

            EnsureStyle();

            var screen = targetCamera.WorldToScreenPoint(target.position + new Vector3(0f, 0.95f, 0f));
            if (screen.z < 0f)
            {
                return;
            }

            var guiPosition = new Vector2(screen.x, Screen.height - screen.y);
            var pulse = Mathf.Sin(Time.time * 8f) * 0.5f + 0.5f;
            purrStyle.normal.textColor = new Color(0.36f, 0.25f, 0.18f, Mathf.Lerp(0.35f, 0.8f, pulse));

            var leftFrame = GetFrame(leftLineFrames, Time.time, 6f);
            var rightFrame = GetFrame(rightLineFrames, Time.time + 0.12f, 6f);
            var sparkleFrame = GetFrame(sparkleFrames, Time.time, 4f);

            if (leftFrame != null)
            {
                GUI.DrawTexture(new Rect(guiPosition.x - 125f, guiPosition.y - 38f, lineSize.x, lineSize.y), leftFrame, ScaleMode.ScaleToFit, true);
            }
            else
            {
                GUI.Label(new Rect(guiPosition.x - 120f, guiPosition.y - 30f, 90f, 38f), ")))", purrStyle);
            }

            if (rightFrame != null)
            {
                GUI.DrawTexture(new Rect(guiPosition.x + 45f, guiPosition.y - 38f, lineSize.x, lineSize.y), rightFrame, ScaleMode.ScaleToFit, true);
            }
            else
            {
                GUI.Label(new Rect(guiPosition.x + 34f, guiPosition.y - 30f, 90f, 38f), "(((", purrStyle);
            }

            if (sparkleFrame != null)
            {
                GUI.DrawTexture(new Rect(guiPosition.x - 22f, guiPosition.y - 72f, sparkleSize.x, sparkleSize.y), sparkleFrame, ScaleMode.ScaleToFit, true);
            }
        }

        private void EnsureStyle()
        {
            if (purrStyle != null)
            {
                return;
            }

            purrStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = fontSize
            };
        }

        private static Texture2D GetFrame(Texture2D[] frames, float time, float fps)
        {
            if (frames == null || frames.Length == 0)
            {
                return null;
            }

            var index = Mathf.FloorToInt(time * fps) % frames.Length;
            return frames[index];
        }
    }
}
