using UnityEngine;
using UnityEngine.InputSystem;

public class ClicObjet : MonoBehaviour
{
    [SerializeField] float distanceClic = 5f;

    void Update()
    {
        if (Mouse.current == null ||
            !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Debug.Log("Clic gauche détecté", this);

        if (gestion_scene.instance == null)
        {
            Debug.LogError("gestion_scene.instance est null", this);
            return;
        }

        if (gestion_scene.instance.etat != EtatJeu.jeu)
        {
            Debug.Log("Clic ignore : état du jeu = " + gestion_scene.instance.etat, this);
            return;
        }

        Camera cameraPrincipale = Camera.main;
        if (cameraPrincipale == null)
        {
            Debug.LogError("Aucune caméra tag MainCamera n'a été trouvée", this);
            return;
        }

        Vector2 positionSouris = Mouse.current.position.ReadValue();
        Ray rayon = cameraPrincipale.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit touche, distanceClic))
        {
            Debug.Log("Objet touch : " + touche.collider.name, touche.collider.gameObject);
            Transform objet = touche.collider.transform;

            while (objet != null)
            {
                if (objet.CompareTag("journal") || objet.CompareTag("interactif"))
                {
                    Debug.Log("Obj détruit : " + objet.name, objet.gameObject);
                    Destroy(objet.gameObject);
                    break;
                }

                objet = objet.parent;
            }
        }
        else
        {
            Debug.Log("Aucun objet touché par le Raycast", this);
        }
    }
}