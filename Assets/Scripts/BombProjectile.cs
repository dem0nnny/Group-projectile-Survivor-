using UnityEngine;
using System.Collections;
using System;

public class CircleProjectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab; // Blinking projectile prefab
    public GameObject explosionPrefab; // Explosion prefab to replace blinking projectile
    public float duration = 2f; // Total duration of blinking
    public float blinkInterval = 0.2f; // Time between each blink

    private float elapsedTime;
    private SpriteRenderer spriteRenderer;
    private Transform objTransform;
    private GameObject currentProjectile; // Stores the active projectile
    private Vector2 currentPos;

    void Update()
    {
        // Check if the X key is pressed
        if (Input.GetKeyDown(KeyCode.Z))
        {
            SpawnProjectile();
        }
    }

    public void SpawnProjectile(float x = 1000, float y = 1000, float z = 1000 )
    {
        // Destroy the previous projectile if it exists
        /*
        if (currentProjectile != null)
        {
            Destroy(currentProjectile);
        }*/

        if (projectilePrefab != null)
        {
            float randomScale = z;
            if (z == 1000)
            {
                 randomScale = UnityEngine.Random.Range(5f, 20f); // Define randomScale here
            }
            else
            {
                 randomScale = z;
            }
            if (x == 1000 && y == 1000)
            {
                Debug.Log("No Position Entered, Random Position");
                float randomX = UnityEngine.Random.Range(-12f + randomScale/2f, 12f - randomScale/2f);
                float randomY = UnityEngine.Random.Range(-6.5f + randomScale/3f, 5.3f - randomScale/3f);
                
                currentPos = new Vector2(randomX, randomY);
                Debug.Log(currentPos);
            }
            else
            {
                currentPos = new Vector2(x, y);
                Debug.Log(currentPos);
            }


            //Vector2 randomPosition = currentPos;
            Debug.Log("Position started with scale: " + currentPos);

            // Instantiate the blinking projectile
            currentProjectile = Instantiate(projectilePrefab, currentPos, Quaternion.identity);

            // Apply random scale
            currentProjectile.transform.localScale = new Vector3(randomScale, randomScale, 1f);

            // Start blinking coroutine on the new projectile
            CircleProjectile projectileScript = currentProjectile.GetComponent<CircleProjectile>();
            if (projectileScript != null)
            {
                projectileScript.StartBlinking(randomScale);
            }
            else
            {
                Debug.LogError("Spawned projectile does not have a CircleProjectile script!");
            }
        }
    }


    public void StartBlinking(float scale)
    {
        // Find SpriteRenderer in the object or its children
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // Check if the object has a SpriteRenderer
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer is missing on this object: " + gameObject.name);
            return;
        }

        objTransform = transform;
        elapsedTime = 0f; // Reset elapsed time
        StartCoroutine(BlinkAndChangeObject(scale));
    }

    IEnumerator BlinkAndChangeObject(float randomScale)
    {
        Debug.Log("Blinking started with scale: " + randomScale);

        while (elapsedTime < duration)
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.enabled = !spriteRenderer.enabled; // Toggle visibility
                objTransform.localScale = new Vector3(randomScale, randomScale, 1f);
                yield return new WaitForSeconds(blinkInterval);
            }

            elapsedTime += blinkInterval;
        }

        Debug.Log("Blinking finished, replacing with explosion...");

        // Replace with explosion object
        if (explosionPrefab != null)
        {
            // Instantiate the explosion at the same position
            GameObject explosion = Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            soundFunction.Instance.PlaySound(6, 0.2f);
            // Match the scale of the blinking projectile
             explosion.transform.localScale = transform.localScale;

            // Destroy the explosion after 0.5 seconds
            Destroy(explosion, 0.5f);
        }

        yield return new WaitForSeconds(0f);

        Debug.Log("Destroying blinking projectile...");
        Destroy(gameObject);
        
        Destroy(gameObject);
    }
}
