using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Scale Feedback")]
    [SerializeField] private float _hoverScale = 1.05f;
    [SerializeField] private float _pressScale = 0.95f;
    [SerializeField] private float _animDuration = 0.12f;

    private Button _button;
    private Coroutine _scaleCoroutine;
    private bool _isHovered;
    private bool _isPressed;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_button != null && !_button.interactable) return;
        _isHovered = true;
        if (!_isPressed)
            AnimateToScale(_hoverScale);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        if (!_isPressed)
            AnimateToScale(1f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (_button != null && !_button.interactable) return;
        _isPressed = true;
        AudioManager.PlayButtonClick();
        AnimateToScale(_pressScale);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPressed = false;
        AnimateToScale(_isHovered ? _hoverScale : 1f);
    }

    private void AnimateToScale(float targetScale)
    {
        if (_scaleCoroutine != null)
            StopCoroutine(_scaleCoroutine);
        _scaleCoroutine = StartCoroutine(ScaleAnimation(targetScale));
    }

    private IEnumerator ScaleAnimation(float targetScale)
    {
        Vector3 start = transform.localScale;
        Vector3 target = Vector3.one * targetScale;
        float elapsed = 0f;
        while (elapsed < _animDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _animDuration));
            transform.localScale = Vector3.Lerp(start, target, t);
            yield return null;
        }
        transform.localScale = target;
    }

    private void OnDisable()
    {
        _isHovered = false;
        _isPressed = false;
        transform.localScale = Vector3.one;
        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }
    }
}
