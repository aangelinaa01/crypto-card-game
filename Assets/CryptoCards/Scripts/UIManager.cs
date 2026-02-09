using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        HideAllPanels();
    }

    [Header("UI Panels")]
    public GameObject aboutPanel;
    public GameObject rulesPanel;
    public GameObject cashPanel;
    public GameObject ratePanel;
    public GameObject healthPanel;
    public GameObject investPanel;
    public GameObject insidePanel;

    private GameObject currentPanel = null;

    public void GoToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void GoToMain()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void ShowPanel(GameObject targetPanel)
    {
        if (targetPanel == null) return;

        if (currentPanel == targetPanel && targetPanel.activeSelf)
        {
            targetPanel.SetActive(false);
            currentPanel = null;
        }
        else
        {
            if (currentPanel != null)
                currentPanel.SetActive(false);
            targetPanel.SetActive(true);
            currentPanel = targetPanel;
        }
    }

    public void HideAllPanels()
    {
        GameObject[] panels = {
            aboutPanel, rulesPanel, cashPanel, ratePanel,
            healthPanel, investPanel, insidePanel
        };

        foreach (var panel in panels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
            else
            {
                Debug.Log("Панель NULL");
            }
        }
    }
}
