using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private TMP_Text redText;
    [SerializeField] private TMP_Text greenText;
    [SerializeField] private TMP_Text blueText;
    [SerializeField] private TMP_Text timerText;

    void Update()
    {
        UpdateSphereCount();
        UpdateTimer();
    }

    void UpdateSphereCount()
    {
        redText.text = "Red Spheres: " + SpawnerManager.Instance.GetRedCount();
        greenText.text = "Green Spheres: " + SpawnerManager.Instance.GetGreenCount();
        blueText.text = "Blue Spheres: " + SpawnerManager.Instance.GetBlueCount();
    }

    void UpdateTimer()
    {
        float time = FindObjectOfType<GameManager>().GetTime();

        int minutes = (int)time / 60;
        int seconds = (int)time % 60;

        timerText.text = minutes.ToString("00") + ":" + seconds.ToString("00");
    }
}