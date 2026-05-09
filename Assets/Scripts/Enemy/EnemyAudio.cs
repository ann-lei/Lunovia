using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    public AudioClip growlClip;
    public AudioClip hitClip;
    public AudioClip deathClip;

    AudioSource _source;

    void Awake()
    {
        _source = gameObject.AddComponent<AudioSource>();
        _source.spatialBlend = 1f;
        _source.volume       = 0.15f;
        _source.maxDistance  = 20f;
        _source.rolloffMode  = AudioRolloffMode.Linear;
    }

    public void PlayGrowl()
    {
        if (growlClip != null && !_source.isPlaying)
            _source.PlayOneShot(growlClip);
    }

    public void PlayHit()
    {
        if (hitClip != null)
            _source.PlayOneShot(hitClip);
    }

    public void PlayDeath()
    {
        if (deathClip != null)
            _source.PlayOneShot(deathClip);
    }
}
