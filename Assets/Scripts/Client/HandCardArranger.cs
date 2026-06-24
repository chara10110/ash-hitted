using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public enum FixedPositionCurve
{
    Linear,
    Arc,
    Parabola,
}

public class HandCardArranger : MonoBehaviour
{
    [Header("Arrange Settings")]
    [SerializeField] private float _moveDuration = 0.25f;
    [SerializeField] private float _staggerDelay = 0.05f;
    [SerializeField] private float _cardSpacing = 5f;
    [SerializeField] private float _maxHandWidth = 1400f;
    [SerializeField] private float _minSpacing = -220f;

    [Header("Fixed Positions")]
    [SerializeField] private FixedPositionCurve _fixedCurve = FixedPositionCurve.Linear;
    [SerializeField] private float _curveIntensity = 54f;
    [SerializeField] private Vector2 _handAreaOffset = Vector2.zero;
    [SerializeField] private float _maxRotationAngle = 15f;

    private RectTransform _containerRect;
    private Coroutine _arrangeCoroutine;
    private List<Coroutine> _moveCoroutines = new List<Coroutine>();

    private List<Vector2> _fixedPositions = new List<Vector2>();
    public IReadOnlyList<Vector2> FixedPositions
    {
        get { return _fixedPositions; }
    }

    private List<float> _fixedAngles = new List<float>();
    public IReadOnlyList<float> FixedAngles
    {
        get { return _fixedAngles; }
    }

    private void Awake()
    {
        _containerRect = GetComponent<RectTransform>();
    }

    public void ArrangeCards()
    {
        CancelArrange();
        _arrangeCoroutine = StartCoroutine(ArrangeSequence());
    }

    public Coroutine ArrangeCoroutine => _arrangeCoroutine;

    public void CancelArrange()
    {
        if (_arrangeCoroutine != null)
            StopCoroutine(_arrangeCoroutine);
        StopAllMoveCoroutines();
        CancelAllHover();
        PauseAllFloating(false);
        PauseAllHover(false);

        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            if (!child.gameObject.activeSelf) continue;
            var rt = child.GetComponent<RectTransform>();
            if (rt == null) continue;
            var draggable = child.GetComponent<DraggableCard>();
            if (draggable != null)
            {
                rt.anchoredPosition = draggable.HomePosition;
                rt.localRotation = Quaternion.Euler(0f, 0f, draggable.FixedAngle);
            }
            else
            {
                var hoverable = child.GetComponent<HoverableCard>();
                if (hoverable != null)
                {
                    rt.anchoredPosition = hoverable.FixedPosition;
                    rt.localRotation = Quaternion.Euler(0f, 0f, hoverable.FixedAngle);
                }
            }
        }
    }

    private void CancelAllHover()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var hoverable = transform.GetChild(i).GetComponent<HoverableCard>();
            if (hoverable != null)
                hoverable.CancelHover();
        }
    }

    private void StopAllMoveCoroutines()
    {
        foreach (var c in _moveCoroutines)
        {
            if (c != null)
                StopCoroutine(c);
        }
        _moveCoroutines.Clear();
    }

    public void PauseAllFloating(bool pause)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var floating = transform.GetChild(i).GetComponent<FloatingCard>();
            if (floating != null)
                floating.Paused = pause;
        }
    }

    public void PauseAllHover(bool pause)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var hoverable = transform.GetChild(i).GetComponent<HoverableCard>();
            if (hoverable != null)
                hoverable.HoverPaused = pause;
        }
    }

    private IEnumerator ArrangeSequence()
    {
        PauseAllFloating(true);
        PauseAllHover(true);
        List<RectTransform> cards = new List<RectTransform>();
        List<Vector2> targetPositions = new List<Vector2>();

        for (int i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            if (!child.gameObject.activeSelf) continue;
            if (child.parent != _containerRect) continue;
            var rt = child.GetComponent<RectTransform>();
            if (rt != null)
            {
                cards.Add(rt);
            }
        }

        if (cards.Count == 0) yield break;

        float spacing = _cardSpacing;
        var layout = GetComponent<UnityEngine.UI.HorizontalLayoutGroup>();
        if (layout != null && layout.enabled)
        {
            spacing = layout.spacing;
        }

        float cardWidth = cards[0].rect.width * cards[0].localScale.x;

        if (cards.Count > 1 && _maxHandWidth > 0f)
        {
            float fitSpacing = (_maxHandWidth - cards.Count * cardWidth) / (cards.Count - 1);
            spacing = Mathf.Clamp(fitSpacing, _minSpacing, spacing);
        }

        CalculateFixedPositions(cards.Count, _handAreaOffset, cardWidth, spacing);

        for (int i = 0; i < cards.Count; i++)
        {
            targetPositions.Add(_fixedPositions[i]);
            var drag = cards[i].GetComponent<DraggableCard>();
            if (drag != null)
            {
                drag.HomePosition = _fixedPositions[i];
                drag.FixedAngle = _fixedAngles[i];
            }
            var hoverable = cards[i].GetComponent<HoverableCard>();
            if (hoverable != null)
            {
                hoverable.FixedPosition = _fixedPositions[i];
                hoverable.FixedAngle = _fixedAngles[i];
            }
        }

        for (int i = 0; i < cards.Count; i++)
        {
            yield return new WaitForSeconds(_staggerDelay);
            var c = StartCoroutine(MoveCardTo(cards[i], targetPositions[i], _fixedAngles[i]));
            _moveCoroutines.Add(c);
        }

        float totalWait = cards.Count * _staggerDelay + _moveDuration;
        yield return new WaitForSeconds(totalWait);

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null) continue;
            var drag = cards[i].GetComponent<DraggableCard>();
            if (drag != null)
            {
                drag.HomePosition = targetPositions[i];
                drag.FixedAngle = _fixedAngles[i];
            }
            var hoverable = cards[i].GetComponent<HoverableCard>();
            if (hoverable != null)
            {
                hoverable.FixedPosition = _fixedPositions[i];
                hoverable.FixedAngle = _fixedAngles[i];
            }
            cards[i].localRotation = Quaternion.Euler(0f, 0f, _fixedAngles[i]);
            var floatingCard = cards[i].GetComponent<FloatingCard>();
            if (floatingCard != null)
            {
                floatingCard.ResetBasePosition();
                floatingCard.Paused = false;
                floatingCard.UpdateSortingOrderBySibling();
            }
        }

        PauseAllHover(false);
    }

    private IEnumerator MoveCardTo(RectTransform card, Vector2 targetPos, float targetAngle = 0f)
    {
        if (card == null || !card.gameObject.activeSelf) yield break;

        Vector2 startPos = card.anchoredPosition;
        Quaternion startRot = card.localRotation;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
        float elapsed = 0f;

        while (elapsed < _moveDuration)
        {
            if (card == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _moveDuration));
            card.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            card.localRotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }

        if (card == null) yield break;
        card.anchoredPosition = targetPos;
        card.localRotation = targetRot;
        var drag = card.GetComponent<DraggableCard>();
        if (drag != null)
        {
            drag.HomePosition = targetPos;
            drag.FixedAngle = targetAngle;
        }
        var hoverable = card.GetComponent<HoverableCard>();
        if (hoverable != null)
        {
            hoverable.FixedPosition = targetPos;
            hoverable.FixedAngle = targetAngle;
        }
    }

    public void CalculateFixedPositions(int handCardCount, Vector2 handAreaPosition, float cardWidth, float cardSpacing)
    {
        _fixedPositions.Clear();
        _fixedAngles.Clear();
        if (handCardCount <= 0) return;

        float totalWidth = handCardCount * cardWidth + (handCardCount - 1) * cardSpacing;
        float startX = -totalWidth / 2f + cardWidth / 2f;

        List<float> yValues = new List<float>();

        for (int i = 0; i < handCardCount; i++)
        {
            float x = startX + i * (cardWidth + cardSpacing);
            float y = 0f;

            switch (_fixedCurve)
            {
                case FixedPositionCurve.Arc:
                {
                    float t = (handCardCount > 1) ? (float)i / (handCardCount - 1) : 0.5f;
                    y = -_curveIntensity * Mathf.Abs(Mathf.Sin(t * Mathf.PI));
                    break;
                }
                case FixedPositionCurve.Parabola:
                {
                    float t = (handCardCount > 1) ? (float)i / (handCardCount - 1) - 0.5f : 0f;
                    y = -_curveIntensity * (t * t * 4f);
                    break;
                }
                default:
                {
                    y = 0f;
                    break;
                }
            }

            _fixedPositions.Add(handAreaPosition + new Vector2(x, y));
            yValues.Add(y);
        }

        float dx = cardWidth + cardSpacing;
        for (int i = 0; i < handCardCount; i++)
        {
            float dy;
            if (handCardCount == 1)
            {
                dy = 0f;
            }
            else if (i == 0)
            {
                dy = yValues[i + 1] - yValues[i];
            }
            else if (i == handCardCount - 1)
            {
                dy = yValues[i] - yValues[i - 1];
            }
            else
            {
                dy = (yValues[i + 1] - yValues[i - 1]) * 0.5f;
            }

            float angle = Mathf.Clamp(Mathf.Atan2(dy, dx) * Mathf.Rad2Deg, -_maxRotationAngle, _maxRotationAngle);
            _fixedAngles.Add(angle);
        }
    }

    public void ClearFixedPositions()
    {
        _fixedPositions.Clear();
        _fixedAngles.Clear();
    }

    public void CopySettingsFrom(HandCardArranger source)
    {
        if (source == null) return;
        _moveDuration = source._moveDuration;
        _staggerDelay = source._staggerDelay;
        _cardSpacing = source._cardSpacing;
        _maxHandWidth = source._maxHandWidth;
        _minSpacing = source._minSpacing;
        _curveIntensity = source._curveIntensity;
        _handAreaOffset = source._handAreaOffset;
        _maxRotationAngle = source._maxRotationAngle;
    }

    private void OnDestroy()
    {
        if (_arrangeCoroutine != null)
            StopCoroutine(_arrangeCoroutine);
        StopAllMoveCoroutines();
        PauseAllFloating(false);
        PauseAllHover(false);
    }
}
