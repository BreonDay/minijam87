using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameController : MonoBehaviour
{

    public float scoreToWin;
    public Stats playerStats;
    public Text scoreText;
    public Text healthText;
    public Text winText;
    public Text resetText;
    // Start is called before the first frame update
    void Start()
    {
        playerStats.init();
    }

    // Update is called once per frame
    void Update()
    {
        
        CheckForWinCondition();
        CheckForLoseCondition();

 
    }

    private void CheckForLoseCondition()
    {
        UpdateHealth();
        if (playerStats.currentHp <= 0)
        {
            SceneManager.LoadScene("Game");
        }
    }

    private void CheckForWinCondition()
    {

        UpdateScore();
        if (playerStats.currentScore >= scoreToWin)
        {
            winText.gameObject.SetActive(true);
            resetText.gameObject.SetActive(true);
            if (Input.GetAxis("Jump")>0)
            {
                SceneManager.LoadScene("Game");
            }
        }
    }

    private void UpdateScore()
    {
        scoreText.text ="Score: "+ playerStats.currentScore.ToString();
   
    }

    private void UpdateHealth()
    {

        healthText.text = "Health: " + playerStats.currentHp.ToString();

    }


}
