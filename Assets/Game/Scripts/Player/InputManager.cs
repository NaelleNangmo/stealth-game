using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;

    AnimatorManager animatorManager;

    PlayerMovement playerMovement;

    public float moveAmount; 
    public Vector2 movementInput;
    public float verticalInput;
    public float horizontalInput;

    private Vector2 cameraInput; 

    public float cameraInputX;
    public float cameraInputY;

    public bool bInput; // État du bouton de sprint

    void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerMovement = GetComponent<PlayerMovement>();
    }

    void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();
            playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();

            playerControls.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();
            
            // Gestion du bouton B pour le sprint
            playerControls.PlayerActions.B.performed += i => bInput = true;
            playerControls.PlayerActions.B.canceled += i => bInput = false;
        }
        playerControls.Enable();
    }

    void OnDisable()
    {
        playerControls.Disable();
    }

    public void HandleAllInputs()
    {
        HandleMovementInput();
        HandleSprintInput();
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;

        //
        cameraInputX = cameraInput.x;
        cameraInputY = cameraInput.y;

        // Calcul de la force du mouvement pour les transitions
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
        animatorManager.UpdateAnimValues(0, moveAmount, playerMovement.isRunning);
    }

    private void HandleSprintInput()
    {
        // On ne court que si on appuie sur B ET qu'on bouge le joystick
        if (bInput && moveAmount > 0.5f)
            playerMovement.isRunning = true;
        else
            playerMovement.isRunning = false;
    }
}