using UnityEngine;

public class ExitBtn : MonoBehaviour {
    [SerializeField] private GameObject panel;

    public void PressGuide() {
        panel.SetActive(true);
    }

    public void PressExit() {
        panel.SetActive(false);
    }
}