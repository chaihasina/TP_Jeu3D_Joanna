using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.AI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class Perso_Controlleur : MonoBehaviour
{
    [Header("Dash")]
    [SerializeField] float vitesseDash = 15f;
    [SerializeField] float dureeDash = 0.15f;

    [Header("Déplacement")]
    [SerializeField] float vitesseDeplacement = 5f;
    [SerializeField] float vitesseRotation = 200f;
    [SerializeField] float gravite = -9.81f;

    [Header("Effet quand un agent approche")]
    [SerializeField] float distanceAlerte = 10f;
    [SerializeField] float pitchAlerte = 0.65f;
    [SerializeField] Color couleurAlerte = Color.red;
    [SerializeField] AudioSource audioAlerte;
    [SerializeField] Volume volumeProximite;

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
    NavMeshAgent[] agents;
    ColorAdjustments ajustementsCouleur;
    Vignette vignette;
    Color couleurFiltreCible = Color.white;
    float intensiteVignetteCible;
    float pitchInitial;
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
        agents = FindObjectsByType<NavMeshAgent>();
        pitchInitial = audioAlerte.pitch;

        VolumeProfile profil = volumeProximite.profile;
        ajustementsCouleur = profil.Add<ColorAdjustments>(true);
        vignette = profil.Add<Vignette>(true);

        ajustementsCouleur.colorFilter.overrideState = true;
        vignette.intensity.overrideState = true;
        ActiverPostTraitementCamera();
        StartCoroutine(SurveillerProximite());
    }

    // Update is called once per frame
    void Update()
    {
        ajustementsCouleur.colorFilter.value = Color.Lerp(
            ajustementsCouleur.colorFilter.value,
            couleurFiltreCible,
            Time.deltaTime * 5f);
        vignette.intensity.value = Mathf.Lerp(
            vignette.intensity.value,
            intensiteVignetteCible,
            Time.deltaTime * 5f);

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

    IEnumerator SurveillerProximite()
    {
        while (true)
        {
            ActiverPostTraitementCamera();
            bool agentProche = false;
            foreach (NavMeshAgent agent in agents)
            {
                if (agent != null && agent.isActiveAndEnabled &&
                    Vector3.Distance(transform.position, agent.transform.position) < distanceAlerte)
                {
                    agentProche = true;
                    break;
                }
            }

            if (agentProche)
            {
                audioAlerte.pitch = pitchAlerte;
                couleurFiltreCible = couleurAlerte;
                intensiteVignetteCible = Random.Range(0.2f, 0.28f);
            }
            else
            {
                audioAlerte.pitch = pitchInitial;
                couleurFiltreCible = Color.white;
                intensiteVignetteCible = 0f;
            }

            yield return new WaitForSeconds(0.1f);
        }
    }

    void ActiverPostTraitementCamera()
    {
        Camera cameraActive = Camera.main;
        if (cameraActive == null)
        {
            return;
        }

        UniversalAdditionalCameraData donneesCamera = cameraActive.GetComponent<UniversalAdditionalCameraData>();
        if (donneesCamera != null)
        {
            donneesCamera.renderPostProcessing = true;
        }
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
