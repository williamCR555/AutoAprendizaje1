using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [Header("Movimiento y Salto")]
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    public Rigidbody2D rb;

    [Header("Vida")]
    public int life = 1;
    public GameObject explossion;

    [Header("Sonidos")]
    public AudioClip DeathSFX;
    public AudioClip jumpSFX;

    [Header("Gravedad personalizada")]
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    [Header("Ground Check")]
    public Transform groundCheck;      // Punto debajo del jugador
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;      // Asigna en el Inspector la capa "Ground"

    private bool isGrounded;

    void Update()
    {
        Movement();
        Jump();
        BetterJump();
        CheckGround();
        AudioListener.pause = false;
    }

    void Movement()
    {
        float x = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        // Girar sprite
        if (x > 0)
        {
            transform.localScale = new Vector3(4, 4, 5);
        }
        else if (x < 0)
        {
            transform.localScale = new Vector3(-4, 4, 5);
        }
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlayRandomSFX(jumpSFX);

            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }

    void BetterJump()
    {
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(KeyCode.Space))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Dibuja un círculo rojo en la vista de Escena
        Debug.DrawRay(groundCheck.position, Vector2.down * groundCheckRadius, Color.red);
    }

    public void takeDamage()
    {
        life -= 1;
        if (life <= 0)
        {
            Instantiate(explossion, transform.position, transform.rotation);

            if (AudioManager.instance != null)
                AudioManager.instance.PlayRandomSFX(DeathSFX);

            Destroy(gameObject);

            Scene currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.name);
        }
    }

    public void EnterDoor()
    {
        Destroy(gameObject);
    }
}
