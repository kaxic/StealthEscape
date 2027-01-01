using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent (typeof(CharacterController))]
public class PlayerDecoyThrower : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NoiseDecoy decoyPrefab;


    [Header("Inventory")]
    [SerializeField, Min(0)] private int startingDecoys = 1;


    [Header("Runtime Debug")]
    [SerializeField] int remainingDecoys;

    public int RemainingDecoys => remainingDecoys;


    [Header("Throw Settings")]
    [SerializeField, Min(0.01f)] private float throwImpulse = 1.2f;
    [SerializeField, Range(0f, 1f)] private float upwardBias = 0.45f;
    [SerializeField, Min(0.1f)] private float spawnForwardDistance = 0.9f;
    [SerializeField] private float spawnHeightOffset = 0.15f;


    [Header("Spawn Safety")]
    [SerializeField, Min(0.01f)] private float spawnCheckRadius = 0.18f;
    [SerializeField] private LayerMask blockingLayers;


    private PlayerMovement playerMovement;
    private CharacterController playerController;

    private Vector3 lastMoveDirection;


    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerController = GetComponent<CharacterController>();

        if (decoyPrefab == null)
        {
            Debug.LogError("PlayerDecoyThrowerの参照が不足しています。", this);

            enabled = false;
            return;
        }


        Rigidbody prefabBody = decoyPrefab.GetComponent<Rigidbody>();
        SphereCollider prefabCollider = decoyPrefab.GetComponent<SphereCollider>();

        if (prefabBody == null || prefabBody.isKinematic || 
            prefabCollider == null || prefabCollider.isTrigger)
        {
            Debug.LogError("NoiseDecoy Prefabの物理設定が不正です。", this);

            enabled = false;
            return;
        }


        remainingDecoys = startingDecoys;

        lastMoveDirection = transform.forward;
        lastMoveDirection.y = 0f;

        if (lastMoveDirection.sqrMagnitude < 0.0001f)
        {
            lastMoveDirection = Vector3.forward;
        }


        lastMoveDirection.Normalize();
    }

    private void LateUpdate()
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


        Vector3 horizontalVelocity = playerController.velocity;
        horizontalVelocity.y = 0f;

        if (horizontalVelocity.sqrMagnitude > 0.04f)
        {
            lastMoveDirection = horizontalVelocity.normalized;
        }


        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.gKey.wasPressedThisFrame)
        {
            return;
        }


        if (remainingDecoys <= 0)
        {
            Debug.Log("NO DECOYS LEFT");
            return;
        }

        ThrowDecoy();
    }


    private void ThrowDecoy()
    {
        Vector3 origin = playerController.bounds.center + Vector3.up * spawnHeightOffset;

        Vector3 spawnPosition = origin + lastMoveDirection * spawnForwardDistance;


        bool blockedOnWay = Physics.SphereCast(origin, spawnCheckRadius, lastMoveDirection, out _,
            spawnForwardDistance, blockingLayers, QueryTriggerInteraction.Ignore);
        bool blockedAtSpawn = Physics.CheckSphere(spawnPosition, spawnCheckRadius,
            blockingLayers, QueryTriggerInteraction.Ignore);

        if (blockedOnWay || blockedAtSpawn)
        {
            Debug.Log("DECOY THROW BLOCKED");
            return;
        }


        NoiseDecoy decoyInstance = Instantiate(decoyPrefab, spawnPosition, Quaternion.identity);


        SphereCollider decoyCollider = decoyInstance.GetComponent<SphereCollider>();

        Physics.IgnoreCollision(decoyCollider, playerController, true);


        Rigidbody decoyBody = decoyInstance.GetComponent<Rigidbody>();

        Vector3 launchDirection = (lastMoveDirection + Vector3.up * upwardBias).normalized;

        decoyBody.AddForce(launchDirection * throwImpulse, ForceMode.Impulse);


        remainingDecoys--;

        Debug.Log($"DECOY THROWN! Remaining={remainingDecoys}");
    }
}
