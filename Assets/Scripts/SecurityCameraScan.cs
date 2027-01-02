using UnityEngine;

public class SecurityCameraScan : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Scan")]
    [SerializeField, Range(0f, 180f)] private float scanAngle = 45f;
    [SerializeField, Min(0f)] private float scanSpeed = 30f;

    private Quaternion initialRotation;
    private float currentAngle = 0f;
    private bool turningRight = true;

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

        initialRotation = transform.localRotation;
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
            return;
        }

        float targetAngle = turningRight ? scanAngle : -scanAngle;

        currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, scanSpeed * Time.deltaTime);

        transform.localRotation = Quaternion.AngleAxis(currentAngle, Vector3.up) * initialRotation;

        if (Mathf.Approximately(currentAngle, targetAngle))
        {
            turningRight = !turningRight;
        }
    }
}
