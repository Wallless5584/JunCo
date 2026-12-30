using System.Collections.Generic;
using UnityEngine;

// Sits on the "VacuumGun" child of the player.
// - Aims at the mouse cursor
// - Suction (hold Left Shift): pulls regular trash into the gun
// - Magnet upgrade (hold Alt): pulls metal trash into the gun (grappling is in PlayerMagnet)
// - Incinerator upgrade (Left Click): shoots a fireball
public class VacuumGun : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] KeyCode suctionKey = KeyCode.LeftShift;
    [SerializeField] KeyCode magnetKey = KeyCode.LeftAlt;
    [SerializeField] KeyCode magnetKeyAlternative = KeyCode.RightAlt;
    [SerializeField] int fireMouseButton = 0;   // 0 = left click

    [Header("Suction range (cone in front of the gun)")]
    [SerializeField] PolygonCollider2D suctionCone;
    [SerializeField] float range = 3f;
    [SerializeField, Range(10f, 180f)] float coneAngle = 90f;
    [SerializeField] float muzzleDistance = 0.6f;   // distance from the player's centre to the tip of the gun

    [Header("Pulling trash")]
    [SerializeField] float suctionSpeed = 8f;           // top speed of regular trash flying to the gun
    [SerializeField] float suctionAcceleration = 30f;   // how quickly it reaches that speed
    [SerializeField] float magnetSpeed = 8f;            // same, for metal trash
    [SerializeField] float magnetAcceleration = 30f;
    [SerializeField] float collectDistance = 0.4f;      // trash this close to the gun tip gets collected

    [Header("Incinerator")]
    [SerializeField] Fireball fireballPrefab;
    [SerializeField] float fireballSpeed = 12f;
    [SerializeField] float fireCooldown = 0.4f;         // seconds between shots

    public bool SuctionHeld { get; private set; }
    public bool MagnetHeld { get; private set; }
    public Vector2 Muzzle => (Vector2)transform.position + (Vector2)transform.right * muzzleDistance;

    PlayerState player;
    Camera cam;
    float nextFireTime;
    float nextFullWarningTime;
    readonly List<Collider2D> hits = new List<Collider2D>();
    ContactFilter2D filter;

    void Awake()
    {
        player = GetComponentInParent<PlayerState>();
        filter = new ContactFilter2D();
        filter.useTriggers = true;    // trigger zones are skipped in the loops below instead
        BuildCone();
    }

    void Start()
    {
        if (GameManager.Instance != null) cam = GameManager.Instance.Cam;
        if (cam == null) cam = FindObjectOfType<Camera>();
    }

    // Input is read in Update (every frame), physics happens in FixedUpdate
    void Update()
    {
        if (!player.CanAct)
        {
            SuctionHeld = false;
            MagnetHeld = false;
            return;
        }

        Aim();
        SuctionHeld = Input.GetKey(suctionKey);
        MagnetHeld = player.Upgrades.magnet && (Input.GetKey(magnetKey) || Input.GetKey(magnetKeyAlternative));

        if (player.Upgrades.incinerator && Input.GetMouseButtonDown(fireMouseButton) && Time.time >= nextFireTime)
            Fire();
    }

    // Rotates the gun so its right side (local x axis) points at the mouse
    void Aim()
    {
        if (cam == null) return;
        Vector2 mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = mouse - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void FixedUpdate()
    {
        // Nothing held = no physics checks at all (keeps it cheap)
        if (!SuctionHeld && !MagnetHeld) return;

        bool storageFull = false;
        int count = suctionCone.OverlapCollider(filter, hits);
        for (int i = 0; i < count; i++)
        {
            Collider2D hit = hits[i];
            if (hit.isTrigger) continue;   // ignore trigger zones (pitfalls, items, shop, camera bounds...)
            bool isRegular = hit.CompareTag("Trash");
            bool isMetal = hit.CompareTag("MetalTrash");

            // Suction only takes regular trash, the magnet only takes metal trash
            if (!(isRegular && SuctionHeld) && !(isMetal && MagnetHeld)) continue;

            if (!player.Resources.HasSpaceFor(isMetal)) { storageFull = true; continue; }

            TrashItem trash = hit.GetComponent<TrashItem>();
            if (trash == null) continue;

            Vector2 muzzle = Muzzle;
            if (Vector2.Distance(trash.transform.position, muzzle) <= collectDistance)
            {
                player.Resources.AddTrash(isMetal);
                trash.Remove();
            }
            else if (isMetal) trash.PullTowards(muzzle, magnetSpeed, magnetAcceleration);
            else trash.PullTowards(muzzle, suctionSpeed, suctionAcceleration);
        }

        if (storageFull && Time.time >= nextFullWarningTime)
        {
            HUD.Show("Storage full! Recycle your trash at the Recycler.");
            nextFullWarningTime = Time.time + 2f;
        }
    }

    // Used by PlayerMagnet: the closest collider with this tag inside the cone (or null if none)
    public Collider2D FindClosestInRange(string tag)
    {
        Collider2D closest = null;
        float closestDistance = float.MaxValue;
        Vector2 muzzle = Muzzle;
        int count = suctionCone.OverlapCollider(filter, hits);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].isTrigger || !hits[i].CompareTag(tag)) continue;
            float distance = Vector2.Distance(hits[i].ClosestPoint(muzzle), muzzle);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = hits[i];
            }
        }
        return closest;
    }

    void Fire()
    {
        nextFireTime = Time.time + fireCooldown;
        if (fireballPrefab == null) return;
        Fireball ball = Instantiate(fireballPrefab, Muzzle, Quaternion.identity);
        ball.Launch((Vector2)transform.right * fireballSpeed, player);
    }

    // Builds the cone-shaped trigger from range + coneAngle (runs when the game starts).
    // Right-click the component > "Rebuild Cone Shape" to preview a change in the editor.
    [ContextMenu("Rebuild Cone Shape")]
    void BuildCone()
    {
        if (suctionCone == null) return;
        const int arcSegments = 10;
        Vector2[] points = new Vector2[arcSegments + 2];
        points[0] = new Vector2(muzzleDistance, 0f);   // tip of the cone = tip of the gun
        for (int i = 0; i <= arcSegments; i++)
        {
            float angle = Mathf.Lerp(-coneAngle / 2f, coneAngle / 2f, i / (float)arcSegments) * Mathf.Deg2Rad;
            points[i + 1] = points[0] + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * range;
        }
        suctionCone.points = points;
    }
}
