using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ClicObjet : MonoBehaviour
{
    [SerializeField] float distanceClic = 1000f;
    [SerializeField] AudioClip sonPorte;
    [SerializeField] TMP_Text messageErreur;
    [SerializeField] Animator animationBookcase;
    [SerializeField] List<GameObject> enigmes = new List<GameObject>();
    GameObject enigmeActive;
    GameObject journalActuel;

    void Awake()
    {
        foreach (GameObject enigme in enigmes)
        {
            enigme.SetActive(false);
        }
    }

    void Start()
    {
        if (messageErreur != null)
        {
            messageErreur.text = "";
        }
    }

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame ||
            gestion_scene.instance.etat != EtatJeu.jeu ||
            (enigmeActive != null && enigmeActive.activeInHierarchy))
        {
            return;
        }

        Camera cameraPrincipale = Camera.main;
        if (cameraPrincipale == null)
        {
            Camera[] cameras = Camera.allCameras;
            if (cameras.Length > 0)
            {
                cameraPrincipale = cameras[0];
            }
        }

        if (cameraPrincipale == null)
        {
            return;
        }

        Vector2 positionSouris = Mouse.current.position.ReadValue();
        Ray rayon = cameraPrincipale.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit touche, distanceClic))
        {
            GameObject objet = touche.collider.gameObject;

            if (objet.CompareTag("porte"))
            {
                AudioSource.PlayClipAtPoint(sonPorte, transform.position);
            }

            if (objet.name == "WoodCupboard03_door1")
            {
                Animator animationPorte = objet.GetComponent<Animator>();
                animationPorte.enabled = true;
                animationPorte.Play("porte_cabin_d", 0, 0f);
            }
            else if (objet.name == "WoodCupboard03_door2")
            {
                Animator animationPorte = objet.GetComponent<Animator>();
                animationPorte.enabled = true;
                animationPorte.Play("porte_cabin_g", 0, 0f);
            }
            else if (objet.CompareTag("journal_arrivee"))
            {
                journalActuel = objet;
                enigmeActive = enigmes[0];
                enigmeActive.SetActive(true);
            }
            else if (objet.CompareTag("enigmes"))
            {
                int numeroEnigme = int.Parse(objet.name) - 1;
                journalActuel = objet;
                enigmeActive = enigmes[numeroEnigme];
                enigmeActive.SetActive(true);
            }
            else if (objet.CompareTag("journal") || objet.CompareTag("interactif"))
            {
                Destroy(objet);
            }
            else
            {
                if (messageErreur != null)
                {
                    messageErreur.text = "Vous vous trompez !";
                }
            }
        }
    }

    public void FermerLettre()
    {
        if (enigmeActive == null)
        {
            return;
        }

        enigmeActive.SetActive(false);

        if (enigmeActive == enigmes[0])
        {
            animationBookcase.enabled = true;
            animationBookcase.Rebind();
            animationBookcase.Play("porte secrete_1", 0, 0f);
        }

        Destroy(journalActuel);
        enigmeActive = null;
        journalActuel = null;
    }
}