using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestObjective
{
    public string Text;
    public bool   Completed;
    public QuestObjective(string text) { Text = text; }
}

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    public static event Action OnQuestChanged;

    public string               QuestTitle  { get; private set; }
    public List<QuestObjective> Objectives  { get; private set; } = new();

    void Awake() { Instance = this; }

    public void SetQuest(string title, params string[] objectives)
    {
        QuestTitle = title;
        Objectives.Clear();
        foreach (var o in objectives) Objectives.Add(new QuestObjective(o));
        OnQuestChanged?.Invoke();
    }

    public void CompleteObjective(int index)
    {
        if (index >= 0 && index < Objectives.Count)
        {
            Objectives[index].Completed = true;
            OnQuestChanged?.Invoke();
        }
    }

    public void UpdateObjectiveText(int index, string text)
    {
        if (index >= 0 && index < Objectives.Count)
        {
            Objectives[index].Text = text;
            OnQuestChanged?.Invoke();
        }
    }

    public void ClearQuest()
    {
        QuestTitle = null;
        Objectives.Clear();
        OnQuestChanged?.Invoke();
    }
}
