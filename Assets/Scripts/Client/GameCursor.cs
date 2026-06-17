using UnityEngine;

public class GameCursor : MonoBehaviour
{
    [SerializeField] private Texture2D _cursorTexture;
    [SerializeField] private Vector2 _hotspot = Vector2.zero;

    private static GameCursor _instance;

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

        if (_cursorTexture != null)
            Cursor.SetCursor(_cursorTexture, _hotspot, CursorMode.Auto);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void OnDisable()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            AudioManager.PlayCursorClick();
    }
}
