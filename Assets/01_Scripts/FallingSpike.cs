using UnityEngine;

public class FallingSpike : MonoBehaviour
{
    public float delay = 0.2f;
    public LayerMask playerLayer;
    public float rayDistance = 1f;
    private Rigidbody2D rb;
    private bool triggered = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.isKinematic = true;
    }

    void Update()
    {
        if (!triggered)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, playerLayer);
            if (hit.collider != null && hit.collider.CompareTag("Player"))
            {
                triggered = true;
                Invoke("Drop", delay);
            }
        }
    }

    void Drop()
    {
        rb.isKinematic = false;
    }
}