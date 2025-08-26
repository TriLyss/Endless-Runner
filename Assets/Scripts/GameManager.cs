using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public int coinCount;
    public bool gameOver;
    public GameObject endGame;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        coinText.text = "Coin: " + coinCount;
    }

    public void GameOver()
    {
        gameOver = true;
        endGame.SetActive(true);
    }

    public void HomeButtom()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void RestartButton()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitButton()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }



}
