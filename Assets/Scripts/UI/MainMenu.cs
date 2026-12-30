using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// The Main Menu scene: title, Play and Options.
// Play loads the game scene; the GameManager there puts the player back where they last were.
public class MainMenu : MonoBehaviour
{
    [SerializeField] string gameScene = "Scene0";

    [SerializeField] GameObject mainPanel;
    [SerializeField] Button playButton;
    [SerializeField] Button optionsButton;

    [Header("Options")]
    [SerializeField] GameObject optionsPanel;
    [SerializeField] Text optionsInfoText;
    [SerializeField] Button resetProgressButton;
    [SerializeField] Button backButton;

    void Awake()
    {
        Time.timeScale = 1f;
        playButton.onClick.AddListener(Play);
        optionsButton.onClick.AddListener(OpenOptions);
        resetProgressButton.onClick.AddListener(ResetProgress);
        backButton.onClick.AddListener(CloseOptions);
        mainPanel.SetActive(true);
        optionsPanel.SetActive(false);
    }

    void Play()
    {
        SceneManager.LoadScene(gameScene);
    }

    void OpenOptions()
    {
        mainPanel.SetActive(false);
        optionsPanel.SetActive(true);
        optionsInfoText.text = SaveSystem.HasSave ? "You have a saved game." : "No saved game yet.";
    }

    void ResetProgress()
    {
        SaveSystem.Delete();
        optionsInfoText.text = "Progress reset. Play will start at the Spawn.";
    }

    void CloseOptions()
    {
        optionsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}
