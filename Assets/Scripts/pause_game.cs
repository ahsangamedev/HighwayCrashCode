using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class pause_game : MonoBehaviour
{
    [SerializeField] GameObject pauseBtn;
    [SerializeField] GameObject continueBtn;

    [SerializeField] GameObject restartBtn;

   


    private void Start()
    {
        continueBtn.SetActive(false);
    }

    public void pauseGame()
    {
        Time.timeScale = 0;
        pauseBtn.SetActive(false);
        continueBtn.SetActive(true);


        

    }

    public void continueGame()
    {

        Time.timeScale = 1;
        

        pauseBtn.SetActive(true);
        continueBtn.SetActive(false);
    }

    public void Restart_Game()
    {
        SceneManager.LoadScene("Level01");
    }
}
