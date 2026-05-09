using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    public TMP_FontAsset font;

    GameObject _panel;
    TMP_Text   _speakerText;
    TMP_Text   _lineText;
    TMP_Text   _continueText;

    string[] _lines;
    string   _speaker;
    int      _index;
    Action   _onComplete;

    public bool IsOpen => _panel != null && _panel.activeSelf;

    void Awake()
    {
        Instance = this;
        BuildUI();
    }

    void BuildUI()
    {
        var canvas = GetComponentInParent<Canvas>();

        // Panel — bottom of screen
        _panel = new GameObject("DialoguePanel");
        _panel.transform.SetParent(canvas.transform, false);

        var bg = _panel.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.06f, 0.04f, 0.92f);

        var rt = _panel.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(0.5f, 0f);
        rt.anchorMax        = new Vector2(0.5f, 0f);
        rt.pivot            = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 30f);
        rt.sizeDelta        = new Vector2(1050f, 210f);

        // Gold top border line
        var border = new GameObject("Border");
        border.transform.SetParent(_panel.transform, false);
        var bImg = border.AddComponent<Image>();
        bImg.color        = new Color(0.8f, 0.65f, 0.1f, 1f);
        bImg.raycastTarget = false;
        var br = border.GetComponent<RectTransform>();
        br.anchorMin        = new Vector2(0f, 1f);
        br.anchorMax        = new Vector2(1f, 1f);
        br.pivot            = new Vector2(0.5f, 1f);
        br.anchoredPosition = Vector2.zero;
        br.sizeDelta        = new Vector2(0f, 2f);

        // Speaker name
        _speakerText = MakeText("Speaker", 26, true, new Color(0.95f, 0.78f, 0.2f));
        var sr = _speakerText.GetComponent<RectTransform>();
        sr.anchorMin        = new Vector2(0f, 1f);
        sr.anchorMax        = new Vector2(1f, 1f);
        sr.pivot            = new Vector2(0f, 1f);
        sr.anchoredPosition = new Vector2(30f, -16f);
        sr.sizeDelta        = new Vector2(-60f, 36f);

        // Dialogue line
        _lineText = MakeText("Line", 23, false, Color.white);
        _lineText.textWrappingMode = TextWrappingModes.Normal;
        var lr = _lineText.GetComponent<RectTransform>();
        lr.anchorMin        = new Vector2(0f, 0f);
        lr.anchorMax        = new Vector2(1f, 1f);
        lr.pivot            = new Vector2(0f, 1f);
        lr.anchoredPosition = new Vector2(30f, -62f);
        lr.sizeDelta        = new Vector2(-60f, -90f);

        // Continue hint
        _continueText = MakeText("Continue", 18, false, new Color(0.7f, 0.7f, 0.7f));
        _continueText.alignment = TextAlignmentOptions.BottomRight;
        var cr = _continueText.GetComponent<RectTransform>();
        cr.anchorMin        = new Vector2(0f, 0f);
        cr.anchorMax        = new Vector2(1f, 0f);
        cr.pivot            = new Vector2(1f, 0f);
        cr.anchoredPosition = new Vector2(-20f, 14f);
        cr.sizeDelta        = new Vector2(-20f, 32f);

        _panel.SetActive(false);
    }

    TMP_Text MakeText(string goName, int size, bool bold, Color color)
    {
        var go  = new GameObject(goName);
        go.transform.SetParent(_panel.transform, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize      = size;
        tmp.fontStyle     = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.color         = color;
        tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        return tmp;
    }

    void Update()
    {
        if (IsOpen && UnityEngine.InputSystem.Keyboard.current.eKey.wasPressedThisFrame)
            NextLine();
    }

    public void StartDialogue(DialogueData data, Action onComplete = null)
    {
        if (data == null || data.lines.Length == 0) return;
        StartDialogue(data.speakerName, data.lines, onComplete);
    }

    public void StartDialogue(string speaker, string[] lines, Action onComplete = null)
    {
        if (lines == null || lines.Length == 0) return;
        _speaker    = speaker;
        _lines      = lines;
        _index      = 0;
        _onComplete = onComplete;
        _panel.SetActive(true);
        ShowLine();
    }

    public void NextLine()
    {
        _index++;
        if (_index >= _lines.Length) { Close(); return; }
        ShowLine();
    }

    void ShowLine()
    {
        _speakerText.text  = _speaker;
        _lineText.text     = _lines[_index];
        bool isLast        = _index >= _lines.Length - 1;
        _continueText.text = isLast ? "[E] Close" : "[E] Continue";
    }

    void Close()
    {
        _panel.SetActive(false);
        _lines = null;
        var cb = _onComplete;
        _onComplete = null;
        cb?.Invoke();
    }
}
