using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class startScreenManager : MonoBehaviour
{

    public void startGame()
    {
        SceneManager.LoadScene("Level_1");
    }
}
