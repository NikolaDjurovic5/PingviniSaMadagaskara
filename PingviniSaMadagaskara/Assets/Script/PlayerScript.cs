using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class PlayerScript : MonoBehaviour
{
    public AudioClip jumpSound;  //zvuk skoka
    public AudioClip pickupSound; //zvuk skupljanja

    private AudioSource audioSource;

    private float moveSpeed = 6f;  //brzina kretanja
    private float jumpHeight = 23f;  //visina skoka
    public bool onPlatform = true; //da li je na platformi
    GameObject MainCanvas;          //referenca na canvas objekat koji drzi ui i sorce
    public TextMeshProUGUI gameOverText;
    private Camera mainCam;     //glavna kamera

    private Rigidbody2D rb;     //rigidbody2d za fiziku

    //skup skupljenih ribica da ne brojimo duplo
    private HashSet<GameObject> collectedRewards = new HashSet<GameObject>();

    void Start()
    {
        MainCanvas = GameObject.Find("Canvas"); //pronadji canvas na sceni
        mainCam = Camera.main;          //pristupi glavnoj kameri
        rb = GetComponent<Rigidbody2D>();      
        rb.gravityScale = 5f;           //postaviiti gravitaciju

        audioSource = GetComponent<AudioSource>();  //pristuo audio soruce-u
    }

    void Update()
    {
        Jump();     //skok
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
        transform.position += movement * moveSpeed * Time.deltaTime;        //Horizontalno kretanje

        CheckGameOver();        //da li je igrac van ekrana
    }

    void Jump()
    {
        if (Input.GetButtonDown("Jump") && onPlatform)      //moze skoci samo ako je na paltformi
        {
            onPlatform = false;                 //ne moze dok je u vazduhu
            rb.velocity = Vector2.zero;         //resetuj vertikalnu brzinu
            rb.AddForce(new Vector2(0f, jumpHeight), ForceMode2D.Impulse);      //impuls za skok
            audioSource.PlayOneShot(jumpSound);         //pusti zvuk skoka
        }
    }
    //proveram da li boja platforme crna, threshold mi je tolerancija na crnu
    bool IsColorBlack(Color c)
    {
        float threshold = 0.05f;
        return c.r < threshold && c.g < threshold && c.b < threshold;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Reward"))        //kad igrac dodirne ribicu
        {
            GameObject rewardObj = collision.collider.gameObject;

            // Ako ribica još nije skupljena, dodaj poen i uništi ribicu
            if (!collectedRewards.Contains(rewardObj))
            {
                collectedRewards.Add(rewardObj);

                CanvasScript canvasScript = MainCanvas.GetComponent<CanvasScript>();
                canvasScript.score++;
                canvasScript.UpdateScore();

                audioSource.PlayOneShot(pickupSound);

                Destroy(rewardObj);
            }
        }

        if (collision.collider.CompareTag("Ground"))   //kad igrac dodirne ground
        {
            Color c = collision.collider.GetComponent<SpriteRenderer>().color;
            if (IsColorBlack(c))
            {
                CanvasScript canvasScript = MainCanvas.GetComponent<CanvasScript>();
                if (canvasScript.score > 0)
                {
                    canvasScript.score--;
                    canvasScript.UpdateScore();
                }
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            onPlatform = true;      //ako stoji na platformi moze opet skoci
        }
    }
    //proverava da li je igrac pao van kamere
    void CheckGameOver()
    {
        if (transform.position.y < mainCam.transform.position.y - 6f)
        {
            GameOverNow();
        }
    }
    //unisti igraca i prikazi tekst na ekranu
    void GameOverNow()
    {
        Destroy(gameObject);
        gameOverText.text = "GAME OVER";
    }
}
