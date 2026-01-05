using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    #region Score Variables
    [Header("Score")]
    [Tooltip("This is the score that will increase for each catch")]
    [SerializeField] private float scoreIncrement;
    [SerializeField] private TextMeshProUGUI scoreText;
    private float scoreNumber;
    [Space]
    #endregion

    #region Player Health Counter
    [Header("Health system")]
    [SerializeField] private float currentHealth;
    [SerializeField] private TextMeshProUGUI healthNumberText;
    [SerializeField] private bool isTesting;
    [Space]
    #endregion

    #region Game Over variables
    [Header("Game Over Variables")]
    public bool isGameOver;
    [SerializeField] public GameObject gameOverPanel;
    [SerializeField] private ObjectSpawner objectSpawner;
    [Space]
    #endregion

    #region Start Game Variables
    [Header("Start Game Variables")]
    [SerializeField] private GameObject startGamePanel;
    public bool isGameStarted;

    #endregion

    #region Script Components
    [SerializeField] private DiscountCalculation discountCalculation;
    #endregion

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        isGameOver = false;
        gameOverPanel.SetActive(false);

        startGamePanel.SetActive(true);

        // Gameplay sound
        AudioManager.Instance.gameplaySource.volume = 1.0f; // Set the volume at full
        AudioManager.Instance.PlayGameplaySound();
        
    }

    private void Update()
    {
        
    }




    #region Score
    // This Method handles scoring
    // Will be called from Player script
    public void UpdateScore()
    {
        // Updated the scoreNumber
        scoreNumber += scoreIncrement;

        if(scoreText != null)
        {
            // Now Update the Text
            scoreText.text = scoreNumber.ToString();

            

        }

       
    }
    #endregion

    #region Health
    // Will Be called from Sensor Script
    public void HealthDecrease()
    {
        if(isTesting == false && 
           healthNumberText != null &&
           currentHealth > 0)
        {
            currentHealth--;
            healthNumberText.text = currentHealth.ToString();


        }

        // Turing "isGameOver" bool true when health is 0

        if(currentHealth == 0)
        {
            isGameOver = true;

            // Executing all the game over tasks
            GameOver();
        }


    }
    #endregion

    #region Game Over
    // Everything Happens when game is over are codded here
    public void GameOver()
    {
        if(isGameOver == true)
        {
            gameOverPanel.SetActive(true);

            // Calculates the Discount and Shows the text output
            discountCalculation.GetFinalDiscount(scoreNumber);

            // Plays Congratulations sound
            AudioManager.Instance.PlayCongratulationSound();

        }
    }
    #endregion

    #region Start Game
    // Starts the Game
    public void StartGame(InputAction.CallbackContext context)
    {
        if(context.performed &&
            isGameOver == false &&
            isGameStarted == false)
        {
            isGameStarted = true;

            // starts the spawning
            StartCoroutine(objectSpawner.SpawningCoroutine());

            // disabling the Start Game Panel
            startGamePanel.SetActive(false);

            // Plays the start Game sound
            AudioManager.Instance.PlayStartSound();

            AudioManager.Instance.gameplaySource.volume = 0.3f; // Set the volume at 30%
        }
        

    }
    #endregion

    #region Restart Game
    // Restarts the game
    public void RestartGame(InputAction.CallbackContext context)
    {
        if(context.performed &&
            isGameOver == true)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    #endregion
}
