using UnityEngine;

public class GameCursor : MonoBehaviour
{
    [SerializeField] private Texture2D _cursorTexture;
    [SerializeField] private Texture2D _clickCursorTexture;
    [SerializeField] private Vector2 _hotspot = Vector2.zero;

    private static GameCursor _instance;
    private bool _isClicking;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInit()
    {
        if (_instance != null) return;
        var go = new GameObject("GameCursor");
        DontDestroyOnLoad(go);
        _instance = go.AddComponent<GameCursor>();
    }

    private void OnEnable()
    {
        if (_cursorTexture == null)
            _cursorTexture = Resources.Load<Texture2D>("pic/Polygon 3 (1)");

        if (_clickCursorTexture == null)
            _clickCursorTexture = Resources.Load<Texture2D>("pic/Polygon 3");

        SetNormalCursor();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        _isClicking = false;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _isClicking = true;
            SetClickCursor();
            AudioManager.PlayCursorClick();
        }

        if (Input.GetMouseButtonUp(0) && _isClicking)
        {
            _isClicking = false;
            SetNormalCursor();
        }
    }

    private void SetNormalCursor()
    {
        if (_cursorTexture != null)
            Cursor.SetCursor(_cursorTexture, _hotspot, CursorMode.Auto);
    }

    private void SetClickCursor()
    {
        if (_clickCursorTexture != null)
            Cursor.SetCursor(_clickCursorTexture, _hotspot, CursorMode.Auto);
    }
}
