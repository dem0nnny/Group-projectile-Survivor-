using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    // Movement
    [Range(0f, 100f)] public float speed;
    [Range(0f, 100f)] public float acceleration;

    // To get
    private Rigidbody2D rb2D;
    private Animator animator;

    // Dashing
    public bool isDashing;
    public bool canDash;
    public float dashingForce;
    [SerializeField] private float dashCooldown;

    //hitboc
    public CircleCollider2D hitbox;
    public float startTimerIFrames = 1.5f;
    private bool ishitboxOff = true;

    // Start is called before the first frame update
    void Start()
    {
        // Setting Variables
        canDash = true;
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        hitbox.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        // If currently dashing do nothing
        if (isDashing)
        return;

        // Alternate Movement
        //rb.velocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) * speed;

        // if the current velocity is smaller than the speed (Max Speed)
        // Add Force in the direction of the Horizontal and Vertical Input and multiply by acceleration
        

        // if the player is considered running
        if (rb2D.velocity.magnitude > 0.1f)
        {
            // play the running animation
            animator.SetBool("isRunning", true);
        }
        else
            animator.SetBool("isRunning", false); // if not play the idle animation


        //if Space is pressed and canDash is true
        // Call the dashingMechanic Function
        if (Input.GetKeyDown(KeyCode.Space) && canDash)
            StartCoroutine(dashingMechanic());
        if (startTimerIFrames > 0)
        {
            startTimerIFrames -= Time.deltaTime;
            if (startTimerIFrames < 0 && ishitboxOff)
            {
                hitbox.enabled = true;
                ishitboxOff = false;
            }
        }
    }
    private void FixedUpdate()
    {
        if (rb2D.velocity.magnitude < speed)
        {
            rb2D.AddForce(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) * acceleration);
        }
    }

    public IEnumerator dashingMechanic()
    {
        // Starting to Dash
        canDash = false;
        isDashing = true;
        animator.SetBool("isDashing", true);
        rb2D.velocity = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) * dashingForce;
        soundFunction.Instance.PlaySound(1, 0.5f);
        Debug.Log("Dashing");

        //Stopping Dashing
        yield return new WaitForSeconds(0.4f);
        isDashing = false;
        animator.SetBool("isDashing", false);
        Debug.Log("Stopped Dashing");

        // Little Dashing Cooldown
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile") && isDashing)
        {
            //Debug.Log("Collided with bread");
            Destroy(collision.gameObject);
        }
    }
}
