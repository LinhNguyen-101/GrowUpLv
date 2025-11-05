using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
     [Header("Movement Settings")]
    public float moveSpeed = 5f;       // tốc độ di chuyển
    public float jumpForce = 7f;       // lực nhảy

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;    // Prefab viên đạn
    public Transform firePoint;        // Vị trí bắn
    public float bulletSpeed = 10f;    // Tốc độ bay của đạn

    private Rigidbody2D rb;
    private bool isGrounded = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move();
        Jump();
        Shoot();
    }

    void Move()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D hoặc ←/→
        rb.velocity = new Vector2(moveX * moveSpeed, rb.velocity.y);

        // Lật hướng nhân vật theo chiều di chuyển
        if (moveX != 0)
            transform.localScale = new Vector3(Mathf.Sign(moveX), 1, 1);
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isGrounded = false;
        }
    }

    void Shoot()
    {
        if (Input.GetMouseButtonDown(0)) // Chuột trái
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
            rbBullet.velocity = new Vector2(transform.localScale.x * bulletSpeed, 0);
        }
    }

    // Kiểm tra chạm đất
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
