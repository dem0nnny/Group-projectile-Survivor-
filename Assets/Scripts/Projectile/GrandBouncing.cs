using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class GrandBouncing : MonoBehaviour
{
    private Rigidbody2D rb;
    private float timer;
    public GameObject BouncingProjectile;
    public Transform GrandBouncingProjectile;
    public CircleProjectile circle;

    [Header("Arbitrary Values")]
    public float stopTime = 1f;
    public int chanceToReverse = 5;
    public int chanceToStop = 10;
    public int chanceToSummonRoomba = 30;
    public float speed = 10f;


    void Start()
    {
        GrandBouncingProjectile = transform;
        rb = GetComponent<Rigidbody2D>();

        //float randomRotation = Random.Range(0f, 360f);

        //transform.rotation = Quaternion.Euler(0, 0, randomRotation);

        rb.velocity = Random.insideUnitCircle * Mathf.Clamp(speed, 15, 20);//transform.right * speed;
    }


    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 30)
        {
            Destroy(gameObject);
        }

    }
    async void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Wall")
        {
            circle.SpawnProjectile(this.transform.position.x, this.transform.position.y);

            if(Random.Range(0, 100) > (100 - chanceToReverse))
            {
                rb.velocity *= new Vector2(-1, -1);
            }

            // chance to reverse velocity
            if (Random.Range(0,100)>(100 - chanceToSummonRoomba))
            {
                SpawnBouncingProjectile();
            }

            // chance to stop for
            if (Random.Range(0,100)> (100 - chanceToStop))
            {
                StartCoroutine(StopForAWhile());
                speed++;
            }
        }
    }
    void SpawnBouncingProjectile()
    {
        GameObject bouncing = Instantiate(BouncingProjectile, GrandBouncingProjectile.position, GrandBouncingProjectile.rotation);
        bouncing.SetActive(true);

    }

    public IEnumerator StopForAWhile()
    {
        Vector2 originalVeloctiy = rb.velocity;
        rb.velocity = Vector2.zero;
        yield return new WaitForSeconds(stopTime);
        rb.velocity = originalVeloctiy;
    }
}
