using UnityEngine;

public class PortesTeleportation : MonoBehaviour
{
    [SerializeField] Transform pointDeTeleportation;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("joueur"))
        {
            CharacterController controleur = other.GetComponent<CharacterController>();
            controleur.enabled = false;
            other.transform.SetPositionAndRotation(
                pointDeTeleportation.position,
                Quaternion.LookRotation(pointDeTeleportation.forward, Vector3.up));
            controleur.enabled = true;
        }
    }
}
