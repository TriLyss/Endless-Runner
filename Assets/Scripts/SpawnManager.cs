using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    private float spawnDelay = 2.0f;
    private float spawnInterval = 2.0f;
    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        InvokeRepeating("ObstacleSpawn", spawnDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Spawn Obstacle
    void ObstacleSpawn()
    {
        //Random obstacle for create
        int index = Random.Range(0, obstaclePrefabs.Length);
        Vector2 spawnLocation = new Vector2(20, Random.Range(-3, 4));

        // Create obstacle
        if (gameManager.gameOver == false)
        {
            Instantiate(obstaclePrefabs[index], spawnLocation, obstaclePrefabs[index].transform.rotation);
        }
       
    }
}
