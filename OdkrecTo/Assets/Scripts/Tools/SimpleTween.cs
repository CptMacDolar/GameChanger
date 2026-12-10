using System;
using System.Collections;
using UnityEngine;

public enum TweenEase
{
    Linear,
    InQuad,
    OutQuad,
    InOutQuad
}

public sealed class SimpleTween
{
    private TweenEase ease = TweenEase.OutQuad;
    private bool unscaledTime;
    private bool killed;
    private Action onComplete;

    public SimpleTween SetEase(TweenEase value)
    {
        ease = value;
        return this;
    }

    public SimpleTween SetUpdate(bool ignoreTimeScale)
    {
        unscaledTime = ignoreTimeScale;
        return this;
    }

    public SimpleTween OnComplete(Action callback)
    {
        onComplete = callback;
        return this;
    }

    public void Kill()
    {
        killed = true;
        onComplete = null;
    }

    public static SimpleTween Value(
        MonoBehaviour host, UnityEngine.Object target, float from, float to,
        float duration, Action<float> setter)
    {
        if (setter == null)
            throw new ArgumentNullException(nameof(setter));

        return Start(host, target, duration, t => setter(Mathf.LerpUnclamped(from, to, t)));
    }

    internal static SimpleTween Start(
        MonoBehaviour host, UnityEngine.Object target, float duration, Action<float> apply)
    {
        if (!host || !host.isActiveAndEnabled)
            throw new ArgumentException("Tween host must be active and enabled.", nameof(host));
        if (!target)
            throw new ArgumentException("Tween target must exist.", nameof(target));
        if (duration < 0f || float.IsNaN(duration) || float.IsInfinity(duration))
            throw new ArgumentOutOfRangeException(nameof(duration));

        var tween = new SimpleTween();
        host.StartCoroutine(tween.Run(host, target, duration, apply));
        return tween;
    }

    private IEnumerator Run(
        MonoBehaviour host, UnityEngine.Object target, float duration, Action<float> apply)
    {
        // Let the caller configure the tween before its first update.
        yield return null;

        float elapsed = 0f;
        while (!killed && host && host.isActiveAndEnabled && target)
        {
            elapsed += unscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            if (elapsed >= duration)
            {
                apply(1f);
                var callback = onComplete;
                onComplete = null;
                callback?.Invoke();
                yield break;
            }

            apply(Evaluate(elapsed / duration));
            yield return null;
        }

        Kill();
    }

    private float Evaluate(float t)
    {
        switch (ease)
        {
            case TweenEase.InQuad:
                return t * t;
            case TweenEase.OutQuad:
                return t * (2f - t);
            case TweenEase.InOutQuad:
                return t < 0.5f ? 2f * t * t : 1f - 2f * (1f - t) * (1f - t);
            default:
                return t;
        }
    }
}

public static class SimpleTweenExtensions
{
    public static SimpleTween TweenMove(
        this Transform target, MonoBehaviour host, Vector3 end, float duration)
    {
        Vector3 start = target.position;
        return SimpleTween.Start(host, target, duration,
            t => target.position = Vector3.LerpUnclamped(start, end, t));
    }

    public static SimpleTween TweenScale(
        this Transform target, MonoBehaviour host, Vector3 end, float duration)
    {
        Vector3 start = target.localScale;
        return SimpleTween.Start(host, target, duration,
            t => target.localScale = Vector3.LerpUnclamped(start, end, t));
    }

    public static SimpleTween TweenRotate(
        this Transform target, MonoBehaviour host, Vector3 endEuler, float duration)
    {
        Quaternion start = target.rotation;
        Quaternion end = Quaternion.Euler(endEuler);
        return SimpleTween.Start(host, target, duration,
            t => target.rotation = Quaternion.SlerpUnclamped(start, end, t));
    }

    public static SimpleTween TweenFade(
        this CanvasGroup target, MonoBehaviour host, float end, float duration)
    {
        return SimpleTween.Value(host, target, target.alpha, Mathf.Clamp01(end),
            duration, alpha => target.alpha = alpha);
    }
}
