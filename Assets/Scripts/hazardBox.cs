using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class hazardBox : MonoBehaviour
{ 
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player damaged");
            levelManager.Instance.Damage();
        }
    }
}
