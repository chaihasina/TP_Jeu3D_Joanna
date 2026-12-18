using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class DeplacementNavMesh : MonoBehaviour
{
    [Header("Etat")]
    [SerializeField] bool peutBouger = true;

    NavMeshAgent agent;

    [Header("Cible")]
    [SerializeField] GameObject joueur;

    [Header("Paramètres de mouvement")]
    [SerializeField] float distancePoursuite = 5f;
    [SerializeField] float vitessePoursuite = 2f;
    [SerializeField] float vitesseRetour = 3f;
    [SerializeField] float vitesseRotation = 200f;
    Vector3 positionInitiale;

    [Header("Composants")]
    [SerializeField] Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.angularSpeed = vitesseRotation;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        positionInitiale = transform.position;
    }

    void Update()
    {
        if (peutBouger && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            GererDeplacement();
        }
    }

    void GererDeplacement()
    {
        Vector3 direction = joueur.transform.position - transform.position;
        float distance = direction.magnitude;

        if (distance < distancePoursuite)
        {
            agent.speed = vitessePoursuite;
            agent.SetDestination(joueur.transform.position);
        }
        else
        {
            agent.speed = vitesseRetour;
            agent.SetDestination(positionInitiale);
        }

        if (animator != null)
        {
            animator.SetFloat("vitesse", agent.velocity.magnitude);
        }
    }

}
