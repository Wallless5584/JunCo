using UnityEngine;

// Shared logic for the Inventory, Shop and Pause menus:
// only one menu can be open at a time, and the player can't move while it is open.
public abstract class MenuBase : MonoBehaviour
{
    public static MenuBase Current { get; private set; }   // the menu that is open right now (or null)

    [SerializeField] protected GameObject panel;   // the part of the UI that is shown / hidden

    public bool IsOpen => Current == this;
    protected PlayerState Player => GameManager.Instance != null ? GameManager.Instance.Player : null;

    protected virtual void Awake()
    {
        panel.SetActive(false);
    }

    protected virtual void OnDestroy()
    {
        if (Current == this) Current = null;
    }

    public void Open()
    {
        if (Current != null || Player == null || !Player.CanAct) return;
        Current = this;
        panel.SetActive(true);
        Player.SetInMenu(true);
        OnOpened();
    }

    public void Close()
    {
        if (!IsOpen) return;
        Current = null;
        panel.SetActive(false);
        if (Player != null) Player.SetInMenu(false);
        OnClosed();
    }

    protected virtual void OnOpened() { }
    protected virtual void OnClosed() { }
}
