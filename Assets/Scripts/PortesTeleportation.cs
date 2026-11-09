using UnityEngine;

public class PortesTeleportation : MonoBehaviour
{
    public Transform pointDeTeleportation;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            CharacterController controleur = other.GetComponent<CharacterController>();
            controleur.enabled = false;
            other.transform.position = pointDeTeleportation.position;
            other.transform.rotation = Quaternion.LookRotation(pointDeTeleportation.forward, Vector3.up);
            controleur.enabled = true;
        }
    }
}