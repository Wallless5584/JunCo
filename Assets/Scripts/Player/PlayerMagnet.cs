using UnityEngine;

// Magnet upgrade, part 2: grappling onto Metal Surfaces (collecting metal trash is in VacuumGun).
// Hold Alt with a Metal Surface inside the gun's cone:
//   1. the player is pulled toward it, faster and faster, until they touch it
//   2. vertical surface (wall)     -> stick to it; press Space for one extra jump off the wall
//      horizontal surface (above)  -> hang on an invisible rope and swing with A / D
//   3. let go of Alt -> normal physics again (swing momentum is kept)
public class PlayerMagnet : MonoBehaviour
{
    enum Mode { None, Pulling, OnWall, Swinging }

    [Header("Pull toward a metal surface")]
    [SerializeField] float pullAcceleration = 25f;   // speed gained per second while being pulled
    [SerializeField] float maxPullSpeed = 12f;

    [Header("Vertical surfaces (walls)")]
    [SerializeField] KeyCode wallJumpKey = KeyCode.Space;
    [SerializeField] Vector2 wallJumpVelocity = new Vector2(5f, 8f);   // x = away from the wall

    [Header("Horizontal surfaces (ceilings)")]
    [SerializeField] float ropeLength = 2f;
    [SerializeField] float swingForce = 15f;     // how hard A / D push the swing
    [SerializeField] float swingGravity = 2f;    // gravity scale while swinging

    [Header("Debug (read only)")]
    [SerializeField] Mode mode = Mode.None;

    PlayerState player;
    DistanceJoint2D rope;
    Collider2D target;
    float pullSpeed;
    float wallSide;            // -1 = wall on the left, 1 = wall on the right
    float gravityBeforeGrab;
    bool waitForKeyRelease;    // after a wall jump / landing, Alt must be pressed again to grab
    bool jumpPressed;
    float swingInput;

    void Awake()
    {
        player = GetComponent<PlayerState>();

        // The "rope" used for swinging. It stays switched off until we hang from a ceiling.
        rope = gameObject.AddComponent<DistanceJoint2D>();
        rope.enabled = false;
        rope.autoConfigureConnectedAnchor = false;
        rope.autoConfigureDistance = false;
        rope.maxDistanceOnly = true;   // acts like a rope (can get shorter), not a stiff stick
    }

    void Update()
    {
        if (player.Gun == null || !player.Gun.MagnetHeld) waitForKeyRelease = false;
        if (mode == Mode.OnWall && Input.GetKeyDown(wallJumpKey)) jumpPressed = true;
        swingInput = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
    }

    void FixedUpdate()
    {
        bool held = player.CanAct && player.Gun != null && player.Gun.MagnetHeld;
        if (!held)
        {
            if (mode != Mode.None) Release();
            return;
        }

        switch (mode)
        {
            case Mode.None:
                if (waitForKeyRelease) break;
                target = player.Gun.FindClosestInRange("MetalSurface");
                if (target != null) StartPull();
                break;

            case Mode.Pulling:
                UpdatePull();
                break;

            case Mode.OnWall:
                player.Rb.velocity = Vector2.zero;   // stay stuck
                if (jumpPressed) WallJump();
                break;

            case Mode.Swinging:
                player.Rb.AddForce(Vector2.right * swingInput * swingForce);
                break;
        }
        jumpPressed = false;
    }

    void StartPull()
    {
        mode = Mode.Pulling;
        pullSpeed = 0f;
        gravityBeforeGrab = player.Rb.gravityScale;
        player.SetMagnetHolding(true);   // RobotController is switched off while the magnet steers
        player.Rb.gravityScale = 0f;
    }

    void UpdatePull()
    {
        if (target == null || !target.gameObject.activeInHierarchy) { Release(); return; }

        if (player.Rb.IsTouching(target)) { Attach(); return; }

        // Accelerating pull toward the closest point of the surface
        Vector2 toSurface = target.ClosestPoint(player.Rb.position) - player.Rb.position;
        pullSpeed = Mathf.Min(pullSpeed + pullAcceleration * Time.fixedDeltaTime, maxPullSpeed);
        player.Rb.velocity = toSurface.normalized * pullSpeed;
    }

    void Attach()
    {
        Vector2 contact = target.ClosestPoint(player.Rb.position);
        Vector2 toSurface = contact - player.Rb.position;
        player.Rb.velocity = Vector2.zero;

        if (Mathf.Abs(toSurface.x) > Mathf.Abs(toSurface.y))
        {
            // Surface is to the side -> vertical surface: stick to it
            mode = Mode.OnWall;
            wallSide = Mathf.Sign(toSurface.x);
            player.Rb.gravityScale = 0f;
        }
        else if (toSurface.y > 0f)
        {
            // Surface is above -> horizontal surface: hang on the rope and swing
            mode = Mode.Swinging;
            rope.connectedAnchor = contact;   // no connected body, so this is a point in the world
            rope.distance = ropeLength;
            rope.enabled = true;
            player.Rb.gravityScale = swingGravity;
        }
        else
        {
            // Surface is below -> we simply landed on it
            Release();
            waitForKeyRelease = true;
        }
    }

    // The "double jump" from a vertical metal surface
    void WallJump()
    {
        Release();
        player.Rb.velocity = new Vector2(-wallSide * wallJumpVelocity.x, wallJumpVelocity.y);
        waitForKeyRelease = true;
    }

    // Lets go of the surface. Normal physics (and RobotController) take over again.
    public void Release()
    {
        rope.enabled = false;
        target = null;
        if (mode != Mode.None)
        {
            player.Rb.gravityScale = gravityBeforeGrab;
            player.SetMagnetHolding(false);
        }
        mode = Mode.None;
    }
}
