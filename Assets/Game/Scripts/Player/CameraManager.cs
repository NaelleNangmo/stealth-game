using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    InputManager inputManager;
    PlayerMovement playerMovement;

    public Transform playerTransform; // L'objet que la caméra suit
    public Transform cameraPivot;    // L'objet qui tourne de haut en bas
    private Vector3 camFollowVelocity = Vector3.zero;

    [Header("Camera Movement and Rotation")]
    public float camFollowSpeed = 0f;
    public float camLookSpeed = 0.1f;
    public float camPivotSpeed = 0.1f;

    public float lookAngle;  // Rotation Gauche/Droite
    public float pivotAngle; // Rotation Haut/Bas

    public float minimumPivotAngle = -30f;
    public float maximumPivotAngle = 30f;

    void Awake()
    {
        // On cache le curseur pour le confort de jeu
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // On trouve automatiquement le joueur
        playerTransform = FindObjectOfType<PlayerManager>().transform;
        // inputManager = FindObjectOfType<InputManager>();
        // playerMovement = FindObjectOfType<PlayerMovement>();
    }


    void Update()
    {
        inputManager = FindObjectOfType<InputManager>();
        //playerMovement = FindObjectOfType<PlayerMovement>();

    }

    // Cette fonction sera appelée par le PlayerManager
    public void HandleAllCameraMovement()
    {
        FollowTarget();
        RotateCamera();
    }

    private void FollowTarget()
    {
        // Suivi fluide de la position du joueur
        Vector3 targetPosition = Vector3.SmoothDamp(transform.position, playerTransform.position, ref camFollowVelocity, camFollowSpeed);
        transform.position = targetPosition;
    }

    private void RotateCamera()
    {
        Vector3 rotation;
        Quaternion targetRotation;

        // Calcul des angles basés sur l'input de la souris (cameraInputX/Y dans ton InputManager)
        lookAngle = lookAngle + (inputManager.cameraInputX * camLookSpeed);
        pivotAngle = pivotAngle - (inputManager.cameraInputY * camPivotSpeed);

        // On limite l'angle vertical pour ne pas faire de 360° avec la tête
        pivotAngle = Mathf.Clamp(pivotAngle, minimumPivotAngle, maximumPivotAngle);

        // Rotation Gauche/Droite (On tourne l'objet CameraManager entier)
        rotation = Vector3.zero;
        rotation.y = lookAngle;
        targetRotation = Quaternion.Euler(rotation);
        transform.rotation = targetRotation;

        // Rotation Haut/Bas (On ne tourne QUE le Pivot interne)
        rotation = Vector3.zero;
        rotation.x = pivotAngle;
        targetRotation = Quaternion.Euler(rotation);
        cameraPivot.localRotation = targetRotation;
    }
}
