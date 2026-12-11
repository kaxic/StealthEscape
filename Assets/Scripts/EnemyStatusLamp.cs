using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class EnemyStatusLamp : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer statusLamp;
    [SerializeField] private PlayerMovement playerMovement;


    [Header("Materials")]
    [SerializeField] private Material patrolMaterial;
    [SerializeField] private Material cautionMaterial;
    [SerializeField] private Material chaseMaterial;


    private EnemyAI enemyAI;


    private void Awake()
    {
        enemyAI = GetComponent<EnemyAI>();

        if (statusLamp == null || playerMovement == null || 
            patrolMaterial == null || cautionMaterial == null || chaseMaterial == null)
        {
            Debug.LogError("警告ランプの参照が不足しています。", this);

            enabled = false;
            return;
        }

        statusLamp.sharedMaterial = patrolMaterial;
    }

    private void LateUpdate()
    {
        if (!playerMovement.enabled)
        {
            return;
        }


        Material nextMaterial = GetStatusMaterial();
        if (statusLamp.sharedMaterial != nextMaterial) 
        {
            statusLamp.sharedMaterial = nextMaterial;
        }
    }


    private Material GetStatusMaterial()
    {
        if (enemyAI.IsChasing)
        {
            return chaseMaterial;
        }


        string state = enemyAI.CurrentStateName;

        if (string.Equals(state, "Search", System.StringComparison.OrdinalIgnoreCase) || 
            string.Equals(state, "Investigate", System.StringComparison.OrdinalIgnoreCase))
        {
            return cautionMaterial;
        }


        return patrolMaterial;
    }
}
