using UnityEngine;

public class GoldPickup : MonoBehaviour
{
    public int   goldAmount    = 10;
    public float collectRadius = 1.5f;
    public float bobSpeed      = 2f;
    public float bobHeight     = 0.2f;
    public float spinSpeed     = 90f;
    public float lifetime      = 20f;

    Transform _player;
    Vector3   _startPos;
    float     _timer;

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;
        _startPos = transform.position;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        transform.position = _startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);

        if (_player == null) return;
        if (Vector3.Distance(transform.position, _player.position) <= collectRadius)
            Collect();
    }

    void Collect()
    {
        GoldSystem.Instance?.AddGold(goldAmount);
        PickupLog.Add($"+ {goldAmount} Gold", PickupLog.ColGold);
        Destroy(gameObject);
    }
}
