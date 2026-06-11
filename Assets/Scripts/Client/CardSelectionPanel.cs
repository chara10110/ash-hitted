using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardSelectionPanel : MonoBehaviour
{
    [SerializeField] private ScrollRect _scrollRect;
    [SerializeField] private HorizontalLayoutGroup _layoutGroup;
    [SerializeField] private Button _panelConfirmButton;

    private readonly List<GameObject> _cardObjects = new List<GameObject>();

    public RectTransform ContentRect
    {
        get
        {
            if (_scrollRect != null && _scrollRect.content != null)
                return _scrollRect.content;
            return null;
        }
    }

    public HorizontalLayoutGroup LayoutGroup => _layoutGroup;

    private void Awake()
    {
        EnsureViewportMask();
    }

    private void EnsureViewportMask()
    {
        if (_scrollRect == null) return;
        var viewport = _scrollRect.viewport;
        if (viewport == null) return;
        if (viewport.GetComponent<Mask>() == null && viewport.GetComponent<RectMask2D>() == null)
            viewport.gameObject.AddComponent<RectMask2D>();
    }

    public void ClearCards()
    {
        foreach (var go in _cardObjects)
        {
            if (go != null)
                Destroy(go);
        }
        _cardObjects.Clear();
    }

    public GameObject AddCard(GameObject prefab)
    {
        if (ContentRect == null) return null;
        var go = Instantiate(prefab, ContentRect);
        StripShadow(go);
        _cardObjects.Add(go);
        return go;
    }

    private static void StripShadow(GameObject go)
    {
        var floating = go.GetComponent<FloatingCard>();
        if (floating != null) Destroy(floating);
        var shadow = go.transform.Find("Shadow");
        if (shadow != null) Destroy(shadow.gameObject);
    }

    public void ApplyLayout(float spacing, int paddingLeft, int paddingRight, int paddingTop, int paddingBottom)
    {
        if (_layoutGroup != null)
        {
            _layoutGroup.spacing = spacing;
            _layoutGroup.padding = new RectOffset(paddingLeft, paddingRight, paddingTop, paddingBottom);
        }
    }

    public int CardCount => _cardObjects.Count;

    public void ResetTrackedCards()
    {
        _cardObjects.Clear();
    }

    public GameObject GetCard(int index)
    {
        if (index < 0 || index >= _cardObjects.Count) return null;
        return _cardObjects[index];
    }

    public void SetConfirmActive(bool active)
    {
        if (_panelConfirmButton != null)
            _panelConfirmButton.gameObject.SetActive(active);
    }

    public void SetConfirmInteractable(bool interactable)
    {
        if (_panelConfirmButton != null)
            _panelConfirmButton.interactable = interactable;
    }

    public void SetConfirmText(string text)
    {
        if (_panelConfirmButton != null)
        {
            var label = _panelConfirmButton.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = text;
        }
    }

    public void BindConfirm(UnityEngine.Events.UnityAction callback)
    {
        if (_panelConfirmButton != null)
        {
            _panelConfirmButton.onClick.RemoveAllListeners();
            _panelConfirmButton.onClick.AddListener(callback);
        }
    }

    public void SetupConfirm(string text, UnityEngine.Events.UnityAction callback, bool interactable = true)
    {
        SetConfirmActive(true);
        SetConfirmText(text);
        SetConfirmInteractable(interactable);
        BindConfirm(callback);
    }
}
