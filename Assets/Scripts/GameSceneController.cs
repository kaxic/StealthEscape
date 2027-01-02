using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(PauseMenu))]
[DefaultExecutionOrder(-100)]
public class GameSceneController : MonoBehaviour
{
    private const int TitleSceneBuildIndex = 0;
    private const int FirstStageBuildIndex = 1;

    [Header("References")]
    [SerializeField, HideInInspector] private GoalTrigger goalTrigger;
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("UI")]
    [SerializeField, HideInInspector] private TextMeshProUGUI stageLabel;

    [Header("Result UI")]
    [SerializeField, HideInInspector] private TextMeshProUGUI resultKicker;
    [SerializeField, HideInInspector] private TextMeshProUGUI resultTitle;
    [SerializeField, HideInInspector] private TextMeshProUGUI resultDescription;
    [SerializeField, HideInInspector] private TextMeshProUGUI resultRestart;

    private PauseMenu pauseMenu;

    private int sceneIndex;
    private bool hasNextStage;
    private bool isLoading = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            goalTrigger = stage.Goal;
            playerMovement = stage.Player;
            stageLabel = stage.StageLabel;
            resultKicker = stage.ResultKicker;
            resultTitle = stage.ResultTitle;
            resultDescription = stage.ResultDescription;
            resultRestart = stage.ResultRestart;
        }

        pauseMenu = GetComponent<PauseMenu>();

        if (goalTrigger == null || playerMovement == null || stageLabel == null ||
            resultKicker == null || resultTitle == null || resultDescription == null ||
            resultRestart == null)
        {
            Debug.LogError("GameSceneControllerの参照が不足しています。", this);

            enabled = false;
            return;
        }

        sceneIndex = gameObject.scene.buildIndex;

        int sceneCount = SceneManager.sceneCountInBuildSettings;
        int stageCount = sceneCount - FirstStageBuildIndex;

        if (sceneIndex < FirstStageBuildIndex || sceneIndex >= sceneCount)
        {
            Debug.LogError("現在のシーンがビルド対象に登録されていません。", this);

            enabled = false;
            return;
        }

        hasNextStage = sceneIndex + 1 < sceneCount;

        int stageNumber = sceneIndex - FirstStageBuildIndex + 1;

        stageLabel.text = $"STAGE {stageNumber}/{stageCount} | EQUIPMENT";

        if (hasNextStage)
        {
            resultKicker.text = $"STAGE {stageNumber}/{stageCount}";
            resultTitle.text = "STAGE CLEAR!";
            resultDescription.text = "PROCEED TO THE NEXT AREA";
            resultRestart.text = "N: NEXT STAGE   R: RESTART   ESC: TITLE";
        }
        else
        {
            resultKicker.text = "EXTRACTION SUCCESSFUL";
            resultTitle.text = "GAME CLEAR!";
            resultDescription.text = "YOU ESCAPED THE FACILITY";
            resultRestart.text = "R: RESTART   ESC: TITLE";
        }
    }

    private void Update()
    {
        if (isLoading)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        //キーボードが存在しない場合は処理を行わない
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            if (!playerMovement.enabled)
            {
                ReturnToTitle();
            }
            else if (PauseMenu.IsPaused)
            {
                pauseMenu.ResumeGame();
            }
            else
            {
                pauseMenu.PauseGame();
            }

            return;
        }

        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        //Rキーが押されたら現在のステージを再読み込み
        if (keyboard.rKey.wasPressedThisFrame)
        {
            RestartStage();
            return;
        }

        if (keyboard.nKey.wasPressedThisFrame && goalTrigger.IsCleared && hasNextStage)
        {
            LoadStage(sceneIndex + 1);
        }
    }

    public void RestartStage()
    {
        LoadStage(sceneIndex);
    }

    public void ReturnToTitle()
    {
        LoadStage(TitleSceneBuildIndex);
    }

    private void LoadStage(int targetSceneIndex)
    {
        if (isLoading || !isActiveAndEnabled)
        {
            return;
        }

        isLoading = true;

        //指定したステージでシーンを置き換える
        SceneManager.LoadScene(targetSceneIndex, LoadSceneMode.Single);
    }
}
