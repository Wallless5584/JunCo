using UnityEngine;

// The information of one unique item / paper. Shown in the inventory pop-up.
[System.Serializable]
public class ItemData
{
    public string itemName = "Unique Item";
    [TextArea(3, 8)] public string description = "Write the item's description here.";
    public Sprite image;                    // close-up image shown when inspecting
    [HideInInspector] public string id;     // filled in automatically
}

// A unique item or paper lying in the world (often buried in trash).
// Touch it and press Q: it goes into the inventory and the inspect pop-up opens.
public class UniqueItem : PlayerZone
{
    [SerializeField] KeyCode pickUpKey = KeyCode.Q;
    [SerializeField] ItemData data = new ItemData();

    public ItemData Data => data;

    protected override void Awake()
    {
        base.Awake();
        data.id = SaveSystem.MakeID(this);
    }

    protected override void OnPlayerEnter()
    {
        HUD.Show("Press Q to pick up: " + data.itemName);
    }

    void Update()
    {
        if (player == null || !player.CanAct || !Input.GetKeyDown(pickUpKey)) return;

        if (!player.Resources.TryAddItem(data))
        {
            HUD.Show("Inventory full!");
            return;
        }

        if (GameManager.Instance != null) GameManager.Instance.MarkRemoved(data.id);
        gameObject.SetActive(false);
        if (InventoryMenu.Instance != null) InventoryMenu.Instance.OpenAndInspect(data);
    }
}
