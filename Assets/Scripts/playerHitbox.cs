using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerHitbox : MonoBehaviour
{
    public playerMovement player;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            levelManager.Instance.Damage();
            //Debug.Log("Player damaged");
        }
        //Debug.Log($"isNotDashing: {!player.isDashing} compareTag: {other.gameObject.CompareTag("Projectile")} ");
        if (other.gameObject.CompareTag("Projectile") && !player.isDashing)
        {
            levelManager.Instance.Damage();
            //Debug.Log("Player damaged");
        }
    }
}
