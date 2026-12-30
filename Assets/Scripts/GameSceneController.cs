using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameSceneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GoalTrigger goalTrigger;


    [Header("UI")]
    [SerializeField] private TextMeshProUGUI stageLabel;


    [Header("Result UI")]
    [SerializeField] private TextMeshProUGUI resultKicker;
    [SerializeField] private TextMeshProUGUI resultTitle;
    [SerializeField] private TextMeshProUGUI resultDescription;
    [SerializeField] private TextMeshProUGUI resultRestart;


    private int sceneIndex;
    private bool hasNextStage;
    private bool isLoading = false;


    private void Awake()
    {
        if (goalTrigger == null || stageLabel == null || resultKicker == null || 
            resultTitle == null || resultDescription == null || resultRestart == null)
        {
            Debug.LogError("GameSceneControllerの参照が不足しています。", this);

            enabled = false;
            return;
        }


        sceneIndex = gameObject.scene.buildIndex;

        int stageCount = SceneManager.sceneCountInBuildSettings;

        if (sceneIndex < 0 || sceneIndex >= stageCount)
        {
            Debug.LogError("現在のシーンがビルド対象に登録されていません。", this);

            enabled = false;
            return;
        }


        hasNextStage = sceneIndex + 1 < stageCount;

        int stageNumber = sceneIndex + 1;


        stageLabel.text = $"STAGE {stageNumber}/{stageCount} | EQUIPMENT";


        if (hasNextStage)
        {
            resultKicker.text = $"STAGE {stageNumber}/{stageCount}";
            resultTitle.text = "STAGE CLEAR!";
            resultDescription.text = "PROCEED TO THE NEXT AREA";
            resultRestart.text = "N : NEXT STAGE       R : RESTART";
        }
        else
        {
            resultKicker.text = "EXTRACTION SUCCESSFUL";
            resultTitle.text = "GAME CLEAR!";
            resultDescription.text = "YOU ESCAPED THE FACILITY";
            resultRestart.text = "PRESS R TO RESTART";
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

        //Rキーが押されたら現在のステージを再読み込み
        if (keyboard.rKey.wasPressedThisFrame)
        {
            LoadStage(sceneIndex);
            return;
        }


        if (keyboard.nKey.wasPressedThisFrame && goalTrigger.IsCleared && hasNextStage)
        {
            LoadStage(sceneIndex + 1);
        }
    }

    private void LoadStage(int targetSceneIndex)
    {
        isLoading = true;

        //指定したステージでシーンを置き換える
        SceneManager.LoadScene(targetSceneIndex, LoadSceneMode.Single);
    }
}
