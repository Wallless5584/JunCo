using UnityEngine;

// Which upgrades the player owns. Tick the boxes in the Inspector to test an upgrade without buying it.
public class PlayerUpgrades : MonoBehaviour
{
    [Header("Vacuum Gun upgrades (tick to test without buying)")]
    public bool incinerator;
    public bool magnet;

    [Header("Stat upgrades bought at the Shop")]
    public int inventoryLevel;
    public int storageLevel;
}
