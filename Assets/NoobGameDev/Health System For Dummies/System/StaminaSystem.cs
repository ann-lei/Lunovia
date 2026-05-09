using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    public float CurrentStamina = 100f;
    public float MaximumStamina = 100f;

    public float DrainRate  = 20f;
    public float RegenRate  = 10f;
    public float RegenDelay = 1.5f;

    public bool HasSmoothAnimation = true;
    public float AnimationDuration = 0.5f;

    public float CurrentStaminaPercentage => CurrentStamina / MaximumStamina * 100f;
    public bool CanSprint => CurrentStamina > 0f;

    public GameObject StaminaBarPrefabToSpawn;

    private float _regenTimer;

    void Awake()
    {
        CurrentStamina = MaximumStamina;
    }

    public void DrainStamina()
    {
        CurrentStamina -= DrainRate * Time.deltaTime;
        if (CurrentStamina < 0f) CurrentStamina = 0f;
        _regenTimer = RegenDelay;
    }

    public void RegenStamina()
    {
        if (_regenTimer > 0f)
        {
            _regenTimer -= Time.deltaTime;
            return;
        }

        CurrentStamina += RegenRate * Time.deltaTime;
        if (CurrentStamina > MaximumStamina) CurrentStamina = MaximumStamina;
    }
}
