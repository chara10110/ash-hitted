using UnityEngine;

public class RenderTextureBootstrap : MonoBehaviour
{
    [SerializeField] private bool _autoRegisterOnStart = true;
    [SerializeField] private bool _destroySelfAfterInit = true;
    [SerializeField] private int _initFrameDelay = 2;

    private void Start()
    {
        if (_autoRegisterOnStart)
            StartCoroutine(InitRoutine());
    }

    private System.Collections.IEnumerator InitRoutine()
    {
        for (int i = 0; i < _initFrameDelay; i++)
            yield return null;

        EnsureManager();

        if (RenderTextureAdapterManager.Instance != null)
            RenderTextureAdapterManager.Instance.RegisterAllCanvasesInScene();

        if (_destroySelfAfterInit)
            Destroy(this);
    }

    private void EnsureManager()
    {
        if (RenderTextureAdapterManager.Instance != null) return;

        var existing = FindObjectOfType<RenderTextureAdapterManager>();
        if (existing != null) return;

        var go = new GameObject("[RenderTextureAdapter]");
        go.AddComponent<RenderTextureAdapterManager>();
    }

    public void InitNow()
    {
        EnsureManager();

        if (RenderTextureAdapterManager.Instance != null)
            RenderTextureAdapterManager.Instance.RegisterAllCanvasesInScene();
    }
}
