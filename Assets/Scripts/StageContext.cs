using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-1000)]
public class StageContext : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject clearPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("UI")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private TextMeshProUGUI stageLabel;
    [SerializeField] private TextMeshProUGUI resultKicker;
    [SerializeField] private TextMeshProUGUI resultTitle;
    [SerializeField] private TextMeshProUGUI resultDescription;
    [SerializeField] private TextMeshProUGUI resultRestart;

    private static StageContext current;

    private GameSceneController sceneController;
    private PauseMenu pauseMenu;

    public PlayerMovement Player { get; private set; }
    public PlayerInventory Inventory { get; private set; }
    public PlayerFootsteps Footsteps { get; private set; }
    public PlayerDecoyThrower DecoyThrower { get; private set; }

    public EnemyAI[] Enemies { get; private set; }
    public NavMeshAgent[] EnemyAgents { get; private set; }

    public SecurityCameraAwareness CameraAwareness { get; private set; }
    public SecurityCameraShutdown CameraShutdown { get; private set; }

    public LockedDoor Door { get; private set; }
    public GoalTrigger Goal { get; private set; }

    public GameObject ClearPanel => clearPanel;
    public GameObject GameOverPanel => gameOverPanel;
    public GameObject PausePanel => pausePanel;

    public Button ResumeButton => resumeButton;
    public TextMeshProUGUI StageLabel => stageLabel;
    public TextMeshProUGUI ResultKicker => resultKicker;
    public TextMeshProUGUI ResultTitle => resultTitle;
    public TextMeshProUGUI ResultDescription => resultDescription;
    public TextMeshProUGUI ResultRestart => resultRestart;

    private void Awake()
    {
        if (current != null && current != this && current.gameObject.scene == gameObject.scene)
        {
            Debug.LogError("StageContextが重複しています。", this);
            enabled = false;
            return;
        }

        GameObject[] roots = gameObject.scene.GetRootGameObjects();

        Player = FindSingle<PlayerMovement>(roots);
        if (Player != null)
        {
            Inventory = Player.GetComponent<PlayerInventory>();
            Footsteps = Player.GetComponent<PlayerFootsteps>();
            DecoyThrower = Player.GetComponent<PlayerDecoyThrower>();
        }

        Enemies = FindAll<EnemyAI>(roots);
        Array.Sort(Enemies, (a, b) => string.CompareOrdinal(a.name, b.name));

        EnemyAgents = new NavMeshAgent[Enemies.Length];
        for (int i = 0; i < Enemies.Length; i++)
        {
            EnemyAgents[i] = Enemies[i].GetComponent<NavMeshAgent>();
        }

        CameraAwareness = FindSingle<SecurityCameraAwareness>(roots);
        if (CameraAwareness != null)
        {
            CameraShutdown = CameraAwareness.GetComponent<SecurityCameraShutdown>();
        }

        Door = FindSingle<LockedDoor>(roots);
        Goal = FindSingle<GoalTrigger>(roots);
        sceneController = FindSingle<GameSceneController>(roots);
        if (sceneController != null)
        {
            pauseMenu = sceneController.GetComponent<PauseMenu>();
        }

        if (Player == null || Inventory == null || Footsteps == null || DecoyThrower == null ||
            Enemies.Length == 0 || Array.Exists(EnemyAgents, agent => agent == null) ||
            CameraAwareness == null || CameraShutdown == null ||
            Door == null || Goal == null || sceneController == null || pauseMenu == null ||
            clearPanel == null || gameOverPanel == null || pausePanel == null ||
            resumeButton == null || stageLabel == null || resultKicker == null ||
            resultTitle == null || resultDescription == null || resultRestart == null)
        {
            Debug.LogError("StageContextの必須参照が不足しています。", this);
            enabled = false;
            return;
        }

        current = this;
    }

    private void OnDestroy()
    {
        //シーン遷移時に参照を解除
        if (current == this)
        {
            current = null;
        }
    }

    private static T[] FindAll<T>(GameObject[] roots) where T : Component
    {
        List<T> components = new List<T>();

        foreach (GameObject root in roots)
        {
            if (root.activeInHierarchy)
            {
                components.AddRange(root.GetComponentsInChildren<T>(false));
            }
        }

        return components.ToArray();
    }

    private T FindSingle<T>(GameObject[] roots) where T : Component
    {
        T[] components = FindAll<T>(roots);

        if (components.Length != 1)
        {
            Debug.LogError($"{typeof(T).Name}の個数が不正です。個数={components.Length}", this);

            return null;
        }

        return components[0];
    }

    public static bool TryGet(Component owner, out StageContext stage)
    {
        stage = current;

        if (owner == null || stage == null || !stage.isActiveAndEnabled || stage.gameObject.scene != owner.gameObject.scene)
        {
            stage = null;
            return false;
        }

        return true;
    }

    public void ResumeGame()
    {
        if (current == this && isActiveAndEnabled)
        {
            pauseMenu.ResumeGame();
        }
    }

    public void RestartStage()
    {
        if (current == this && isActiveAndEnabled)
        {
            sceneController.RestartStage();
        }
    }

    public void ReturnToTitle()
    {
        if (current == this && isActiveAndEnabled)
        {
            sceneController.ReturnToTitle();
        }
    }
}
