using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UselessMasters.MiniGames.Cat
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class CatUiPressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float pressedScale = 0.94f;
        [SerializeField] private float easeSpeed = 18f;

        private RectTransform rectTransform;
        private Button button;
        private float targetScale = 1f;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            button = GetComponent<Button>();
        }

        private void Update()
        {
            if (rectTransform == null)
            {
                return;
            }

            var current = rectTransform.localScale.x;
            var next = Mathf.Lerp(current, targetScale, Time.unscaledDeltaTime * easeSpeed);
            rectTransform.localScale = new Vector3(next, next, 1f);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (button != null && !button.interactable)
            {
                return;
            }

            targetScale = pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            targetScale = 1f;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            targetScale = 1f;
        }
    }
}
