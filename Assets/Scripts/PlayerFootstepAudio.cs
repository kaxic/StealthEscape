using UnityEngine;

[RequireComponent(typeof(PlayerFootsteps))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(AudioSource))]
public class PlayerFootstepAudio : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip walkClip;
    [SerializeField] private AudioClip crouchClip;


    [Header("Volume")]
    [SerializeField, Range(0f, 1f)] private float crouchVolumeScale = 0.5f;


    private PlayerFootsteps playerFootsteps;
    private PlayerMovement playerMovement;
    private AudioSource audioSource;


    private void Awake()
    {
        playerFootsteps = GetComponent<PlayerFootsteps>();
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();

        if (walkClip == null || crouchClip == null)
        {
            Debug.LogError("足音の音源が設定されていません。", this);

            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        playerFootsteps.FootstepOccurred += PlayFootstep;
    }

    private void OnDisable()
    {
        playerFootsteps.FootstepOccurred -= PlayFootstep;
    }


    private void PlayFootstep(Vector3 footPosition, float hearingRadius)
    {
        bool isCrouching = playerMovement.IsCrouching;
        AudioClip clip = isCrouching ? crouchClip : walkClip;

        float volumeScale = isCrouching ? crouchVolumeScale : 1f;


        audioSource.PlayOneShot(clip, volumeScale);
    }
}
