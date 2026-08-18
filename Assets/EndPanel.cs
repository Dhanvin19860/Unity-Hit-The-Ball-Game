using UnityEngine;
using TMPro;

public class EndPanel : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text redCountText;
    [SerializeField] private TMP_Text greenCountText;
    [SerializeField] private TMP_Text blueCountText;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void ShowEndScreen(int redDestroyed, int greenDestroyed, int blueDestroyed)
    {
        titleText.text = "Game Over";
        redCountText.text = "Red Destroyed: " + redDestroyed;
        greenCountText.text = "Green Destroyed: " + greenDestroyed;
        blueCountText.text = "Blue Destroyed: " + blueDestroyed;

        gameObject.SetActive(true);
    }

    public void OnRestartButtonClicked()
    {
        GameManager.Instance.RestartGame();
    }

    public void OnQuitButtonClicked()
    {
        Application.Quit();
    }
}