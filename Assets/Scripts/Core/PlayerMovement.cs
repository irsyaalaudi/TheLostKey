
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        if (rb == null)
            Debug.LogError("Rigidbody2D belum dipasang pada Player!");

        if (spriteRenderer == null)
            Debug.LogError("SpriteRenderer belum dipasang pada Player!");

        if (animator == null)
            Debug.LogError("Animator belum dipasang pada Player!");
    }

    private void Update()
    {
        movement = Vector2.zero;

        if (Keyboard.current == null)
            return;

        // Atas: W atau Arrow Up
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
            movement.y += 1;

        // Bawah: S atau Arrow Down
        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
            movement.y -= 1;

        // Kiri: A atau Arrow Left
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
            movement.x -= 1;

        // Kanan: D atau Arrow Right
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
            movement.x += 1;

        // Normalisasi agar kecepatan diagonal konsisten
        movement = movement.normalized;

        // Mirror sprite untuk arah kiri dan kanan
        if (spriteRenderer != null)
        {
            if (movement.x > 0)
                spriteRenderer.flipX = false;
            else if (movement.x < 0)
                spriteRenderer.flipX = true;
        }

        // Hubungkan movement dengan Animator
        if (animator != null)
        {
            animator.SetFloat("MoveX", movement.x);
            animator.SetFloat("MoveY", movement.y);
            animator.SetBool("IsMoving", movement != Vector2.zero);
        }
    }

    private void FixedUpdate()
    {
        if (rb == null)
            return;

        // Gerakan Player
        rb.linearVelocity = movement * moveSpeed;
    }
}
