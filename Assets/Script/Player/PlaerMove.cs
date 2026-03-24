using UnityEngine;

public class PlaerMove : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Vector2 moveInput;
    

    private void Update()
    {
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput.normalized * speed;
    }

    public void SetSpeed(float speed)
    {
        this.speed += speed;
    }
}
