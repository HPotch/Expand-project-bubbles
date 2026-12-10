using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartManager : MonoBehaviour
{
    private void Start()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            SceneManager.LoadScene("Main", LoadSceneMode.Single);
    }
}
