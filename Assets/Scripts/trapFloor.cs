using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class trapFloor : MonoBehaviour
{
    private SpriteRenderer sr;
    private Color originalColour;
    private GameObject hazardBox;
    private Animator anim;
    // Start is called before the first frame update
    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        hazardBox = this.transform.GetChild(0).gameObject;
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !anim.GetBool("Active"))
        {
            StartCoroutine(trapTriggered());
        }
    }

    public IEnumerator trapTriggered()
    {
        Debug.Log("Trap Triggered");
        anim.SetBool("Active", true);
        yield return new WaitForSeconds(.5f);
        anim.SetBool("isUp", true);
        hazardBox.SetActive(true);
        Debug.Log("Trap On");

        yield return new WaitForSeconds(1f);
        anim.SetBool("isUp", false);
        anim.SetBool("Active", false);
        hazardBox.SetActive(false);
        Debug.Log("Trap Off");
    }
}
