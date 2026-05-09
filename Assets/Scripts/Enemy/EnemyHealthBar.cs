using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    public Image fillImage;
    public Text nameText;
    public string enemyName = "Wolf";

    EnemyHealth _health;
    Camera _cam;

    void Start()
    {
        _health = GetComponentInParent<EnemyHealth>();
        _cam    = Camera.main;

        if (nameText != null)
            nameText.text = enemyName;
    }

    void LateUpdate()
    {
        if (_health == null || fillImage == null) return;

        fillImage.fillAmount = (float)_health.currentHealth / _health.maxHealth;

        // Billboard - face camera
        if (_cam != null)
            transform.LookAt(transform.position + _cam.transform.forward);
    }
}
