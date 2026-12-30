using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs the game: spawns the player, handles death + respawning, and saving / loading.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] RobotController robotPrefab;
    [SerializeField] CameraController mainCamera;
    RobotController PlayerInstance;
    Vector2 spawnPos = new Vector2(0f, 10f);   // used if the scene has no object tagged "Spawn"

    [Header("Death & Respawn")]
    [SerializeField] float fadeOutTime = 1f;   // fade to black
    [SerializeField] float fadeInTime = 1f;    // fade back in

    [Header("Saving (untick loadSaveOnStart to always start fresh while testing)")]
    [SerializeField] bool loadSaveOnStart = true;
    [SerializeField] bool saveOnQuit = true;
    [SerializeField] string mainMenuScene = "MainMenu";

    public PlayerState Player { get; private set; }
    public Camera Cam { get; private set; }
    public bool IsRespawning { get; private set; }

    MagnetCrane crane;
    readonly HashSet<string> removedObjects = new HashSet<string>();

    // The player is created in Awake, so every other script can use it from its Start()
    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;

        // Trash should not bump into the player (it flies into the vacuum gun)
        int robotLayer = LayerMask.NameToLayer("Robot");
        int trashLayer = LayerMask.NameToLayer("Trash");
        if (robotLayer >= 0 && trashLayer >= 0) Physics2D.IgnoreLayerCollision(robotLayer, trashLayer);

        GameObject spawn = GameObject.FindWithTag("Spawn");
        if (spawn != null)
        {
            spawnPos = spawn.transform.position;
            crane = spawn.GetComponentInChildren<MagnetCrane>(true);
        }

        PlayerInstance = Instantiate(robotPrefab, position: spawnPos, rotation: Quaternion.identity);
        mainCamera.robot = PlayerInstance;
        Player = PlayerInstance.GetComponent<PlayerState>();
        Cam = mainCamera.GetComponent<Camera>();
    }

    void Start()
    {
        if (loadSaveOnStart) LoadGame();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void OnApplicationQuit()
    {
        if (saveOnQuit) SaveGame();
    }

    #region Death & Respawn
    // Called by a Pitfall
    public void KillPlayer()
    {
        if (IsRespawning || Player.IsDead) return;
        StartCoroutine(RespawnRoutine(true));
    }

    // Called by the "Respawn" button in the Pause Menu (resources are kept)
    public void Respawn()
    {
        if (IsRespawning) return;
        StartCoroutine(RespawnRoutine(false));
    }

    IEnumerator RespawnRoutine(bool playerDied)
    {
        IsRespawning = true;
        if (MenuBase.Current != null) MenuBase.Current.Close();
        if (Player.Magnet != null) Player.Magnet.Release();

        if (playerDied)
        {
            Player.SetDead(true);                   // no more control over movement or the gun
            Player.Resources.LoseCarriedTrash();    // trash + metal are lost, Juns are kept
            mainCamera.enabled = false;             // camera freezes
        }
        else
        {
            Player.SetOnCrane(true);
        }

        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeTo(1f, fadeOutTime));

        // 1. Teleport the player to the start of the crane animation
        Player.SetDead(false);
        Player.SetOnCrane(true);
        if (crane != null) crane.PickUp(Player, spawnPos);
        else Player.Rb.position = spawnPos;
        Player.transform.position = Player.Rb.position;

        // Snap the camera to the player so it doesn't fly across the map
        mainCamera.transform.position = new Vector3(Player.Rb.position.x, Player.Rb.position.y, -10f);
        mainCamera.enabled = true;

        // 2. Fade in from black
        if (ScreenFader.Instance != null) yield return StartCoroutine(ScreenFader.Instance.FadeTo(0f, fadeInTime));

        // 3. The Magnet Crane brings the player down to the spawn
        if (crane != null)
        {
            yield return StartCoroutine(crane.Lower(Player));
            crane.Release(Player);
        }

        Player.SetOnCrane(false);   // player can move again
        IsRespawning = false;
    }
    #endregion

    #region Saving & Loading
    // Remembers that a scene object (trash, unique item, wooden obstacle) is gone
    public void MarkRemoved(string id)
    {
        removedObjects.Add(id);
    }

    public void ReturnToMainMenu()
    {
        SaveGame();
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuScene);
    }

    public void SaveGame()
    {
        PlayerResources res = Player.Resources;
        PlayerUpgrades upgrades = Player.Upgrades;

        // While dead / respawning the player is saved at the spawn
        Vector2 position = (Player.IsDead || IsRespawning) ? spawnPos : (Vector2)Player.transform.position;

        SaveData data = new SaveData
        {
            positionX = position.x,
            positionY = position.y,
            trash = res.trash,
            metal = res.metal,
            juns = res.juns,
            lifetimeTrash = res.lifetimeTrash,
            lifetimeMetal = res.lifetimeMetal,
            trashCapacity = res.trashCapacity,
            metalCapacity = res.metalCapacity,
            inventorySlots = res.inventorySlots,
            inventoryLevel = upgrades.inventoryLevel,
            storageLevel = upgrades.storageLevel,
            incinerator = upgrades.incinerator,
            magnet = upgrades.magnet,
            removedObjectIDs = new List<string>(removedObjects)
        };
        foreach (ItemData item in res.items) data.itemIDs.Add(item.id);

        SaveSystem.Save(data);
    }

    void LoadGame()
    {
        SaveData data = SaveSystem.Load();
        if (data == null) return;   // first time playing: start at the spawn

        PlayerResources res = Player.Resources;
        PlayerUpgrades upgrades = Player.Upgrades;
        res.trash = data.trash;
        res.metal = data.metal;
        res.juns = data.juns;
        res.lifetimeTrash = data.lifetimeTrash;
        res.lifetimeMetal = data.lifetimeMetal;
        res.trashCapacity = data.trashCapacity;
        res.metalCapacity = data.metalCapacity;
        res.inventorySlots = data.inventorySlots;
        upgrades.inventoryLevel = data.inventoryLevel;
        upgrades.storageLevel = data.storageLevel;
        upgrades.incinerator |= data.incinerator;   // "|=" keeps the Inspector test toggles working
        upgrades.magnet |= data.magnet;

        // Remove everything that was already collected or destroyed
        removedObjects.UnionWith(data.removedObjectIDs);
        foreach (TrashItem trash in FindObjectsOfType<TrashItem>())
            if (removedObjects.Contains(trash.ID)) Destroy(trash.gameObject);
        foreach (WoodenObstacle obstacle in FindObjectsOfType<WoodenObstacle>())
            if (removedObjects.Contains(obstacle.ID)) Destroy(obstacle.gameObject);

        // Put picked-up unique items back into the inventory (their info lives on the scene objects)
        Dictionary<string, UniqueItem> itemsInScene = new Dictionary<string, UniqueItem>();
        foreach (UniqueItem sceneItem in FindObjectsOfType<UniqueItem>()) itemsInScene[sceneItem.Data.id] = sceneItem;
        res.items.Clear();
        foreach (string id in data.itemIDs)
            if (itemsInScene.TryGetValue(id, out UniqueItem found)) res.items.Add(found.Data);
        foreach (UniqueItem sceneItem in itemsInScene.Values)
            if (removedObjects.Contains(sceneItem.Data.id)) sceneItem.gameObject.SetActive(false);

        // Put the player where they were
        Vector2 position = new Vector2(data.positionX, data.positionY);
        Player.Rb.position = position;
        Player.transform.position = position;
        mainCamera.transform.position = new Vector3(position.x, position.y, -10f);

        res.NotifyChanged();
    }

    // Right-click the GameManager component > "Delete Save File" to start fresh
    [ContextMenu("Delete Save File")]
    void DeleteSaveFile()
    {
        SaveSystem.Delete();
        Debug.Log("Save file deleted");
    }
    #endregion
}
