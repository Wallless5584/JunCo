using UnityEngine;

// The Shop in the world. Walk into it and press R to open the Shop Menu.
// All prices and upgrade amounts are set here.
public class Shop : PlayerZone
{
    [SerializeField] KeyCode openKey = KeyCode.R;

    [Header("Vacuum Gun upgrades (price in Juns)")]
    public int incineratorPrice = 60;
    public int magnetPrice = 100;

    [Header("Stat upgrades")]
    public int inventoryUpgradePrice = 40;
    public int storageUpgradePrice = 40;
    public int priceIncreasePerLevel = 20;   // every next level costs this much more
    public int maxStatLevel = 3;
    public int slotsPerUpgrade = 2;          // inventory slots added per upgrade
    public int trashCapacityPerUpgrade = 10;
    public int metalCapacityPerUpgrade = 5;

    public int InventoryPrice(int level) { return inventoryUpgradePrice + level * priceIncreasePerLevel; }
    public int StoragePrice(int level) { return storageUpgradePrice + level * priceIncreasePerLevel; }

    protected override void OnPlayerEnter()
    {
        HUD.Show("Press R to open the Shop");
    }

    void Update()
    {
        if (player != null && player.CanAct && Input.GetKeyDown(openKey) && ShopMenu.Instance != null)
            ShopMenu.Instance.OpenShop(this);
    }
}
