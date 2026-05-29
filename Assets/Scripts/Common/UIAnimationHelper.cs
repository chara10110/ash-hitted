using System;
using System.Collections;
using UnityEngine;

public static class UIAnimationHelper
{
    public static float EaseInQuad(float t) => t * t;
    public static float EaseOutQuad(float t) => 1f - (1f - t) * (1f - t);
    public static float EaseInOutQuad(float t) => t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
    public static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
    public static float EaseInCubic(float t) => t * t * t;

    public static float EaseOutBack(float t)
    {
        float c1 = 1.70158f;
        float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    public static float EaseOutBounce(float t)
    {
        float n1 = 7.5625f;
        float d1 = 2.75f;
        if (t < 1f / d1)
            return n1 * t * t;
        if (t < 2f / d1)
            return n1 * (t -= 1.5f / d1) * t + 0.75f;
        if (t < 2.5f / d1)
            return n1 * (t -= 2.25f / d1) * t + 0.9375f;
        return n1 * (t -= 2.625f / d1) * t + 0.984375f;
    }

    public static IEnumerator ExpandPanel(RectTransform panel, float from, float to, float duration, Action onDone = null)
    {
        if (panel == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOutQuad(Mathf.Clamp01(elapsed / duration));
            float h = Mathf.Lerp(from, to, t);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
            yield return null;
        }

        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, to);
        onDone?.Invoke();
    }

    public static IEnumerator FadeIn(CanvasGroup canvasGroup, float duration = 0.3f, Action onDone = null)
    {
        if (canvasGroup == null) yield break;
        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOutQuad(Mathf.Clamp01(elapsed / duration));
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        onDone?.Invoke();
    }

    public static IEnumerator FadeOut(CanvasGroup canvasGroup, float duration = 0.3f, Action onDone = null)
    {
        if (canvasGroup == null) yield break;
        float startAlpha = canvasGroup.alpha;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOutQuad(Mathf.Clamp01(elapsed / duration));
            canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(false);
        onDone?.Invoke();
    }

    public static IEnumerator ScalePopIn(RectTransform target, float duration = 0.3f, Action onDone = null)
    {
        if (target == null) yield break;
        target.localScale = Vector3.one * 0.1f;
        target.gameObject.SetActive(true);

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float easedT = EaseOutBack(Mathf.Clamp01(elapsed / duration));
            target.localScale = Vector3.Lerp(Vector3.one * 0.1f, Vector3.one, easedT);
            yield return null;
        }

        target.localScale = Vector3.one;
        onDone?.Invoke();
    }

    public static IEnumerator ScalePopOut(RectTransform target, float duration = 0.25f, Action onDone = null)
    {
        if (target == null) yield break;
        Vector3 startScale = target.localScale;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = EaseInOutQuad(Mathf.Clamp01(elapsed / duration));
            target.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        target.localScale = Vector3.zero;
        target.gameObject.SetActive(false);
        onDone?.Invoke();
    }

    public static IEnumerator FadeInPanel(GameObject panel, float duration = 0.3f, Action onDone = null)
    {
        if (panel == null) yield break;
        CanvasGroup cg = GetOrAddCanvasGroup(panel);
        yield return FadeIn(cg, duration, onDone);
    }

    public static IEnumerator FadeOutPanel(GameObject panel, float duration = 0.3f, Action onDone = null)
    {
        if (panel == null) yield break;
        CanvasGroup cg = GetOrAddCanvasGroup(panel);
        yield return FadeOut(cg, duration, onDone);
    }

    public static IEnumerator SwitchPanel(GameObject from, GameObject to, float duration = 0.3f, Action onDone = null)
    {
        if (from != null && from.activeSelf)
            yield return FadeOutPanel(from, duration);

        yield return FadeInPanel(to, duration);
        onDone?.Invoke();
    }

    public static IEnumerator DelayedAction(float delay, Action action)
    {
        yield return new WaitForSeconds(delay);
        action?.Invoke();
    }

    public static IEnumerator ShowTempText(TMPro.TMP_Text text, string message, float duration)
    {
        if (text == null) yield break;
        text.text = message;
        text.gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        text.gameObject.SetActive(false);
    }

    public static IEnumerator FadePageIn(GameObject go, float duration = 0.35f)
    {
        if (go == null) yield break;
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = go.AddComponent<CanvasGroup>();
        cg.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = EaseOutCubic(Mathf.Clamp01(elapsed / duration));
            cg.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }
        cg.alpha = 1f;
    }

    public static IEnumerator ScoreBounce(TMPro.TMP_Text text, float duration = 0.5f, bool isDamage = true)
    {
        if (text == null) yield break;

        RectTransform rt = text.rectTransform;
        Color originalColor = text.color;
        Color flashColor = isDamage ? new Color(1f, 0.25f, 0.2f, 1f) : new Color(0.3f, 1f, 0.4f, 1f);

        Vector3 startScale = rt.localScale;
        float peakScale = 1.75f;
        float flashDuration = 0.3f;

        float elapsed = 0f;
        float halfDuration = duration * 0.5f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = EaseOutBack(Mathf.Clamp01(elapsed / halfDuration));
            rt.localScale = Vector3.Lerp(startScale, Vector3.one * peakScale, t);

            if (elapsed <= flashDuration)
            {
                float ft = elapsed / flashDuration;
                text.color = Color.Lerp(flashColor, originalColor, ft * ft);
            }

            yield return null;
        }

        elapsed = 0f;
        Vector3 peakStart = Vector3.one * peakScale;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = EaseOutCubic(Mathf.Clamp01(elapsed / halfDuration));
            rt.localScale = Vector3.Lerp(peakStart, startScale, t);
            yield return null;
        }

        rt.localScale = startScale;
        text.color = originalColor;
    }

    private static CanvasGroup GetOrAddCanvasGroup(GameObject go)
    {
        CanvasGroup cg = go.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = go.AddComponent<CanvasGroup>();
        return cg;
    }
}
