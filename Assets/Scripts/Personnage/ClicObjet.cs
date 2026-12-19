using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ClicObjet : MonoBehaviour
{
    [SerializeField] float distanceClic = 5f;
    [SerializeField] TMP_Text messageErreur;
    [SerializeField] PortesTeleportation porteArrivee;
    [SerializeField] GameObject premiereEnigme;
    GameObject journalArrivee;

    void Start()
    {
        messageErreur.text = "";
    }

    void Update()
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame ||
            gestion_scene.instance.etat != EtatJeu.jeu ||
            premiereEnigme.activeInHierarchy)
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
        messageErreur.text = "";

        if (Physics.Raycast(rayon, out RaycastHit touche, distanceClic))
        {
            GameObject objet = touche.collider.gameObject;

            if (objet.CompareTag("journal_arrivee"))
            {
                journalArrivee = objet;
                premiereEnigme.SetActive(true);
            }
            else if (objet.CompareTag("journal") || objet.CompareTag("interactif"))
            {
                Destroy(objet);
            }
            else
            {
                messageErreur.text = "Vous vous trompez !";
            }
        }
    }

    public void FermerLettre()
    {
        premiereEnigme.SetActive(false);
        porteArrivee.DeclencherAnimation();
        Destroy(journalArrivee);
    }
}