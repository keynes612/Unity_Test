using UnityEngine;
using UnityEngine.InputSystem;

// 3D가 아닌 Rigidbody2D가 자동으로 함께 추가되도록 강제합니다.
[RequireComponent(typeof(Rigidbody2D))]
public class SimplePlayer2D : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    // 1. 2D 전용 컴포넌트 변수로 변경
    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpAction;

    void Start()
    {
        // 2. GetComponent도 2D용으로 호출
        rb = GetComponent<Rigidbody2D>();

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
    }

    void Update()
    {
        // 키보드 입력(WASD)을 Vector2(X, Y) 데이터로 읽습니다.
        Vector2 input = moveAction.ReadValue<Vector2>();

        // 3. 2D 물리 속도 제어: Z축을 제외하고 X축 이동과 Y축 점프/중력 속도만 지정합니다.
        rb.linearVelocity = new Vector2(input.x * speed, rb.linearVelocity.y);

        // 점프 키(Space)를 누른 순간이 감지되면 2D 위쪽 방향(Vector2.up)으로 힘을 가합니다.
        if (jumpAction.WasPressedThisFrame())
        {
            // 4. 2D는 ForceMode.Impulse 대신 ForceMode2D.Impulse를 사용합니다.
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}