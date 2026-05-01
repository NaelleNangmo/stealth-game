using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorManager : MonoBehaviour
{
    Animator animator;
    private int horizontal;
    private int vertical;

    void Awake()
    {
        animator = GetComponent<Animator>();
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");
    }

    public void UpdateAnimValues(float horizontalMovement, float verticalMovement, bool isSprinting)
    {
        float snappedHorizontal;
        float snappedVertical;

       #region Snapped Horizontal
        // Ce bloc permet d'arrondir les valeurs de mouvement latéral pour l'Animator.
        // On évite ainsi que l'animation "flotte" entre deux états.

        if (horizontalMovement > 0f && horizontalMovement < 0.55f)
        {
            // Le joueur pousse légèrement vers la droite (Marche latérale)
            snappedHorizontal = 0.5f;
        }
        else if (horizontalMovement > 0.55f)
        {
            // Le joueur pousse à fond vers la droite (Course latérale)
            snappedHorizontal = 1f;
        }
        else if (horizontalMovement < 0f && horizontalMovement > -0.55f)
        {
            // Le joueur pousse légèrement vers la gauche
            snappedHorizontal = -0.5f;
        }
        else if (horizontalMovement < -0.55f)
        {
            // Le joueur pousse à fond vers la gauche
            snappedHorizontal = -1f;
        }
        else
        {
            // L'input est proche de zéro, le personnage reste de face (Idle latéral)
            snappedHorizontal = 0f;
        }
        #endregion

       #region Snapped Vertical
        // Si on avance légèrement (Marche)
        if (verticalMovement > 0f && verticalMovement < 0.55f) 
        {
            snappedVertical = 0.5f; // Déclenche l'animation "Walking" à Pos Y: 0.5
        }
        // Si on avance pleinement (Course)
        else if (verticalMovement > 0.55f) 
        {
            snappedVertical = 1f; // Déclenche l'animation "Running" (ou transition vers le sprint)
        }
        // Si on recule légèrement
        else if (verticalMovement < 0f && verticalMovement > -0.55f) 
        {
            snappedVertical = -0.5f; // Déclenche la marche arrière (vérifie que Pos Y est à -0.5 dans Unity)
        }
        // Si on recule pleinement
        else if (verticalMovement < -0.55f) 
        {
            snappedVertical = -1f; // Déclenche la course arrière
        }
        // Si on ne bouge pas
        else 
        {
            snappedVertical = 0f; // Idle
        }
        #endregion

        // Si on sprint et qu'on avance (valeur positive), on boost à 2
        
        if (isSprinting && snappedVertical > 0)
        {
            snappedVertical = 2f;
            snappedHorizontal = horizontalMovement;
        }

        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);
    }
}