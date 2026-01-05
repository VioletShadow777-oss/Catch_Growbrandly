using UnityEngine;
using UnityEngine.Windows;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    [Space]
    [Tooltip("Applied this bool for Tea game of Game Raft. " +
        "Because the cup of tea will not Show any animation " +
        "and I want to seemlessly stop and start the animation for any future game of this type")]
    public bool characterFlip;
    

    private float _input;
    float playerYRotaion;

    #region Components
    [Header("Components")]
    public BagSystem bagSystem;
    #endregion
    private void Start()
    {

    }

    private void Update()
    {
        _input = InputTaking.Instance.moveInput;

        if (GameManager.instance.isGameStarted == true &&
            GameManager.instance.isGameOver == false)
        {
            Movement();
            CharacterFlip();
        }
    }



    #region Movement
    // This method handles Left and Right Movement of the Player
    private void Movement()
    {
        

            transform.Translate(transform.right * playerSpeed * _input * Time.deltaTime);


            // Clipping player x Position
            if (transform.position.x > 6)
            {
                transform.position = new Vector2(5.99f, -2);
            }
            else if (transform.position.x < -6)
            {
                transform.position = new Vector2(-5.99f, -2);
            }
        
    }
    #endregion

    

    #region Character Flip
    // Handles the Character Flip
    private void CharacterFlip()
    {
        if(characterFlip == true)
        {
            if (_input < 0)
            {
                playerYRotaion = Mathf.MoveTowards(playerYRotaion, 180, 1800 * Time.deltaTime);
            }
            else if (_input > 0)
            {
                playerYRotaion = Mathf.MoveTowards(playerYRotaion, 0, 1800 * Time.deltaTime);


            }
        }
        else
        {
            return;
        }

            transform.rotation = Quaternion.Euler(0, playerYRotaion, 0);
    }
    #endregion

    #region Trigger Events
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Object"))
        {
            // Updates the Score
            GameManager.instance.UpdateScore();

            // Appears Bag
            bagSystem.BagAppear();

            // Plays Catch sound
            AudioManager.Instance.PlayCatchSound();
        }
    }
    #endregion

}
