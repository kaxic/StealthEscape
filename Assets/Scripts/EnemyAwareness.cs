using UnityEngine;

[RequireComponent(typeof(EnemyVision))]
[DefaultExecutionOrder(0)]
public class EnemyAwareness : MonoBehaviour
{
    //警戒度の最大値
    public const float MaxAwareness = 100f;

    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Awareness")]
    [SerializeField, Min(0f)] private float increasePerSecond = 66.67f;
    [SerializeField, Min(0f)] private float crouchIncreasePerSecond = 33.33f;
    [SerializeField, Min(0f)] private float decreasePerSecond = 50f;

    [Header("Runtime Debug")]
    [SerializeField, Range(0f, MaxAwareness)] private float awareness = 0f;

    private EnemyVision enemyVision;

    //他のスクリプトから警戒度を読み取れる
    public float CurrentAwareness => awareness;

    //他のスクリプトから警戒度が最大かを読み取れる
    public bool IsAtMaximum => awareness >= MaxAwareness;

    //前のフレームで最大値だったか記録
    private bool wasAtMaximum = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
        }

        enemyVision = GetComponent<EnemyVision>();

        if (playerMovement == null)
        {
            Debug.LogError("EnemyAwarenessの参照が不足しています。", this);
            enabled = false;
            return;
        }

        //最初は警戒度0
        awareness = 0f;
        wasAtMaximum = false;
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
            return;
        }

        //Playerが見えているか
        bool canSeePlayer = enemyVision.isActiveAndEnabled && enemyVision.IsDetecting;

        //見えているなら100を見えていないなら0を目指す
        float targetAwareness = canSeePlayer ? MaxAwareness : 0f;

        //見えているなら増加見えていないなら減少
        float changeSpeed;

        if (canSeePlayer)
        {
            if (playerMovement.IsCrouching)
            {
                changeSpeed = crouchIncreasePerSecond;
            }
            else
            {
                changeSpeed = increasePerSecond;
            }
        }
        else
        {
            changeSpeed = decreasePerSecond;
        }

        //警戒度を時間で変化
        awareness = Mathf.MoveTowards(awareness, targetAwareness, changeSpeed * Time.deltaTime);

        //警戒度が最大になった瞬間にログを出す
        if (IsAtMaximum && !wasAtMaximum)
        {
            Debug.Log("敵の警戒度が最大になりました。");
        }

        wasAtMaximum = IsAtMaximum;
    }
}
