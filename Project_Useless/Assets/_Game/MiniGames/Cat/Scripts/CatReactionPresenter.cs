using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CatReactionPresenter : MonoBehaviour
    {
        [SerializeField] private CatReactionSpriteSetSO spriteSet;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private float transitionSeconds = 0.12f;
        [SerializeField] private float poseEaseSpeed = 12f;
        [SerializeField] private float purrBobAmount = 0.025f;
        [SerializeField] private float warningShakeAmount = 0.025f;
        [SerializeField] private float headRubAmount = 0.055f;
        [SerializeField] private float bellyTrembleAmount = 0.045f;
        [SerializeField] private float startledJumpAmount = 0.08f;
        [SerializeField] private float animationFramesPerSecond = 8f;
        [SerializeField] private float entryImpulseSeconds = 0.22f;
        [SerializeField] private float relaxedBreathAmount = 0.012f;
        [SerializeField] private float counterHoldSeconds = 0.85f;

        private SpriteRenderer transitionRenderer;
        private Vector3 baseLocalPosition;
        private Vector3 baseLocalScale;
        private Quaternion baseLocalRotation;
        private Vector3 targetLocalPosition;
        private Vector3 targetLocalScale;
        private Quaternion targetLocalRotation;
        private CatReactionState currentState;
        private bool hasCurrentState;
        private float stateElapsed;
        private Sprite[] currentFrames;
        private float transitionTimeRemaining;
        private float transitionDuration;

        private void Awake()
        {
            if (targetRenderer == null)
            {
                targetRenderer = GetComponent<SpriteRenderer>();
            }

            EnsureTransitionRenderer();
            baseLocalPosition = transform.localPosition;
            baseLocalScale = transform.localScale;
            baseLocalRotation = transform.localRotation;
            targetLocalPosition = baseLocalPosition;
            targetLocalScale = baseLocalScale;
            targetLocalRotation = baseLocalRotation;
            Show(CatReactionState.Idle);
        }

        private void Update()
        {
            stateElapsed += Time.deltaTime;
            UpdateAnimationFrame();
            ApplyPoseMotion();

            if (transitionRenderer == null || transitionTimeRemaining <= 0f)
            {
                return;
            }

            transitionTimeRemaining = Mathf.Max(0f, transitionTimeRemaining - Time.deltaTime);
            var alpha = transitionDuration > 0f ? transitionTimeRemaining / transitionDuration : 0f;
            SetRendererAlpha(transitionRenderer, alpha);

            if (transitionTimeRemaining <= 0f)
            {
                transitionRenderer.enabled = false;
            }
        }

        public void Show(CatReactionState state)
        {
            if (targetRenderer == null || spriteSet == null)
            {
                return;
            }

            if (hasCurrentState && state == currentState)
            {
                return;
            }

            var sprite = spriteSet.Get(state);
            if (sprite != null)
            {
                BeginTransition(sprite);
                targetRenderer.sprite = sprite;
                currentFrames = spriteSet.GetFrames(state);
                currentState = state;
                hasCurrentState = true;
                stateElapsed = 0f;
                SetPoseTarget(state);
            }
        }

        private void UpdateAnimationFrame()
        {
            if (targetRenderer == null || currentFrames == null || currentFrames.Length == 0)
            {
                return;
            }

            var rawFrame = Mathf.FloorToInt(stateElapsed * animationFramesPerSecond);
            var frame = ShouldLoopAnimation(currentState) ? rawFrame % currentFrames.Length : Mathf.Min(rawFrame, currentFrames.Length - 1);
            if (currentFrames[frame] != null)
            {
                targetRenderer.sprite = currentFrames[frame];
            }
        }

        private void ApplyPoseMotion()
        {
            var position = targetLocalPosition;
            var rotation = targetLocalRotation;
            var scale = targetLocalScale;
            var impulse = GetEntryImpulse();

            if (currentState == CatReactionState.Purr)
            {
                position += new Vector3(0f, Mathf.Sin(Time.time * 16f) * purrBobAmount, 0f);
            }
            else if (currentState == CatReactionState.Idle)
            {
                position += new Vector3(0f, Mathf.Sin(Time.time * 2.6f) * relaxedBreathAmount, 0f);
            }
            else if (currentState == CatReactionState.HeadSuccess)
            {
                position += new Vector3(Mathf.Sin(Time.time * 16f) * headRubAmount * (0.35f + impulse * 0.65f), -0.015f * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 16f) * (1.2f + impulse * 1.8f));
            }
            else if (currentState == CatReactionState.ChinSuccess)
            {
                position += new Vector3(0f, Mathf.Sin(Time.time * 10f) * 0.016f + impulse * 0.035f, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 9f) * (0.8f + impulse * 0.8f));
            }
            else if (currentState == CatReactionState.BackSuccess)
            {
                scale = Vector3.Scale(scale, new Vector3(1.018f + Mathf.Sin(Time.time * 8f) * 0.008f, 0.992f, 1f));
                position += new Vector3(0.035f * impulse, -0.01f * impulse, 0f);
            }
            else if (currentState == CatReactionState.BellySuccess)
            {
                position += new Vector3(Mathf.Sin(Time.time * 38f) * bellyTrembleAmount * impulse, Mathf.Sin(Time.time * 34f) * bellyTrembleAmount * 0.35f * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 34f) * 2.4f * impulse);
            }
            else if (currentState == CatReactionState.BellyWarning)
            {
                position += new Vector3(Mathf.Sin(Time.time * 46f) * bellyTrembleAmount, Mathf.Cos(Time.time * 40f) * bellyTrembleAmount * 0.28f + startledJumpAmount * 0.25f * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, -2f * impulse + Mathf.Sin(Time.time * 44f) * 2.6f);
            }
            else if (currentState == CatReactionState.BellyCounter)
            {
                var counterEnvelope = Mathf.Clamp01(1f - Mathf.Max(0f, stateElapsed - counterHoldSeconds) / 0.18f);
                position += new Vector3(Mathf.Sin(Time.time * 52f) * 0.055f * counterEnvelope, Mathf.Cos(Time.time * 48f) * 0.045f * counterEnvelope, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 34f) * 4.5f * counterEnvelope);
            }
            else if (currentState == CatReactionState.TailWarning)
            {
                position += new Vector3(Mathf.Sin(Time.time * 30f) * warningShakeAmount, startledJumpAmount * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, -6f * impulse + Mathf.Sin(Time.time * 30f) * 2.2f);
            }
            else if (currentState == CatReactionState.EarWarning)
            {
                position += new Vector3(Mathf.Sin(Time.time * 38f) * warningShakeAmount * 0.75f, startledJumpAmount * 0.45f * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 38f) * 2.2f);
            }
            else if (currentState == CatReactionState.BackPawTwitch)
            {
                position += new Vector3(Mathf.Sin(Time.time * 38f) * warningShakeAmount * impulse, 0.018f * impulse, 0f);
                rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 36f) * 2f * impulse);
            }
            else if (currentState == CatReactionState.FrontPawTouch)
            {
                position += new Vector3(0.018f * impulse, Mathf.Sin(Time.time * 10f) * 0.012f, 0f);
            }

            transform.localPosition = Vector3.Lerp(transform.localPosition, position, Time.deltaTime * poseEaseSpeed);
            transform.localScale = Vector3.Lerp(transform.localScale, scale, Time.deltaTime * poseEaseSpeed);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, rotation, Time.deltaTime * poseEaseSpeed);
        }

        private float GetEntryImpulse()
        {
            if (entryImpulseSeconds <= 0f)
            {
                return 0f;
            }

            var t = Mathf.Clamp01(stateElapsed / entryImpulseSeconds);
            return Mathf.Sin((1f - t) * Mathf.PI * 0.5f);
        }

        private static bool ShouldLoopAnimation(CatReactionState state)
        {
            return state == CatReactionState.Purr
                || state == CatReactionState.EarWarning
                || state == CatReactionState.TailWarning
                || state == CatReactionState.BellyWarning;
        }

        private void SetPoseTarget(CatReactionState state)
        {
            targetLocalPosition = baseLocalPosition;
            targetLocalScale = baseLocalScale;
            targetLocalRotation = baseLocalRotation;

            switch (state)
            {
                case CatReactionState.ChinSuccess:
                    targetLocalPosition = baseLocalPosition + new Vector3(0f, 0.05f, 0f);
                    targetLocalRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, -1.5f);
                    break;
                case CatReactionState.HeadSuccess:
                    targetLocalPosition = baseLocalPosition + new Vector3(0f, -0.035f, 0f);
                    targetLocalRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, 1.5f);
                    break;
                case CatReactionState.BackSuccess:
                    targetLocalScale = new Vector3(baseLocalScale.x * 1.025f, baseLocalScale.y * 0.99f, baseLocalScale.z);
                    break;
                case CatReactionState.BellySuccess:
                    targetLocalPosition = baseLocalPosition + new Vector3(0.025f, 0.035f, 0f);
                    targetLocalScale = baseLocalScale * 1.015f;
                    break;
                case CatReactionState.BellyWarning:
                    targetLocalPosition = baseLocalPosition + new Vector3(0.02f, 0.04f, 0f);
                    targetLocalRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, -1.8f);
                    targetLocalScale = baseLocalScale * 1.018f;
                    break;
                case CatReactionState.BellyCounter:
                    targetLocalPosition = baseLocalPosition + new Vector3(-0.04f, 0.03f, 0f);
                    targetLocalRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, -3f);
                    break;
                case CatReactionState.FrontPawTouch:
                    targetLocalPosition = baseLocalPosition + new Vector3(0.02f, -0.02f, 0f);
                    targetLocalRotation = baseLocalRotation * Quaternion.Euler(0f, 0f, 1.2f);
                    break;
                case CatReactionState.BackPawTwitch:
                    targetLocalPosition = baseLocalPosition + new Vector3(-0.025f, 0.025f, 0f);
                    targetLocalScale = baseLocalScale * 1.01f;
                    break;
            }
        }

        private void EnsureTransitionRenderer()
        {
            if (transitionRenderer != null || targetRenderer == null)
            {
                return;
            }

            var transitionObject = new GameObject("ReactionTransitionRenderer");
            transitionObject.transform.SetParent(transform, false);
            transitionObject.transform.localPosition = Vector3.zero;
            transitionObject.transform.localRotation = Quaternion.identity;
            transitionObject.transform.localScale = Vector3.one;

            transitionRenderer = transitionObject.AddComponent<SpriteRenderer>();
            transitionRenderer.sortingLayerID = targetRenderer.sortingLayerID;
            transitionRenderer.sortingOrder = targetRenderer.sortingOrder + 1;
            transitionRenderer.enabled = false;
        }

        private void BeginTransition(Sprite nextSprite)
        {
            if (transitionRenderer == null || targetRenderer.sprite == null || nextSprite == null || transitionSeconds <= 0f)
            {
                return;
            }

            var oldRect = targetRenderer.sprite.rect;
            var newRect = nextSprite.rect;
            if (Mathf.Abs(oldRect.width - newRect.width) > 32f || Mathf.Abs(oldRect.height - newRect.height) > 32f)
            {
                transitionRenderer.enabled = false;
                transitionTimeRemaining = 0f;
                return;
            }

            transitionRenderer.sprite = targetRenderer.sprite;
            transitionRenderer.color = targetRenderer.color;
            transitionRenderer.flipX = targetRenderer.flipX;
            transitionRenderer.flipY = targetRenderer.flipY;
            transitionRenderer.enabled = true;

            transitionDuration = transitionSeconds;
            transitionTimeRemaining = transitionDuration;
            SetRendererAlpha(transitionRenderer, 1f);
        }

        private static void SetRendererAlpha(SpriteRenderer renderer, float alpha)
        {
            var color = renderer.color;
            color.a = alpha;
            renderer.color = color;
        }
    }
}
