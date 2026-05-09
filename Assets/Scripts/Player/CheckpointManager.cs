using System.Collections.Generic;
using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    List<Checkpoint> _all        = new List<Checkpoint>();
    List<Checkpoint> _activated  = new List<Checkpoint>();

    void Awake() { Instance = this; }

    public void RegisterCheckpoint(Checkpoint cp)
    {
        if (!_all.Contains(cp)) _all.Add(cp);
    }

    public void ActivateCheckpoint(Checkpoint cp)
    {
        if (!_activated.Contains(cp)) _activated.Add(cp);
    }

    public Vector3? GetRandomCheckpointPosition()
    {
        if (_all.Count == 0) return null;
        return _all[Random.Range(0, _all.Count)].Position;
    }

    public List<string> GetActivatedNames()
    {
        var names = new List<string>();
        foreach (var cp in _activated)
            names.Add(cp.gameObject.name);
        return names;
    }

    public void RestoreCheckpoints(List<string> names)
    {
        foreach (var cp in _all)
            if (names.Contains(cp.gameObject.name))
                cp.RestoreSilent();
    }

    public List<Checkpoint> GetActivated() => new List<Checkpoint>(_activated);

    public Vector3 GetNearestRespawnPosition(Vector3 playerPos, Vector3 fallback)
    {
        if (_activated.Count == 0) return fallback;

        Checkpoint nearest  = null;
        float      minDist  = float.MaxValue;

        foreach (var cp in _activated)
        {
            float dist = Vector3.Distance(playerPos, cp.Position);
            if (dist < minDist)
            {
                minDist  = dist;
                nearest  = cp;
            }
        }

        return nearest != null ? nearest.Position : fallback;
    }
}
