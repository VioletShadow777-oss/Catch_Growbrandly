using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    [Header("Components")]
    private Animator playerAnimator;


    private float _input;

    private void Start()
    {
        playerAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        _input = InputTaking.Instance.moveInput;

        if (GameManager.instance.isGameStarted == true &&
            GameManager.instance.isGameOver == false)
        {
            AnimationHandler();
        }

        AnimationStopper();


    }


    #region Animation
    // Handles the Animation
    private void AnimationHandler()
    {
        if (_input == 0)
        {
            playerAnimator.SetBool("run_b", false);
        }
        else if (_input != 0)
        {
            playerAnimator.SetBool("run_b", true);

        }

        
    }

    // Stops Animations as per need
    private void AnimationStopper()
    {
        // Stops Running Animation When game is Over
        if (GameManager.instance.isGameOver == true)
        {
            playerAnimator.SetBool("run_b", false);

        }
    }
    #endregion
}
