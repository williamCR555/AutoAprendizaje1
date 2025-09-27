using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private HashSet<int> keys = new HashSet<int>(); // Guarda IDs de llaves

    public void AddKey(int keyID)
    {
        if (!keys.Contains(keyID))
        {
            keys.Add(keyID);
            Debug.Log("Llave recogida: " + keyID);
        }
    }

    public bool HasKey(int keyID)
    {
        return keys.Contains(keyID);
    }
}
