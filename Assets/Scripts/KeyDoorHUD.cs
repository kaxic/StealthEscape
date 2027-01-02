using UnityEngine;
using TMPro;

public class KeyDoorHUD : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;
    [SerializeField, HideInInspector] private PlayerInventory playerInventory;
    [SerializeField, HideInInspector] private LockedDoor lockedDoor;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI keyStatusText;
    [SerializeField] private TextMeshProUGUI doorHintText;
    [SerializeField] private GameObject objectivePanel;
    [SerializeField] private TextMeshProUGUI objectiveText;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
            playerInventory = stage.Inventory;
            lockedDoor = stage.Door;
        }

        if (playerMovement == null || playerInventory == null || lockedDoor == null ||
            keyStatusText == null || doorHintText == null || objectivePanel == null || objectiveText == null)
        {
            Debug.LogError("KeyDoorHUDの参照が不足しています。", this);

            enabled = false;
            return;
        }

        SetVisible(doorHintText.gameObject, false);
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            SetVisible(keyStatusText.gameObject, false);
            SetVisible(doorHintText.gameObject, false);
            SetVisible(objectivePanel, false);

            return;
        }

        SetVisible(keyStatusText.gameObject, true);
        SetVisible(objectivePanel, true);

        bool hasKey = playerInventory.HasKey;
        bool isDoorOpen = lockedDoor.IsOpen;

        string keyMessage = hasKey ? "KEY: ACQUIRED" : "KEY: NONE";
        if (keyStatusText.text != keyMessage)
        {
            keyStatusText.text = keyMessage;
        }
        keyStatusText.color = hasKey ? Color.green : Color.white;

        string doorMessage = null;
        if (lockedDoor.IsPlayerInRange)
        {
            if (isDoorOpen)
            {
                doorMessage = "DOOR UNLOCKED";
            }
            else
            {
                doorMessage = hasKey ? "PRESS E TO UNLOCK" : "KEY REQUIRED";
            }
        }

        bool showHint = doorMessage != null;
        if (showHint && doorHintText.text != doorMessage)
        {
            doorHintText.text = doorMessage;
        }
        doorHintText.color = isDoorOpen ? Color.green : Color.yellow;

        SetVisible(doorHintText.gameObject, showHint);

        string objectiveMessage;
        if (!hasKey)
        {
            objectiveMessage = "OBJECTIVE: FIND THE KEY";
        }
        else if (!isDoorOpen)
        {
            objectiveMessage = "OBJECTIVE: UNLOCK DOOR (E)";
        }
        else
        {
            objectiveMessage = "OBJECTIVE: CROUCH TO EXIT";
        }

        if (objectiveText.text != objectiveMessage)
        {
            objectiveText.text = objectiveMessage;
        }
    }

    private void SetVisible(GameObject target, bool visible)
    {
        if (target.activeSelf != visible)
        {
            target.SetActive(visible);
        }
    }
}
