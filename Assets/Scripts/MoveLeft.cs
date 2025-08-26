using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    [SerializeField] private float speed;
    private float leftBound = -13;
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        //Obstacle move left
        if (gameManager.gameOver == false)
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime, Space.World);
        }
         // Destroy game object when out of the scene
        if(transform.position.x < leftBound)
        {
            Destroy(gameObject);
        }
    }
}
