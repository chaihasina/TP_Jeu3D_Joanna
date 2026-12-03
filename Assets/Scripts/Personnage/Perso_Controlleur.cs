using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class Perso_Controlleur : MonoBehaviour
{
    [Header("Dash")]
    [SerializeField] float vitesseDash = 15f;
    [SerializeField] float dureeDash = 0.15f;

    [Header("Déplacement")]
    [SerializeField] float vitesseDeplacement = 5f;
    [SerializeField] float vitesseRotation = 200f;
    [SerializeField] float gravite = -9.81f;

         [Header("Déplacement")]
        [SerializeField] InputAction marcheAction;
        [SerializeField] InputAction AccAction;
        [SerializeField] InputAction interactAction;
         [SerializeField] InputAction curseurAction;
        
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
    bool dashEnCours;
    bool defaiteEnCours;
    float vitesseVerticale;

 void OnEnable()
    {
        curseurAction.Enable();
        marcheAction.Enable();
        AccAction.Enable();
        interactAction.Enable();
    }
    void OnDisable()
    {
        curseurAction.Disable();
        marcheAction.Disable();
        AccAction.Disable();
        interactAction.Disable();
    }

    
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (defaiteEnCours)
        {
            return;
        }

        deplacementTotal = Vector3.zero;

        Vector2 deplacementInput = marcheAction.ReadValue<Vector2>();
        bool dashInput = AccAction.WasPressedThisFrame();

        deplacementGeneral = transform.forward * deplacementInput.y * vitesseDeplacement;
        transform.RotateAround(
            characterController.bounds.center,
            Vector3.up,
            deplacementInput.x * vitesseRotation * Time.deltaTime);

        if (dashInput && !dashEnCours)
        {
            StartCoroutine(FaireDash());
        }

        if (dashEnCours)
        {
            deplacementGeneral = Vector3.zero;
        }

        if (characterController.isGrounded && vitesseVerticale < 0f)
        {
            vitesseVerticale = -2f;
        }
        else
        {
            vitesseVerticale += gravite * Time.deltaTime;
        }

        deplacementGravite = Vector3.up * vitesseVerticale;
        deplacementSpecial = Vector3.zero;
        deplacementTotal = deplacementGeneral + deplacementGravite + deplacementSpecial;
        characterController.Move(deplacementTotal * Time.deltaTime);

        float vitesseAnimation = deplacementInput.magnitude;
        if (dashEnCours)
        {
            vitesseAnimation = 6f;
        }
        animator.SetFloat("vitesse", vitesseAnimation, 0.12f, Time.deltaTime);
    }

    IEnumerator FaireDash()
    {
        dashEnCours = true;
        float temps = 0f;
        Vector3 direction = transform.forward;

        while (temps < dureeDash)
        {
            characterController.Move(direction * vitesseDash * Time.deltaTime);
            temps += Time.deltaTime;
            yield return null;
        }

        dashEnCours = false;
    }

    public IEnumerator JouerDefaite()
    {
        if (defaiteEnCours)
        {
            yield break;
        }

        defaiteEnCours = true;
        marcheAction.Disable();
        AccAction.Disable();
        interactAction.Disable();

        characterController.enabled = false;

        animator.ResetTrigger("perdu");
        animator.SetTrigger("perdu");
        yield return new WaitForSecondsRealtime(7f);
    }
}
