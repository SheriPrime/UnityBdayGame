using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class movementBunny : MonoBehaviour
{
    public float jumpForce;
    public float moveSpeed;
    public bool isGrounded;
    public float bounceForce = 3f;
    private Rigidbody2D rb;
    private Animator animator;
    private float horizontalInput;
    private bool jumpRequested;
    private Vector3 initialScale;
    private readonly List<ContactPoint2D> contacts = new List<ContactPoint2D>();
    private float ignoreGroundUntil;
    void Awake() { animator = GetComponent<Animator>(); rb = GetComponent<Rigidbody2D>(); initialScale = transform.localScale; }
    void Update()
    {
        horizontalInput = GameplayState.WorldInputBlocked ? 0 : Input.GetAxisRaw("Horizontal");
        if (!GameplayState.WorldInputBlocked && Input.GetButtonDown("Jump")) jumpRequested = true;
        animator.SetBool("isRunning", horizontalInput != 0);
        animator.SetBool("isJumping", !isGrounded);
        if (horizontalInput != 0) transform.localScale = new Vector3(-Mathf.Sign(horizontalInput) * Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
    }
    void FixedUpdate()
    {
        rb.GetContacts(contacts);
        isGrounded = false;
        if (Time.time >= ignoreGroundUntil)
            foreach (var contact in contacts)
                if (contact.normal.y > 0.5f) { isGrounded = true; break; }
        rb.linearVelocity = new Vector2(GameplayState.WorldInputBlocked ? 0 : horizontalInput * moveSpeed, rb.linearVelocity.y);
        if (jumpRequested && isGrounded && !GameplayState.WorldInputBlocked)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false; ignoreGroundUntil = Time.time + 0.1f;
        }
        jumpRequested = false;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy") && rb.linearVelocity.y < 0 && other.TryGetComponent<Collider2D>(out var hit) && transform.position.y > hit.bounds.center.y)
        {
            var enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null) { enemy.Die(); rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce); ignoreGroundUntil = Time.time + 0.1f; }
        }
        if (other.CompareTag("coin") && other.gameObject.activeInHierarchy)
        {
            GameSession.AddCoins(1); other.gameObject.SetActive(false); Destroy(other.gameObject);
        }
    }
}
