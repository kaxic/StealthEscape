using UnityEngine;
using TMPro;

public class JammerHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;
    [SerializeField, HideInInspector] private PlayerInventory playerInventory;
    [SerializeField, HideInInspector] private SecurityCameraShutdown cameraShutdown;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI jammerCountText;
    [SerializeField] private TextMeshProUGUI jammerStatusText;

    private bool? displayedHasJammer;
    private int? displayedRemainingSecond;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
            playerInventory = stage.Inventory;
            cameraShutdown = stage.CameraShutdown;
        }

        if (playerMovement == null || playerInventory == null || cameraShutdown == null ||
            jammerCountText == null || jammerStatusText == null)
        {
            Debug.LogError("JammerHUDの参照が不足しています。", this);

            enabled = false;
            return;
        }
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            SetTextVisible(jammerCountText, false);
            SetTextVisible(jammerStatusText, false);

            return;
        }

        bool hasJammer = playerInventory.HasJammer;

        if (displayedHasJammer != hasJammer)
        {
            jammerCountText.text = hasJammer ? "JAMMER: 1" : "JAMMER: 0";
            displayedHasJammer = hasJammer;
        }

        SetTextVisible(jammerCountText, true);

        int remainingSeconds = cameraShutdown.IsShutdown ?
            Mathf.CeilToInt(cameraShutdown.RemainingTime) : 0;

        if (displayedRemainingSecond != remainingSeconds)
        {
            jammerStatusText.text = remainingSeconds > 0 ? $"CAMERA OFF: {remainingSeconds}s" : "H: USE";
            displayedRemainingSecond = remainingSeconds;
        }

        SetTextVisible(jammerStatusText, hasJammer || remainingSeconds > 0);
    }

    private void SetTextVisible(TextMeshProUGUI targetText, bool visible)
    {
        if (targetText.gameObject.activeSelf != visible)
        {
            targetText.gameObject.SetActive(visible);
        }
    }
}
