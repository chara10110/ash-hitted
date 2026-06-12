using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatusIconDisplay : MonoBehaviour
{
    [SerializeField] private GameObject _poisonRoot;
    [SerializeField] private TMP_Text _poisonCountText;
    [SerializeField] private GameObject _shieldRoot;
    [SerializeField] private TMP_Text _shieldCountText;

    public void UpdatePoison(int stacks)
    {
        if (_poisonRoot == null) return;
        if (stacks > 0)
        {
            _poisonRoot.SetActive(true);
            if (_poisonCountText != null) _poisonCountText.text = stacks.ToString();
        }
        else
        {
            _poisonRoot.SetActive(false);
        }
    }

    public void UpdateShield(int stacks)
    {
        if (_shieldRoot == null) return;
        if (stacks > 0)
        {
            _shieldRoot.SetActive(true);
            if (_shieldCountText != null) _shieldCountText.text = stacks.ToString();
        }
        else
        {
            _shieldRoot.SetActive(false);
        }
    }

    public void ResetAll()
    {
        UpdatePoison(0);
        UpdateShield(0);
    }
}
