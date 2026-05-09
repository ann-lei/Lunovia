using System.Collections;
using UnityEngine;
using TMPro;

public class PlayerRespawn : MonoBehaviour
{
    [Header("UI")]
    public CanvasGroup deathOverlay;
    public GameObject  deathPanel;
    public TMP_Text    goldLostText;
    public TMP_Text    countdownText;

    [Header("Settings")]
    public float fadeSpeed    = 2f;
    public float respawnDelay = 3f;

    PlayerHealth     _health;
    PlayerController _controller;
    Vector3          _startPosition;
    bool             _dead;

    void Awake()
    {
        _health        = GetComponent<PlayerHealth>() ?? GetComponentInChildren<PlayerHealth>();
        _controller    = GetComponent<PlayerController>();
        _startPosition = transform.position;

        if (deathOverlay != null) deathOverlay.alpha = 0f;
        if (deathPanel   != null) deathPanel.SetActive(false);
    }

    void Update()
    {
        if (!_dead && _health != null && _health.IsDead)
        {
_dead = true;
            StartCoroutine(RespawnSequence());
        }
    }

    IEnumerator RespawnSequence()
    {
        // Fade in overlay
        while (deathOverlay != null && deathOverlay.alpha < 1f)
        {
            deathOverlay.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        // Show death panel
        if (deathPanel != null) deathPanel.SetActive(true);

        // Deduct gold and show how much was lost
        int goldBefore = GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0;
        GoldSystem.Instance?.DeductDeathPenalty();
        int goldLost = goldBefore - (GoldSystem.Instance != null ? GoldSystem.Instance.gold : 0);

        if (goldLostText != null)
            goldLostText.text = goldLost > 0 ? $"Gold Lost: {goldLost}" : "No gold lost";

        // Countdown
        float timer = respawnDelay;
        while (timer > 0f)
        {
            if (countdownText != null)
                countdownText.text = $"Respawning in {Mathf.CeilToInt(timer)}...";
            timer -= Time.deltaTime;
            yield return null;
        }

        // Hide death panel
        if (deathPanel != null) deathPanel.SetActive(false);

        // Respawn at checkpoint
        Vector3 respawnPos = CheckpointManager.Instance != null
            ? CheckpointManager.Instance.GetNearestRespawnPosition(transform.position, _startPosition)
            : _startPosition;

        transform.position = respawnPos;
        _health.Revive();

        // Fade out overlay
        while (deathOverlay != null && deathOverlay.alpha > 0f)
        {
            deathOverlay.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        _dead = false;
    }
}
