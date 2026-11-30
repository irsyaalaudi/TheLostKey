
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody2D belum dipasang pada Player!");
        }
    }

    private void Update()
    {
        // Membaca input dari keyboard menggunakan New Input System
        movement = Vector2.zero;

        if (Keyboard.current == null) return;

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

        // Menyamakan kecepatan gerakan diagonal
        movement = movement.normalized;
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        // Menggerakkan player
        rb.linearVelocity = movement * moveSpeed;
    }
}
