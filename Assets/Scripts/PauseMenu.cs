using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private NavMeshAgent[] enemyAgents;

    [Header("UI")]
    [SerializeField, HideInInspector] private GameObject pausePanel;
    [SerializeField, HideInInspector] private Button resumeButton;

    public static bool IsPaused { get; private set; }

    private static int resumeFrame = -1;

    public static bool BlocksGameplay => IsPaused || Time.frameCount == resumeFrame;

    private readonly List<NavMeshAgent> pausedAgents = new List<NavMeshAgent>();
    private bool ownsPause = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            enemyAgents = stage.EnemyAgents;
            pausePanel = stage.PausePanel;
            resumeButton = stage.ResumeButton;
        }

        if (pausePanel == null || resumeButton == null ||
            enemyAgents == null || enemyAgents.Length == 0)
        {
            Debug.LogError("PauseMenuの参照が不足しています。", this);

            enabled = false;
            return;
        }

        foreach (NavMeshAgent agent in enemyAgents)
        {
            if (agent == null)
            {
                Debug.LogError("敵のNavMeshAgentが未設定です。", this);

                enabled = false;
                return;
            }
        }

        IsPaused = false;
        resumeFrame = -1;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        pausePanel.SetActive(false);
    }

    private void OnDisable()
    {
        //シーンの終了やコンポーネントの無効化で停止状態を解除する
        ResumeGame();
    }

    public void PauseGame()
    {
        if (!isActiveAndEnabled || IsPaused)
        {
            return;
        }

        IsPaused = true;
        ownsPause = true;

        foreach (NavMeshAgent agent in enemyAgents)
        {
            if (agent.isActiveAndEnabled && agent.isOnNavMesh && !agent.isStopped)
            {
                agent.isStopped = true;
                pausedAgents.Add(agent);
            }
        }

        Time.timeScale = 0f;
        AudioListener.pause = true;

        pausePanel.SetActive(true);
        resumeButton.Select();
    }

    public void ResumeGame()
    {
        if (!ownsPause)
        {
            return;
        }

        foreach (NavMeshAgent agent in pausedAgents)
        {
            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }
        }

        pausedAgents.Clear();

        IsPaused = false;
        ownsPause = false;

        resumeFrame = Time.frameCount;

        Time.timeScale = 1f;
        AudioListener.pause = false;

        if (!gameObject.scene.isLoaded)
        {
            return;
        }

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem != null && eventSystem.gameObject.scene == gameObject.scene)
        {
            eventSystem.SetSelectedGameObject(null);
        }
    }
}
