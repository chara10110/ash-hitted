using UnityEngine;
using UnityEngine.UI;

public class GameCursor : MonoBehaviour
{
    [SerializeField] private Sprite _cursorSprite;
    [SerializeField] private Vector2 _hotspot = Vector2.zero;
    [SerializeField] private Vector2 _size = new Vector2(32, 32);

    private Image _cursorImage;
    private RectTransform _cursorRect;
    private Canvas _canvas;

    private void OnEnable()
    {
        _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null)
        {
            Debug.LogError("[GameCursor] 需要挂在 Canvas 下");
            enabled = false;
            return;
        }

        var go = new GameObject("GameCursorImage");
        go.transform.SetParent(transform, false);

        _cursorRect = go.AddComponent<RectTransform>();
        _cursorRect.sizeDelta = _size;
        _cursorRect.pivot = new Vector2(0, 1);

        _cursorImage = go.AddComponent<Image>();
        if (_cursorSprite != null)
        {
            _cursorImage.sprite = _cursorSprite;
            _cursorImage.preserveAspect = true;
        }
        else
        {
            _cursorImage.color = new Color(1, 1, 1, 0.8f);
        }

        _cursorImage.raycastTarget = false;

        Cursor.visible = false;
    }

    private void OnDisable()
    {
        if (_cursorImage != null)
            Destroy(_cursorImage.gameObject);
        _cursorImage = null;
        _cursorRect = null;

        Cursor.visible = true;
    }

    private void Update()
    {
        if (_cursorRect == null || _canvas == null) return;

        Vector2 mousePos = Input.mousePosition;
        _cursorRect.position = mousePos - _hotspot;

        if (Input.GetMouseButtonDown(0))
            AudioManager.PlayCursorClick();
    }
}
