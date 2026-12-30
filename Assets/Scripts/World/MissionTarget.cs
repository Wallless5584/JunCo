using System.Collections.Generic;
using UnityEngine;

// A mission subject the Locator points to. Every active target registers itself in a list,
// so the Locator never has to search the whole scene.
public class MissionTarget : MonoBehaviour
{
    public static readonly List<MissionTarget> Active = new List<MissionTarget>();

    void OnEnable() { Active.Add(this); }
    void OnDisable() { Active.Remove(this); }

    public static MissionTarget FindClosest(Vector2 from)
    {
        MissionTarget closest = null;
        float closestDistance = float.MaxValue;
        foreach (MissionTarget target in Active)
        {
            float distance = Vector2.Distance(from, target.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = target;
            }
        }
        return closest;
    }
}
