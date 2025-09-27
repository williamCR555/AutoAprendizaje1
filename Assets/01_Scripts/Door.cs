using UnityEngine;

using UnityEngine.SceneManagement;

using System.Collections;

public class Door : MonoBehaviour

{

    public int requiredKeyID;

    public Collider2D solidCollider;

    public AudioClip OpenDoorSFX;

    public LayerMask playerLayer;

    public float rayDistance = 0.5f;

    void Update()

    {

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.up, rayDistance, playerLayer);

        if (hit.collider != null && hit.collider.CompareTag("Player"))

        {

            PlayerInventory inventory = hit.collider.GetComponent<PlayerInventory>();

            if (inventory != null && inventory.HasKey(requiredKeyID))

            {

                AudioManager.instance.PlayRandomSFX(OpenDoorSFX);

                solidCollider.enabled = false;

                player p = hit.collider.GetComponent<player>();

                p.EnterDoor();

                StartCoroutine(LoadNextLevel());

            }

        }

    }

    private IEnumerator LoadNextLevel()

    {

        yield return new WaitForSeconds(3f);

        Scene currentScene = SceneManager.GetActiveScene();

        if (currentScene.name == "Level1")

            SceneManager.LoadScene("Level2");

        else if (currentScene.name == "Level2")

            SceneManager.LoadScene("Congratulations");

    }

}

