using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class End : MonoBehaviour {
    private bool _last;
    [SerializeField] private GameObject Text;
    

    private void Awake() {
        StartCoroutine(WaitSome());
    }

    private IEnumerator WaitSome() {
        yield return new WaitForSeconds(2);
        _last = true;
        Text.SetActive(true);
    }

    private void Update() {
        if(!_last) return;
        if (Keyboard.current.anyKey.isPressed) {
            Application.Quit();
        }
    }
}