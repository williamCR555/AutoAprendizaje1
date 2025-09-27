using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Controller2D))]
public class player : MonoBehaviour
{
    [Header("Movimiento y salto")]
    public float jumpHeight = 4;
    public float timeToJumpApex = .4f;
    float accelerationTimeAirborne = .2f;
    float accelerationTimeGrounded = .1f;
    float moveSpeed = 6;

    float gravity;
    float jumpVelocity;
    Vector3 velocity;
    float velocityXSmoothing;

    [Header("Vida")]
    public int life = 1;
    public GameObject explossion;

    [Header("Sonidos")]
    public AudioClip DeathSFX;
    public AudioClip jumpSFX;

    Controller2D controller;

    void Start()
    {
        controller = GetComponent<Controller2D>();

        gravity = -(2 * jumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        jumpVelocity = Mathf.Abs(gravity) * timeToJumpApex;
        print("Gravity: " + gravity + "  Jump Velocity: " + jumpVelocity);
    }

    void Update()
    {
        if (controller.collisions.above || controller.collisions.below)
        {
            velocity.y = 0;
        }

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        if (Input.GetKeyDown(KeyCode.Space) && controller.collisions.below)
        {
            if (AudioManager.instance != null)
                AudioManager.instance.PlayRandomSFX(jumpSFX);

            velocity.y = jumpVelocity;
        }

        float targetVelocityX = input.x * moveSpeed;
        velocity.x = Mathf.SmoothDamp(
            velocity.x,
            targetVelocityX,
            ref velocityXSmoothing,
            (controller.collisions.below) ? accelerationTimeGrounded : accelerationTimeAirborne
        );

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // =============================
    // 👇 Métodos extras agregados
    // =============================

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
