using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class floorSpawner : MonoBehaviour
{
    // game object for both the normal an trap floor tiles
    [SerializeField] private GameObject trapFloorTile;
    [SerializeField] private GameObject normalFloorTile;

    private GameObject floorCopy;
    private GameObject normalfloorCopy;

    public Boolean turnOnSpikeFloor;

    void Start()
    {
        for (int i = 0; i < 19; i++) // 19 columns
            for (int j = 0; j < 9; j++) // 9 rows
            {
                
                if (turnOnSpikeFloor == true ) // there's a 3% chance that a trap tile gets spawned
                {
                    floorCopy = Instantiate(trapFloorTile, new Vector3(i * 1.05f - 9.4f, j * 1.05f - 5f, 0f), Quaternion.identity);
                    normalfloorCopy = Instantiate(normalFloorTile, new Vector3(i * 1.05f - 9.4f, j * 1.05f - 5f, 0f), Quaternion.identity);

                }

                else // otherwise spawn in a normal tile
                {
                floorCopy = Instantiate(normalFloorTile, new Vector3(i * 1.05f - 9.4f, j * 1.05f - 5f, 0f), Quaternion.identity);
                }
                // turn the copied floor on
                floorCopy.SetActive(true);
            }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
