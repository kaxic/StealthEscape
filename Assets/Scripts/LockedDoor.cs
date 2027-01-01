using UnityEngine;
using UnityEngine.InputSystem;

public class LockedDoor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerInventory playerInventory;


    [Header("Interaction")]
    [SerializeField, Min(0.1f)] private float interactionDistance = 2f;


    private bool isOpen = false;
    public bool IsOpen => isOpen;

    public bool IsPlayerInRange
    {
        get
        {
            if (playerMovement == null)
            {
                return false;
            }

            Vector3 toPlayer = playerMovement.transform.position - transform.position;
            toPlayer.y = 0f;


            return toPlayer.sqrMagnitude <= interactionDistance * interactionDistance;
        }
    }


    private void Awake()
    {
        if (playerMovement == null || playerInventory == null)
        {
            Debug.LogError("LockedDoorのPlayer参照が不足しています。", this);
            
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

        if (isOpen || !playerMovement.enabled)
        {
            return;
        }


        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.eKey.wasPressedThisFrame) 
        {
            return;
        }


        if (!IsPlayerInRange)
        {
            return;
        }


        if (!playerInventory.HasKey)
        {
            Debug.Log("DOOR LOCKED - NEED KEY");
            return;
        }

        OpenDoor();
    }


    private void OpenDoor()
    {
        isOpen = true;
        Debug.Log("DOOR OPENED!");

        GameSoundEffects.Play(GameSoundType.DoorUnlock);

        gameObject.SetActive(false);
    }
}
