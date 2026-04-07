using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    public Rigidbody2D player2d;
    public float jumpForce = 1f;
    public TextMeshProUGUI gameOvertext;

    public TextMeshProUGUI scoreText;
    public bool isGameOver = false;
    public Button restartButton;
    public float bottomLimt = -7.0f;
    public float topLimit = 4.0f;
    int score = 0;

    public GameObject titleScreen ;

    public SpawnManager spawnManager;

    public static PlayerController Instance;
    private bool gameStarted  = false;

    void Awake() => Instance = this;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Time.timeScale = 0f;
        player2d = GetComponent<Rigidbody2D>();

        gameOvertext.gameObject.SetActive(false);

        // play.onClick.AddListener(PlayGame);

        restartButton.onClick.AddListener(RestartGame);
        restartButton.gameObject.SetActive(false);
        titleScreen.gameObject.SetActive(true); 
        gameStarted= false;

        UpdateScoreText();
    }

    
    void Update()
    {
        if (isGameOver) return;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0) )
        {


            player2d.linearVelocity = Vector2.zero;
            player2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        }

        if (transform.position.y < bottomLimt || transform.position.y > topLimit)
        {
            GameOver();

        }


    }
    
    public void Play()
    { gameStarted = true;
      Time.timeScale = 1f;
      titleScreen.gameObject.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
        Debug.Log("Here");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // collision.gameObject is how you access the pipe
        if (collision.gameObject.CompareTag("pipe"))
        {
            GameOver();

            Debug.Log("Bonk! Game Over");


        }



    }



    public void GameOver()
    {
        isGameOver = true;
        gameOvertext.gameObject.SetActive(true);
        Time.timeScale = 0; // Freeze the 
        restartButton.gameObject.SetActive(true);
    }



    public void RestartGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
 




    public void UpdateScore(int addToScore)
    {   if(!gameStarted || isGameOver) return;
        score += addToScore;

        UpdateScoreText();
        if (score % 5 == 0)
        {
            spawnManager.increaseTheDifficulty();
        }
    }
    void UpdateScoreText()
    {
        scoreText.text = "Score:" + score;
    }




}
