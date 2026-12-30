using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Everything that is written to the save file
[System.Serializable]
public class SaveData
{
    public float positionX;
    public float positionY;
    public int trash;
    public int metal;
    public int juns;
    public int lifetimeTrash;
    public int lifetimeMetal;
    public int trashCapacity;
    public int metalCapacity;
    public int inventorySlots;
    public int inventoryLevel;
    public int storageLevel;
    public bool incinerator;
    public bool magnet;
    public List<string> itemIDs = new List<string>();            // unique items in the inventory
    public List<string> removedObjectIDs = new List<string>();   // collected trash, picked-up items, destroyed boxes
}

// Saves / loads the game as a small JSON text file.
public static class SaveSystem
{
    static string FilePath => Path.Combine(Application.persistentDataPath, "junco_save.json");

    public static bool HasSave => File.Exists(FilePath);

    public static void Save(SaveData data)
    {
        File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
    }

    public static SaveData Load()
    {
        if (!HasSave) return null;
        try
        {
            return JsonUtility.FromJson<SaveData>(File.ReadAllText(FilePath));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Could not read the save file: " + e.Message);
            return null;
        }
    }

    public static void Delete()
    {
        if (HasSave) File.Delete(FilePath);
    }

    // A stable ID for objects placed in the scene, based on their starting position.
    // (If you move an object in the editor, an old save simply won't recognise it any more.)
    public static string MakeID(Component component)
    {
        Vector3 p = component.transform.position;
        return component.gameObject.scene.name + "/" + component.tag + "/"
             + Mathf.RoundToInt(p.x * 100f) + "/" + Mathf.RoundToInt(p.y * 100f);
    }
}
