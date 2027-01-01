using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class KeyPickup : MonoBehaviour
{
    private void Awake()
    {
        BoxCollider pickupCollider = GetComponent<BoxCollider>();
        Rigidbody pickupBody = GetComponent<Rigidbody>();
        if (!pickupCollider.enabled || !pickupCollider.isTrigger || !pickupBody.isKinematic)
        {
            Debug.LogError("鍵には、有効なトリガーとキネマティックなRigidbodyが必要です。", this);

            enabled = false;
            return;
        }
    }
    //他のコライダーが鍵のコライダーに入った時
    private void OnTriggerEnter(Collider other)
    {
        //接触相手がプレイヤーか確認
        if (!isActiveAndEnabled || !other.TryGetComponent(out PlayerMovement movement))
        {
            return;
        }

        if (!movement.enabled)
        {
            return;
        }

        if (!other.TryGetComponent(out PlayerInventory inventory))
        {
            return;
        }

        //鍵を取得
        bool acquired = inventory.TryAcquireKey();

        //失敗すれば終了
        if (!acquired)
        {
            return;
        }

        //取得した鍵を非表示
        gameObject.SetActive(false);
    }
}
