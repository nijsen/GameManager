// Main Menu and UI Logic:
// This handles the Main Menu, Settings, and Quit stories.
// 
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;

    // Story: Launch game/Start
    public void StartGame()
    {
        // Replace "Level1" with your actual scene name
        SceneManager.LoadScene("Level1");
    }

    // Story: Settings Menu Toggle
    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    // Story: Quit/Exit Option
    public void QuitGame()
    {
        Debug.Log("Game is exiting...");
        Application.Quit(); 
    }
}
