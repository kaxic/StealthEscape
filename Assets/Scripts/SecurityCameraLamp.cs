using UnityEngine;

[RequireComponent(typeof(SecurityCameraAwareness))]
[RequireComponent(typeof(SecurityCameraShutdown))]
[DefaultExecutionOrder(100)]
public class SecurityCameraLamp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer lensRenderer;
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Materials")]
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material suspiciousMaterial;
    [SerializeField] private Material detectedMaterial;
    [SerializeField] private Material offlineMaterial;

    private SecurityCameraAwareness cameraAwareness;
    private SecurityCameraShutdown cameraShutdown;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
        }

        cameraAwareness = GetComponent<SecurityCameraAwareness>();
        cameraShutdown = GetComponent<SecurityCameraShutdown>();

        if (lensRenderer == null || playerMovement == null ||
            normalMaterial == null || suspiciousMaterial == null || detectedMaterial == null ||
            offlineMaterial == null)
        {
            Debug.LogError("監視カメラのランプの参照が不足しています。", this);

            enabled = false;
            return;
        }

        lensRenderer.sharedMaterial = normalMaterial;
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            return;
        }

        Material nextMaterial = GetStatusMaterial();
        if (lensRenderer.sharedMaterial != nextMaterial)
        {
            lensRenderer.sharedMaterial = nextMaterial;
        }
    }

    private Material GetStatusMaterial()
    {
        if (cameraShutdown.IsShutdown)
        {
            return offlineMaterial;
        }
        if (!cameraAwareness.isActiveAndEnabled)
        {
            return normalMaterial;
        }

        if (cameraAwareness.IsAtMaximum)
        {
            return detectedMaterial;
        }

        if (cameraAwareness.CurrentAwareness > 0.01f)
        {
            return suspiciousMaterial;
        }

        return normalMaterial;
    }
}
