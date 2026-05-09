using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUI : MonoBehaviour
{
    public static QuestUI Instance { get; private set; }

    public TMP_FontAsset font;

    GameObject     _panel;
    TMP_Text       _titleText;
    GameObject     _objectivesRoot;

    static readonly Color ColGold      = new Color(0.95f, 0.78f, 0.2f);
    static readonly Color ColGoldDim   = new Color(0.8f,  0.65f, 0.1f, 0.7f);
    static readonly Color ColWhite     = new Color(0.88f, 0.88f, 0.88f);
    static readonly Color ColDone      = new Color(0.45f, 0.78f, 0.45f);
    static readonly Color ColBorder    = new Color(0.8f,  0.65f, 0.1f, 1f);
    static readonly Color ColBg        = new Color(0.08f, 0.06f, 0.04f, 0.88f);

    void Awake()
    {
        Instance = this;
        BuildUI();
    }

    void Start()
    {
        QuestManager.OnQuestChanged += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        QuestManager.OnQuestChanged -= Refresh;
    }

    void BuildUI()
    {
        var canvas = GetComponentInParent<Canvas>();

        // Root panel
        _panel = new GameObject("QuestPanel");
        _panel.transform.SetParent(canvas.transform, false);

        var bg = _panel.AddComponent<Image>();
        bg.color = ColBg;

        var rt = _panel.GetComponent<RectTransform>();
        rt.anchorMin        = new Vector2(1f, 0.5f);
        rt.anchorMax        = new Vector2(1f, 0.5f);
        rt.pivot            = new Vector2(1f, 0.5f);
        rt.anchoredPosition = new Vector2(-20f, 0f);
        rt.sizeDelta        = new Vector2(320f, 90f);

        // Gold left border
        var border = new GameObject("Border");
        border.transform.SetParent(_panel.transform, false);
        var bImg = border.AddComponent<Image>();
        bImg.color        = ColBorder;
        bImg.raycastTarget = false;
        var br = border.GetComponent<RectTransform>();
        br.anchorMin        = new Vector2(0f, 0f);
        br.anchorMax        = new Vector2(0f, 1f);
        br.pivot            = new Vector2(0f, 0.5f);
        br.anchoredPosition = Vector2.zero;
        br.sizeDelta        = new Vector2(2f, 0f);

        // "QUEST" label
        var header = MakeLabel("Header", _panel.transform, 15, true, ColGoldDim);
        header.text      = "QUEST";
        header.alignment = TextAlignmentOptions.TopLeft;
        var hr = header.GetComponent<RectTransform>();
        hr.anchorMin        = new Vector2(0f, 1f);
        hr.anchorMax        = new Vector2(1f, 1f);
        hr.pivot            = new Vector2(0f, 1f);
        hr.anchoredPosition = new Vector2(14f, -10f);
        hr.sizeDelta        = new Vector2(-14f, 24f);

        // Quest title
        _titleText           = MakeLabel("Title", _panel.transform, 19, true, ColGold);
        _titleText.alignment = TextAlignmentOptions.TopLeft;
        var tr = _titleText.GetComponent<RectTransform>();
        tr.anchorMin        = new Vector2(0f, 1f);
        tr.anchorMax        = new Vector2(1f, 1f);
        tr.pivot            = new Vector2(0f, 1f);
        tr.anchoredPosition = new Vector2(14f, -34f);
        tr.sizeDelta        = new Vector2(-14f, 26f);

        // Objectives container
        _objectivesRoot = new GameObject("Objectives");
        _objectivesRoot.transform.SetParent(_panel.transform, false);
        var vlg = _objectivesRoot.AddComponent<VerticalLayoutGroup>();
        vlg.spacing                = 2f;
        vlg.childControlHeight     = false;
        vlg.childControlWidth      = true;
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        vlg.padding                = new RectOffset(0, 0, 0, 0);
        var or_ = _objectivesRoot.GetComponent<RectTransform>();
        or_.anchorMin        = new Vector2(0f, 1f);
        or_.anchorMax        = new Vector2(1f, 1f);
        or_.pivot            = new Vector2(0f, 1f);
        or_.anchoredPosition = new Vector2(14f, -64f);
        or_.sizeDelta        = new Vector2(-14f, 200f);

        _panel.SetActive(false);
    }

    TMP_Text MakeLabel(string name, Transform parent, int size, bool bold, Color color)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.fontSize      = size;
        tmp.fontStyle     = bold ? FontStyles.Bold : FontStyles.Normal;
        tmp.color         = color;
        tmp.raycastTarget = false;
        if (font != null) tmp.font = font;
        return tmp;
    }

    void Refresh()
    {
        var qm = QuestManager.Instance;
        if (qm == null || string.IsNullOrEmpty(qm.QuestTitle))
        {
            _panel.SetActive(false);
            return;
        }

        _panel.SetActive(true);
        _titleText.text = qm.QuestTitle;

        foreach (Transform child in _objectivesRoot.transform)
            Destroy(child.gameObject);

        foreach (var obj in qm.Objectives)
        {
            var txt = MakeLabel("Obj", _objectivesRoot.transform, 16, false,
                                obj.Completed ? ColDone : ColWhite);
            txt.text = (obj.Completed ? "<color=#72C472>[done]</color> " : "• ") + obj.Text;
            txt.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 24f);
        }

        // Resize panel to fit content
        float panelH = 68f + qm.Objectives.Count * 26f + 12f;
        _panel.GetComponent<RectTransform>().sizeDelta = new Vector2(320f, Mathf.Max(panelH, 96f));
    }
}
