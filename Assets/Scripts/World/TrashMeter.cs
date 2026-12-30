using UnityEngine;

// One of the two meters at the spawn: shows how much regular or metal trash
// the player has collected over the whole playthrough.
public class TrashMeter : MonoBehaviour
{
    enum MeterType { RegularTrash, MetalTrash }

    [SerializeField] MeterType type = MeterType.RegularTrash;
    [SerializeField] TextMesh label;   // a text label is created automatically if this is empty

    PlayerResources resources;

    void Start()
    {
        if (label == null) label = CreateLabel();
        if (GameManager.Instance == null || GameManager.Instance.Player == null) return;

        resources = GameManager.Instance.Player.Resources;
        resources.Changed += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (resources != null) resources.Changed -= Refresh;
    }

    void Refresh()
    {
        if (type == MeterType.RegularTrash) label.text = "Trash collected\n" + resources.lifetimeTrash;
        else label.text = "Metal collected\n" + resources.lifetimeMetal;
    }

    // Placeholder text until real meter visuals are made
    TextMesh CreateLabel()
    {
        GameObject labelObject = new GameObject("Label");
        labelObject.transform.SetParent(transform, false);
        TextMesh text = labelObject.AddComponent<TextMesh>();
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.font = font;
        text.fontSize = 48;
        text.characterSize = 0.05f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = Color.white;
        MeshRenderer textRenderer = labelObject.GetComponent<MeshRenderer>();
        textRenderer.material = font.material;
        textRenderer.sortingLayerName = "Foreground";
        return text;
    }
}
