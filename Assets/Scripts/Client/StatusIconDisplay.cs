using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusIconDisplay : MonoBehaviour
{
    [SerializeField] private GameObject _poisonRoot;
    [SerializeField] private TMP_Text _poisonCountText;
    [SerializeField] private GameObject _shieldRoot;
    [SerializeField] private TMP_Text _shieldCountText;
    [SerializeField] private float _fadeDuration = 0.25f;

    private CanvasGroup _poisonCg;
    private CanvasGroup _shieldCg;
    private Coroutine _poisonFadeCoroutine;
    private Coroutine _shieldFadeCoroutine;

    private CanvasGroup EnsureCanvasGroup(GameObject go)
    {
        if (go == null) return null;
        var cg = go.GetComponent<CanvasGroup>();
        if (cg == null) cg = go.AddComponent<CanvasGroup>();
        return cg;
    }

    private void Awake()
    {
        _poisonCg = EnsureCanvasGroup(_poisonRoot);
        _shieldCg = EnsureCanvasGroup(_shieldRoot);
    }

    private void OnDisable()
    {
        ResetAll();
    }

    public void UpdatePoison(int stacks)
    {
        if (_poisonRoot == null) return;
        if (_poisonCg == null) _poisonCg = EnsureCanvasGroup(_poisonRoot);
        if (stacks > 0)
        {
            if (_poisonCountText != null) _poisonCountText.text = stacks.ToString();
            if (!_poisonRoot.activeSelf)
            {
                if (_poisonFadeCoroutine != null) StopCoroutine(_poisonFadeCoroutine);
                _poisonFadeCoroutine = StartCoroutine(FadeIn(_poisonRoot, _poisonCg));
            }
        }
        else
        {
            if (_poisonRoot.activeSelf)
            {
                if (_poisonFadeCoroutine != null) StopCoroutine(_poisonFadeCoroutine);
                _poisonFadeCoroutine = StartCoroutine(FadeOut(_poisonRoot, _poisonCg));
            }
        }
    }

    public void UpdateShield(int stacks)
    {
        if (_shieldRoot == null) return;
        if (_shieldCg == null) _shieldCg = EnsureCanvasGroup(_shieldRoot);
        if (stacks > 0)
        {
            if (_shieldCountText != null) _shieldCountText.text = stacks.ToString();
            if (!_shieldRoot.activeSelf)
            {
                if (_shieldFadeCoroutine != null) StopCoroutine(_shieldFadeCoroutine);
                _shieldFadeCoroutine = StartCoroutine(FadeIn(_shieldRoot, _shieldCg));
            }
        }
        else
        {
            if (_shieldRoot.activeSelf)
            {
                if (_shieldFadeCoroutine != null) StopCoroutine(_shieldFadeCoroutine);
                _shieldFadeCoroutine = StartCoroutine(FadeOut(_shieldRoot, _shieldCg));
            }
        }
    }

    public void ResetAll()
    {
        if (_poisonFadeCoroutine != null) { StopCoroutine(_poisonFadeCoroutine); _poisonFadeCoroutine = null; }
        if (_shieldFadeCoroutine != null) { StopCoroutine(_shieldFadeCoroutine); _shieldFadeCoroutine = null; }
        if (_poisonRoot != null) _poisonRoot.SetActive(false);
        if (_shieldRoot != null) _shieldRoot.SetActive(false);
        if (_poisonCg != null) _poisonCg.alpha = 1f;
        if (_shieldCg != null) _shieldCg.alpha = 1f;
    }

    private IEnumerator FadeIn(GameObject go, CanvasGroup cg)
    {
        go.SetActive(true);
        cg.alpha = 0f;
        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _fadeDuration));
            cg.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }
        cg.alpha = 1f;
    }

    private IEnumerator FadeOut(GameObject go, CanvasGroup cg)
    {
        float startAlpha = cg.alpha;
        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInQuad(Mathf.Clamp01(elapsed / _fadeDuration));
            cg.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }
        cg.alpha = 0f;
        go.SetActive(false);
    }
}
