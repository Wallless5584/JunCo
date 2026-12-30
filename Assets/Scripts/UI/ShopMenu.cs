using UnityEngine;
using UnityEngine.UI;

// The Shop Menu: one row for Vacuum Gun upgrades, one row for stat upgrades.
// Opened by the Shop object (R). Closed with R, Escape or the Close button.
// Prices and amounts come from the Shop object, so different shops could have different prices.
public class ShopMenu : MenuBase
{
    public static ShopMenu Instance { get; private set; }

    [SerializeField] KeyCode closeKey = KeyCode.R;
    [SerializeField] Text junsText;

    [Header("Row 1: Vacuum Gun upgrades")]
    [SerializeField] Text incineratorText;
    [SerializeField] Button incineratorButton;
    [SerializeField] Text magnetText;
    [SerializeField] Button magnetButton;

    [Header("Row 2: Stat upgrades")]
    [SerializeField] Text inventoryText;
    [SerializeField] Button inventoryButton;
    [SerializeField] Text storageText;
    [SerializeField] Button storageButton;

    [SerializeField] Button closeButton;

    Shop shop;
    int openedFrame;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        incineratorButton.onClick.AddListener(BuyIncinerator);
        magnetButton.onClick.AddListener(BuyMagnet);
        inventoryButton.onClick.AddListener(BuyInventorySpace);
        storageButton.onClick.AddListener(BuyStorageSpace);
        closeButton.onClick.AddListener(Close);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Instance == this) Instance = null;
    }

    public void OpenShop(Shop fromShop)
    {
        shop = fromShop;
        Open();
        if (!IsOpen) return;
        openedFrame = Time.frameCount;   // so the same R press doesn't close it straight away
        Refresh();
    }

    void Update()
    {
        if (IsOpen && Time.frameCount != openedFrame && Input.GetKeyDown(closeKey)) Close();
    }

    void BuyIncinerator()
    {
        if (!Player.Upgrades.incinerator && Pay(shop.incineratorPrice)) Player.Upgrades.incinerator = true;
        Refresh();
    }

    void BuyMagnet()
    {
        if (!Player.Upgrades.magnet && Pay(shop.magnetPrice)) Player.Upgrades.magnet = true;
        Refresh();
    }

    void BuyInventorySpace()
    {
        PlayerUpgrades upgrades = Player.Upgrades;
        if (upgrades.inventoryLevel < shop.maxStatLevel && Pay(shop.InventoryPrice(upgrades.inventoryLevel)))
        {
            upgrades.inventoryLevel++;
            Player.Resources.inventorySlots += shop.slotsPerUpgrade;
            Player.Resources.NotifyChanged();
        }
        Refresh();
    }

    void BuyStorageSpace()
    {
        PlayerUpgrades upgrades = Player.Upgrades;
        if (upgrades.storageLevel < shop.maxStatLevel && Pay(shop.StoragePrice(upgrades.storageLevel)))
        {
            upgrades.storageLevel++;
            Player.Resources.trashCapacity += shop.trashCapacityPerUpgrade;
            Player.Resources.metalCapacity += shop.metalCapacityPerUpgrade;
            Player.Resources.NotifyChanged();
        }
        Refresh();
    }

    bool Pay(int price)
    {
        if (Player.Resources.TrySpend(price)) return true;
        HUD.Show("Not enough Juns");
        return false;
    }

    // Updates all texts and buttons
    void Refresh()
    {
        PlayerUpgrades upgrades = Player.Upgrades;
        junsText.text = "Your Juns: " + Player.Resources.juns;

        SetRow(incineratorText, incineratorButton, "Incinerator", shop.incineratorPrice, upgrades.incinerator, "Owned");
        SetRow(magnetText, magnetButton, "Magnet", shop.magnetPrice, upgrades.magnet, "Owned");

        bool inventoryMaxed = upgrades.inventoryLevel >= shop.maxStatLevel;
        SetRow(inventoryText, inventoryButton,
            "Inventory Space +" + shop.slotsPerUpgrade + " (level " + upgrades.inventoryLevel + "/" + shop.maxStatLevel + ")",
            shop.InventoryPrice(upgrades.inventoryLevel), inventoryMaxed, "Maxed");

        bool storageMaxed = upgrades.storageLevel >= shop.maxStatLevel;
        SetRow(storageText, storageButton,
            "Trash Storage +" + shop.trashCapacityPerUpgrade + " / Metal +" + shop.metalCapacityPerUpgrade
            + " (level " + upgrades.storageLevel + "/" + shop.maxStatLevel + ")",
            shop.StoragePrice(upgrades.storageLevel), storageMaxed, "Maxed");
    }

    void SetRow(Text label, Button button, string upgradeName, int price, bool unavailable, string unavailableText)
    {
        label.text = unavailable ? upgradeName : upgradeName + "\n" + price + " Juns";
        button.interactable = !unavailable && Player.Resources.juns >= price;
        Text buttonText = button.GetComponentInChildren<Text>();
        if (buttonText != null) buttonText.text = unavailable ? unavailableText : "Buy";
    }
}
