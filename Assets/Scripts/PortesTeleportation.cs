using UnityEngine;

public class PortesTeleportation : MonoBehaviour
{
    //POUR PLUS TARD
    public Transform pointDeTeleportation;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "joueur")
        {
            other.transform.position = pointDeTeleportation.position;
            other.transform.rotation = Quaternion.LookRotation(pointDeTeleportation.forward, Vector3.up);
        }
    }
}