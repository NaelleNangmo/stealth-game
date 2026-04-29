using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    InputManager inputManager;
    PlayerMovement playerMovement;
    AnimatorManager animatorManager;

    void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerMovement = GetComponent<PlayerMovement>();
        animatorManager = GetComponent<AnimatorManager>();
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
        // On met à jour l'animation selon les inputs réels
        animatorManager.UpdateAnimValues(inputManager.horizontalInput, inputManager.verticalInput, playerMovement.isRunning);
    }
}