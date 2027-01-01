using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(CharacterController))]
public class PlayerVisualPresenter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerModelRoot;
    [SerializeField] private Animator characterAnimator;


    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float speedDampTime = 0.1f;


    [Header("Rotation Settings")]
    [SerializeField, Min(0f)] private float rotationSpeed = 720f;


    private PlayerMovement playerMovement;
    private CharacterController characterController;

    private const float MinimumMovementSpeed = 0.05f;


    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int CrouchingHash = Animator.StringToHash("Crouching");


    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
        characterController = GetComponent<CharacterController>();

        if (playerModelRoot == null || characterAnimator == null) 
        {
            Debug.LogError("PlayerVisualPresenter: 参照が不足しています。", this);

            enabled = false;
        }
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
            characterAnimator.speed = 0f;
            return;
        }


        characterAnimator.speed = 1f;

        Vector3 horizontalVelocity = characterController.velocity;
        horizontalVelocity.y = 0f;

        float standingSpeed = Mathf.Max(playerMovement.StandingMoveSpeed, 0.01f);
        float normalizedSpeed = Mathf.Clamp01(horizontalVelocity.magnitude / standingSpeed);

        characterAnimator.SetFloat(SpeedHash, normalizedSpeed, speedDampTime, Time.deltaTime);
        characterAnimator.SetBool(CrouchingHash, playerMovement.IsCrouching);


        if (horizontalVelocity.sqrMagnitude < MinimumMovementSpeed * MinimumMovementSpeed)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(horizontalVelocity.normalized, Vector3.up);

        playerModelRoot.rotation = Quaternion.RotateTowards(playerModelRoot.rotation, 
            targetRotation, rotationSpeed * Time.deltaTime);
    }
}
