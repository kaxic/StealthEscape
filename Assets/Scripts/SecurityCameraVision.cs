using UnityEngine;

[DefaultExecutionOrder(10)]
public class SecurityCameraVision : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Vision")]
    [SerializeField, Min(0f)] private float viewDistance = 8f;
    [SerializeField, Range(0f, 180f)] private float viewAngle = 60f;
    [SerializeField] private LayerMask obstacleMask;
    [SerializeField, Range(0f, 0.4f)] private float targetTopInset = 0.15f;

    public bool IsDetecting { get; private set; }

    private CharacterController playerController;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
        }

        if (playerMovement == null)
        {
            Debug.LogError("Playerが設定されていません。", this);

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
    }

    private void Update()
    {
        //一時停止中はゲーム処理を行わない
        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        if (!playerMovement.enabled)
        {
            IsDetecting = false;
            return;
        }

        bool wasDetected = IsDetecting;
        IsDetecting = IsPlayerInSight();

        if (IsDetecting && !wasDetected)
        {
            Debug.Log("プレイヤーが監視カメラの視界に入りました。");
        }
    }

    private void OnDisable()
    {
        IsDetecting = false;
    }

    private bool IsPlayerInSight()
    {
        Vector3 cameraPosition = transform.position;

        Bounds playerBounds = playerController.bounds;

        Vector3 playerTarget = playerBounds.center;
        playerTarget.y = playerBounds.max.y - targetTopInset;

        Vector3 toPlayer = playerTarget - cameraPosition;

        if (toPlayer.sqrMagnitude > viewDistance * viewDistance)
        {
            return false;
        }

        float angle = Vector3.Angle(transform.forward, toPlayer);
        if (angle > viewAngle / 2f)
        {
            return false;
        }

        bool isBlocked = Physics.Linecast(cameraPosition,
            playerTarget, obstacleMask, QueryTriggerInteraction.Ignore);

        return !isBlocked;
    }
}
