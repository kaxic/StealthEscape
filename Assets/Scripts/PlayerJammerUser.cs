using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerInventory))]
[DefaultExecutionOrder(-10)]
public class PlayerJammerUser : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SecurityCameraShutdown cameraShutdown;


    private PlayerMovement playerMovement;
    private PlayerInventory playerInventory;


    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerInventory = GetComponent<PlayerInventory>();

        if (cameraShutdown == null)
        {
            Debug.LogError("監視カメラが設定されていません。", this);

            enabled = false;
        }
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


        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.hKey.wasPressedThisFrame)
        {
            return;
        }

        if (!playerInventory.HasJammer)
        {
            Debug.Log("監視妨害装置を所持していません。");
            return;
        }

        if (!cameraShutdown.TryShutdown())
        {
            Debug.Log("監視カメラを停止できません。");
            return;
        }

        playerInventory.TryConsumeJammer();

        Debug.Log("監視妨害装置を使用しました。");

        GameSoundEffects.Play(GameSoundType.JammerUse);
    }
}
