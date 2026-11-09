using UnityEngine;
using UnityEngine.InputSystem;

public class ClicObjet : MonoBehaviour
{
    [SerializeField] float distanceClic = 5f;

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 positionSouris = Mouse.current.position.ReadValue();
        Ray rayon = Camera.main.ScreenPointToRay(positionSouris);

        if (Physics.Raycast(rayon, out RaycastHit touche, distanceClic))
        {
            Transform objet = touche.collider.transform;

            while (objet != null)
            {
                if (objet.CompareTag("journal") || objet.CompareTag("interactif"))
                {
                    Destroy(objet.gameObject);
                    break;
                }

                objet = objet.parent;
            }
        }
    }
}