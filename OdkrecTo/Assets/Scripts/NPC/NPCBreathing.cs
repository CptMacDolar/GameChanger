using UnityEngine;

[DisallowMultipleComponent]
public sealed class NPCBreathing : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField, Min(0f)] private float scaleIncreasePercent = 3f;
    [SerializeField, Min(0.01f)] private float halfCycleDuration = 1.2f;

    private Transform spriteTransform;
    private float restScaleY;
    private float inhaleScaleY;
    private SimpleTween breathingTween;

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        if (!spriteRenderer)
            return;

        spriteTransform = spriteRenderer.transform;
        restScaleY = spriteTransform.localScale.y;
        float multiplier = 1f + scaleIncreasePercent / 100f;
        inhaleScaleY = restScaleY * multiplier;

        Inhale();
    }

    private void OnDisable()
    {
        breathingTween?.Kill();
        breathingTween = null;

        if (spriteTransform)
            SetScaleY(restScaleY);

        spriteTransform = null;
    }

    private void SetScaleY(float value)
    {
        Vector3 scale = spriteTransform.localScale;
        scale.y = value;
        spriteTransform.localScale = scale;
    }

    private void Inhale()
    {
        breathingTween = SimpleTween.Value(this, spriteTransform, restScaleY, inhaleScaleY, halfCycleDuration, SetScaleY)
            .SetEase(TweenEase.InOutQuad)
            .OnComplete(Exhale);
    }

    private void Exhale()
    {
        breathingTween = SimpleTween.Value(this, spriteTransform, inhaleScaleY, restScaleY, halfCycleDuration, SetScaleY)
            .SetEase(TweenEase.InOutQuad)
            .OnComplete(Inhale);
    }
}
