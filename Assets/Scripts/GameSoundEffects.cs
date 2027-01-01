using UnityEngine;


public enum GameSoundType
{
    ItemPickup,
    DoorUnlock,
    JammerUse,
    Alert,
    StageClear,
    GameOver
}


[RequireComponent(typeof(AudioSource))]
public class GameSoundEffects : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip itemPickupClip;
    [SerializeField] private AudioClip doorUnlockClip;
    [SerializeField] private AudioClip jammerUseClip;
    [SerializeField] private AudioClip alertClip;
    [SerializeField] private AudioClip stageClearClip;
    [SerializeField] private AudioClip gameOverClip;


    private static GameSoundEffects instance;


    private AudioSource audioSource;
    private double nextAlertDspTime;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (itemPickupClip == null || doorUnlockClip == null || jammerUseClip == null || 
            alertClip == null || stageClearClip == null || gameOverClip == null)
        {
            Debug.LogError("効果音の音源が不足しています。", this);

            enabled = false;
            return;
        }
    }

    private void OnEnable()
    {
        if (instance != null && instance != this)
        {
            Debug.LogError("GameSoundEffectsが重複しています。", this);

            enabled = false;
            return;
        }

        instance = this;
    }

    private void OnDisable()
    {
        if (instance == this)
        {
            instance = null;
        }
    }


    public static void Play(GameSoundType soundType)
    {
        if (instance == null || PauseMenu.BlocksGameplay)
        {
            return;
        }

        instance.PlaySound(soundType);
    }

    private void PlaySound(GameSoundType soundType)
    {
        AudioClip clip;

        switch (soundType)
        {
            case GameSoundType.ItemPickup:
                clip = itemPickupClip;
                break;
            case GameSoundType.DoorUnlock:
                clip = doorUnlockClip;
                break;
            case GameSoundType.JammerUse:
                clip = jammerUseClip;
                break;
            case GameSoundType.Alert:
                //警報の再生中に再検知しても同じ音を重ねない
                double now = AudioSettings.dspTime;
                if (now < nextAlertDspTime)
                {
                    return;
                }

                clip = alertClip;
                nextAlertDspTime = now + clip.length;
                break;
            case GameSoundType.StageClear:
                clip = stageClearClip;
                break;
            case GameSoundType.GameOver:
                clip = gameOverClip;
                break;

            default:
                return;
        }

        audioSource.PlayOneShot(clip);
    }
}
