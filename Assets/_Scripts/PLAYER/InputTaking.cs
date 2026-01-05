using UnityEngine;
using UnityEngine.InputSystem;

public class InputTaking : MonoBehaviour
{
    public static InputTaking Instance;


    [HideInInspector] public float moveInput;
    private void Awake()
    {
        Instance = this;
    }

    public void InputHandler(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<float>();
    }
}
