using UnityEngine;

namespace GameTemplate
{
    /// <summary>
    /// PlayerController는 간단한 2D 플레이어 이동을 처리합니다. WASD/화살표 입력을 읽어 Rigidbody2D에 힘을 적용하며,
    /// GameManager의 현재 상태가 Gameplay일 때만 동작합니다. 이 스크립트는 기본 예제이며 게임에 맞게 확장할 수 있습니다.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;        // 이동 속도
        private Rigidbody2D rb;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void FixedUpdate()
        {
            // GameManager가 존재하는지 확인하고, 상태가 Gameplay인지 검사
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Gameplay)
            {
                // 이동 중지
                rb.velocity = Vector2.zero;
                return;
            }

            // 입력 읽기
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");
            Vector2 direction = new Vector2(moveX, moveY).normalized;

            // Rigidbody2D 속도 설정
            rb.velocity = direction * moveSpeed;
        }
    }
}