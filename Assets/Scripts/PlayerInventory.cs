using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Runtime Debug")]
    [SerializeField] private bool hasKey = false;
    [SerializeField] private bool hasJammer = false;

    //読み取り用
    public bool HasKey => hasKey;
    public bool HasJammer => hasJammer;


    private void Awake()
    {
        hasKey = false;
        hasJammer = false;
    }


    //鍵の取得を試みる
    public bool TryAcquireKey()
    {
        if (hasKey)
        {
            return false;
        }

        //鍵を所持状態にする
        hasKey = true;

        Debug.Log("鍵を取得しました。");

        GameSoundEffects.Play(GameSoundType.ItemPickup);

        return true;
    }

    public bool TryAcquireJammer()
    {
        if (hasJammer)
        {
            return false;
        }


        hasJammer = true;

        Debug.Log("監視妨害装置を取得しました。");

        GameSoundEffects.Play(GameSoundType.ItemPickup);

        return true;
    }

    public bool TryConsumeJammer()
    {
        if (!hasJammer)
        {
            return false;
        }


        hasJammer = false;

        return true;
    }
}
