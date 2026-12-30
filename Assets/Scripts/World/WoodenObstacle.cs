using UnityEngine;

// A box / wooden obstacle that blocks the path. Destroyed by an Incinerator fireball.
public class WoodenObstacle : MonoBehaviour
{
    public string ID { get; private set; }

    void Awake()
    {
        ID = SaveSystem.MakeID(this);
    }

    public void Break()
    {
        if (GameManager.Instance != null) GameManager.Instance.MarkRemoved(ID);
        Destroy(gameObject);
    }
}
