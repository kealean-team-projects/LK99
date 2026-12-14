using UnityEngine;

public sealed class ExitBtn : MonoBehaviour {
    [SerializeField] private GameObject panel;

    public void PressGuide() {
        SetPanelActive(true);
    }

    public void PressExit() {
        SetPanelActive(false);
    }

    private void SetPanelActive(bool isActive) {
        if (panel != null) {
            panel.SetActive(isActive);
        }
    }
}
