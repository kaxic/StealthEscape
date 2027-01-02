using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class GoalTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField, HideInInspector] private GameObject clearPanel;
    [SerializeField, HideInInspector] private LockedDoor lockedDoor;

    private bool isCleared = false;

    public bool IsCleared => isCleared;

    private void Awake()
    {
        if (StageContext.TryGet(this, out StageContext stage))
        {
            clearPanel = stage.ClearPanel;
            lockedDoor = stage.Door;
        }

        if (clearPanel == null || lockedDoor == null)
        {
            Debug.LogError("GoalTriggerの参照が不足しています。", this);

            enabled = false;
            return;
        }

        BoxCollider goalCollider = GetComponent<BoxCollider>();
        Rigidbody goalBody = GetComponent<Rigidbody>();

        if (!goalCollider.enabled || !goalCollider.isTrigger || !goalBody.isKinematic)
        {
            Debug.LogError("Goalには有効なトリガーとキネマティックなRigidbodyが必要です。", this);

            enabled = false;
            return;
        }

        clearPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        //すでにクリア済みの場合は処理を行わない
        if (!isActiveAndEnabled || isCleared)
        {
            return;
        }

        //接触したオブジェクトがプレイヤーかどうかを判定
        if (!other.TryGetComponent(out PlayerMovement player) || !player.enabled)
        {
            return;
        }

        if (!other.TryGetComponent(out PlayerInventory inventory) || !inventory.HasKey)
        {
            Debug.Log("ゴールするには鍵が必要です。");
            return;
        }

        if (!lockedDoor.IsOpen)
        {
            Debug.Log("ゴールするには扉を開ける必要があります。");
            return;
        }

        //クリア処理
        isCleared = true;

        //プレイヤーの移動を停止
        player.enabled = false;
        //クリアパネルを表示
        clearPanel.SetActive(true);

        Debug.Log("ステージをクリアしました。");

        GameSoundEffects.Play(GameSoundType.StageClear);
    }
}
