using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(200)]
public class GameHUDPresentation : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private PlayerMovement playerMovement;

    [Header("Background Panels")]
    [SerializeField] private GameObject equipmentPanel;
    [SerializeField] private GameObject alertPanel;
    [SerializeField] private GameObject doorHintPanel;
    [SerializeField] private GameObject debugPanel;

    [Header("Existing UI")]
    [SerializeField] private GameObject awarenessGauge;
    [SerializeField] private GameObject doorHintText;
    [SerializeField] private GameObject enemyStateText;

    [Header("Development")]
    [SerializeField] private bool showDebugState = false;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            playerMovement = stage.Player;
        }

        if (playerMovement == null || equipmentPanel == null || alertPanel == null ||
            doorHintPanel == null || debugPanel == null || awarenessGauge == null ||
            doorHintText == null || enemyStateText == null)
        {
            Debug.LogError("GameHUDPresentationの参照が不足しています。", this);

            enabled = false;
            return;
        }

        SetVisible(alertPanel, false);
        SetVisible(doorHintPanel, false);

        SetVisible(debugPanel, showDebugState);
        SetVisible(enemyStateText, showDebugState);
    }

    private void LateUpdate()
    {
        //一時停止中はゲーム処理を行わない
        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        bool isPlaying = playerMovement.enabled;
        Keyboard keyboard = Keyboard.current;

        if (isPlaying && keyboard != null && keyboard.f3Key.wasPressedThisFrame)
        {
            showDebugState = !showDebugState;
        }

        SetVisible(equipmentPanel, isPlaying);

        bool showAlert = isPlaying && awarenessGauge.activeSelf;
        SetVisible(alertPanel, showAlert);

        bool showDoorHint = isPlaying && doorHintText.activeSelf;
        SetVisible(doorHintPanel, showDoorHint);

        bool showDebug = isPlaying && showDebugState;
        SetVisible(debugPanel, showDebug);
        SetVisible(enemyStateText, showDebug);
    }

    private void SetVisible(GameObject target, bool visible)
    {
        if (target.activeSelf != visible)
        {
            target.SetActive(visible);
        }
    }
}
