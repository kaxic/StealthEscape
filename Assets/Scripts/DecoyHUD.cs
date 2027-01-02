using UnityEngine;
using TMPro;

public class DecoyHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;
    [SerializeField, HideInInspector] private PlayerDecoyThrower playerDecoyThrower;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI decoyCountText;
    [SerializeField] private TextMeshProUGUI decoyThrowHintText;

    private int? displayedRemaining;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
            playerDecoyThrower = stage.DecoyThrower;
        }

        if (playerMovement == null || playerDecoyThrower == null ||
            decoyCountText == null || decoyThrowHintText == null)
        {
            Debug.LogError("DecoyHUDの参照が不足しています。", this);

            enabled = false;
            return;
        }

        decoyThrowHintText.text = "G: THROW";
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            SetTextVisible(decoyCountText, false);
            SetTextVisible(decoyThrowHintText, false);

            return;
        }

        int remaining = playerDecoyThrower.RemainingDecoys;

        if (displayedRemaining != remaining)
        {
            decoyCountText.text = $"DECOY: {remaining}";
            displayedRemaining = remaining;
        }

        SetTextVisible(decoyCountText, true);

        bool canThrow = remaining > 0;
        SetTextVisible(decoyThrowHintText, canThrow);
    }

    private void SetTextVisible(TextMeshProUGUI targetText, bool visible)
    {
        if (targetText.gameObject.activeSelf != visible)
        {
            targetText.gameObject.SetActive(visible);
        }
    }
}
