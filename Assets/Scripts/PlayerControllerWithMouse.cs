using UnityEngine;

public class PlayerControllerWithMouse : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator animator;
    private Vector2 targetPosition;
    private Vector2 movement;
    bool isMoving = false;


    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            movement = (targetPosition - rb.position).normalized;
        }
        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", movement.sqrMagnitude);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        if (Vector2.Distance(rb.position, targetPosition) < 0.1f)
        {
            movement = Vector2.zero;
        }
    }
}
