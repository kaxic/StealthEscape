using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class JammerPickup : MonoBehaviour
{
    private void Awake()
    {
        BoxCollider pickupCollider = GetComponent<BoxCollider>();
        Rigidbody pickupBody = GetComponent<Rigidbody>();
        if (!pickupCollider.enabled || !pickupCollider.isTrigger || !pickupBody.isKinematic)
        {
            Debug.LogError("監視妨害装置には、有効なトリガーとキネマティックなRigidbodyが必要です。", this);

            enabled = false;
            return;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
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

        if (!inventory.TryAcquireJammer())
        {
            return;
        }


        gameObject.SetActive(false);
    }
}
