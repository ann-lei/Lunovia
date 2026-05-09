using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyTargetUI : MonoBehaviour
{
    public static EnemyTargetUI Instance { get; private set; }

    [Header("References")]
    public Image fillImage;
    public TMP_Text nameText;
    public TMP_Text hpText;

    [Header("Settings")]
    public float hideDelay      = 3f;
    public float animDuration   = 0.1f;

    CanvasGroup            _group;
    HealthSystemForDummies _currentTarget;
    Coroutine              _hideRoutine;
    Coroutine              _fillRoutine;
    float                  _leftover;

    void Awake()
    {
        Instance = this;
        _group   = GetComponent<CanvasGroup>();
        if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
        _group.alpha = 0f;
    }

    public void SetTarget(HealthSystemForDummies healthSystem, string enemyName)
    {
        if (_currentTarget != null)
            _currentTarget.OnCurrentHealthChanged.RemoveListener(OnHealthChanged);

        _currentTarget = healthSystem;
        _currentTarget.OnCurrentHealthChanged.AddListener(OnHealthChanged);

        if (nameText != null) nameText.text = enemyName;

        UpdateHPText();
        fillImage.fillAmount = _currentTarget.CurrentHealthPercentage / 100f;

        Show();
    }

    void OnHealthChanged(CurrentHealth health)
    {
        UpdateHPText();

        if (_fillRoutine != null) StopCoroutine(_fillRoutine);
        _fillRoutine = StartCoroutine(AnimateFill(health));

        if (_hideRoutine != null) StopCoroutine(_hideRoutine);
        _hideRoutine = StartCoroutine(HideAfterDelay());
    }

    void UpdateHPText()
    {
        if (hpText != null && _currentTarget != null)
            hpText.text = (int)_currentTarget.CurrentHealth + " / " + (int)_currentTarget.MaximumHealth;
    }

    IEnumerator AnimateFill(CurrentHealth health)
    {
        float target    = health.percentage / 100f;
        float startFill = (health.previous / _currentTarget.MaximumHealth) + _leftover;
        float elapsed   = 0f;

        while (elapsed < animDuration)
        {
            float fill       = Mathf.Lerp(startFill, target, elapsed / animDuration);
            _leftover        = fill - target;
            fillImage.fillAmount = fill;
            elapsed         += Time.deltaTime;
            yield return null;
        }

        _leftover            = 0f;
        fillImage.fillAmount = target;
    }

    public void Hide()
    {
        if (_currentTarget != null)
        {
            _currentTarget.OnCurrentHealthChanged.RemoveListener(OnHealthChanged);
            _currentTarget = null;
        }
        if (_hideRoutine != null) StopCoroutine(_hideRoutine);
        if (_fillRoutine != null) StopCoroutine(_fillRoutine);
        _group.alpha = 0f;
    }

    void Show()
    {
        _group.alpha = 1f;
        if (_hideRoutine != null) StopCoroutine(_hideRoutine);
        _hideRoutine = StartCoroutine(HideAfterDelay());
    }

    IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(hideDelay);

        float t = 0f;
        while (t < 0.5f)
        {
            _group.alpha = Mathf.Lerp(1f, 0f, t / 0.5f);
            t += Time.deltaTime;
            yield return null;
        }
        _group.alpha = 0f;
    }
}
