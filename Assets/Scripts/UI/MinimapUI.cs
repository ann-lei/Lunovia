using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinimapUI : MonoBehaviour
{
    public RenderTexture renderTexture;
    public MinimapCamera minimapCamera;

    const float MapSize    = 260f;
    const float DotRadius  = MapSize / 2f;

    Transform        _player;
    RectTransform    _panelRt;
    List<RectTransform> _enemyDots = new List<RectTransform>();
    EnemyHealth[]    _enemies = new EnemyHealth[0];
    float            _refreshTimer;

    void Awake()
    {
        var canvas = GetComponentInParent<Canvas>();

        // Root container — fixed square in top-right corner
        var root = new GameObject("MinimapRoot");
        root.transform.SetParent(canvas.transform, false);
        var rootRt = root.AddComponent<RectTransform>();
        rootRt.anchorMin        = new Vector2(1f, 1f);
        rootRt.anchorMax        = new Vector2(1f, 1f);
        rootRt.pivot            = new Vector2(1f, 1f);
        rootRt.anchoredPosition = new Vector2(-20f, -20f);
        rootRt.sizeDelta        = new Vector2(MapSize + 12f, MapSize + 12f);

        // Gold border (outside mask, drawn first so it's behind)
        var border = new GameObject("Border");
        border.transform.SetParent(root.transform, false);
        var borderRt = border.AddComponent<RectTransform>();
        borderRt.anchorMin  = Vector2.zero;
        borderRt.anchorMax  = Vector2.one;
        borderRt.offsetMin  = Vector2.zero;
        borderRt.offsetMax  = Vector2.zero;
        var borderImg = border.AddComponent<Image>();
        borderImg.sprite        = CreateCircleSprite();
        borderImg.color         = new Color(0.8f, 0.65f, 0.1f, 1f);
        borderImg.raycastTarget = false;

        // Masked panel (circle clip)
        var panel = new GameObject("MinimapPanel");
        panel.transform.SetParent(root.transform, false);
        var rt = panel.AddComponent<RectTransform>();
        rt.anchorMin  = Vector2.zero;
        rt.anchorMax  = Vector2.one;
        rt.offsetMin  = new Vector2(6f, 6f);
        rt.offsetMax  = new Vector2(-6f, -6f);
        var maskImg = panel.AddComponent<Image>();
        maskImg.sprite = CreateCircleSprite();
        maskImg.color  = Color.white;
        var mask = panel.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        _panelRt = rt;

        // RawImage showing the camera feed
        var mapGo = new GameObject("MapImage");
        mapGo.transform.SetParent(panel.transform, false);
        var mapRt = mapGo.AddComponent<RectTransform>();
        mapRt.anchorMin = Vector2.zero;
        mapRt.anchorMax = Vector2.one;
        mapRt.offsetMin = Vector2.zero;
        mapRt.offsetMax = Vector2.zero;
        var raw = mapGo.AddComponent<RawImage>();
        raw.texture = renderTexture;

        // Player dot in center
        var dot = new GameObject("PlayerDot");
        dot.transform.SetParent(panel.transform, false);
        var dotRt = dot.AddComponent<RectTransform>();
        dotRt.anchorMin        = new Vector2(0.5f, 0.5f);
        dotRt.anchorMax        = new Vector2(0.5f, 0.5f);
        dotRt.pivot            = new Vector2(0.5f, 0.5f);
        dotRt.anchoredPosition = Vector2.zero;
        dotRt.sizeDelta        = new Vector2(10f, 10f);
        var dotImg = dot.AddComponent<Image>();
        dotImg.color        = new Color(0.2f, 0.8f, 1f);
        dotImg.raycastTarget = false;
    }

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;
        RefreshEnemyList();
    }

    void Update()
    {
        if (_player == null || _panelRt == null) return;

        _refreshTimer -= Time.deltaTime;
        if (_refreshTimer <= 0f)
        {
            RefreshEnemyList();
            _refreshTimer = 2f;
        }

        float zoom    = minimapCamera != null ? minimapCamera.zoomSize : 60f;
        float panelPx = MapSize;
        float scale   = panelPx / (2f * zoom);

        int dotIdx = 0;
        foreach (var eh in _enemies)
        {
            if (eh == null || !eh.gameObject.activeInHierarchy) continue;
            if (eh.currentHealth <= 0) continue;

            Vector3 worldOffset = eh.transform.position - _player.position;
            Vector2 mapOffset   = new Vector2(worldOffset.x, worldOffset.z) * scale;

            if (mapOffset.magnitude > DotRadius) mapOffset = mapOffset.normalized * DotRadius;

            if (dotIdx >= _enemyDots.Count)
                _enemyDots.Add(CreateEnemyDot());

            var d = _enemyDots[dotIdx];
            d.gameObject.SetActive(true);
            d.anchoredPosition = mapOffset;
            dotIdx++;
        }

        for (int i = dotIdx; i < _enemyDots.Count; i++)
            _enemyDots[i].gameObject.SetActive(false);
    }

    void RefreshEnemyList()
    {
        _enemies = Object.FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);
    }

    RectTransform CreateEnemyDot()
    {
        var go = new GameObject("EnemyDot");
        go.transform.SetParent(_panelRt, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0.5f);
        rt.anchorMax        = new Vector2(0.5f, 0.5f);
        rt.pivot            = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta        = new Vector2(8f, 8f);
        var img = go.AddComponent<Image>();
        img.color        = new Color(1f, 0.2f, 0.15f);
        img.raycastTarget = false;
        return rt;
    }

    Sprite CreateCircleSprite()
    {
        int   res    = 128;
        var   tex    = new Texture2D(res, res, TextureFormat.RGBA32, false);
        float center = res / 2f;
        float radius = res / 2f;

        for (int y = 0; y < res; y++)
        for (int x = 0; x < res; x++)
        {
            float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
            tex.SetPixel(x, y, dist <= radius ? Color.white : Color.clear);
        }
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
    }
}
