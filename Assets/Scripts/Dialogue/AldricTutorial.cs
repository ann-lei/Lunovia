using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class AldricTutorial : MonoBehaviour
{
    public Transform   shrineTarget;
    public Transform[] shrineWaypoints;
    public Animator    animator;
    public float       interactRadius = 3f;
    public float       approachRadius = 2f;

    public static event System.Action OnTutorialComplete;

    enum Phase { WalkToPlayer, Greeting, WaitForLoot, TeachInventory, WaitForTenKills, WaitForReturn, WalkToShrine, ShrineDialogue, Done }

    Phase        _phase = Phase.WalkToPlayer;
    int          _wolfKills;
    int          _prevItemCount;
    int          _waypointIndex;
    bool         _playerNearby;
    Transform    _player;
    NavMeshAgent _agent;
    Animator     _animator;
    Vector3      _prevPos;
    Vector3      _spawnPosition;

    static readonly int HashSpeed = Animator.StringToHash("Speed");

    static readonly string[] GreetingLines =
    {
        "Hey. Name's Aldric. You look lost, so I'll keep this quick.",
        "Move with W A S D. Hold Shift if you want to go faster. Space jumps, C crouches.",
        "There are wolves out past the tree line. Kill one and bring back what it drops.",
        "Go on then. I'll be here."
    };

    static readonly string[] InventoryLines =
    {
        "You actually made it back. Good.",
        "Hit I to open your inventory. That gear you picked up should be in there.",
        "Drag it over to the slot on the right side to equip it.",
        "Gear makes a real difference out here. Attack, defense, health... all of it goes up.",
        "Now I need to know you can handle yourself. Kill ten wolves and come find me."
    };

    static readonly string[] ReturnLines =
    {
        "Ten wolves. Not bad.",
        "Come with me, there's one more thing you need to see."
    };

    static readonly string[] ShrineLines =
    {
        "This is a waystone shrine. Walk up to it and press E.",
        "If you die out there, you'll wake up here instead of back at the start.",
        "There are more of these scattered around Lunovia. Find them.",
        "That's all I've got for you. The rest you'll figure out on your own. Try not to die."
    };

    IEnumerator Start()
    {
        _spawnPosition = transform.position;
        _agent    = GetComponent<NavMeshAgent>();
        _animator = animator != null ? animator : GetComponentInChildren<Animator>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) _player = p.transform;

        // Wait one frame so the save system can finish loading inventory
        yield return null;

        EnemyHealth.OnAnyEnemyDied += OnEnemyDied;
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnChanged += OnInventoryChanged;
            _prevItemCount = InventoryManager.Instance.Items.Count;
        }
        Debug.Log($"[Aldric] Started. Phase={_phase}, Items={_prevItemCount}");
    }

    void OnDestroy()
    {
        EnemyHealth.OnAnyEnemyDied -= OnEnemyDied;
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnChanged -= OnInventoryChanged;
    }

    void Update()
    {
        if (_player == null) return;

        float speed = (transform.position - _prevPos).magnitude / Time.deltaTime;
        _prevPos = transform.position;
        _animator?.SetFloat(HashSpeed, speed);

        switch (_phase)
        {
            case Phase.WalkToPlayer:
                if (_agent != null) _agent.SetDestination(_player.position);
                if (Vector3.Distance(transform.position, _player.position) <= approachRadius)
                {
                    if (_agent != null) _agent.ResetPath();
                    FacePlayer();
                    _phase = Phase.Greeting;
                    Debug.Log("[Aldric] Reached player — starting greeting");
                    DialogueUI.Instance.StartDialogue("Aldric", GreetingLines, () =>
                    {
                        Debug.Log("[Aldric] Greeting done → WaitForLoot");
                        _phase = Phase.WaitForLoot;
                        QuestManager.Instance?.SetQuest("First Blood", "Kill a wolf and pick up what it drops");
                    });
                }
                break;

            case Phase.WaitForReturn:
                bool near = Vector3.Distance(transform.position, _player.position) <= interactRadius;
                if (near && !_playerNearby)
                {
                    _playerNearby = true;
                    ShrineUI.Instance?.ShowPrompt("talk");
                }
                else if (!near && _playerNearby)
                {
                    _playerNearby = false;
                    ShrineUI.Instance?.HidePrompt();
                }
                if (_playerNearby && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    if (DialogueUI.Instance.IsOpen) { DialogueUI.Instance.NextLine(); return; }
                    ShrineUI.Instance?.HidePrompt();
                    _phase = Phase.WalkToShrine;
                    QuestManager.Instance?.SetQuest("The Waystone", "Follow Aldric to the shrine");
                    DialogueUI.Instance.StartDialogue("Aldric", ReturnLines, StartWalkingToShrine);
                }
                break;

            case Phase.WalkToShrine:
                if (_agent != null)
                {
                    // Walk through each waypoint in order, then to the shrine
                    bool hasWaypoints = shrineWaypoints != null && shrineWaypoints.Length > 0;
                    if (hasWaypoints && _waypointIndex < shrineWaypoints.Length)
                    {
                        Transform wp = shrineWaypoints[_waypointIndex];
                        if (wp != null) _agent.SetDestination(wp.position);
                        if (Vector3.Distance(transform.position, wp.position) <= approachRadius)
                            _waypointIndex++;
                    }
                    else if (shrineTarget != null)
                    {
                        _agent.SetDestination(shrineTarget.position);
                        if (Vector3.Distance(transform.position, shrineTarget.position) <= approachRadius)
                        {
                            _agent.ResetPath();
                            _phase = Phase.ShrineDialogue;
                            QuestManager.Instance?.CompleteObjective(0);
                            DialogueUI.Instance.StartDialogue("Aldric", ShrineLines, () =>
                            {
                                _phase = Phase.Done;
                                QuestManager.Instance?.ClearQuest();
                                OnTutorialComplete?.Invoke();
                            });
                        }
                    }
                }
                break;

            case Phase.WaitForLoot:
            case Phase.WaitForTenKills:
                if (_agent != null)
                {
                    if (Vector3.Distance(transform.position, _spawnPosition) > approachRadius)
                        _agent.SetDestination(_spawnPosition);
                    else
                        _agent.ResetPath();
                }
                break;

            case Phase.Greeting:
            case Phase.TeachInventory:
            case Phase.ShrineDialogue:
                // E key handled globally by DialogueUI
                break;
        }
    }

    void OnEnemyDied(string enemyName)
    {
        if (!enemyName.ToLower().Contains("wolf")) return;
        _wolfKills++;
        Debug.Log($"[Aldric] Wolf kill {_wolfKills}/10, phase={_phase}");

        if (_phase == Phase.WaitForTenKills)
        {
            QuestManager.Instance?.UpdateObjectiveText(0, $"Slay wolves ({_wolfKills}/10)");
            if (_wolfKills >= 10)
            {
                QuestManager.Instance?.CompleteObjective(0);
                _phase = Phase.WaitForReturn;
                QuestManager.Instance?.SetQuest("Return to Aldric", "Find Aldric and speak with him");
                Debug.Log("[Aldric] 10 kills done → WaitForReturn. Return to Aldric.");
            }
        }
    }

    void OnInventoryChanged()
    {
        if (_phase != Phase.WaitForLoot) return;
        int current = InventoryManager.Instance.Items.Count;
        Debug.Log($"[Aldric] Inventory changed: {_prevItemCount} → {current}");
        if (current > _prevItemCount)
        {
            _prevItemCount = current;
            _phase = Phase.TeachInventory;
            Debug.Log("[Aldric] Item picked up → TeachInventory");
            QuestManager.Instance?.CompleteObjective(0);
            DialogueUI.Instance.StartDialogue("Aldric", InventoryLines, () =>
            {
                Debug.Log("[Aldric] Inventory lesson done → WaitForTenKills");
                _phase = Phase.WaitForTenKills;
                QuestManager.Instance?.SetQuest("Prove Your Worth", "Slay wolves (0/10)");
            });
        }
        _prevItemCount = current;
    }

    void StartWalkingToShrine()
    {
        _waypointIndex = 0;
        _phase = Phase.WalkToShrine;
    }

    void OnDrawGizmos()
    {
        // Spawn position marker
        Gizmos.color = new Color(0.2f, 0.8f, 1f);
        Gizmos.DrawWireSphere(Application.isPlaying ? _spawnPosition : transform.position, 0.4f);

        if (shrineWaypoints == null || shrineWaypoints.Length == 0)
        {
            // No waypoints — draw direct line to shrine
            if (shrineTarget != null)
            {
                Gizmos.color = new Color(1f, 0.7f, 0.1f);
                Gizmos.DrawLine(transform.position, shrineTarget.position);
                Gizmos.DrawWireSphere(shrineTarget.position, 0.4f);
            }
            return;
        }

        // Draw each waypoint and connect them
        Vector3 prev = Application.isPlaying ? _spawnPosition : transform.position;
        for (int i = 0; i < shrineWaypoints.Length; i++)
        {
            if (shrineWaypoints[i] == null) continue;
            Vector3 wp = shrineWaypoints[i].position;

            Gizmos.color = new Color(1f, 0.7f, 0.1f);
            Gizmos.DrawLine(prev, wp);

            Gizmos.color = new Color(1f, 0.9f, 0.3f);
            Gizmos.DrawWireSphere(wp, 0.35f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(wp + Vector3.up * 0.6f, $"WP {i + 1}");
#endif
            prev = wp;
        }

        // Final line to shrine
        if (shrineTarget != null)
        {
            Gizmos.color = new Color(1f, 0.7f, 0.1f);
            Gizmos.DrawLine(prev, shrineTarget.position);
            Gizmos.color = new Color(0.8f, 0.3f, 1f);
            Gizmos.DrawWireSphere(shrineTarget.position, 0.5f);
#if UNITY_EDITOR
            UnityEditor.Handles.Label(shrineTarget.position + Vector3.up * 0.7f, "Shrine");
#endif
        }
    }

    void FacePlayer()
    {
        if (_player == null) return;
        Vector3 dir = (_player.position - transform.position);
        dir.y = 0f;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);
    }

}
