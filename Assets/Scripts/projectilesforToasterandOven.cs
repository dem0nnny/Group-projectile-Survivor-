using UnityEngine;
using System.Collections;

public class ProjectileLauncher2D : MonoBehaviour
{
    [Header("Starting Buttons")]
    public KeyCode launchButtonforToaster = KeyCode.Space;
    public KeyCode launchOven = KeyCode.X;

    [Header("Bread Settings")]
    public GameObject projectilePrefab;  // Assign a projectile prefab in the Inspector
    public float launchForce = 10f;      // Adjust the launch force

    [Header("Toaster Settings")]
    public GameObject hazardPrefab;      // Assign a hazard image prefab (UI or 2D Sprite)
    public float hazardDuration = 2f;    // Time before launching projectiles

    

    private bool canLaunch = true;      // Flag to check if the launch is allowed

    // Define different hazard spawn offsets for each case
    private Vector2 hazardSpawnOffsetCase1 = new Vector2(-1, 0);
    private Vector2 hazardSpawnOffsetCase2 = new Vector2(1, 0);
    private Vector2 hazardSpawnOffsetCase3 = new Vector2(0, -1);
    private Vector2 hazardSpawnOffsetCase4 = new Vector2(0, 1);

    void Update()
    {
       
        if (Input.GetKeyDown(launchButtonforToaster))  
        {
            canLaunch = true;  // Allow launching projectiles when the button is pressed
            StartCoroutine(ShowHazardAndLaunch()); // Start the hazard show and projectile launch
        }

        
    }

    // Code for Toaster Projectile
    Vector2 GetRandomSpawnPosition(int caseNum)
    {
        float randomX = 0f;
        float randomY = 0f;

        // Define different ranges for different cases
        switch (caseNum)
        {
            case 1:
                
                randomX = -9f;
                randomY = Random.Range(-3f, 3f);
                break;

            case 2:
                
                randomX = 9f;
                randomY = Random.Range(-3f, 3f);
                break;

            case 3:
                
                randomX = Random.Range(-9f, 9f);
                randomY = -4.2f;
                break;

            case 4:
                
                randomX = Random.Range(-9f, 9f);
                randomY = 3f;
                break;
        }

        return new Vector2(randomX, randomY);  // Return the final random position
    }

    public IEnumerator ShowHazardAndLaunch(int pos = 0)
    {
        int currentCase = pos;
        if (pos == 0)
        {
            currentCase = Random.Range(1, 5);
        }
        
          

        // Get the spawn position for both the hazard and the projectiles
        Vector2 spawnPosition = GetRandomSpawnPosition(currentCase);

        // Define the hazard spawn offset based on the current case
        Vector2 hazardSpawnOffset = GetHazardSpawnOffset(currentCase);

        
        if (hazardPrefab != null)
        {
            Vector2 hazardPosition = spawnPosition + hazardSpawnOffset;  // Apply the hazard offset
            GameObject hazard = Instantiate(hazardPrefab, hazardPosition, Quaternion.identity);

            
            SpriteRenderer hazardSprite = hazard.GetComponent<SpriteRenderer>();
            if (hazardSprite != null) hazardSprite.enabled = true;

            yield return new WaitForSeconds(hazardDuration); // Wait before launching projectiles
            if (canLaunch)
            {
                LaunchProjectiles(spawnPosition, currentCase);  // Pass the spawn position and case to direction 
            }
            yield return new WaitForSeconds(0.5f);
            Destroy(hazard); // Remove hazard before launching
        }

        // Launch the projectiles
        
    }

    void LaunchProjectiles(Vector2 spawnPosition, int currentCase)
    {
        if (projectilePrefab == null)
        {
            return;
        }

        // Create the first projectile and apply the correct direction
        GameObject projectile1 = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        HandleProjectile(projectile1, currentCase, "Projectile 1");

        // Launch the second projectile 
        StartCoroutine(LaunchSecondProjectileAfterDelay(spawnPosition, currentCase));
    }

    IEnumerator LaunchSecondProjectileAfterDelay(Vector2 spawnPosition, int currentCase)
    {
        
        yield return new WaitForSeconds(0.5f);

        // Create second projectile and apply the direction
        GameObject projectile2 = Instantiate(projectilePrefab, spawnPosition, Quaternion.identity);
        HandleProjectile(projectile2, currentCase, "Projectile 2");
    }

    void HandleProjectile(GameObject projectile, int caseNum, string name)
    {
        if (projectile == null)
        {
            return;
        }

        
        SpriteRenderer sprite = projectile.GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            sprite.enabled = true;
        }

        // Get the correct direction based on the case
        Vector2 direction = GetDirectionForCase(caseNum);

        // Apply Rigidbody2D force in the correct direction
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.AddForce(direction * launchForce, ForceMode2D.Impulse);
            soundFunction.Instance.PlaySound(2, 0.1f);
        }
    }

    private Vector2 GetDirectionForCase(int caseNum)
    {
        switch (caseNum)
        {
            case 1:
                return Vector2.right; 
            case 2:
                return Vector2.left;  
            case 3:
                return Vector2.up; 
            case 4:
                return Vector2.down;    
            default:
                return Vector2.zero;  
        }
    }

    // Get the hazard spawn offset based on the case
    private Vector2 GetHazardSpawnOffset(int caseNum)
    {
        switch (caseNum)
        {
            case 1:
                return hazardSpawnOffsetCase1;  
            case 2:
                return hazardSpawnOffsetCase2;  
            case 3:
                return hazardSpawnOffsetCase3;  
            case 4:
                return hazardSpawnOffsetCase4;  
            default:
                return Vector2.zero;  
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
