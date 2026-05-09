using UnityEngine;
using UnityEngine.InputSystem;

public class NPC : MonoBehaviour
{
    public DialogueData dialogue;
    public float        interactRadius = 3f;

    Transform _player;
    bool      _playerNearby;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;
    }

    void Update()
    {
        if (_player == null) return;

        bool inRange = Vector3.Distance(transform.position, _player.position) <= interactRadius;

        if (inRange && !_playerNearby)
        {
            _playerNearby = true;
            ShrineUI.Instance?.ShowPrompt("talk");
        }
        else if (!inRange && _playerNearby)
        {
            _playerNearby = false;
            ShrineUI.Instance?.HidePrompt();
        }

        if (_playerNearby && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (DialogueUI.Instance.IsOpen)
                DialogueUI.Instance.NextLine();
            else
                DialogueUI.Instance.StartDialogue(dialogue);
        }
    }
}
