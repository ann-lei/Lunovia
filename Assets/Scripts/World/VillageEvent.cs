using UnityEngine;

public class VillageEvent : MonoBehaviour
{
    [Header("Goblins")]
    public GameObject[] goblins;
    public GameObject   goblinBoss;

    [Header("Rewards")]
    public int goldReward     = 30;
    public int bossGoldReward = 100;

    [Header("Dialogue")]
    public string rewardSpeaker = "Villager";
    public string[] preBossLines =
    {
        "Wait... do you hear that?",
        "That's their chief. He's here."
    };
    public string[] rewardLines =
    {
        "It's over. You actually did it.",
        "We thought nobody would come. Thank you.",
        "Take this. You earned it."
    };

    int  _totalGoblins;
    int  _deadGoblins;
    bool _started;
    bool _bossPhase;
    bool _completed;

    void Start()
    {
        AldricTutorial.OnTutorialComplete += StartEvent;

        foreach (var g in goblins)
            if (g != null) g.SetActive(false);

        if (goblinBoss != null) goblinBoss.SetActive(false);
    }

    void Update()
    {
#if UNITY_EDITOR
        if (UnityEngine.InputSystem.Keyboard.current.f8Key.wasPressedThisFrame)
            StartEvent();
        if (UnityEngine.InputSystem.Keyboard.current.f7Key.wasPressedThisFrame)
            SkipToBoss();
#endif
    }

    void SkipToBoss()
    {
        if (!_started) StartEvent();
        if (_bossPhase || _completed) return;
        _deadGoblins = _totalGoblins;
        StartBossPhase();
    }

    void OnDestroy()
    {
        AldricTutorial.OnTutorialComplete -= StartEvent;
    }

    void StartEvent()
    {
        if (_started) return;
        _started = true;

        _totalGoblins = 0;
        foreach (var g in goblins)
        {
            if (g == null) continue;
            g.SetActive(true);
            var health = g.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.OnDied += OnGoblinDied;
                _totalGoblins++;
            }
        }

        QuestManager.Instance?.SetQuest("Defend the Village",
            $"Defeat the goblins (0/{_totalGoblins})");

        Debug.Log($"[VillageEvent] Started with {_totalGoblins} goblins.");
    }

    void OnGoblinDied()
    {
        _deadGoblins++;
        QuestManager.Instance?.UpdateObjectiveText(0,
            $"Defeat the goblins ({_deadGoblins}/{_totalGoblins})");

        if (_deadGoblins >= _totalGoblins && !_bossPhase)
            StartBossPhase();
    }

    void StartBossPhase()
    {
        _bossPhase = true;
        QuestManager.Instance?.CompleteObjective(0);
        GoldSystem.Instance?.AddGold(goldReward);

        DialogueUI.Instance?.StartDialogue(rewardSpeaker, preBossLines, ActivateBoss);
    }

    void ActivateBoss()
    {
        if (goblinBoss == null)
        {
            Complete();
            return;
        }

        goblinBoss.SetActive(true);
        var bossHealth = goblinBoss.GetComponent<EnemyHealth>();
        if (bossHealth != null)
            bossHealth.OnDied += OnBossDied;

        QuestManager.Instance?.SetQuest("Defend the Village", "Defeat the Goblin Chief");
    }

    void OnBossDied()
    {
        Complete();
    }

    void Complete()
    {
        _completed = true;
        QuestManager.Instance?.CompleteObjective(0);
        GoldSystem.Instance?.AddGold(bossGoldReward);

        DialogueUI.Instance?.StartDialogue(rewardSpeaker, rewardLines, () =>
        {
            QuestManager.Instance?.ClearQuest();
        });

        Debug.Log("[VillageEvent] Complete!");
    }
}
