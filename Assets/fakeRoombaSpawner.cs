using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fakeRoombaSpawner : MonoBehaviour
{
    public Transform[] spawners;
    public Transform[] endSpawns;
    public GameObject roomba;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator moveTowards(int spawnerNum)
    {
        int repeats = 0;
        Vector2 spawnPos = new Vector2(spawners[spawnerNum].position.x, spawners[spawnerNum].position.y);
        //Instantiate Object at passed in spawner
        GameObject roombaOther = Instantiate(roomba, spawnPos, Quaternion.identity);
        roombaOther.SetActive(true);

        while (roombaOther.transform.position != endSpawns[spawnerNum].transform.position)
        {
            roombaOther.transform.position = Vector2.Lerp(roombaOther.transform.position, endSpawns[spawnerNum].transform.position, 0.5f);
            yield return new WaitForSeconds(0.2f);
            repeats++;
            if (repeats == 5)
            {
                Destroy(roombaOther.gameObject);
                yield break;
            }
        }

    }

    public void DestroyFake()
    {
        Destroy(this.gameObject);
    }
}
