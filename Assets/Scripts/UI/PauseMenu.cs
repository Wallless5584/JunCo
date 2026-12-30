using UnityEngine;
using UnityEngine.UI;

// Escape: closes whichever menu is open, or opens the Pause Menu (which freezes time).
public class PauseMenu : MenuBase
{
    [SerializeField] KeyCode pauseKey = KeyCode.Escape;
    [SerializeField] Button resumeButton;
    [SerializeField] Button respawnButton;
    [SerializeField] Button mainMenuButton;

    protected override void Awake()
    {
        base.Awake();
        resumeButton.onClick.AddListener(Close);
        respawnButton.onClick.AddListener(RespawnPressed);
        mainMenuButton.onClick.AddListener(MainMenuPressed);
    }

    void Update()
    {
        if (!Input.GetKeyDown(pauseKey)) return;
        if (Current != null) Current.Close();   // Escape closes any open menu (also this one)
        else Open();
    }

    protected override void OnOpened() { Time.timeScale = 0f; }
    protected override void OnClosed() { Time.timeScale = 1f; }

    void RespawnPressed()
    {
        Close();
        GameManager.Instance.Respawn();   // back to spawn with the crane, resources are kept
    }

    void MainMenuPressed()
    {
        Close();
        GameManager.Instance.ReturnToMainMenu();   // saves first, so the position is kept
    }
}
