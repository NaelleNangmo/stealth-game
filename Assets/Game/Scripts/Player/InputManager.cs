using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;

    PlayerMovement playerMovement;

    public float moveAmount;
    public Vector2 movementInput;
    public float verticalInput;
    public float horizontalInput;

    private Vector2 cameraInput;

    public float cameraInputX;
    public float cameraInputY;

    public bool bInput; // État du bouton de sprint (B manette / Shift clavier)

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();

            // Lecture du stick gauche / WASD pour le déplacement
            playerControls.PlayerMovement.Movement.performed += i => movementInput = i.ReadValue<Vector2>();


            playerControls.PlayerMovement.CameraMovement.performed += i => cameraInput = i.ReadValue<Vector2>();

            // Gestion du sprint : bouton B (manette) ou Shift (clavier)
            playerControls.PlayerActions.B.performed += i => bInput = true;
            playerControls.PlayerActions.B.canceled  += i => bInput = false;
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
        verticalInput   = movementInput.y;
        horizontalInput = movementInput.x;

        // Lecture des axes caméra pour que CameraManager puisse les utiliser
        cameraInputX = cameraInput.x;
        cameraInputY = cameraInput.y;

        // Force globale du mouvement (utilisée pour les transitions d'animation et le sprint)
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));


    }

    private void HandleSprintInput()
    {
        // On ne court que si le bouton sprint est enfoncé ET que le joueur bouge
        if (bInput && moveAmount > 0.5f)
            playerMovement.isRunning = true;
        else
            playerMovement.isRunning = false;
    }
}