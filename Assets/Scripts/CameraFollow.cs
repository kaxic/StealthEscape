using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    [SerializeField] private Vector3 offset = new Vector3(0f, 12f, -9f);


    private void Awake()
    {
        if (target == null)
        {
            Debug.LogError("CameraFollowに追従対象が設定されていません。", this);

            enabled = false;
            return;
        }
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        //プレイヤーから一定距離離れた位置に移動
        transform.position = target.position + offset;

        //プレイヤーの方向を向く
        transform.LookAt(target);
    }
}
