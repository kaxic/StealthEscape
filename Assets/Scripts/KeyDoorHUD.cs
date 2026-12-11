using UnityEngine;
using TMPro;

public class KeyDoorHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private LockedDoor lockedDoor;


    [Header("UI")]
    [SerializeField] private TextMeshProUGUI keyStatusText;
    [SerializeField] private TextMeshProUGUI doorHintText;


    private void Awake()
    {
        if(playerMovement==null||playerInventory==null||lockedDoor==null
            || keyStatusText == null || doorHintText == null)
        {
            Debug.LogError("KeyDoorHUDの参照が不足しています。", this);

            enabled = false;
            return;
        }

        SetTextVisible(doorHintText, false);
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            SetTextVisible(keyStatusText, false);
            SetTextVisible(doorHintText, false);

            return;
        }

        SetTextVisible(keyStatusText, true);


        string keyMessage = playerInventory.HasKey ? "KEY: ACQUIRED" : "KEY: NONE";
        if (keyStatusText.text != keyMessage) 
        {
            keyStatusText.text = keyMessage;
        }
        keyStatusText.color = playerInventory.HasKey ? Color.green : Color.white;


        string doorMessage = null;
        if (lockedDoor.IsOpen)
        {
            doorMessage = "DOOR UNLOCKED";
        }
        else if (lockedDoor.IsPlayerInRange)
        {
            doorMessage = playerInventory.HasKey ? "PRESS E TO UNLOCK" : "KEY REQUIRED";
        }

        bool showHint = doorMessage != null;

        if (showHint && doorHintText.text != doorMessage)
        {
            doorHintText.text = doorMessage;
        }

        doorHintText.color = lockedDoor.IsOpen ? Color.green : Color.yellow;

        SetTextVisible(doorHintText, showHint);
    }


    private void SetTextVisible(TextMeshProUGUI targetText, bool visible)
    {
        if (targetText.gameObject.activeSelf != visible)
        {
            targetText.gameObject.SetActive(visible);
        }
    }
}
