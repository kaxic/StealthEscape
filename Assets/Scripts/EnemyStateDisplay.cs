using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class EnemyStateDisplay : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private EnemyAI[] enemies;

    private TextMeshProUGUI stateText;

    private string[] displayedStates;
    private string[] stateLines;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            enemies = stage.Enemies;
        }

        stateText = GetComponent<TextMeshProUGUI>();

        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogError("Enemyが設定されていません。", this);

            enabled = false;
            return;
        }

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null)
            {
                Debug.LogError("Enemyの参照が不足しています。", this);

                enabled = false;
                return;
            }
        }

        displayedStates = new string[enemies.Length];
        stateLines = new string[enemies.Length];
    }

    private void LateUpdate()
    {
        bool hasChanged = false;

        for (int i = 0; i < enemies.Length; i++)
        {
            string stateName = enemies[i].CurrentStateName;

            if (displayedStates[i] == stateName)
            {
                continue;
            }

            displayedStates[i] = stateName;

            stateLines[i] = enemies[i].gameObject.name + ": " + stateName.ToUpperInvariant();

            hasChanged = true;
        }

        //状態が変わった時だけ文字を更新
        if (hasChanged)
        {
            stateText.text = string.Join("\n", stateLines);
        }
    }
}
