using UnityEngine;

public sealed class PetCarePanelController : MonoBehaviour
{
    private CanvasGroup currentPanel;

    public void ShowScenePanel(CanvasGroup panel)
    {
        if (currentPanel == panel)
            return;

        if (currentPanel != null)
        {
            currentPanel.interactable = false;
            currentPanel.blocksRaycasts = false;
            currentPanel.gameObject.SetActive(false);
        }

        currentPanel = panel;
        panel.alpha = 1f;
        panel.interactable = true;
        panel.blocksRaycasts = true;
        panel.gameObject.SetActive(true);
    }
}
