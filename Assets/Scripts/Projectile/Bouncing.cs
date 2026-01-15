using UnityEngine;

public class Bouncing : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    private float timer;
    private Animator anim;
    private bool isDying = true;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        //float randomRotation = Random.Range(0f, 360f);

        //transform.rotation = Quaternion.Euler(0, 0, randomRotation);

        rb.velocity = Random.insideUnitCircle * speed;//transform.right * speed;
    }

    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 10 && isDying)
        {
            Debug.Log("DESTROY");
            anim.SetBool("isDeath", isDying);
            soundFunction.Instance.PlaySound(4, 0.3f);
            rb.velocity = new Vector2 (0, 0);
            isDying = false;
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        soundFunction.Instance.PlaySound(0);
    }

    public void DestroyBall()
    {
        Destroy(gameObject);
    }
}
