using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    InputManager inputManager;
    PlayerMovement playerMovement;
    AnimatorManager animatorManager;

    CameraManager cameraManager;

    void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>();
        animatorManager = GetComponent<AnimatorManager>();

        cameraManager = FindObjectOfType<CameraManager>();
    }

    void Update()
    {
        // On lit les touches à chaque image
        inputManager.HandleAllInputs();

    }

    void FixedUpdate()
    {
        // On bouge le corps physique
        playerMovement.HandleAllMovement();
    }

    void LateUpdate()
    {
        // On bouge la caméra après que le joueur ait bougé
        cameraManager.HandleAllCameraMovement();

        // On met à jour l'animation selon les inputs réels
        animatorManager.UpdateAnimValues(inputManager.horizontalInput, inputManager.verticalInput, playerMovement.isRunning);
    }
}