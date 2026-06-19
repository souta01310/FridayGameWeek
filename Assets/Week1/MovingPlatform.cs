using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingPlatform : MonoBehaviour
{
    [Header("移動の設定")]
    public Vector3 moveDirection = Vector3.right; // 動く方向 (Vector3.right は右、Vector3.forward なら奥)
    public float moveDistance = 5.0f;             // 往復する距離
    public float moveSpeed = 2.0f;                // 動くスピード

    private Rigidbody rb;
    private Vector3 startPosition; // スタート位置を記憶

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 移動の基準となる初期位置を記録
        startPosition = transform.position;

        // 【重要】動く床の物理設定
        rb.isKinematic = true; // スクリプトから物理挙動を制御（重力などで落ちないようにする）
        rb.useGravity = false;
    }

    void FixedUpdate()
    {
        // Mathf.PingPong を使って 0 〜 moveDistance の間を往復する値を作る
        float currentDistance = Mathf.PingPong(Time.time * moveSpeed, moveDistance);

        // 新しい移動先の座標を計算
        Vector3 targetPosition = startPosition + (moveDirection.normalized * currentDistance);

        // transform.position ではなく、RigidbodyのMovePositionを使うことで
        // 上に乗っているプレイヤーを綺麗に巻き込んで一緒に運んでくれます
        rb.MovePosition(targetPosition);
    }

    //// 開発画面（Scene表示）で移動ルートを線で視覚化する
    //private void OnDrawGizmos()
    //{
    //    // ゲーム実行中・停止中どちらでもルート線を描画
    //    Vector3 start = Application.isPlaying ? startPosition : transform.position;
    //    Vector3 end = start + (moveDirection.normalized * moveDistance);

    //    Gizmos.color = Color.cyan;
    //    Gizmos.DrawLine(start, end);
    //    Gizmos.DrawWireCube(start, transform.localScale);
    //    Gizmos.DrawWireCube(end, transform.localScale);
    //}
}