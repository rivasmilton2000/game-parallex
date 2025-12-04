using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;//importamos los componentes de interfaz
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //[Range (0f, 0.20f)] //si deseamos limitar a los usuarios
    public float parallaxSpeed = 0.05f; //Inicializamos la variable

    public float scaleTime = 4f;
    public float scaleInc = 0.25f;

    public RawImage background;
    public RawImage platform;
    public GameObject uiIdle;
    public GameObject uiScore;

    public enum GameState { Idle, Playing, Ended };
    public GameState gameState = GameState.Idle;
    public Text pointsText;

    public GameObject player;
    public GameObject enemyGenerator;

    private AudioSource musicPlayer;
    private int points = 0;
    void Start()
    {
        musicPlayer = GetComponent<AudioSource>();
    }

    public void IncreasePoints() {
        pointsText.text = (++points).ToString();
    }

    void Update()
    {
        //Comienza la partida
        if (gameState == GameState.Idle && (Input.GetKeyDown("up") || Input.GetMouseButtonDown(0)))
        {
            gameState = GameState.Playing;
            uiIdle.SetActive(false);
            uiScore.SetActive(true);
            player.SendMessage("UpdateState", "PlayerRun");
            enemyGenerator.SendMessage("StartGenerator");
            musicPlayer.Play();
            InvokeRepeating("GameTimeScale", scaleTime, scaleTime);
        }
        else if (gameState == GameState.Playing)
        {
            Parallax();
        }
        else if (gameState == GameState.Ended) {
            if (Input.GetKeyDown("up") || Input.GetMouseButtonDown(0)) {
                ResetTimeScale();
                RestartGame();
            }
        }
    }


    void Parallax()
    {
        float finalSpeed = parallaxSpeed * Time.deltaTime; //Deltatime es una valor estándar de velocidad
        background.uvRect = new Rect(background.uvRect.x + finalSpeed, 0f, 1f, 1f);//asignamos velocidad al fondo
        platform.uvRect = new Rect(platform.uvRect.x + finalSpeed * 4, 0f, 1f, 1f);//asignamos velocidad al suelo

    }

    public void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void ResetTimeScale(float newTimeScale = 1f)
    {
        CancelInvoke("GameTimeScale");
        Time.timeScale = newTimeScale;
        Debug.Log("Ritmo reestablecido: " + Time.timeScale.ToString());
    }

    void GameTimeScale() {
        Time.timeScale += scaleInc;
        Debug.Log("Ritmo incrementado: " + Time.timeScale.ToString());

    }
}