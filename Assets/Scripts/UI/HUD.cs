using UnityEngine;
using UnityEngine.UI;

// Gameplay UI: trash / metal / Juns counters (top left) and short messages (top centre).
public class HUD : MonoBehaviour
{
    public static HUD Instance { get; private set; }

    [SerializeField] Text trashText;
    [SerializeField] Text metalText;
    [SerializeField] Text junsText;
    [SerializeField] Text messageText;
    [SerializeField] float messageDuration = 2.5f;

    PlayerResources resources;

    void Awake()
    {
        Instance = this;
        messageText.text = "";
    }

    void Start()
    {
        resources = GameManager.Instance.Player.Resources;
        resources.Changed += Refresh;   // redraw only when the numbers change
        Refresh();
    }

    void OnDestroy()
    {
        if (resources != null) resources.Changed -= Refresh;
        if (Instance == this) Instance = null;
    }

    void Refresh()
    {
        trashText.text = "Trash: " + resources.trash + "/" + resources.trashCapacity;
        metalText.text = "Metal: " + resources.metal + "/" + resources.metalCapacity;
        junsText.text = "Juns: " + resources.juns;
    }

    // Any script can call HUD.Show("text") to show a short message
    public static void Show(string message)
    {
        if (Instance != null) Instance.ShowMessage(message);
    }

    void ShowMessage(string message)
    {
        messageText.text = message;
        CancelInvoke(nameof(ClearMessage));
        Invoke(nameof(ClearMessage), messageDuration);
    }

    void ClearMessage()
    {
        messageText.text = "";
    }
}
