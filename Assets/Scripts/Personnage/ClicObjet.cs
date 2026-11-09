using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClicObjet : MonoBehaviour
{
    [SerializeField] Camera cameraJeu;
    [SerializeField] TMP_Text texteMessage;
    [SerializeField] float distanceClic = 5f;

    void Awake()
    {
        if (cameraJeu == null)
        {
            cameraJeu = Camera.main;
        }
    }

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (cameraJeu == null)
        {
            return;
        }

        Vector2 positionSouris = Mouse.current.position.ReadValue();
        Ray rayon = cameraJeu.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit touche, distanceClic))
        {
            Transform objet = touche.collider.transform;

            while (objet != null && !objet.CompareTag("interactif"))
            {
                objet = objet.parent;
            }

            if (objet != null)
            {
                Destroy(objet.gameObject);
                AfficherMessage("Objet trouvé !");
            }
            else
            {
                AfficherMessage("Ça ne sert à rien ici.");
            }
        }
    }

    void AfficherMessage(string message)
    {
        if (texteMessage != null)
        {
            texteMessage.text = message;
        }
    }
}