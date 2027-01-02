using UnityEngine;

[RequireComponent(typeof(SecurityCameraScan))]
[RequireComponent(typeof(SecurityCameraVision))]
[DefaultExecutionOrder(-20)]
public class SecurityCameraShutdown : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Shutdown")]
    [SerializeField, Min(0.1f)] private float shutdownDuration = 5f;

    [Header("Runtime Debug")]
    [SerializeField] private float remainingTime = 0f;

    private SecurityCameraScan cameraScan;
    private SecurityCameraVision cameraVision;

    public bool IsShutdown => remainingTime > 0f;
    public float RemainingTime => remainingTime;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
        }

        cameraScan = GetComponent<SecurityCameraScan>();
        cameraVision = GetComponent<SecurityCameraVision>();

        if (playerMovement == null)
        {
            Debug.LogError("Playerが設定されていません。", this);

            enabled = false;
            return;
        }

        remainingTime = 0f;
    }

    private void Update()
    {
        //一時停止中はゲーム処理を行わない
        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        if (!playerMovement.enabled || !IsShutdown)
        {
            return;
        }

        remainingTime = Mathf.Max(0f, remainingTime - Time.deltaTime);

        if (!IsShutdown)
        {
            ResumeCamera();
        }
    }

    public bool TryShutdown()
    {
        if (!isActiveAndEnabled || !playerMovement.enabled || IsShutdown)
        {
            return false;
        }

        if (!cameraScan.isActiveAndEnabled || !cameraVision.isActiveAndEnabled)
        {
            return false;
        }

        remainingTime = shutdownDuration;

        cameraScan.enabled = false;
        cameraVision.enabled = false;

        return true;
    }

    private void ResumeCamera()
    {
        cameraScan.enabled = true;
        cameraVision.enabled = true;

        Debug.Log("監視カメラが復帰しました。");
    }
}
