using System;
using UnityEngine;

public class EnemyHearing : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerFootsteps playerFootsteps;

    [Header("Debug")]
    [SerializeField] private bool showDebugLog = true;

    //敵が足音または囮の音を聞いたときに他のスクリプトへ通知する
    public event Action<Vector3> SoundHeard;


    private void OnEnable()
    {
        //Playerの足音イベントを購読
        if(playerFootsteps != null)
        {
            playerFootsteps.FootstepOccurred += OnFootstepOccurred;
        }

        NoiseEventHub.NoiseEmitted += OnNoiseEmitted;
    }

    private void Start()
    {
        if (playerFootsteps == null)
        {
            Debug.LogWarning("EnemyHearingにPlayerFootstepsが設定されていません。", this);
        }
    }

    private void OnDisable()
    {
        if (playerFootsteps != null)
        {
            playerFootsteps.FootstepOccurred -= OnFootstepOccurred;
        }

        NoiseEventHub.NoiseEmitted -= OnNoiseEmitted;
    }


    private void OnFootstepOccurred(Vector3 soundPosition, float hearingRadius)
    {
        TryHearSound(soundPosition, hearingRadius, false);
    }

    private void OnNoiseEmitted(Vector3 soundPosition, float hearingRadius)
    {
        TryHearSound(soundPosition, hearingRadius, true);
    }

    private void TryHearSound(Vector3 soundPosition,float hearingRadius,bool isDecoy)
    {
        if (hearingRadius <= 0f)
        {
            return;
        }


        Vector3 toSound = soundPosition - transform.position;
        toSound.y = 0f;

        float sqrDistance = toSound.sqrMagnitude;
        float sqrRadius = hearingRadius * hearingRadius;

        if(sqrDistance > sqrRadius)
        {
            return;
        }


        if (showDebugLog)
        {
            string soundType = isDecoy ? "DECOY HEARD!" : "FOOTSTEP HEARD!";

            Debug.Log(soundType +
                "Distance = " + toSound.magnitude.ToString("F2") +
                " Range = " + hearingRadius +
                " Position = " + soundPosition);
        }


        SoundHeard?.Invoke(soundPosition);
    }
}
