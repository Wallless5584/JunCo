using UnityEngine;

// The player's "status". Other scripts ask CanAct before reacting to input.
// It also switches RobotController (walking + jumping) on/off, so that code never has to change.
[RequireComponent(typeof(RobotController))]
public class PlayerState : MonoBehaviour
{
    // Shortcuts to the other player components (filled in Awake)
    public RobotController Robot { get; private set; }
    public Rigidbody2D Rb { get; private set; }
    public Collider2D Col { get; private set; }
    public PlayerResources Resources { get; private set; }
    public PlayerUpgrades Upgrades { get; private set; }
    public VacuumGun Gun { get; private set; }
    public PlayerMagnet Magnet { get; private set; }

    [Header("Current state (read only - for debugging)")]
    [SerializeField] bool isDead;
    [SerializeField] bool isOnCrane;
    [SerializeField] bool inMenu;
    [SerializeField] bool isMagnetHolding;

    public bool IsDead => isDead;
    public bool IsOnCrane => isOnCrane;

    // Set by the Recycler while the player stands inside it
    public bool AtRecycler { get; set; }

    // True when the player may move, use the vacuum gun and open the locator / menus
    public bool CanAct => !isDead && !isOnCrane && !inMenu;

    void Awake()
    {
        Robot = GetComponent<RobotController>();
        Rb = GetComponent<Rigidbody2D>();
        Col = GetComponent<Collider2D>();
        Resources = GetComponent<PlayerResources>();
        Upgrades = GetComponent<PlayerUpgrades>();
        Gun = GetComponentInChildren<VacuumGun>();
        Magnet = GetComponent<PlayerMagnet>();
    }

    public void SetDead(bool value) { isDead = value; RefreshControls(); }
    public void SetOnCrane(bool value) { isOnCrane = value; RefreshControls(); }
    public void SetInMenu(bool value) { inMenu = value; RefreshControls(); }
    public void SetMagnetHolding(bool value) { isMagnetHolding = value; RefreshControls(); }

    // Walking + jumping only run while the player is free AND the magnet isn't steering them
    void RefreshControls()
    {
        Robot.enabled = CanAct && !isMagnetHolding;
    }

    // Used by explosions: launches the player with this velocity
    public void Propel(Vector2 velocity)
    {
        Rb.velocity = velocity;
    }

    // Returns the PlayerState if this collider belongs to the player (checked with the "Player" tag), otherwise null
    public static PlayerState FromCollider(Collider2D other)
    {
        Rigidbody2D body = other.attachedRigidbody;
        if (body == null || !body.CompareTag("Player")) return null;
        return body.GetComponent<PlayerState>();
    }
}
