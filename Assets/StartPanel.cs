using UnityEngine;

public class StartPanel : MonoBehaviour
{
    public void OnStartButtonClicked()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        GameManager.Instance.StartGame();
        gameObject.SetActive(false);
    }

    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }
}