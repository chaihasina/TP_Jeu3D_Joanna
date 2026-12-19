using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DeplacementNavMesh : MonoBehaviour
{
    [Header("Etat")]
    [SerializeField] bool peutBouger = true;

    NavMeshAgent agent;
    Animator animator;

    [Header("Cible")]
    [SerializeField] GameObject joueur;

    [Header("Paramètres de mouvement")]
    [SerializeField] float distancePoursuite = 5f;
    [SerializeField] float vitessePoursuite = 2f;
    [SerializeField] float vitesseRetour = 3f;
    [SerializeField] float vitesseRotation = 200f;
    [SerializeField] AudioClip sonProximite;
    bool sonProximiteJoue;
    Vector3 positionInitiale;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        agent.angularSpeed = vitesseRotation;
        positionInitiale = transform.position;

        CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
        Vector3 echelle = transform.lossyScale;
        capsule.radius = agent.radius / Mathf.Max(echelle.x, echelle.z);
        capsule.height = agent.height / echelle.y;
        capsule.center = Vector3.up * (capsule.height / 2f);
    }

    void Update()
    {
        if (peutBouger)
        {
            GererDeplacement();
        }
    }

    void GererDeplacement()
    {
        if (agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            Vector3 direction = joueur.transform.position - transform.position;
            float distance = direction.magnitude;

            if (distance < distancePoursuite)
            {
                if (!sonProximiteJoue)
                {
                    AudioSource.PlayClipAtPoint(sonProximite, transform.position);
                    sonProximiteJoue = true;
                }

                agent.speed = vitessePoursuite;
                agent.SetDestination(joueur.transform.position);
            }
            else
            {
                sonProximiteJoue = false;
                agent.speed = vitesseRetour;
                agent.SetDestination(positionInitiale);
            }

            animator.SetFloat("vitesse", agent.velocity.magnitude);
        }
    }

}
