using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    bool isGameOver = false; // ADD THIS

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    public void RestartGame()
    {
        if (isGameOver) return; // STOP multiple calls

        isGameOver = true;
        Invoke("RestarteAfterTime", 2f);
    }

    void RestarteAfterTime()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameplayScence2.0");
    }
}