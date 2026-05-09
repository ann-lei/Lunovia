using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Image fillImage;
    public TextMeshProUGUI hpText;

    void Update()
    {
        if (playerHealth == null || fillImage == null) return;

        float pct = (float)playerHealth.currentHealth / playerHealth.maxHealth;
        fillImage.fillAmount = pct;

        if (hpText != null)
            hpText.text = playerHealth.currentHealth + " / " + playerHealth.maxHealth;
    }
}
