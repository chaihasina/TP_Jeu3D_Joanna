using Unity.Cinemachine;
using UnityEngine;

public class camera : MonoBehaviour
{
  public CinemachineCamera cameraAllumee;
    public CinemachineCamera cameraDesactivee;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (cameraAllumee != null) cameraAllumee.Priority = 20;
            if (cameraDesactivee != null) cameraDesactivee.Priority = 10;
        }
    }
}
