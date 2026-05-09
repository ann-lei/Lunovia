using UnityEngine;
using UnityEngine.InputSystem;

public class DebugItems : MonoBehaviour
{
    public ItemData[] itemsToGive;

    void Update()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            foreach (var item in itemsToGive)
                if (item != null) InventoryManager.Instance?.AddItem(item);
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame)
            TeleportToRandomShrine();
    }

    void TeleportToRandomShrine()
    {
        var pos = CheckpointManager.Instance?.GetRandomCheckpointPosition();
        if (pos == null) { Debug.Log("No shrines found."); return; }

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        var cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = new Vector3(pos.Value.x, pos.Value.y + 1f, pos.Value.z);
        Physics.SyncTransforms();
        if (cc != null) cc.enabled = true;
        player.GetComponent<PlayerController>()?.ResetVelocity();
        ThirdPersonCamera.Instance?.SnapToTarget();
        ThirdPersonCamera.Instance?.LockCursor();

        Debug.Log($"Teleported to shrine at {pos.Value}");
    }
}
