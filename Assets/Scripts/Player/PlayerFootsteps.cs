using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFootsteps : MonoBehaviour
{
    public AudioClip[] footstepClips;
    public float walkInterval = 0.8f;
    public float runInterval  = 0.28f;

    AudioSource _source;
    float       _timer;

    void Awake()
    {
        _source              = gameObject.AddComponent<AudioSource>();
        _source.spatialBlend = 0f;
        _source.volume       = 0.05f;
    }

    void Update()
    {
        if (footstepClips.Length == 0) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        bool moving = kb.wKey.isPressed || kb.sKey.isPressed ||
                      kb.aKey.isPressed || kb.dKey.isPressed ||
                      kb.upArrowKey.isPressed || kb.downArrowKey.isPressed ||
                      kb.leftArrowKey.isPressed || kb.rightArrowKey.isPressed;

        if (!moving) { _timer = 0f; return; }

        bool  running  = kb.leftShiftKey.isPressed;
        float interval = running ? runInterval : walkInterval;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            _timer = interval;
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            if (clip != null) _source.PlayOneShot(clip);
        }
    }
}
