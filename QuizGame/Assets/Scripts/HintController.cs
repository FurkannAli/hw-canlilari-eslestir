using UnityEngine;
using TMPro;

public class HintController : MonoBehaviour
{
    [SerializeField] private GameObject hintPanel;
    [SerializeField] private TextMeshProUGUI hintText;

    private void Awake()
    {
        hintPanel.SetActive(false);
    }

    public void Show(string hint)
    {
        hintText.text = hint;
        hintPanel.SetActive(true);
    }

    public void Hide()
    {
        hintPanel.SetActive(false);
    }
}