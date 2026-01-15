using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Spawning : MonoBehaviour
{
    public GameObject BasicProjectile;
    public GameObject HomingProjectile;
    public GameObject BouncingProjectile;
    public GameObject GrandBouncingProjectile;
    public GameObject TrapDoor;
    public GameObject GrandTrapDoor;
    public Transform Spawner;

    public GameObject[] homingSpawnLocation;
    public GameObject[] bouncingSpawnLocation;
    public GameObject[] grandSpawnLocation;


    public fakeRoombaSpawner fRS;
    public fakeRoombaSpawner bFRS;


    void Start()
    {
        Spawner = transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            SpawnHomingProjectile();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            StartCoroutine(SpawnBouncingProjectile());
        }
        else if (Input.GetKeyDown(KeyCode.Q))
        {
            StartCoroutine(SpawnGrandBouncingProjectile());
            Debug.Log("Big Guy");
        }
    }

    public void SpawnHomingProjectile(float x = 1000f, float y = 1000f)
    {
        // choosing between 4 random spawns
        int randomNumber = UnityEngine.Random.Range(0, 4);
        Vector3 spawnPos = homingSpawnLocation[randomNumber].transform.position;
        Debug.Log(randomNumber);

        // if parameters are filled change position to the given x and y
        if (x != 1000f || y != 1000f)
            spawnPos = new Vector3(x, y, 0);

        // instantiate object
        GameObject homing = Instantiate(HomingProjectile, spawnPos , Spawner.rotation);
        homing.SetActive(true);

    }
    public IEnumerator SpawnBouncingProjectile(float x = 1000f, float y = 1000f)
    {
        int randomNumber = UnityEngine.Random.Range(0, 4);
        Vector3 spawnPos = bouncingSpawnLocation[randomNumber].transform.position;
        Debug.Log(randomNumber);

        if (x != 1000f || y != 1000f)
            spawnPos = new Vector3(x, y, 0);

        //if Spawn location is on left side
        if (spawnPos.x == bouncingSpawnLocation[0].transform.position.x)
        {
            //clone the trap door
            GameObject newDoor = Instantiate(TrapDoor, spawnPos, Quaternion.identity);
            newDoor.SetActive(true);
            //Get the script from the instantiated object and run the OpenDoor function
            openSquareScript script = newDoor.GetComponent<openSquareScript>();
            script.OpenDoor();

            soundFunction.Instance.PlaySound(3, 0.2f);

            // wait for a second then make a fake roomba on the exact same spawn location as the door then wait another second
            yield return new WaitForSeconds(1f);
            StartCoroutine(fRS.moveTowards(randomNumber));
            yield return new WaitForSeconds(1f);

            // add 0.9 to the spawn position so the ball doesn't spawn in the wall
            spawnPos.x += 0.9f;

            //destroy the door
            script.DestroyDoor();
        }

        //if Spawn location is on right side
        else if (spawnPos.x == bouncingSpawnLocation[2].transform.position.x)
        {
            GameObject newDoor = Instantiate(TrapDoor, spawnPos, Quaternion.identity);
            newDoor.SetActive(true);

            openSquareScript script = newDoor.GetComponent<openSquareScript>();
            script.OpenDoor();

            soundFunction.Instance.PlaySound(3, 0.2f);


            yield return new WaitForSeconds(1f);
            StartCoroutine(fRS.moveTowards(randomNumber));
            yield return new WaitForSeconds(1f);

            spawnPos.x -= 0.9f;
            script.DestroyDoor();
        }
        GameObject bouncing = Instantiate(BouncingProjectile, spawnPos, Spawner.rotation);
        bouncing.SetActive(true);

    }
    public IEnumerator SpawnGrandBouncingProjectile(float x = 1000f, float y = 1000f)
    {
        int randomNumber = UnityEngine.Random.Range(0, 2);
        Vector3 spawnPos = grandSpawnLocation[randomNumber].transform.position;
        Debug.Log(randomNumber);

        if (x != 1000f || y != 1000f)
            spawnPos = new Vector3(x, y, 0);

        //if Spawn location is on left side
        if (spawnPos.x == grandSpawnLocation[0].transform.position.x)
        {
            //clone the trap door
            GameObject newDoor = Instantiate(GrandTrapDoor, spawnPos, Quaternion.identity);
            newDoor.SetActive(true);
            //Get the script from the instantiated object and run the OpenDoor function
            openSquareScript script = newDoor.GetComponent<openSquareScript>();
            script.OpenDoor();

            soundFunction.Instance.PlaySound(3, 0.5f);


            // wait for a second then make a fake roomba on the exact same spawn location as the door then wait another second
            yield return new WaitForSeconds(1f);
            StartCoroutine(bFRS.moveTowards(randomNumber));
            yield return new WaitForSeconds(1f);

            // add 0.9 to the spawn position so the ball doesn't spawn in the wall
            spawnPos.x += 1.5f;

            //destroy the door
            script.DestroyDoor();
        }

        //if Spawn location is on right side
        else if (spawnPos.x == grandSpawnLocation[1].transform.position.x)
        {
            GameObject newDoor = Instantiate(GrandTrapDoor, spawnPos, Quaternion.identity);
            newDoor.SetActive(true);

            openSquareScript script = newDoor.GetComponent<openSquareScript>();
            script.OpenDoor();

            soundFunction.Instance.PlaySound(3, 0.5f);

            yield return new WaitForSeconds(1f);
            StartCoroutine(bFRS.moveTowards(randomNumber));
            yield return new WaitForSeconds(1f);

            spawnPos.x -= 1.5f;

            script.DestroyDoor();
        }

        GameObject grandBouncing = Instantiate(GrandBouncingProjectile, spawnPos, Spawner.rotation);
        grandBouncing.SetActive(true);

    }
}
