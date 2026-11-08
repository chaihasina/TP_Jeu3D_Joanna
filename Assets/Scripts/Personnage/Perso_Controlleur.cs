using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class Perso_Controlleur : MonoBehaviour
{
         [Header("Déplacement")]
        [SerializeField] InputAction marcheAction;
        [SerializeField] InputAction AccAction;
        [SerializeField] InputAction dashAction;
        [SerializeField] InputAction interactAction;
        [SerializeField] InputAction SurpriseAction;
        
            [Header("Calcul déplacements")]
    Vector3 deplacementTotal = Vector3.zero; // Le déplacement total du joueur, combinant le mouvement, la gravité et les forces spéciales
    Vector3 deplacementGeneral = Vector3.zero; // Le déplacement calculé à partir des entrées du joueur
    Vector3 deplacementGravite = Vector3.zero; // Le déplacement vertical calculé à partir de la gravité
    Vector3 deplacementSpecial = Vector3.zero;

 [Header("autres scripts du perso")]
   // SanteJoueur santeJoueur;
   // DeplacementJoueur deplacementJoueur;
   // InteractionJoueur interactionJoueur;
    CharacterController characterController;
    Animator animator;

 void OnEnable()
    {
        marcheAction.Enable();
        AccAction.Enable();
        dashAction.Enable();
        interactAction.Enable();
        SurpriseAction.Enable();
    }
    void OnDisable()
    {
        marcheAction.Disable();
        AccAction.Disable();
        dashAction.Disable();
        interactAction.Disable();
        SurpriseAction.Disable();
    }

    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
