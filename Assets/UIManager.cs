using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject optionsPanel;

    public void StartGame()
    {
        Debug.Log("Game Started");
    }

    public void OpenOptions()
    {
        Debug.Log("Open Options");

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
        }
    }

    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}