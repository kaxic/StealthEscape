using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [Header("Runtime Debug")]
    [SerializeField] private bool hasKey = false;

    //読み取り用
    public bool HasKey => hasKey;


    private void Awake()
    {
        hasKey = false;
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

        Debug.Log("KEY ACQUIRED!");

        return true;
    }
}
