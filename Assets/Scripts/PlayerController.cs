using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    [SerializeField] private float jetpackSpeed;
    [SerializeField] private Vector2 gravityModifier = new Vector2(0, -20f);
    [SerializeField] private bool jetpackPressed;

    private Rigidbody2D playerRb;
    private GameManager gameManager;
    public AudioClip explosionSound;
    public AudioClip coinSound;
    private AudioSource playerAudio;

    public GameObject runParticle;
    public GameObject jetpackParticle;
    public GameObject explosionParticle;

 
    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        playerAudio = GetComponent<AudioSource>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Physics2D.gravity = gravityModifier;
    }

    void Update()
    {
        //Khi nhan hoac giu space cho jectpackpress
        if (Input.GetKey(KeyCode.Space) && !gameManager.gameOver)
        {
            jetpackPressed = true;
            SetParticles(false, true, false);
        }
        // Tha nut space de tat jectpackpress
        else if (Input.GetKeyUp(KeyCode.Space) && !gameManager.gameOver)
        {
            jetpackPressed = false;
            SetParticles(false, false, false);
        }
    }

    void FixedUpdate()
    {
        // Player bay len
        if (jetpackPressed == true && !gameManager.gameOver)
        {
            playerRb.AddForce(Vector2.up * jetpackSpeed, ForceMode2D.Force);
        }
    }

    //Set trang thai cho particles
    private void SetParticles(bool running, bool jetpacking, bool explosion = false)
    {
        runParticle.SetActive(running);
        jetpackParticle.SetActive(jetpacking);
        explosionParticle.SetActive(explosion);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //setactive for Run particle
        if (collision.gameObject.CompareTag("Ground") && !gameManager.gameOver)
        {
            SetParticles(true, false, false);
        }
            
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Obstacle"))
        {
            SetParticles(false, false, true);
            Debug.Log("Game Over");
            Destroy(other.gameObject);
            playerAudio.PlayOneShot(explosionSound, 1.0f);          
            gameManager.GameOver();
        }


        else if (other.gameObject.CompareTag("Coin"))
        {
            playerAudio.PlayOneShot(coinSound, 1.0f);
            gameManager.coinCount++;
            Destroy(other.gameObject);
        }
    }

}
