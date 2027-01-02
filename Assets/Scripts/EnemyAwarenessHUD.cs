using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DefaultExecutionOrder(100)]
public class EnemyAwarenessHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private EnemyAI[] enemies;
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;
    [SerializeField, HideInInspector] private SecurityCameraAwareness cameraAwareness;

    [Header("UI")]
    [SerializeField] private GameObject awarenessGauge;
    [SerializeField] private Image awarenessFill;
    [SerializeField] private TextMeshProUGUI warningText;

    private EnemyAwareness[] enemyAwarenessComponents;

    private bool wasDetected = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
            enemies = stage.Enemies;
            cameraAwareness = stage.CameraAwareness;
        }

        if (enemies == null || enemies.Length == 0 || playerMovement == null ||
            cameraAwareness == null || awarenessGauge == null || awarenessFill == null ||
            warningText == null)
        {
            Debug.LogError("EnemyAwarenessHUDの参照が不足しています。", this);

            enabled = false;
            return;
        }

        enemyAwarenessComponents = new EnemyAwareness[enemies.Length];

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null)
            {
                Debug.LogError("Enemyが設定されていません。", this);

                enabled = false;
                return;
            }

            enemyAwarenessComponents[i] = enemies[i].GetComponent<EnemyAwareness>();
        }

        //初期化
        awarenessFill.fillAmount = 0f;
        SetUIVisible(false);
    }

    private void LateUpdate()
    {
        //一時停止中はゲーム処理を行わない
        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        if (!playerMovement.enabled)
        {
            SetUIVisible(false);
            return;
        }

        float displayedAwareness = 0f;
        bool isDetected = false;

        for (int i = 0; i < enemies.Length; i++)
        {
            //追跡中か警戒度MAXなら発見
            if (enemies[i].IsChasing || enemyAwarenessComponents[i].IsAtMaximum)
            {
                isDetected = true;
                displayedAwareness = EnemyAwareness.MaxAwareness;
                break;
            }

            displayedAwareness = Mathf.Max(displayedAwareness, enemyAwarenessComponents[i].CurrentAwareness);
        }

        if (cameraAwareness.isActiveAndEnabled)
        {
            displayedAwareness = Mathf.Max(displayedAwareness, cameraAwareness.CurrentAwareness);
            isDetected = isDetected || cameraAwareness.IsAtMaximum;
        }

        if (isDetected && !wasDetected)
        {
            GameSoundEffects.Play(GameSoundType.Alert);
        }
        wasDetected = isDetected;

        //警戒度をゲージに反映
        awarenessFill.fillAmount = Mathf.Clamp01(displayedAwareness / EnemyAwareness.MaxAwareness);

        //表示上の警戒度がしきい値以下ならUIを隠す
        bool showWarning = displayedAwareness > 0.01f;

        SetUIVisible(showWarning);

        if (!showWarning)
        {
            return;
        }

        //発見状態に応じて文字変更
        string message = isDetected ? "! DETECTED !" : "SUSPICIOUS";

        if (warningText.text != message)
        {
            warningText.text = message;
        }

        //警戒中は黄色、発見したら赤
        Color warningColor = isDetected ? Color.red : Color.yellow;

        warningText.color = warningColor;
        awarenessFill.color = warningColor;
    }

    //ゲージと警戒文字をまとめて切り替える
    private void SetUIVisible(bool visible)
    {
        if (awarenessGauge.activeSelf != visible)
        {
            awarenessGauge.SetActive(visible);
        }

        if (warningText.gameObject.activeSelf != visible)
        {
            warningText.gameObject.SetActive(visible);
        }
    }
}
