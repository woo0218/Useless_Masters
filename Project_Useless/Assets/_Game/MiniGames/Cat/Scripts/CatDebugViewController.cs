using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatDebugViewController : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;

        private GUIStyle labelStyle;
        private bool visible;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update()
        {
            if (IsTogglePressed())
            {
                visible = !visible;
            }
        }

        private void OnGUI()
        {
            if (!visible || gameManager == null)
            {
                return;
            }

            if (labelStyle == null)
            {
                labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    normal = { textColor = Color.white }
                };
            }

            var rect = new Rect(16f, 16f, 320f, 172f);
            GUI.Box(rect, GUIContent.none);

            var y = rect.y + 12f;
            DrawLine(rect.x + 14f, ref y, "Cat Debug View");
            DrawLine(rect.x + 14f, ref y, "Active Part: " + gameManager.ActivePart);
            DrawLine(rect.x + 14f, ref y, "Contact Time: " + gameManager.ActivePartTime.ToString("0.00"));
            DrawLine(rect.x + 14f, ref y, "Satisfaction: " + gameManager.Satisfaction.ToString("0.00"));
            DrawLine(rect.x + 14f, ref y, "Purr: " + gameManager.IsPurrActive);
            DrawLine(rect.x + 14f, ref y, "Hand: " + gameManager.CurrentHandCursorState);
        }

        private void DrawLine(float x, ref float y, string text)
        {
            GUI.Label(new Rect(x, y, 292f, 22f), text, labelStyle);
            y += 24f;
        }

        private static bool IsTogglePressed()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            {
                return true;
            }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.F1);
#else
            return false;
#endif
        }
#endif
    }
}
