using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamareScrip : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Player;

    // Update is called once per frame
    void Update()
    {
        if (Player != null)  // solo sigue si existe
        {
            Vector3 pos = transform.position;
            pos.x = Player.transform.position.x;
            transform.position = pos;
        }

    }
}
