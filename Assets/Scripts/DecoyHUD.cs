using UnityEngine;
using TMPro;

public class DecoyHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerDecoyThrower playerDecoyThrower;


    [Header("UI")]
    [SerializeField] private TextMeshProUGUI decoyCountText;
    [SerializeField] private TextMeshProUGUI decoyThrowHintText;


    private void Awake()
    {
        if (playerMovement == null || playerDecoyThrower == null || 
            decoyCountText == null || decoyThrowHintText == null)
        {
            Debug.LogError("DecoyHUDの参照が不足しています。");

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
        string countMessage = $"DECOY: {remaining}";

        if (decoyCountText.text != countMessage)
        {
            decoyCountText.text = countMessage;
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
