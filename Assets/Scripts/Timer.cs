using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Timer : MonoBehaviour
{

    float startTimer = 15;

    public LevelManager LevelManager;

    public int seconds;

    // Start is called before the first frame update
    void Start()
    {
        


    }

    // Update is called once per frame
    void Update()
    {
        startTimer -= 1 * Time.deltaTime;

        seconds = Mathf.RoundToInt(startTimer);

        if (startTimer <= 0) {

            TimerEnd();

        }

    }

    void TimerEnd()
    {
        LevelManager.GameOver();
    }
}
