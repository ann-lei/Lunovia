using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float lifetime   = 0.7f;

    TextMeshPro _text;
    Camera      _cam;
    float       _timer;
    Color       _color;
    Vector3     _floatDir;

    void Awake()
    {
        _text     = GetComponent<TextMeshPro>();
        _cam      = Camera.main;
        _color    = _text.color;
        _floatDir = new Vector3(Random.Range(-1f, 1f), 0.4f, 0f).normalized;
    }

    public void Init(int amount)
    {
        _text.text = amount.ToString();
    }

    void Update()
    {
        transform.position += _floatDir * floatSpeed * Time.deltaTime;

        _timer  += Time.deltaTime;
        _color.a = 1f - (_timer / lifetime);
        _text.color = _color;

        if (_cam != null)
            transform.forward = _cam.transform.forward;

        if (_timer >= lifetime)
            Destroy(gameObject);
    }
}
