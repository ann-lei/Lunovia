using UnityEngine;
using UnityEngine.InputSystem;

public class Checkpoint : MonoBehaviour
{
    public float   interactRadius  = 3f;
    public bool    activateOnStart = false;
    public Vector3 respawnOffset   = new Vector3(2f, 0f, 0f);

    Renderer[]  _renderers;
    Color[]     _originalColors;
    bool        _activated;
    bool        _playerNearby;
    Transform   _player;

    void Start()
    {
        _renderers = GetComponentsInChildren<Renderer>();
        _originalColors = new Color[_renderers.Length];

        for (int i = 0; i < _renderers.Length; i++)
        {
            _originalColors[i] = _renderers[i].material.color;
            _renderers[i].material.color = Color.gray;
        }

        CheckpointManager.Instance?.RegisterCheckpoint(this);

        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) _player = playerObj.transform;

        if (activateOnStart) RestoreSilent();
    }

    void Update()
    {
        if (_activated || _player == null) return;

        float dist = Vector3.Distance(transform.position, _player.position);
        bool inRange = dist <= interactRadius;

        if (inRange && !_playerNearby)
        {
            _playerNearby = true;
            ShrineUI.Instance?.ShowPrompt(gameObject.name);
        }
        else if (!inRange && _playerNearby)
        {
            _playerNearby = false;
            ShrineUI.Instance?.HidePrompt();
        }

        if (_playerNearby && Keyboard.current.eKey.wasPressedThisFrame)
            Activate();
    }

    void Activate()
    {
        RestoreSilent();
        ShrineUI.Instance?.ShowUnlocked(gameObject.name);
        SaveSystem.Instance?.Save(Position);
    }

    public void RestoreSilent()
    {
        _activated    = true;
        _playerNearby = false;

        for (int i = 0; i < _renderers.Length; i++)
            _renderers[i].material.color = _originalColors[i];

        CheckpointManager.Instance?.ActivateCheckpoint(this);
        ShrineUI.Instance?.HidePrompt();
    }

    public Vector3 Position => transform.position + respawnOffset;
}
