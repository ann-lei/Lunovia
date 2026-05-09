using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    public Transform playerSpawn;

    const string SaveKey = "LunoviaSave";

    void Awake() { Instance = this; }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.2f);

        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnChanged += Save;
        if (GoldSystem.Instance != null)
            GoldSystem.Instance.OnGoldChanged += _ => Save();

        if (PlayerPrefs.HasKey(SaveKey))
            Load();

        InvokeRepeating(nameof(Save), 5f, 5f);
    }

    void Update()
    {
#if UNITY_EDITOR
        if (UnityEngine.InputSystem.Keyboard.current.f9Key.wasPressedThisFrame)
            StartCoroutine(FullReset());
#endif
    }

    IEnumerator FullReset()
    {
        DeleteSave();

        InventoryManager.Instance?.Clear();
        GoldSystem.Instance?.SetGold(0);
        PlayerLevel.Instance?.LoadState(1, 0);
        CheckpointManager.Instance?.RestoreCheckpoints(new System.Collections.Generic.List<string>());

        // Teleport player back to spawn point
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && playerSpawn != null)
        {
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.transform.position = playerSpawn.position;
            player.transform.rotation = playerSpawn.rotation;
            Physics.SyncTransforms();
            yield return new WaitForSeconds(0.1f);
            if (cc != null) cc.enabled = true;
            player.GetComponent<PlayerController>()?.ResetVelocity();
            ThirdPersonCamera.Instance?.SnapToTarget();
            ThirdPersonCamera.Instance?.LockCursor();
        }

        Debug.Log("[SaveSystem] Full reset done.");
    }

    public void Save(Vector3 shrinePosition)
    {
        SaveInternal(shrinePosition);
    }

    public void Save()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        Vector3 pos = player != null ? player.transform.position : Vector3.zero;
        SaveInternal(pos);
    }

    void SaveInternal(Vector3 position)
    {
        var data = new SaveData();
        data.px = position.x;
        data.py = position.y;
        data.pz = position.z;

        data.gold  = GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0;
        data.level = PlayerLevel.Instance != null ? PlayerLevel.Instance.Level : 1;
        data.xp    = PlayerLevel.Instance != null ? PlayerLevel.Instance.XP    : 0;

        if (InventoryManager.Instance != null)
        {
            foreach (var item in InventoryManager.Instance.Items)
                data.inventory.Add(ToSavedItem(item));

            foreach (var kv in InventoryManager.Instance.Equipped)
                data.equipped.Add(new SavedEquipped
                {
                    slot     = kv.Key.ToString(),
                    itemName = kv.Value.data.name,
                    attack   = kv.Value.attackBonus,
                    defense  = kv.Value.defenseBonus,
                    health   = kv.Value.healthBonus,
                    stamina  = kv.Value.staminaBonus,
                    speed    = kv.Value.speedBonus
                });
        }

        if (CheckpointManager.Instance != null)
            data.checkpoints = CheckpointManager.Instance.GetActivatedNames();

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(SaveKey)) return;
        var data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(SaveKey));

        var pos = new Vector3(data.px, data.py, data.pz);
        if (pos != Vector3.zero)
            StartCoroutine(TeleportPlayer(pos));

        GoldSystem.Instance?.SetGold(data.gold);

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.Clear();

            foreach (var saved in data.inventory)
            {
                var itemData = Resources.Load<ItemData>("Items/" + saved.itemName);
                if (itemData != null)
                    InventoryManager.Instance.AddItemInstance(MakeInstance(itemData, saved));
                else
                    Debug.LogWarning($"[SaveSystem] Could not find item: {saved.itemName}");
            }

            foreach (var saved in data.equipped)
            {
                var itemData = Resources.Load<ItemData>("Items/" + saved.itemName);
                if (itemData == null) { Debug.LogWarning($"[SaveSystem] Could not find equipped item: {saved.itemName}"); continue; }
                if (System.Enum.TryParse<ItemType>(saved.slot, out var slotType))
                    InventoryManager.Instance.EquipInstance(slotType, MakeInstance(itemData, saved));
            }
        }

        CheckpointManager.Instance?.RestoreCheckpoints(data.checkpoints);

        if (PlayerLevel.Instance != null && data.level > 0)
            PlayerLevel.Instance.LoadState(data.level, data.xp);

        Debug.Log("[SaveSystem] Loaded.");
    }

    IEnumerator TeleportPlayer(Vector3 pos)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) yield break;

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = new Vector3(pos.x, pos.y + 1f, pos.z);
        Physics.SyncTransforms();
        yield return new WaitForSeconds(0.1f);
        if (cc != null) cc.enabled = true;
        player.GetComponent<PlayerController>()?.ResetVelocity();

        if (ThirdPersonCamera.Instance != null)
        {
            ThirdPersonCamera.Instance.SnapToTarget();
            ThirdPersonCamera.Instance.LockCursor();
        }

        Debug.Log($"[SaveSystem] Teleported to {pos}");
    }

    public void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
    }

    public bool HasSave() => PlayerPrefs.HasKey(SaveKey);

    static SavedItem ToSavedItem(ItemInstance item) => new SavedItem
    {
        itemName = item.data.name,
        attack   = item.attackBonus,
        defense  = item.defenseBonus,
        health   = item.healthBonus,
        stamina  = item.staminaBonus,
        speed    = item.speedBonus
    };

    static ItemInstance MakeInstance(ItemData data, SavedItem s) => new ItemInstance
    {
        data         = data,
        attackBonus  = s.attack,
        defenseBonus = s.defense,
        healthBonus  = s.health,
        staminaBonus = s.stamina,
        speedBonus   = s.speed
    };
}
