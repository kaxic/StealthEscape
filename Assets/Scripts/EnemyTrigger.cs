using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class EnemyTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private GameObject gameOverPanel;

    //ゲームオーバーになったかどうかを判定
    private bool isGameOver = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            gameOverPanel = stage.GameOverPanel;
        }

        if (gameOverPanel == null)
        {
            Debug.LogError("GameOverPanelが設定されていません。", this);
            enabled = false;
            return;
        }

        BoxCollider enemyCollider = GetComponent<BoxCollider>();
        Rigidbody enemyBody = GetComponent<Rigidbody>();

        if (!enemyCollider.enabled || !enemyCollider.isTrigger || !enemyBody.isKinematic)
        {
            Debug.LogError("敵には、有効なトリガーとキネマティックなRigidbodyが必要です。", this);

            enabled = false;
            return;
        }

        //ゲーム開始時はゲームオーバーパネルを非表示
        gameOverPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        //無効化されている場合や、すでにゲームオーバーになっている場合は処理しない
        if (!isActiveAndEnabled || isGameOver)
        {
            return;
        }

        //接触したオブジェクトがプレイヤーかどうかを判定
        if (!other.TryGetComponent(out PlayerMovement player) || !player.enabled)
        {
            return;
        }

        //ゲームオーバーにする
        isGameOver = true;

        Debug.Log("プレイヤーが捕まりました。");

        GameSoundEffects.Play(GameSoundType.GameOver);

        //プレイヤーの移動を停止
        player.enabled = false;

        //ゲームオーバー画面を表示
        gameOverPanel.SetActive(true);
    }
}
