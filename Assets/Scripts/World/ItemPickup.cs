using UnityEngine;

public class ItemPickup : MonoBehaviour
{
    public ItemData item;
    public float    collectRadius = 1.5f;
    public float    bobSpeed      = 2f;
    public float    bobHeight     = 0.15f;
    public float    spinSpeed     = 60f;
    public float    lifetime      = 30f;

    Transform _player;
    Vector3   _startPos;

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;
        _startPos = transform.position;
        Destroy(gameObject, lifetime);

    }

    void Update()
    {
        transform.Rotate(Vector3.up * spinSpeed * Time.deltaTime, Space.World);
        transform.position = _startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        if (_player == null) return;
        if (Vector3.Distance(transform.position, _player.position) <= collectRadius)
            Collect();
    }

    void Collect()
    {
        if (InventoryManager.Instance == null) return;
        if (InventoryManager.Instance.AddItem(item))
        {
            PickupLog.Add(item.itemName, item.TierColor());
            Destroy(gameObject);
        }
    }
}
