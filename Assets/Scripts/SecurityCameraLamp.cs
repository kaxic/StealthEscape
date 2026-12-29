using UnityEngine;

[RequireComponent(typeof(SecurityCameraAwareness))]
[DefaultExecutionOrder(100)]
public class SecurityCameraLamp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer lensRenderer;
    [SerializeField] private PlayerMovement playerMovement;


    [Header("Materials")]
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material suspiciousMaterial;
    [SerializeField] private Material detectedMaterial;


    private SecurityCameraAwareness cameraAwareness;


    private void Awake()
    {
        cameraAwareness = GetComponent<SecurityCameraAwareness>();

        if (lensRenderer == null || playerMovement == null || 
            normalMaterial == null || suspiciousMaterial == null || detectedMaterial == null)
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
