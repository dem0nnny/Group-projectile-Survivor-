using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    public LevelManager LevelManager;

    int HP = 1;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Damage(int damage)
    {
        HP -= damage;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Hazard") {

            Damage(1);

        }

        if(HP <= 0)
        {

            LevelManager.GameOver();

        }
    }

}
