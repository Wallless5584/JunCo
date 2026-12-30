using UnityEngine;
using UnityEngine.UI;

// TAB opens / closes the Locator: shows the straight-line distance (in Unity units)
// from the player to the closest Mission Target, plus an arrow pointing at it.
public class Locator : MonoBehaviour
{
    [SerializeField] KeyCode toggleKey = KeyCode.Tab;
    [SerializeField] GameObject panel;
    [SerializeField] Text distanceText;
    [SerializeField] RectTransform arrow;

    PlayerState player;

    void Start()
    {
        player = GameManager.Instance.Player;
        panel.SetActive(false);
    }

    void Update()
    {
        // Only usable while the player can move freely
        if (!player.CanAct)
        {
            if (panel.activeSelf) panel.SetActive(false);
            return;
        }

        if (Input.GetKeyDown(toggleKey)) panel.SetActive(!panel.activeSelf);
        if (panel.activeSelf) Refresh();   // only does work while open
    }

    void Refresh()
    {
        Vector2 playerPosition = player.transform.position;
        MissionTarget target = MissionTarget.FindClosest(playerPosition);
        if (target == null)
        {
            distanceText.text = "No mission target";
            arrow.gameObject.SetActive(false);
            return;
        }

        Vector2 toTarget = (Vector2)target.transform.position - playerPosition;
        distanceText.text = "Target: " + toTarget.magnitude.ToString("0.0") + " units";
        arrow.gameObject.SetActive(true);
        arrow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg);
    }
}
