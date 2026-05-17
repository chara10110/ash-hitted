using System;
using System.Collections;
using UnityEngine;

public static class UIAnimationHelper
{
    public static IEnumerator ExpandPanel(RectTransform panel, float from, float to, float duration, Action onDone = null)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            t = t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
            float h = Mathf.Lerp(from, to, t);
            panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
            yield return null;
        }

        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, to);
        onDone?.Invoke();
    }
}
