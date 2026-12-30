using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// E opens / closes the inventory. Shows one slot per inventory space (4 by default).
// Clicking an item opens a pop-up with its image (left) and description (right);
// clicking outside the pop-up closes it. At the Recycler the pop-up also shows a Recycle button.
public class InventoryMenu : MenuBase
{
    public static InventoryMenu Instance { get; private set; }

    [SerializeField] KeyCode toggleKey = KeyCode.E;

    [Header("Slot grid")]
    [SerializeField] RectTransform slotContainer;
    [SerializeField] Button slotTemplate;   // hidden example slot that gets copied for every slot
    [SerializeField] int columns = 4;
    [SerializeField] Vector2 cellSize = new Vector2(160f, 160f);
    [SerializeField] Vector2 spacing = new Vector2(20f, 20f);

    [Header("Item pop-up")]
    [SerializeField] GameObject popup;
    [SerializeField] Button popupBackground;   // invisible full-screen button behind the pop-up window
    [SerializeField] Image popupImage;
    [SerializeField] Text popupTitle;
    [SerializeField] Text popupDescription;
    [SerializeField] Button recycleButton;
    [SerializeField] Text recycleButtonText;

    readonly List<Button> slots = new List<Button>();
    ItemData shownItem;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        slotTemplate.gameObject.SetActive(false);
        popup.SetActive(false);
        popupBackground.onClick.AddListener(HidePopup);
        recycleButton.onClick.AddListener(RecycleShownItem);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (!Input.GetKeyDown(toggleKey)) return;
        if (IsOpen) Close();
        else Open();   // Open() checks that no other menu is open and the player is free
    }

    protected override void OnOpened()
    {
        BuildSlots();
        HidePopup();
    }

    // Used when picking up an item with Q
    public void OpenAndInspect(ItemData item)
    {
        Open();
        if (IsOpen) ShowItem(item);
    }

    // Rebuilds the slots (only when the menu opens or an item is recycled)
    void BuildSlots()
    {
        foreach (Button oldSlot in slots) Destroy(oldSlot.gameObject);
        slots.Clear();

        PlayerResources res = Player.Resources;
        int slotCount = res.inventorySlots;
        int rows = Mathf.CeilToInt(slotCount / (float)columns);
        Vector2 step = cellSize + spacing;
        Vector2 firstSlot = new Vector2(-(Mathf.Min(columns, slotCount) - 1) * step.x / 2f, (rows - 1) * step.y / 2f);

        for (int i = 0; i < slotCount; i++)
        {
            Button slot = Instantiate(slotTemplate, slotContainer);
            slot.gameObject.SetActive(true);
            RectTransform slotRect = (RectTransform)slot.transform;
            slotRect.sizeDelta = cellSize;
            slotRect.anchoredPosition = firstSlot + new Vector2((i % columns) * step.x, -(i / columns) * step.y);

            Text label = slot.GetComponentInChildren<Text>();
            Transform iconTransform = slot.transform.Find("Icon");
            Image icon = iconTransform != null ? iconTransform.GetComponent<Image>() : null;

            if (i < res.items.Count)
            {
                ItemData item = res.items[i];
                label.text = item.itemName;
                if (icon != null)
                {
                    icon.sprite = item.image;
                    icon.enabled = item.image != null;
                }
                slot.onClick.AddListener(() => ShowItem(item));
            }
            else
            {
                label.text = "Empty";
                if (icon != null) icon.enabled = false;
                slot.interactable = false;
            }
            slots.Add(slot);
        }
    }

    void ShowItem(ItemData item)
    {
        shownItem = item;
        popup.SetActive(true);
        popupTitle.text = item.itemName;
        popupDescription.text = item.description;
        popupImage.sprite = item.image;   // no image yet = plain grey box

        recycleButton.gameObject.SetActive(Player.AtRecycler);
        recycleButtonText.text = "Recycle (+" + Player.Resources.junsPerUniqueItem + " Juns)";
    }

    void HidePopup()
    {
        popup.SetActive(false);
        shownItem = null;
    }

    void RecycleShownItem()
    {
        if (shownItem == null) return;
        Player.Resources.RecycleItem(shownItem);
        HUD.Show("Recycled " + shownItem.itemName + " for " + Player.Resources.junsPerUniqueItem + " Juns");
        HidePopup();
        BuildSlots();
    }
}
