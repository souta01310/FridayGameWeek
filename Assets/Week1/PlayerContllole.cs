using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; // シーン切り替えに必要

[RequireComponent(typeof(Rigidbody))]
public class PlayerContllole : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5.0f;

    [Header("ジャンプ設定")]
    public float jumpForce = 5.0f;

    [Header("落下・ライフ設定")]
    public float fallThresholdY = -10.0f;
    public int maxLives = 3;

    [Header("ゲームオーバー設定")]
    public string gameOverSceneName = "GameOverScene";

    [Header("クリア設定")]
    public string clearTargetTag = "Goal";           //  ゴールオブジェクトに設定するタグ名
    public string clearSceneName = "ClearScene";    //  移動したいクリアシーンの名前

    private Rigidbody rb;
    private Vector2 moveInput;
    private bool jumpRequested;
    private bool isGrounded;

    private Vector3 initialPosition;
    private int currentLives;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 回転を固定
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationY |
                         RigidbodyConstraints.FreezeRotationZ;

        initialPosition = transform.position;
        currentLives = maxLives;
        Debug.Log("ゲーム開始");
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (value.isPressed && isGrounded)
        {
            jumpRequested = true;
        }
    }

    void FixedUpdate()
    {
        Move();

        if (jumpRequested)
        {
            Jump();
        }

        isGrounded = false;
        CheckFall();
    }

    void Move()
    {
        Vector3 movement = new Vector3(moveInput.x, 0f, moveInput.y);
        rb.linearVelocity = new Vector3(movement.x * moveSpeed, rb.linearVelocity.y, movement.z * moveSpeed);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        jumpRequested = false;
    }

    void CheckFall()
    {
        if (transform.position.y < fallThresholdY)
        {
            currentLives--;
            Debug.Log($"残りライフ: {currentLives}");

            if (currentLives > 0)
            {
                ResetPlayerPosition();
            }
            else
            {
                GameOver();
            }
        }
    }

    void ResetPlayerPosition()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = initialPosition;
    }

    void GameOver()
    {
        SceneManager.LoadScene(gameOverSceneName);
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
                break;
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        // 触れたオブジェクトのタグが、インスペクターで指定したタグ（デフォルトは "Goal"）と一致するか
        if (other.CompareTag(clearTargetTag))
        {
            // 指定したクリアシーンに移動
            SceneManager.LoadScene(clearSceneName);
        }
    }
}