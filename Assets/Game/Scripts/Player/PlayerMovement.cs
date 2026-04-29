using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    InputManager inputManager;
    Rigidbody playerRigidbody;

    [Header("Movement Settings")]
    public Transform camObject;
    public float walkingSpeed = 2f;
    public float runningSpeed = 5f;
    public float rotationSpeed = 15f;

    [Header("Flags")]
    public bool isRunning;

    Vector3 moveDirection;

    void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
    }

    public void HandleAllMovement()
    {
        HandleMovement();
        HandleRotation();
    }

    void HandleMovement()
    {
        // 1. Calcul de direction par rapport à la caméra
        moveDirection = camObject.forward * inputManager.verticalInput;
        moveDirection += camObject.right * inputManager.horizontalInput;
        moveDirection.Normalize();
        moveDirection.y = 0;

        // 2. Choix de la vitesse
        float currentSpeed = isRunning ? runningSpeed : walkingSpeed;

        // 3. Application de la vitesse uniquement si on bouge
        if (inputManager.moveAmount > 0.1f)
        {
            moveDirection *= currentSpeed;
        }
        else
        {
            moveDirection = Vector3.zero;
        }

        // 4. On applique la vélocité (on ne remultiplie plus ici !)
        playerRigidbody.velocity = moveDirection;
    }

    void HandleRotation()
    {
        Vector3 targetDirection = Vector3.zero;
        targetDirection = camObject.forward * inputManager.verticalInput;
        targetDirection += camObject.right * inputManager.horizontalInput;
        targetDirection.Normalize();
        targetDirection.y = 0;

        if (targetDirection == Vector3.zero)
            targetDirection = transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}