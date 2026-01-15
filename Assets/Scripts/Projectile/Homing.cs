using System.Collections;
using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    public Transform target;
    public float speed = 5f;
    public float trackingSpeed = 2f;
    private Animator animat;
    private bool explodingNow = false;
    public float timer = 10f;

    void Start()
    {
        target = GameObject.Find("Player").transform;
        animat = GetComponent<Animator>();
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (!explodingNow && timer > 0)
        {
            Vector2 direction = (target.position - transform.position).normalized;
            Vector2 newVelocity = Vector2.Lerp(GetComponent<Rigidbody2D>().velocity, direction * speed, trackingSpeed * Time.deltaTime);

            GetComponent<Rigidbody2D>().velocity = newVelocity;
            if (Mathf.Round(direction.x) == 1f)
                this.gameObject.transform.localScale = new Vector2(-0.26f, 0.26f);
            else if (Mathf.Round(direction.x) == -1f)
                this.gameObject.transform.localScale = new Vector2(0.26f, 0.26f);
        }
        

        if (explodingNow || timer <= 0)
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(0, 0);
            StartCoroutine(ExplodeAndDestroy());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
        {
            explodingNow = true;
        }
    }

    public IEnumerator ExplodeAndDestroy()
    {
        animat.SetBool("toExplode", explodingNow = true);

        yield return new WaitForSeconds(1.18f);
        Destroy(this.gameObject);
    }
}
