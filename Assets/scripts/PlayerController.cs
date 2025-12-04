using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public GameObject game;
    public GameObject enemyGenerator;
    private Animator animator; //obtenemos el componente animator en una variable.

    public AudioClip jumpClip;
    public AudioClip dieClip;
    public AudioClip pointClip;

    private AudioSource audioPlayer;

    private float startY;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioPlayer = GetComponent<AudioSource>();
        startY = transform.position.y;
    }

    void Update()
    {
        bool isGrounded = transform.position.y == startY;
        bool userAction = Input.GetKeyDown("up") || Input.GetMouseButtonDown(0);
        bool gamePlaying = game.GetComponent<GameManager>().gameState == GameManager.GameState.Playing;
        if (isGrounded && gamePlaying && userAction)
        {
            UpdateState("PlayerJump");
            audioPlayer.clip = jumpClip;
            audioPlayer.Play();
        }
        if (gamePlaying && (Input.GetKeyDown("up") || Input.GetMouseButtonDown(0)))
        {
            UpdateState("PlayerJump");
        }

    }

    public void UpdateState(string state = null)
    {
        //le pasaremos parámetros a este método
        //creamos este método público, que será actualizado desde el script GameController.
        if (state != null)
        {//Comprobamos el estado
            animator.Play(state);//pasamos el nombre de la animación.
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            UpdateState("PlayerDie");
            game.GetComponent<GameManager>().gameState = GameManager.GameState.Ended;
            enemyGenerator.SendMessage("CancelGenerator");
            game.SendMessage("ResetTimeScale", 1f);

            game.GetComponent<AudioSource>().Stop();
            audioPlayer.clip = dieClip;
            audioPlayer.Play();
        }
        else if (other.gameObject.tag == "PointCollider")
        {
            game.SendMessage("IncreasePoints");
            audioPlayer.clip = pointClip;
            audioPlayer.Play();
        }

    }
}