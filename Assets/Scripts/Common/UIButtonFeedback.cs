using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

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
    private readonly List<Transform> _excludedChildren = new List<Transform>();
    private readonly List<Vector3> _excludedOriginalScales = new List<Vector3>();

    public void ExcludeFromScale(Transform child)
    {
        if (child == null) return;
        for (int i = 0; i < _excludedChildren.Count; i++)
            if (_excludedChildren[i] == child) return;
        _excludedChildren.Add(child);
        _excludedOriginalScales.Add(child.localScale);
    }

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
            Vector3 current = Vector3.Lerp(start, target, t);
            transform.localScale = current;
            SyncExcludedChildren(current.x);
            yield return null;
        }
        transform.localScale = target;
        SyncExcludedChildren(targetScale);
    }

    private void SyncExcludedChildren(float parentScale)
    {
        if (_excludedChildren.Count == 0) return;
        for (int i = _excludedChildren.Count - 1; i >= 0; i--)
        {
            if (_excludedChildren[i] != null)
                _excludedChildren[i].localScale = _excludedOriginalScales[i] / parentScale;
            else
            {
                _excludedChildren.RemoveAt(i);
                _excludedOriginalScales.RemoveAt(i);
            }
        }
    }

    private void ResetExcludedChildren()
    {
        for (int i = 0; i < _excludedChildren.Count; i++)
        {
            if (_excludedChildren[i] != null)
                _excludedChildren[i].localScale = _excludedOriginalScales[i];
        }
    }

    private void OnDisable()
    {
        _isHovered = false;
        _isPressed = false;
        transform.localScale = Vector3.one;
        ResetExcludedChildren();
        if (_scaleCoroutine != null)
        {
            StopCoroutine(_scaleCoroutine);
            _scaleCoroutine = null;
        }
    }
}
