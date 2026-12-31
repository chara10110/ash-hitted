using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The render-texture raycaster restores screen coordinates before dispatching drag events.
[RequireComponent(typeof(RectTransform))]
public sealed class CardPoolInput : MonoBehaviour, IScrollHandler, IInitializePotentialDragHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private ScrollRect _scroll;

    private void Awake()
    {
        _scroll = GetComponentInParent<ScrollRect>();
    }

    public void OnScroll(PointerEventData data)
    {
        // Scroll down advances right in a horizontal list. Preserve native horizontal input.
        var delta = data.scrollDelta;
        data.scrollDelta = new Vector2(delta.x, -delta.y);
        try { _scroll.OnScroll(data); }
        finally { data.scrollDelta = delta; }
    }

    public void OnInitializePotentialDrag(PointerEventData data) => _scroll.OnInitializePotentialDrag(data);

    public void OnBeginDrag(PointerEventData data)
    {
        data.eligibleForClick = false;
        ForwardDrag(data, true);
    }

    public void OnDrag(PointerEventData data) => ForwardDrag(data, false);

    private void ForwardDrag(PointerEventData data, bool begin)
    {
        var screen = data.position;
        data.position = RenderTextureAdapterManager.ConvertScreenPoint(screen);
        try
        {
            if (begin) _scroll.OnBeginDrag(data);
            else _scroll.OnDrag(data);
        }
        finally { data.position = screen; }
    }

    public void OnEndDrag(PointerEventData data) => _scroll.OnEndDrag(data);
}
