using UnityEngine;
using UnityEngine.UI;

public class StaminaBar : MonoBehaviour
{
    [SerializeField] Image fillImage;
    [SerializeField] StaminaSystem staminaSystem;
    [SerializeField] Text staminaText;

    void Update()
    {
        if (staminaSystem == null || fillImage == null) return;

        float target = staminaSystem.CurrentStaminaPercentage / 100f;

        if (staminaSystem.HasSmoothAnimation)
            fillImage.fillAmount = Mathf.Lerp(fillImage.fillAmount, target, Time.deltaTime / staminaSystem.AnimationDuration);
        else
            fillImage.fillAmount = target;

        if (staminaText != null)
            staminaText.text = $"{(int)staminaSystem.CurrentStamina} / {(int)staminaSystem.MaximumStamina}";
    }
}
