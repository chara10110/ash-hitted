using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HandCardArranger : MonoBehaviour
{
    [Header("Arrange Settings")]
    [SerializeField] private float _moveDuration = 0.25f;
    [SerializeField] private float _staggerDelay = 0.05f;
    [SerializeField] private float _cardSpacing = 3f;

    private RectTransform _containerRect;
    private Coroutine _arrangeCoroutine;
    private List<Coroutine> _moveCoroutines = new List<Coroutine>();

    private void Awake()
    {
        _containerRect = GetComponent<RectTransform>();
    }

    public void ArrangeCards()
    {
        CancelArrange();
        _arrangeCoroutine = StartCoroutine(ArrangeSequence());
    }

    public void CancelArrange()
    {
        if (_arrangeCoroutine != null)
            StopCoroutine(_arrangeCoroutine);
        StopAllMoveCoroutines();
        PauseAllFloating(false);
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

    private void PauseAllFloating(bool pause)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            var floating = transform.GetChild(i).GetComponent<FloatingCard>();
            if (floating != null)
                floating.Paused = pause;
        }
    }

    private IEnumerator ArrangeSequence()
    {
        PauseAllFloating(true);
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

        float containerWidth = _containerRect.rect.width;
        float totalWidth = 0f;
        float spacing = _cardSpacing;
        var layout = GetComponent<UnityEngine.UI.HorizontalLayoutGroup>();
        if (layout != null && layout.enabled)
        {
            spacing = layout.spacing;
        }

        for (int i = 0; i < cards.Count; i++)
        {
            totalWidth += cards[i].rect.width * cards[i].localScale.x;
        }
        totalWidth += (cards.Count - 1) * spacing;

        float startX = -totalWidth / 2f + cards[0].rect.width * cards[0].localScale.x / 2f;

        for (int i = 0; i < cards.Count; i++)
        {
            float xPos = startX + i * (cards[i].rect.width * cards[i].localScale.x + spacing);
            targetPositions.Add(new Vector2(xPos, 0f));
        }

        for (int i = 0; i < cards.Count; i++)
        {
            yield return new WaitForSeconds(_staggerDelay);
            var c = StartCoroutine(MoveCardTo(cards[i], targetPositions[i]));
            _moveCoroutines.Add(c);
        }

        float totalWait = cards.Count * _staggerDelay + _moveDuration;
        yield return new WaitForSeconds(totalWait);

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i] == null) continue;
            var drag = cards[i].GetComponent<DraggableCard>();
            if (drag != null) drag.HomePosition = targetPositions[i];
            var floatingCard = cards[i].GetComponent<FloatingCard>();
            if (floatingCard != null)
            {
                floatingCard.ResetBasePosition();
                floatingCard.Paused = false;
            }
        }
    }

    private IEnumerator MoveCardTo(RectTransform card, Vector2 targetPos)
    {
        if (card == null || !card.gameObject.activeSelf) yield break;

        Vector2 startPos = card.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < _moveDuration)
        {
            if (card == null) yield break;
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _moveDuration));
            card.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            yield return null;
        }

        if (card == null) yield break;
        card.anchoredPosition = targetPos;
        var drag = card.GetComponent<DraggableCard>();
        if (drag != null) drag.HomePosition = targetPos;
    }

    private void OnDestroy()
    {
        if (_arrangeCoroutine != null)
            StopCoroutine(_arrangeCoroutine);
        StopAllMoveCoroutines();
        PauseAllFloating(false);
    }
}
