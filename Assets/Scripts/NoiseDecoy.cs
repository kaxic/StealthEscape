using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(SphereCollider))]
public class NoiseDecoy : MonoBehaviour
{
    [Header("Impact Detection")]
    [SerializeField] private LayerMask impactLayers;
    [SerializeField, Min(0f)] private float minimumImpactSpeed = 1f;


    [Header("Hearing")]
    [SerializeField, Min(0f)] private float hearingRadius = 8f;


    [Header("Lifetime")]
    [SerializeField, Min(0.1f)] private float maximumLifetime = 12f;
    [SerializeField, Min(0.1f)] private float despawnDelayAfterImpact = 3f;



    private bool hasImpacted = false;
    private float remainingLifetime;
    private AudioSource audioSource;

    public bool HasImpacted => hasImpacted;


    private void Awake()
    {
        hasImpacted = false;

        audioSource = GetComponent<AudioSource>();

        remainingLifetime = maximumLifetime;
    }

    private void Update()
    {
        //一時停止中はゲーム処理を行わない
        if (PauseMenu.BlocksGameplay)
        {
            return;
        }

        remainingLifetime -= Time.deltaTime;

        if (remainingLifetime > 0)
        {
            return;
        }


        Debug.Log("囮が消滅しました。");

        Destroy(gameObject);
        enabled = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasImpacted)
        {
            return;
        }


        int otherLayer = collision.gameObject.layer;
        if ((impactLayers.value & (1 << otherLayer)) == 0)
        {
            return;
        }


        float impactSpeedSqr = collision.relativeVelocity.sqrMagnitude;
        float minimumSpeedSqr = minimumImpactSpeed * minimumImpactSpeed;

        if (impactSpeedSqr < minimumSpeedSqr)
        {
            return;
        }

        if (collision.contactCount == 0)
        {
            return;
        }


        hasImpacted = true;

        Vector3 impactPosition = collision.GetContact(0).point;

        Debug.Log($"囮が衝突しました。衝突対象={collision.gameObject.name} 位置={impactPosition}");


        NoiseEventHub.EmitNoise(impactPosition, hearingRadius);

        Debug.Log($"囮の音を通知しました。聴覚範囲={hearingRadius} 位置={impactPosition}");


        AudioClip clip = audioSource == null ? null : audioSource.clip;

        if (audioSource != null && (clip != null || audioSource.resource != null)) 
        {
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("NoiseDecoyのAudioSourceまたは音源が未設定です。", this);
        }

        float clipDuration = clip != null ? clip.length : 0f;

        remainingLifetime = Mathf.Max(despawnDelayAfterImpact, clipDuration + 0.2f);
    }
}
