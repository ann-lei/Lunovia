using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float normalAlpha = 0.6f;
    public float hoverAlpha  = 1f;
    public float hoverScale  = 1.08f;
    public float animSpeed   = 10f;

    RectTransform _rect;
    Image         _image;
    Vector3       _normalScale;
    Vector3       _targetScale;
    float         _targetAlpha;

    void Awake()
    {
        _rect        = GetComponent<RectTransform>();
        _image       = GetComponent<Image>();
        _normalScale = _rect.localScale;
        _targetScale = _normalScale;
        _targetAlpha = normalAlpha;

        SetAlpha(normalAlpha);
    }

    void Update()
    {
        _rect.localScale = Vector3.Lerp(_rect.localScale, _targetScale, Time.deltaTime * animSpeed);

        if (_image != null)
        {
            Color c = _image.color;
            c.a = Mathf.Lerp(c.a, _targetAlpha, Time.deltaTime * animSpeed);
            _image.color = c;
        }
    }

    public void OnPointerEnter(PointerEventData e)
    {
        _targetScale = _normalScale * hoverScale;
        _targetAlpha = hoverAlpha;
    }

    public void OnPointerExit(PointerEventData e)
    {
        _targetScale = _normalScale;
        _targetAlpha = normalAlpha;
    }

    void SetAlpha(float a)
    {
        if (_image == null) return;
        Color c = _image.color;
        c.a = a;
        _image.color = c;
    }
}
