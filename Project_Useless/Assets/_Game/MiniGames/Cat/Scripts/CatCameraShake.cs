using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatCameraShake : MonoBehaviour
    {
        [SerializeField] private Camera targetCamera;

        private Vector3 baseLocalPosition;
        private float timeRemaining;
        private float duration;
        private float magnitude;

        private void Awake()
        {
            if (targetCamera == null)
            {
                targetCamera = Camera.main;
            }

            if (targetCamera != null)
            {
                baseLocalPosition = targetCamera.transform.localPosition;
            }
        }

        private void Update()
        {
            if (targetCamera == null || timeRemaining <= 0f)
            {
                return;
            }

            timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
            var strength = duration > 0f ? timeRemaining / duration : 0f;
            var offset = Random.insideUnitCircle * magnitude * strength;
            targetCamera.transform.localPosition = baseLocalPosition + new Vector3(offset.x, offset.y, 0f);

            if (timeRemaining <= 0f)
            {
                targetCamera.transform.localPosition = baseLocalPosition;
            }
        }

        public void Shake(float shakeDuration, float shakeMagnitude)
        {
            if (targetCamera == null || shakeDuration <= 0f || shakeMagnitude <= 0f)
            {
                return;
            }

            baseLocalPosition = targetCamera.transform.localPosition;
            duration = shakeDuration;
            timeRemaining = shakeDuration;
            magnitude = shakeMagnitude;
        }
    }
}
