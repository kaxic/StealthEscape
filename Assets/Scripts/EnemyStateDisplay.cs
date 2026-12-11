using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class EnemyStateDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyAI enemyAI;

    private TextMeshProUGUI stateText;

    private string displayedStateName;


    private void Awake()
    {
        stateText = GetComponent<TextMeshProUGUI>();

        if (enemyAI == null)
        {
            Debug.LogError("EnemyStateDisplayにEnemyAIが設定されていません。", this);

            enabled = false;
            return;
        }
    }

    private void LateUpdate()
    {
        if(enemyAI == null)
        {
            return;
        }

        //現在の状態を取得
        string stateName = enemyAI.CurrentStateName;

        //状態が変わった時だけ文字を更新
        if(displayedStateName != stateName )
        {
            //表示用文字列
            stateText.text = "STATE : " + stateName.ToUpperInvariant();
            displayedStateName = stateName;
        }
    }
}
