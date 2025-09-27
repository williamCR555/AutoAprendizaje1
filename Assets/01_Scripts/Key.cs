using UnityEngine;

public class Key : MonoBehaviour

{

    public int keyID;

    public LayerMask playerLayer;

    public float rayDistance = 0.5f;

    void Update()

    {

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, rayDistance, playerLayer);

        if (hit.collider != null && hit.collider.CompareTag("Player"))

        {

            PlayerInventory inventory = hit.collider.GetComponent<PlayerInventory>();

            inventory.AddKey(keyID);

            Destroy(gameObject);

        }

    }

}

