using UnityEngine;

// A piece of trash. The tag decides the type: "Trash" = regular, "MetalTrash" = metal.
[RequireComponent(typeof(Rigidbody2D))]
public class TrashItem : MonoBehaviour
{
    public string ID { get; private set; }   // used by the save system to remember collected trash
    public bool IsMetal => CompareTag("MetalTrash");

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        ID = SaveSystem.MakeID(this);
    }

    // Called every physics step by the vacuum gun: speeds the trash up toward the gun
    public void PullTowards(Vector2 target, float maxSpeed, float acceleration)
    {
        Vector2 direction = (target - rb.position).normalized;
        rb.velocity = Vector2.MoveTowards(rb.velocity, direction * maxSpeed, acceleration * Time.fixedDeltaTime);
    }

    // Collected or burned: remove it from the world (and remember that for the save file)
    public void Remove()
    {
        if (GameManager.Instance != null) GameManager.Instance.MarkRemoved(ID);
        Destroy(gameObject);
    }
}
