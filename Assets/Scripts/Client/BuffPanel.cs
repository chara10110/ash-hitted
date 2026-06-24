using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuffPanel : MonoBehaviour
{
    [SerializeField] private GameObject _buffPrefab;
    [SerializeField] private Transform _buffContainer;
    [SerializeField] private Button _viewMoreButton;
    [SerializeField] private int _maxVisible = 3;
    [SerializeField] private float _animationDuration = 0.3f;
    [SerializeField] private float _slideDistance = 100f;
    [SerializeField] private float _slotWidth = 120f;
    [SerializeField] private float _slotHeight = 30f;
    [SerializeField] private bool _shiftUp = false;
    [SerializeField] private bool _newestFirst = true;

    public event Action<List<PlayerBuff>> OnViewMoreClicked;

    private readonly List<BuffSlot> _slots = new List<BuffSlot>();
    private readonly List<PlayerBuff> _allBuffs = new List<PlayerBuff>();
    private VerticalLayoutGroup _layoutGroup;
    private GameObject _tooltipPanel;
    private TMP_Text _tooltipText;
    private RectTransform _tooltipRect;
    private Coroutine _buffAnimCoroutine;

    private class BuffSlot
    {
        public GameObject gameObject;
        public RectTransform rectTransform;
        public CanvasGroup canvasGroup;
        public TMP_Text text;
        public LayoutElement layoutElement;
    }

    private void Awake()
    {
        if (_buffContainer != null)
            _layoutGroup = _buffContainer.GetComponent<VerticalLayoutGroup>();

        if (_viewMoreButton != null)
            _viewMoreButton.onClick.AddListener(() => OnViewMoreClicked?.Invoke(_allBuffs));
    }

    private void OnDisable()
    {
        if (_buffAnimCoroutine != null) { StopCoroutine(_buffAnimCoroutine); _buffAnimCoroutine = null; }
    }

    public void InitTooltip(GameObject tooltipPanel, TMP_Text tooltipText, RectTransform tooltipRect)
    {
        _tooltipPanel = tooltipPanel;
        _tooltipText = tooltipText;
        _tooltipRect = tooltipRect;

        for (int i = 0; i < _slots.Count; i++)
        {
            string buffId = i < _allBuffs.Count ? GetBuffId(_allBuffs[i]) : null;
            SetupTooltipOnSlot(_slots[i], buffId);
        }
    }

    public void UpdateBuffs(List<PlayerBuff> newBuffs)
    {
        if (newBuffs == null)
            newBuffs = new List<PlayerBuff>();

        var filtered = new List<PlayerBuff>();
        foreach (var b in newBuffs)
        {
            if (b.shieldStacks > 0 || b.poisonStacks > 0) continue;
            filtered.Add(b);
        }

        var oldBuffs = new List<PlayerBuff>(_allBuffs);
        _allBuffs.Clear();
        if (_newestFirst)
        {
            for (int i = filtered.Count - 1; i >= 0; i--)
                _allBuffs.Add(filtered[i]);
        }
        else
        {
            _allBuffs.AddRange(filtered);
        }

        int oldCount = oldBuffs.Count;
        int newCount = _allBuffs.Count;

        if (newCount == 0)
        {
            ClearAllSlots();
            UpdateViewMoreButton();
            return;
        }

        if (oldCount == 0)
        {
            ClearAllSlots();
            StopBuffAnimCoroutine();
            _buffAnimCoroutine = StartCoroutine(AnimateNewBuffAdded());
            return;
        }

        bool firstBuffChanged = newCount > 0 && !BuffsEqual(_allBuffs[0], oldBuffs[0]);

        if (firstBuffChanged)
        {
            StopBuffAnimCoroutine();
            _buffAnimCoroutine = StartCoroutine(AnimateNewBuffAdded());
        }
        else
        {
            RefreshSlotTexts();
            EnsureSlotCount();
            UpdateViewMoreButton();
        }
    }

    public List<PlayerBuff> GetAllBuffs()
    {
        return new List<PlayerBuff>(_allBuffs);
    }

    private void StopBuffAnimCoroutine()
    {
        if (_buffAnimCoroutine != null) { StopCoroutine(_buffAnimCoroutine); _buffAnimCoroutine = null; }
    }

    private IEnumerator AnimateNewBuffAdded()
    {
        int existingCount = _slots.Count;
        bool removeLast = existingCount >= _maxVisible;

        if (existingCount > 0)
        {
            float spacing = _layoutGroup != null ? _layoutGroup.spacing : 0f;
            float step = _slotHeight + spacing;

            var oldPositions = new Vector2[existingCount];
            var newPositions = new Vector2[existingCount];
            for (int i = 0; i < existingCount; i++)
            {
                oldPositions[i] = _slots[i].rectTransform.anchoredPosition;
                newPositions[i] = new Vector2(oldPositions[i].x, oldPositions[i].y + (_shiftUp ? step : -step));
                _slots[i].layoutElement.ignoreLayout = true;
            }

            float elapsed = 0f;
            while (elapsed < _animationDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / _animationDuration);
                float easedT = UIAnimationHelper.EaseOutCubic(t);

                int shiftCount = removeLast ? existingCount - 1 : existingCount;
                for (int i = 0; i < shiftCount; i++)
                    _slots[i].rectTransform.anchoredPosition = Vector2.Lerp(oldPositions[i], newPositions[i], easedT);

                if (removeLast)
                {
                    float fadeT = UIAnimationHelper.EaseInQuad(t);
                    var last = _slots[existingCount - 1];
                    last.rectTransform.anchoredPosition = Vector2.Lerp(oldPositions[existingCount - 1], newPositions[existingCount - 1], easedT);
                    last.canvasGroup.alpha = Mathf.Lerp(1f, 0f, fadeT);
                }

                yield return null;
            }

            int remainCount = removeLast ? existingCount - 1 : existingCount;
            for (int i = 0; i < remainCount; i++)
                _slots[i].rectTransform.anchoredPosition = newPositions[i];

            if (removeLast)
            {
                var last = _slots[existingCount - 1];
                _slots.RemoveAt(existingCount - 1);
                DestroySlot(last);
            }
        }

        var newSlot = CreateSlot(0, 0f);
        if (newSlot != null)
        {
            ForceRebuildLayout();
            yield return StartCoroutine(SlideInSlot(newSlot));
        }

        for (int i = 0; i < _slots.Count; i++)
            _slots[i].layoutElement.ignoreLayout = false;

        ForceRebuildLayout();

        RefreshSlotTexts();
        EnsureSlotCount();
        UpdateViewMoreButton();
    }

    private BuffSlot CreateSlot(int index, float initialAlpha = 1f)
    {
        if (_buffPrefab == null || _buffContainer == null)
        {
            Debug.LogError("BuffPanel: _buffPrefab or _buffContainer is null!");
            return null;
        }

        var go = Instantiate(_buffPrefab, _buffContainer);
        if (go == null)
        {
            Debug.LogError("BuffPanel: Failed to instantiate buff prefab!");
            return null;
        }

        var slot = new BuffSlot
        {
            gameObject = go,
            rectTransform = go.GetComponent<RectTransform>(),
            canvasGroup = go.GetComponent<CanvasGroup>(),
            text = go.GetComponentInChildren<TMP_Text>(),
            layoutElement = go.GetComponent<LayoutElement>()
        };

        if (slot.rectTransform == null)
            slot.rectTransform = go.AddComponent<RectTransform>();

        if (slot.canvasGroup == null)
            slot.canvasGroup = go.AddComponent<CanvasGroup>();

        if (slot.layoutElement == null)
            slot.layoutElement = go.AddComponent<LayoutElement>();

        slot.layoutElement.minWidth = _slotWidth;
        slot.layoutElement.minHeight = _slotHeight;
        slot.layoutElement.preferredWidth = _slotWidth;
        slot.layoutElement.preferredHeight = _slotHeight;
        slot.layoutElement.flexibleWidth = 0;
        slot.layoutElement.flexibleHeight = 0;

        go.transform.SetSiblingIndex(index);
        _slots.Insert(index, slot);

        if (index < _allBuffs.Count)
        {
            string buffText = FormatBuffText(_allBuffs[index]);
            if (slot.text != null)
                slot.text.text = buffText;
        }

        slot.canvasGroup.alpha = initialAlpha;

        if (slot.text != null)
        {
            var textGraphic = slot.text as Graphic;
            if (textGraphic != null)
                textGraphic.raycastTarget = false;
        }

        string buffId = index < _allBuffs.Count ? GetBuffId(_allBuffs[index]) : null;
        SetupTooltipOnSlot(slot, buffId);

        return slot;
    }

    private void SetupTooltipOnSlot(BuffSlot slot, string buffId = null)
    {
        if (slot == null || slot.gameObject == null || _tooltipPanel == null) return;

        var existing = slot.gameObject.GetComponent<BuffTooltip>();
        if (existing != null)
        {
            existing.Init(_tooltipPanel, _tooltipText, _tooltipRect);
            if (!string.IsNullOrEmpty(buffId))
                existing.SetDirectBuffId(buffId);
            return;
        }

        var tip = slot.gameObject.AddComponent<BuffTooltip>();
        tip.Init(_tooltipPanel, _tooltipText, _tooltipRect);
        if (!string.IsNullOrEmpty(buffId))
            tip.SetDirectBuffId(buffId);
    }

    private IEnumerator SlideInSlot(BuffSlot slot)
    {
        if (slot == null || slot.rectTransform == null) yield break;

        slot.layoutElement.ignoreLayout = true;

        slot.canvasGroup.alpha = 0f;

        Vector2 targetPos = slot.rectTransform.anchoredPosition;
        Vector2 startPos = new Vector2(targetPos.x - _slideDistance, targetPos.y);
        slot.rectTransform.anchoredPosition = startPos;

        float elapsed = 0f;
        while (elapsed < _animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseOutCubic(Mathf.Clamp01(elapsed / _animationDuration));
            slot.rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            slot.canvasGroup.alpha = Mathf.Lerp(0f, 1f, t);
            yield return null;
        }

        slot.rectTransform.anchoredPosition = targetPos;
        slot.canvasGroup.alpha = 1f;

        slot.layoutElement.ignoreLayout = false;

        ForceRebuildLayout();
    }

    private IEnumerator FadeOutSlot(BuffSlot slot)
    {
        if (slot == null || slot.canvasGroup == null) yield break;

        float elapsed = 0f;
        float startAlpha = slot.canvasGroup.alpha;

        while (elapsed < _animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = UIAnimationHelper.EaseInQuad(Mathf.Clamp01(elapsed / _animationDuration));
            slot.canvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, t);
            yield return null;
        }

        slot.canvasGroup.alpha = 0f;
    }

    private void RefreshSlotTexts()
    {
        int visibleCount = Mathf.Min(_allBuffs.Count, _maxVisible);
        for (int i = 0; i < _slots.Count && i < visibleCount; i++)
        {
            var slot = _slots[i];
            if (slot.text != null && i < _allBuffs.Count)
            {
                slot.text.text = FormatBuffText(_allBuffs[i]);
            }
            var tip = slot.gameObject.GetComponent<BuffTooltip>();
            if (tip != null && i < _allBuffs.Count)
            {
                tip.SetDirectBuffId(GetBuffId(_allBuffs[i]));
            }
        }
    }

    private string FormatBuffText(PlayerBuff buff)
    {
        if (buff == null) return "";

        string buffName = buff.buffName ?? "";

        if (buff.chargeStacks > 0)
            return $"<link=\"{buffName}\">{buffName}{buff.chargeStacks}</link>";
        if (buff.energyStacks > 0)
            return $"<link=\"{buffName}\">{buffName}{buff.energyStacks}</link>";
        if (!string.IsNullOrEmpty(buffName))
            return $"<link=\"{buffName}\">{buffName}</link>";

        return "";
    }

    private string GetBuffId(PlayerBuff buff)
    {
        if (buff == null) return null;
        return buff.buffName;
    }

    private void EnsureSlotCount()
    {
        int targetCount = Mathf.Min(_allBuffs.Count, _maxVisible);

        while (_slots.Count > targetCount)
        {
            var lastSlot = _slots[_slots.Count - 1];
            _slots.RemoveAt(_slots.Count - 1);
            DestroySlot(lastSlot);
        }

        while (_slots.Count < targetCount)
        {
            CreateSlot(_slots.Count);
        }
    }

    private void ClearAllSlots()
    {
        foreach (var slot in _slots)
        {
            DestroySlot(slot);
        }
        _slots.Clear();
    }

    private void DestroySlot(BuffSlot slot)
    {
        if (slot?.gameObject != null)
            Destroy(slot.gameObject);
    }

    private void UpdateViewMoreButton()
    {
        if (_viewMoreButton != null)
            _viewMoreButton.gameObject.SetActive(_allBuffs.Count > _maxVisible);
    }

    private void ForceRebuildLayout()
    {
        if (_layoutGroup != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(_layoutGroup.GetComponent<RectTransform>());
        }
    }

    private bool BuffsEqual(PlayerBuff a, PlayerBuff b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;
        return a.buffName == b.buffName
            && a.shieldStacks == b.shieldStacks
            && a.poisonStacks == b.poisonStacks
            && a.chargeStacks == b.chargeStacks
            && a.energyStacks == b.energyStacks;
    }
}
