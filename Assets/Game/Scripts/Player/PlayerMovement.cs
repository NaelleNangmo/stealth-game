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
    public bool isGrounded;

    


    [Header("Gravity")]

    public float gravity = -9.81f;
    public float fallspeed = 5f;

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
        ApplyGravity();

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
        
        // CORRECTION ICI : On utilise le Rigidbody pour conserver la gravité actuelle (y)
        // tout en appliquant notre direction de mouvement (x et z)
        Vector3 velocity = moveDirection;
        velocity.y = playerRigidbody.velocity.y; 

        // 4. On applique la vélocité finale au Rigidbody
        playerRigidbody.velocity = velocity;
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

    void ApplyGravity()
    {
        if(!isGrounded)
        {
            Vector3 currentVelocity = playerRigidbody.velocity;
            currentVelocity.y += gravity * Time.deltaTime;
            playerRigidbody.velocity = currentVelocity;
            
        }
    }

 
    private void OnCollisionStay(Collision collision)
    {
        isGrounded = true;
    }

    private void OnCollisionExit(Collision collision) 
    {
        isGrounded = false;
    }
}