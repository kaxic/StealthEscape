using System;
using UnityEngine;

public static class NoiseEventHub
{
    public static event Action<Vector3, float> NoiseEmitted;


    public static void EmitNoise(Vector3 soundPosition,float hearingRadius)
    {
        if (hearingRadius <= 0)
        {
            return;
        }


        NoiseEmitted?.Invoke(soundPosition, hearingRadius);
    }
}
