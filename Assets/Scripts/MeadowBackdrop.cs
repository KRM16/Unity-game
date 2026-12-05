using System.Collections;
using UnityEngine;

namespace SignQuest
{
    /// <summary>
    /// Animates the 2D Pixel-Art meadow stage: drifting clouds, gentle hero breathing bob,
    /// signpost milestones, and celebratory hero hop when a sign is matched.
    /// </summary>
    public class MeadowBackdrop : MonoBehaviour
    {
        public Transform[] Clouds;
        public Transform[] ParallaxScenery;
        public Transform HeroTransform;
        public SpriteRenderer HeroRenderer;
        public Sprite HeroIdleSprite;
        public Sprite HeroHopSprite;
        public Transform[] Signposts;
        public ParticleSystem ConfettiParticles;

        float[] cloudBaseY;
        float[] sceneryBaseX;
        Vector3 heroStartPos;
        int currentStep;
        Coroutine hopRoutine;

        public bool TitlePanActive { get; set; } = true;

        void Awake()
        {
            if (Clouds != null)
            {
                cloudBaseY = new float[Clouds.Length];
                for (int i = 0; i < Clouds.Length; i++)
                {
                    if (Clouds[i] != null) cloudBaseY[i] = Clouds[i].position.y;
                }
            }

            if (ParallaxScenery != null)
            {
                sceneryBaseX = new float[ParallaxScenery.Length];
                for (int i = 0; i < ParallaxScenery.Length; i++)
                {
                    if (ParallaxScenery[i] != null) sceneryBaseX[i] = ParallaxScenery[i].position.x;
                }
            }

            if (HeroTransform != null)
            {
                heroStartPos = HeroTransform.position;
            }
        }

        void Update()
        {
            // Drift clouds slowly across the sky
            if (Clouds != null)
            {
                for (int i = 0; i < Clouds.Length; i++)
                {
                    Transform c = Clouds[i];
                    if (c == null) continue;
                    float speed = 0.28f + (i % 3) * 0.12f;
                    Vector3 p = c.position;
                    p.x += speed * Time.unscaledDeltaTime;
                    if (p.x > 12f) p.x = -12f;
                    p.y = cloudBaseY[i] + Mathf.Sin(Time.unscaledTime * 0.7f + i) * 0.08f;
                    c.position = p;
                }
            }

            // Gentle idle breathing bob on hero (nothing is statuary)
            if (HeroTransform != null && hopRoutine == null)
            {
                float bob = Mathf.Sin(Time.time * 3.14f) * 0.05f;
                Vector3 p = HeroTransform.position;
                p.y = heroStartPos.y + bob;
                HeroTransform.position = p;
            }

            // Gentle parallax pan during Title state
            if (TitlePanActive && ParallaxScenery != null)
            {
                float pan = Mathf.Sin(Time.unscaledTime * 0.35f) * 0.65f;
                for (int i = 0; i < ParallaxScenery.Length; i++)
                {
                    Transform t = ParallaxScenery[i];
                    if (t == null) continue;
                    float depth = (i % 2 == 0) ? 0.5f : 0.85f;
                    Vector3 p = t.position;
                    p.x = sceneryBaseX[i] + pan * depth;
                    t.position = p;
                }
            }
        }

        public void ResetHeroProgress()
        {
            currentStep = 0;
            if (hopRoutine != null)
            {
                StopCoroutine(hopRoutine);
                hopRoutine = null;
            }
            if (HeroTransform != null)
            {
                HeroTransform.position = heroStartPos;
                HeroTransform.localScale = Vector3.one;
            }
            if (HeroRenderer != null && HeroIdleSprite != null)
            {
                HeroRenderer.sprite = HeroIdleSprite;
            }
        }

        public void AdvanceHeroToStep(int step, int totalSteps)
        {
            currentStep = Mathf.Clamp(step, 0, Mathf.Max(1, totalSteps));
            if (hopRoutine != null) StopCoroutine(hopRoutine);
            hopRoutine = StartCoroutine(HopRoutine(currentStep, Mathf.Max(1, totalSteps)));
        }

        public void PlayCelebrationBurst()
        {
            if (ConfettiParticles != null)
            {
                ConfettiParticles.Play();
            }
        }

        IEnumerator HopRoutine(int step, int totalSteps)
        {
            if (HeroTransform == null)
            {
                hopRoutine = null;
                yield break;
            }

            if (HeroRenderer != null && HeroHopSprite != null)
                HeroRenderer.sprite = HeroHopSprite;

            Vector3 start = HeroTransform.position;
            float endX = Mathf.Lerp(-6.5f, 6.5f, (float)step / totalSteps);
            Vector3 target = new Vector3(endX, heroStartPos.y, heroStartPos.z);

            yield return Ease.Tween(0.32f, t =>
            {
                float arc = Mathf.Sin(t * Mathf.PI) * 0.95f;
                HeroTransform.position = Vector3.Lerp(start, target, t) + Vector3.up * arc;
            }, Ease.OutCubic, unscaled: false);

            // Landing squash
            yield return Ease.Tween(0.10f, t =>
            {
                float sy = Mathf.Lerp(0.84f, 1.0f, t);
                float sx = Mathf.Lerp(1.16f, 1.0f, t);
                HeroTransform.localScale = new Vector3(sx, sy, 1f);
            }, Ease.OutBack, unscaled: false);

            HeroTransform.position = target;
            HeroTransform.localScale = Vector3.one;
            if (HeroRenderer != null && HeroIdleSprite != null)
                HeroRenderer.sprite = HeroIdleSprite;

            if (ConfettiParticles != null)
            {
                ConfettiParticles.transform.position = target + Vector3.up * 0.9f;
                ConfettiParticles.Play();
            }

            hopRoutine = null;
        }
    }
}
