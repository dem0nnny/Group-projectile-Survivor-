using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
//using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    
    public PlayerHealth player;

    public Timer TimerScript;

    //public Text TimerText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //TimerText.text = TimerScript.seconds.ToString();
    
    }



    public void GameOver()
    {

        SceneManager.LoadScene("Debug");

    }
    

}
