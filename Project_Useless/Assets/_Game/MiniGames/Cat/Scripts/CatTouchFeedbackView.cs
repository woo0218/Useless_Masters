using UnityEngine;

namespace UselessMasters.MiniGames.Cat
{
    public sealed class CatTouchFeedbackView : MonoBehaviour
    {
        [SerializeField] private CatPettingGameManager gameManager;
        [SerializeField] private float markerSize = 58f;
        [SerializeField] private float pulseSpeed = 18f;
        [SerializeField] private int burstCount = 12;
        [SerializeField] private float burstLifetime = 0.42f;
        [SerializeField] private float continuousSparkInterval = 0.075f;

        private Texture2D pixel;
        private readonly System.Collections.Generic.List<TouchParticle> particles = new System.Collections.Generic.List<TouchParticle>(64);
        private CatBodyPart lastPart;
        private float nextContinuousSparkTime;

        private struct TouchParticle
        {
            public Vector2 position;
            public Vector2 velocity;
            public Color color;
            public float age;
            public float lifetime;
            public float size;
            public int shape;
        }

        private void OnGUI()
        {
            TickParticles();

            if (gameManager == null || !gameManager.AcceptsInput || gameManager.ActivePart == CatBodyPart.None)
            {
                lastPart = CatBodyPart.None;
                DrawParticles();
                return;
            }

            EnsurePixel();
            var pointer = gameManager.CurrentPointerScreenPosition;
            if (pointer == Vector3.zero)
            {
                return;
            }

            var center = new Vector2(pointer.x, Screen.height - pointer.y);
            var pulse = 0.72f + Mathf.Sin(Time.time * pulseSpeed) * 0.18f;
            var size = markerSize * pulse;
            var color = GetMarkerColor(gameManager.ActivePart);

            if (lastPart != gameManager.ActivePart)
            {
                SpawnBurst(center, gameManager.ActivePart, 1.25f);
                lastPart = gameManager.ActivePart;
            }

            if (Time.unscaledTime >= nextContinuousSparkTime)
            {
                SpawnBurst(center + Random.insideUnitCircle * 8f, gameManager.ActivePart, 0.42f);
                nextContinuousSparkTime = Time.unscaledTime + continuousSparkInterval;
            }

            DrawCross(center, size, color);
            DrawSignalLines(center, gameManager.ActivePart, color);
            DrawParticles();
        }

        private void DrawBar(float x, float y, float width, float height, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(x, y, width, height), pixel);
            GUI.color = previous;
        }

        private void DrawCross(Vector2 center, float size, Color color)
        {
            var thickness = Mathf.Max(3f, size * 0.075f);
            DrawBar(center.x - size * 0.5f, center.y - thickness * 0.5f, size, thickness, color);
            DrawBar(center.x - thickness * 0.5f, center.y - size * 0.5f, thickness, size, color);
            DrawBar(center.x - size * 0.34f, center.y - size * 0.34f, size * 0.18f, thickness, color);
            DrawBar(center.x + size * 0.16f, center.y - size * 0.34f, size * 0.18f, thickness, color);
            DrawBar(center.x - size * 0.34f, center.y + size * 0.32f, size * 0.18f, thickness, color);
            DrawBar(center.x + size * 0.16f, center.y + size * 0.32f, size * 0.18f, thickness, color);
        }

        private void EnsurePixel()
        {
            if (pixel != null)
            {
                return;
            }

            pixel = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            pixel.SetPixel(0, 0, Color.white);
            pixel.Apply();
        }

        private static Color GetMarkerColor(CatBodyPart part)
        {
            switch (part)
            {
                case CatBodyPart.Ear:
                    return new Color(1f, 0.75f, 0.2f, 0.82f);
                case CatBodyPart.Tail:
                    return new Color(1f, 0.45f, 0.2f, 0.82f);
                case CatBodyPart.Belly:
                case CatBodyPart.BackPaw:
                    return new Color(1f, 0.62f, 0.86f, 0.82f);
                case CatBodyPart.FrontPaw:
                    return new Color(0.42f, 0.78f, 1f, 0.82f);
                default:
                    return new Color(1f, 0.92f, 0.48f, 0.82f);
            }
        }

        private void DrawSignalLines(Vector2 center, CatBodyPart part, Color color)
        {
            if (part != CatBodyPart.Ear &&
                part != CatBodyPart.Tail &&
                part != CatBodyPart.Belly &&
                part != CatBodyPart.BackPaw &&
                part != CatBodyPart.FrontPaw)
            {
                return;
            }

            var previous = GUI.color;
            GUI.color = color;
            var wave = Mathf.Sin(Time.time * 24f) * 5f;
            DrawBar(center.x + 26f, center.y - 30f + wave, 24f, 4f, color);
            DrawBar(center.x + 36f, center.y - 10f - wave, 30f, 4f, color);
            DrawBar(center.x - 54f, center.y - 22f - wave, 24f, 4f, color);
            DrawBar(center.x - 48f, center.y + 20f + wave, 28f, 4f, color);
            GUI.color = previous;
        }

        private void SpawnBurst(Vector2 center, CatBodyPart part, float scale)
        {
            EnsurePixel();
            var color = GetMarkerColor(part);
            var count = Mathf.Max(1, Mathf.RoundToInt(burstCount * scale));
            for (var i = 0; i < count; i++)
            {
                var angle = (Mathf.PI * 2f * i / count) + Random.Range(-0.22f, 0.22f);
                var speed = Random.Range(48f, 112f) * Mathf.Lerp(0.6f, 1.1f, scale);
                particles.Add(new TouchParticle
                {
                    position = center + Random.insideUnitCircle * 5f,
                    velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed,
                    color = color,
                    age = 0f,
                    lifetime = burstLifetime * Random.Range(0.75f, 1.18f),
                    size = Random.Range(5f, 10f) * Mathf.Lerp(0.75f, 1.2f, scale),
                    shape = Random.Range(0, 3)
                });
            }
        }

        private void TickParticles()
        {
            if (particles.Count == 0)
            {
                return;
            }

            var delta = Time.unscaledDeltaTime;
            for (var i = particles.Count - 1; i >= 0; i--)
            {
                var particle = particles[i];
                particle.age += delta;
                if (particle.age >= particle.lifetime)
                {
                    particles.RemoveAt(i);
                    continue;
                }

                particle.position += particle.velocity * delta;
                particle.velocity *= 0.86f;
                particle.velocity += new Vector2(0f, 26f) * delta;
                particles[i] = particle;
            }
        }

        private void DrawParticles()
        {
            EnsurePixel();
            for (var i = 0; i < particles.Count; i++)
            {
                var particle = particles[i];
                var t = particle.lifetime > 0f ? particle.age / particle.lifetime : 1f;
                var color = particle.color;
                color.a *= 1f - t;
                var size = particle.size * (1f + t * 0.35f);
                if (particle.shape == 0)
                {
                    DrawBar(particle.position.x - size * 0.5f, particle.position.y - size * 0.5f, size, size, color);
                }
                else
                {
                    DrawBar(particle.position.x - size * 0.5f, particle.position.y - 1.5f, size, 3f, color);
                    DrawBar(particle.position.x - 1.5f, particle.position.y - size * 0.5f, 3f, size, color);
                }
            }
        }
    }
}
