using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(EnemyAI))]
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyVisualPresenter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private Animator characterAnimator;


    [Header("Animation Settings")]
    [SerializeField, Min(0f)] private float speedDampTime = 0.1f;


    private EnemyAI enemyAI;
    private NavMeshAgent agent;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");


    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();
        agent = GetComponent<NavMeshAgent>();

        if (playerMovement == null || characterAnimator == null)
        {
            Debug.LogError("EnemyVisualPresenter: 参照が不足しています。", this);

            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            characterAnimator.speed = 0f;
            return;
        }


        characterAnimator.speed = 1f;

        float actualSpeed = 0f;
        float targetSpeed = 0f;

        if (agent.enabled && agent.isOnNavMesh)
        {
            Vector3 velocity = agent.velocity;
            velocity.y = 0f;

            actualSpeed = velocity.magnitude;
            targetSpeed = agent.speed;
        }


        float movementRate = 0f;

        if (targetSpeed > 0.01f)
        {
            movementRate = Mathf.Clamp01(actualSpeed / targetSpeed);
        }


        float animatorSpeed = enemyAI.IsChasing ? movementRate : movementRate * 0.5f;

        characterAnimator.SetFloat(SpeedHash, animatorSpeed, speedDampTime, Time.deltaTime);
    }
}
