using UnityEngine;

[RequireComponent(typeof(SecurityCameraVision))]
[DefaultExecutionOrder(0)]
public class SecurityCameraAwareness : MonoBehaviour
{
    public const float MaxAwareness = EnemyAwareness.MaxAwareness;

    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;
    [SerializeField, HideInInspector] private EnemyAI[] enemies;

    [Header("Awareness")]
    [SerializeField, Min(0f)] private float increasePerSecond = 66.67f;
    [SerializeField, Min(0f)] private float crouchIncreasePerSecond = 33.33f;
    [SerializeField, Min(0f)] private float decreasePerSecond = 50f;

    [Header("Runtime Debug")]
    [SerializeField, Range(0f, MaxAwareness)] private float awareness = 0f;

    private SecurityCameraVision cameraVision;
    private CharacterController playerController;

    public float CurrentAwareness => awareness;
    public bool IsAtMaximum => awareness >= MaxAwareness;

    private bool hasReported = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
            enemies = stage.Enemies;
        }

        cameraVision = GetComponent<SecurityCameraVision>();

        if (playerMovement == null || enemies == null || enemies.Length == 0)
        {
            Debug.LogError("SecurityCameraAwarenessの参照が不足しています。", this);

            enabled = false;
            return;
        }

        playerController = playerMovement.GetComponent<CharacterController>();

        if (playerController == null)
        {
            Debug.LogError("PlayerにCharacterControllerがありません。", this);

            enabled = false;
            return;
        }

        foreach (EnemyAI enemy in enemies)
        {
            if (enemy == null)
            {
                Debug.LogError("Enemyが設定されていません。", this);

                enabled = false;
                return;
            }
        }

        awareness = 0f;
        hasReported = false;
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

        bool canSeePlayer = cameraVision.isActiveAndEnabled && cameraVision.IsDetecting;
        float targetAwareness = canSeePlayer ? MaxAwareness : 0f;

        float changeSpeed;
        if (canSeePlayer)
        {
            changeSpeed = playerMovement.IsCrouching ? crouchIncreasePerSecond : increasePerSecond;
        }
        else
        {
            changeSpeed = decreasePerSecond;
        }

        awareness = Mathf.MoveTowards(awareness, targetAwareness, changeSpeed * Time.deltaTime);

        if (canSeePlayer && IsAtMaximum && !hasReported)
        {
            hasReported = true;
            ReportDetection();
        }

        if (awareness <= 0f)
        {
            hasReported = false;
        }
    }

    private void ReportDetection()
    {
        Vector3 playerPosition = playerMovement.transform.position;
        playerPosition.y = playerController.bounds.min.y;

        foreach (EnemyAI enemy in enemies)
        {
            enemy.ReportCameraDetection(playerPosition);
        }

        Debug.Log("監視カメラが敵に発見位置を通知しました。");
    }
}
