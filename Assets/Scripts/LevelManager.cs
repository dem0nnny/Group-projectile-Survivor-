using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class levelManager : MonoBehaviour
{
    private int playerHealth;
    private int timer;
    public static levelManager Instance;
    public int lvlRN;

    public Sprite[] timerSprites;
    public SpriteRenderer timerRendererSprites;

    public float timeUntilBalls = 5f;
    public Spawning spawner;
    public ProjectileLauncher2D pj2d;
    public CircleProjectile circle;
    public string Nextlevel;
    public GameObject bingFellerPrefab;
    public GameObject Hitbox;

    [SerializeField] Animator transitionAnim;

    private int previousFrameTimer;
    public bool enableTimerSounds = true;

    public void nextLevel()
    {
        
        StartCoroutine(LoadLevel());
        Hitbox.SetActive(false);
    }

    IEnumerator LoadLevel()
    {

        transitionAnim.SetTrigger("End");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(Nextlevel);
        transitionAnim.SetTrigger("Start");
    }


    private bool canSpawn = true;

    [Range(0f,1000f)]public float lvlTime;

    public void Awake()
    {
        Instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        playerHealth = 1;
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Q))
        {
            nextLevel();
        }

        // Mathf Max to make sure the number doesnt go below zero
        // using Time.timeSinceLevelLoad as its the seconds as the scene loads
        float timeUntil = Mathf.Max(0f, Time.timeSinceLevelLoad);
        //Debug.Log(timeUntil);    

       

        // set current timer sprite to the time left divided by 10 then rounded down
        // timerRenderer.sprite = timerSprites[Mathf.FloorToInt(98/10f)]
        //                                    [9]
        timerRendererSprites.sprite = timerSprites[Mathf.Clamp(Mathf.FloorToInt(timeUntil / (lvlTime/10f)),0, timerSprites.Length - 1)];

        if (Mathf.FloorToInt(timeUntil / (lvlTime / 10f)) != previousFrameTimer && enableTimerSounds)
        {
            soundFunction.Instance.PlaySound(5, 0.5f);
        }

        previousFrameTimer = Mathf.FloorToInt(timeUntil / (lvlTime / 10f));

        if (timeUntil >= lvlTime)
        {
            nextLevel();
        }

        if (timeUntil >= 2.5f && canSpawn)
        {
            StartCoroutine(lvlSpawning(lvlRN));
            canSpawn = false;
        }
    }
    public void Damage()
    {
        playerHealth -= 1;
        if (playerHealth <= 0 )
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public IEnumerator lvlSpawning(int currentLvl)
    {
        switch (currentLvl)
        {
            case 0:
                //summon exploding oven
                circle.SpawnProjectile(0, -5, 10);

                circle.SpawnProjectile(0, 3, 10);

                

                

                
                circle.SpawnProjectile();
                break;
            case 2:

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                bingFellerPrefab.SetActive(true);

                yield return new WaitForSeconds(1f);


                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                bingFellerPrefab.SetActive(false);

                yield return new WaitForSeconds(2f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                yield return new WaitForSeconds(1f);


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                break;
            case 3:
                break;

            case 4:

                spawner.SpawnHomingProjectile(-9f, 3f);

                yield return new WaitForSeconds(2f);


                spawner.SpawnHomingProjectile(9f, -4f);

                yield return new WaitForSeconds(2f);

                spawner.SpawnHomingProjectile(-9f, -4f);

                spawner.SpawnHomingProjectile(9f, -4f);

                yield return new WaitForSeconds(2f);

                spawner.SpawnHomingProjectile(-9f, 3f);

                spawner.SpawnHomingProjectile(9f, -4f);

                yield return new WaitForSeconds(3f);

                spawner.SpawnHomingProjectile(-9f, 3f);

                spawner.SpawnHomingProjectile(-9f, -4f);

                spawner.SpawnHomingProjectile(9f, -4f);

                spawner.SpawnHomingProjectile(9f, 3f);

                break;

            case 1:


                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                yield return new WaitForSeconds(5f);

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                break;

                case 5:

                circle.SpawnProjectile(0, -1, 15);

                circle.SpawnProjectile(2, -1, 15);

                circle.SpawnProjectile(-2, -1, 15);

                circle.SpawnProjectile(0, 1, 15);

                circle.SpawnProjectile(0, -3, 15);

                yield return new WaitForSeconds(3f);
            //col 1
                circle.SpawnProjectile(-8.83f, 2.76f, 10);

                circle.SpawnProjectile(-8.83f, 1.05f, 10);

                circle.SpawnProjectile(-8.83f, -0.73f, 10);

                circle.SpawnProjectile(-8.83f, -2.57f, 10);

                circle.SpawnProjectile(-8.83f, -4.36f, 10);
                //col 2
                circle.SpawnProjectile(-4.8f, 2.76f, 10);

                circle.SpawnProjectile(-4.8f, 1.05f, 10);

                circle.SpawnProjectile(-4.8f, -0.73f, 10);

                circle.SpawnProjectile(-4.8f, -2.57f, 10);

                circle.SpawnProjectile(-4.8f, -4.36f, 10);



                // col 3

                circle.SpawnProjectile(0f, 2.76f, 10);

                circle.SpawnProjectile(0f, 1.05f, 10);

                circle.SpawnProjectile(0f, -0.73f, 10);

                circle.SpawnProjectile(0f, -2.57f, 10);

                circle.SpawnProjectile(0f, -4.36f, 10);

                //col 4

                circle.SpawnProjectile(4.58f, 2.76f, 10);

                circle.SpawnProjectile(4.58f, 1.05f, 10);

                circle.SpawnProjectile(4.58f, -0.73f, 10);

                circle.SpawnProjectile(4.58f, -2.57f, 10);

                circle.SpawnProjectile(4.58f, -4.36f, 10);

                //col 5

                circle.SpawnProjectile(8.78f, 2.76f, 10);

                circle.SpawnProjectile(8.78f, 1.05f, 10);

                circle.SpawnProjectile(8.78f, -0.73f, 10);

                circle.SpawnProjectile(8.78f, -2.57f, 10);

                circle.SpawnProjectile(8.78f, -4.36f, 10);


                yield return new WaitForSeconds(3f);

                //row 1
                circle.SpawnProjectile(-8.83f, 2.76f, 10);

                circle.SpawnProjectile(-7f, 2.76f, 10);


                circle.SpawnProjectile(-5.19f, 2.76f, 10);

                circle.SpawnProjectile(-3.41f, 2.76f, 10);

                circle.SpawnProjectile(-1.54f, 2.76f, 10);

                circle.SpawnProjectile(0.3f, 2.76f, 10);

                circle.SpawnProjectile(2.15f, 2.76f, 10);

                circle.SpawnProjectile(3.99f, 2.76f, 10);

                circle.SpawnProjectile(5.8f, 2.76f, 10);

                circle.SpawnProjectile(7.6f, 2.76f, 10);

                circle.SpawnProjectile(9.35f, 2.76f, 10);

                //row 2

                circle.SpawnProjectile(-8.83f, -0.73f, 10);

                circle.SpawnProjectile(-7f, -0.73f, 10);


                circle.SpawnProjectile(-5.19f, -0.73f, 10);

                circle.SpawnProjectile(-3.41f, -0.73f, 10);

                circle.SpawnProjectile(-1.54f, -0.73f, 10);

                circle.SpawnProjectile(0.3f, -0.73f, 10);

                circle.SpawnProjectile(2.15f, -0.73f, 10);

                circle.SpawnProjectile(3.99f, -0.73f, 10);

                circle.SpawnProjectile(5.8f, -0.73f, 10);

                circle.SpawnProjectile(7.6f, -0.73f, 10);

                circle.SpawnProjectile(9.35f, -0.73f, 10);


                //row 3

                circle.SpawnProjectile(-8.83f, -4.36f, 10);

                circle.SpawnProjectile(-7f, -4.36f, 10);


                circle.SpawnProjectile(-5.19f, -4.36f, 10);

                circle.SpawnProjectile(-3.41f, -4.36f, 10);

                circle.SpawnProjectile(-1.54f, -4.36f, 10);

                circle.SpawnProjectile(0.3f, -4.36f, 10);

                circle.SpawnProjectile(2.15f, -4.36f, 10);

                circle.SpawnProjectile(3.99f, -4.36f, 10);

                circle.SpawnProjectile(5.8f, -4.36f, 10);

                circle.SpawnProjectile(7.6f, -4.36f, 10);

                circle.SpawnProjectile(9.35f, -4.36f, 10);

                yield return new WaitForSeconds(3f);

                //row 4

                circle.SpawnProjectile(-8.83f, -2.57f, 10);

                circle.SpawnProjectile(-7f, -2.57f, 10);


                circle.SpawnProjectile(-5.19f, -2.57f, 10);

                circle.SpawnProjectile(-3.41f, -2.57f, 10);

                circle.SpawnProjectile(-1.54f, -2.57f, 10);

                circle.SpawnProjectile(0.3f, -2.57f, 10);

                circle.SpawnProjectile(2.15f, -2.57f, 10);

                circle.SpawnProjectile(3.99f, -2.57f, 10);

                circle.SpawnProjectile(5.8f, -2.57f, 10);

                circle.SpawnProjectile(7.6f, -2.57f, 10);

                circle.SpawnProjectile(9.35f, -2.57f, 10);

                //row 2

                circle.SpawnProjectile(-8.83f, 1.05f, 10);

                circle.SpawnProjectile(-7f, 1.05f, 10);


                circle.SpawnProjectile(-5.19f, 1.05f, 10);

                circle.SpawnProjectile(-3.41f, 1.05f, 10);

                circle.SpawnProjectile(-1.54f, 1.05f, 10);

                circle.SpawnProjectile(0.3f, 1.05f, 10);

                circle.SpawnProjectile(2.15f, 1.05f, 10);

                circle.SpawnProjectile(3.99f, 1.05f, 10);

                circle.SpawnProjectile(5.8f, 1.05f, 10);

                circle.SpawnProjectile(7.6f, 1.05f, 10);

                circle.SpawnProjectile(9.35f, 1.05f, 10);

                yield return new WaitForSeconds(3f);

                circle.SpawnProjectile(-8.83f, 2.76f, 10);

                circle.SpawnProjectile(-8.83f, 1.05f, 10);

                circle.SpawnProjectile(-8.83f, -0.73f, 10);

                circle.SpawnProjectile(-8.83f, -2.57f, 10);

                circle.SpawnProjectile(-8.83f, -4.36f, 10);
                //col 2
                circle.SpawnProjectile(-4.8f, 2.76f, 10);

                circle.SpawnProjectile(-4.8f, 1.05f, 10);

                circle.SpawnProjectile(-4.8f, -0.73f, 10);

                circle.SpawnProjectile(-4.8f, -2.57f, 10);

                circle.SpawnProjectile(-4.8f, -4.36f, 10);



                // col 3

                circle.SpawnProjectile(0f, 2.76f, 10);

                circle.SpawnProjectile(0f, 1.05f, 10);

                circle.SpawnProjectile(0f, -0.73f, 10);

                circle.SpawnProjectile(0f, -2.57f, 10);

                circle.SpawnProjectile(0f, -4.36f, 10);

                //col 4

                circle.SpawnProjectile(4.58f, 2.76f, 10);

                circle.SpawnProjectile(4.58f, 1.05f, 10);

                circle.SpawnProjectile(4.58f, -0.73f, 10);

                circle.SpawnProjectile(4.58f, -2.57f, 10);

                circle.SpawnProjectile(4.58f, -4.36f, 10);

                //col 5

                circle.SpawnProjectile(8.78f, 2.76f, 10);

                circle.SpawnProjectile(8.78f, 1.05f, 10);

                circle.SpawnProjectile(8.78f, -0.73f, 10);

                circle.SpawnProjectile(8.78f, -2.57f, 10);

                circle.SpawnProjectile(8.78f, -4.36f, 10);

                //row 1
                circle.SpawnProjectile(-8.83f, 2.76f, 10);

                circle.SpawnProjectile(-7f, 2.76f, 10);


                circle.SpawnProjectile(-5.19f, 2.76f, 10);

                circle.SpawnProjectile(-3.41f, 2.76f, 10);

                circle.SpawnProjectile(-1.54f, 2.76f, 10);

                circle.SpawnProjectile(0.3f, 2.76f, 10);

                circle.SpawnProjectile(2.15f, 2.76f, 10);

                circle.SpawnProjectile(3.99f, 2.76f, 10);

                circle.SpawnProjectile(5.8f, 2.76f, 10);

                circle.SpawnProjectile(7.6f, 2.76f, 10);

                circle.SpawnProjectile(9.35f, 2.76f, 10);

                //row 2

                circle.SpawnProjectile(-8.83f, -0.73f, 10);

                circle.SpawnProjectile(-7f, -0.73f, 10);


                circle.SpawnProjectile(-5.19f, -0.73f, 10);

                circle.SpawnProjectile(-3.41f, -0.73f, 10);

                circle.SpawnProjectile(-1.54f, -0.73f, 10);

                circle.SpawnProjectile(0.3f, -0.73f, 10);

                circle.SpawnProjectile(2.15f, -0.73f, 10);

                circle.SpawnProjectile(3.99f, -0.73f, 10);

                circle.SpawnProjectile(5.8f, -0.73f, 10);

                circle.SpawnProjectile(7.6f, -0.73f, 10);

                circle.SpawnProjectile(9.35f, -0.73f, 10);


                //row 3

                circle.SpawnProjectile(-8.83f, -4.36f, 10);

                circle.SpawnProjectile(-7f, -4.36f, 10);


                circle.SpawnProjectile(-5.19f, -4.36f, 10);

                circle.SpawnProjectile(-3.41f, -4.36f, 10);

                circle.SpawnProjectile(-1.54f, -4.36f, 10);

                circle.SpawnProjectile(0.3f, -4.36f, 10);

                circle.SpawnProjectile(2.15f, -4.36f, 10);

                circle.SpawnProjectile(3.99f, -4.36f, 10);

                circle.SpawnProjectile(5.8f, -4.36f, 10);

                circle.SpawnProjectile(7.6f, -4.36f, 10);

                circle.SpawnProjectile(9.35f, -4.36f, 10);

                yield return new WaitForSeconds(3f);

                //row 1
                circle.SpawnProjectile(-8.83f, 2.76f, 10);

                circle.SpawnProjectile(-7f, 2.76f, 10);


                circle.SpawnProjectile(-5.19f, 2.76f, 10);

                circle.SpawnProjectile(-3.41f, 2.76f, 10);

                circle.SpawnProjectile(-1.54f, 2.76f, 10);

                circle.SpawnProjectile(0.3f, 2.76f, 10);

                circle.SpawnProjectile(2.15f, 2.76f, 10);

                circle.SpawnProjectile(3.99f, 2.76f, 10);

                circle.SpawnProjectile(5.8f, 2.76f, 10);

                circle.SpawnProjectile(7.6f, 2.76f, 10);

                circle.SpawnProjectile(9.35f, 2.76f, 10);


                yield return new WaitForSeconds(1.5f);

                //row 2

                circle.SpawnProjectile(-8.83f, 1.05f, 10);

                circle.SpawnProjectile(-7f, 1.05f, 10);


                circle.SpawnProjectile(-5.19f, 1.05f, 10);

                circle.SpawnProjectile(-3.41f, 1.05f, 10);

                circle.SpawnProjectile(-1.54f, 1.05f, 10);

                circle.SpawnProjectile(0.3f, 1.05f, 10);

                circle.SpawnProjectile(2.15f, 1.05f, 10);

                circle.SpawnProjectile(3.99f, 1.05f, 10);

                circle.SpawnProjectile(5.8f, 1.05f, 10);

                circle.SpawnProjectile(7.6f, 1.05f, 10);

                circle.SpawnProjectile(9.35f, 1.05f, 10);


                yield return new WaitForSeconds(1.5f);

                //row 3

                circle.SpawnProjectile(-8.83f, -0.73f, 10);

                circle.SpawnProjectile(-7f, -0.73f, 10);


                circle.SpawnProjectile(-5.19f, -0.73f, 10);

                circle.SpawnProjectile(-3.41f, -0.73f, 10);

                circle.SpawnProjectile(-1.54f, -0.73f, 10);

                circle.SpawnProjectile(0.3f, -0.73f, 10);

                circle.SpawnProjectile(2.15f, -0.73f, 10);

                circle.SpawnProjectile(3.99f, -0.73f, 10);

                circle.SpawnProjectile(5.8f, -0.73f, 10);

                circle.SpawnProjectile(7.6f, -0.73f, 10);

                circle.SpawnProjectile(9.35f, -0.73f, 10);

                yield return new WaitForSeconds(1.5f);

                //row 4

                circle.SpawnProjectile(-8.83f, -2.57f, 10);

                circle.SpawnProjectile(-7f, -2.57f, 10);


                circle.SpawnProjectile(-5.19f, -2.57f, 10);

                circle.SpawnProjectile(-3.41f, -2.57f, 10);

                circle.SpawnProjectile(-1.54f, -2.57f, 10);

                circle.SpawnProjectile(0.3f, -2.57f, 10);

                circle.SpawnProjectile(2.15f, -2.57f, 10);

                circle.SpawnProjectile(3.99f, -2.57f, 10);

                circle.SpawnProjectile(5.8f, -2.57f, 10);

                circle.SpawnProjectile(7.6f, -2.57f, 10);

                circle.SpawnProjectile(9.35f, -2.57f, 10);


                yield return new WaitForSeconds(1.5f);

                //row 5

                circle.SpawnProjectile(-8.83f, -4.36f, 10);

                circle.SpawnProjectile(-7f, -4.36f, 10);


                circle.SpawnProjectile(-5.19f, -4.36f, 10);

                circle.SpawnProjectile(-3.41f, -4.36f, 10);

                circle.SpawnProjectile(-1.54f, -4.36f, 10);

                circle.SpawnProjectile(0.3f, -4.36f, 10);

                circle.SpawnProjectile(2.15f, -4.36f, 10);

                circle.SpawnProjectile(3.99f, -4.36f, 10);

                circle.SpawnProjectile(5.8f, -4.36f, 10);

                circle.SpawnProjectile(7.6f, -4.36f, 10);

                circle.SpawnProjectile(9.35f, -4.36f, 10);

                break;

            case 9:

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                yield return new WaitForSeconds(3f);

                spawner.SpawnHomingProjectile(-9f, 3f);

                spawner.SpawnHomingProjectile(-9f, -4f);

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                yield return new WaitForSeconds(3f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));


                yield return new WaitForSeconds(5f);

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                circle.SpawnProjectile();

                yield return new WaitForSeconds(3f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                StartCoroutine(pj2d.ShowHazardAndLaunch(1));

                yield return new WaitForSeconds(.5f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                yield return new WaitForSeconds(.5f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));

                StartCoroutine(pj2d.ShowHazardAndLaunch(2));


                yield return new WaitForSeconds(.5f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                yield return new WaitForSeconds(3f);

                spawner.SpawnHomingProjectile(-9f, 3f);

                yield return new WaitForSeconds(1f);

                spawner.SpawnHomingProjectile(-9f, -4f);

                yield return new WaitForSeconds(1f);

                spawner.SpawnHomingProjectile(9f, -4f);

                yield return new WaitForSeconds(1f);

                spawner.SpawnHomingProjectile(9f, 3f);

                yield return new WaitForSeconds(3f);

                circle.SpawnProjectile(0, 6, 50);

                circle.SpawnProjectile(0, -6, 50);

                circle.SpawnProjectile(6, 0, 50);

                circle.SpawnProjectile(-6, 0, 50);

                break;

            case 6:


                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                yield return new WaitForSeconds(2.5f);

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

               


                yield return new WaitForSeconds(3f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                yield return new WaitForSeconds(3f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                StartCoroutine(pj2d.ShowHazardAndLaunch(4));


                StartCoroutine(pj2d.ShowHazardAndLaunch(4));


                StartCoroutine(pj2d.ShowHazardAndLaunch(4));


                StartCoroutine(pj2d.ShowHazardAndLaunch(4));

                yield return new WaitForSeconds(3f);

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                StartCoroutine(pj2d.ShowHazardAndLaunch(3));


                StartCoroutine(pj2d.ShowHazardAndLaunch(3));

                yield return new WaitForSeconds(3f);


                circle.SpawnProjectile(-8.83f, 0, 10);

                


                circle.SpawnProjectile(-5.19f, 0, 10);

                

                circle.SpawnProjectile(-1.54f, 0, 10);

                

                circle.SpawnProjectile(2.15f, 0, 10);

                

                circle.SpawnProjectile(5.8f, 0, 10);

                

                circle.SpawnProjectile(9.35f, 0, 10);

                yield return new WaitForSeconds(2f);

                circle.SpawnProjectile(-7f, 0, 10);

                circle.SpawnProjectile(-3.41f, 0, 10);

                circle.SpawnProjectile(0.3f, 0, 10);

                circle.SpawnProjectile(3.99f, 0, 10);

                circle.SpawnProjectile(7.6f, 0, 10);


                yield return new WaitForSeconds(3f);

                circle.SpawnProjectile(-8.83f, 0, 10);
                circle.SpawnProjectile(9.35f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(-7f, 0, 10);
                circle.SpawnProjectile(7.6f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(-5.19f, 0, 10);
                circle.SpawnProjectile(5.8f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(-3.41f, 0, 10);
                circle.SpawnProjectile(3.99f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(-1.54f, 0, 10);
                circle.SpawnProjectile(2.15f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(0.3f, 0, 10);
                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(2.15f, 0, 10);
                circle.SpawnProjectile(-1.54f, 0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(3.99f, 0, 10);
                circle.SpawnProjectile(-3.41f,0, 10);

                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(5.8f, 0, 10);
                circle.SpawnProjectile(-5.19f, 0, 10);
                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(7.6f, 0, 10);
                circle.SpawnProjectile(-7f, 0f, 10);
                yield return new WaitForSeconds(1.5f);

                circle.SpawnProjectile(9.35f, 0, 10);
                circle.SpawnProjectile(-8.83f, 0, 10);





                break;

            case 7:



              

                spawner.SpawnHomingProjectile(-9f, 3f);

                yield return new WaitForSeconds(5f);

                spawner.SpawnHomingProjectile(-9f, -4f);

                yield return new WaitForSeconds(5f);

                spawner.SpawnHomingProjectile(9f, -4f);

                yield return new WaitForSeconds(5f);

                spawner.SpawnHomingProjectile(9f, 3f);

                yield return new WaitForSeconds(5f);

                bingFellerPrefab.SetActive(true);

                yield return new WaitForSeconds(2f);

                bingFellerPrefab.SetActive(false);

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                StartCoroutine(spawner.SpawnBouncingProjectile());

                break;

                case 10:

                bingFellerPrefab.SetActive(true);

                yield return new WaitForSeconds(2f);

                StartCoroutine(spawner.SpawnGrandBouncingProjectile());

                yield return new WaitForSeconds(2f);

                bingFellerPrefab.SetActive(false);

                break;
        }
       
    }
}
