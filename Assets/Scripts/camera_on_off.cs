using Unity.Cinemachine;
using UnityEngine;

public class camera : MonoBehaviour
{
    public CinemachineCamera cameraAllumee;
    public CinemachineCamera cameraDesactivee;
   public void ChangementOrdreCam(Camera newCamera)
    {
         GameObject MainCam = GameObject.FindGameObjectWithTag("MainCamera");
         if(MainCam != null)
        {
            MainCam.tag = "Untagged";
            MainCam.GetComponent<Camera>().enabled = false;
        }
        newCamera.gameObject.tag = "MainCamera";
        newCamera.enabled = true;
    }

    void Start()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
            if (mainCamera != null)
            {
                mainCamera.gameObject.tag = "MainCamera";
                Debug.Log("MainCamera assignée automatiquement : " + mainCamera.name, mainCamera);
            }
            else
            {
                Debug.LogError("Aucune caméra Unity trouvée dans la scène", this);
            }
        }

        cameraAllumee.Priority = 20;
        cameraDesactivee.Priority = 10;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("joueur"))
        {
            Debug.Log("Joueur entré dans la zone : activation de " + cameraDesactivee.name, cameraDesactivee);
            cameraAllumee.Priority = 10;
            cameraDesactivee.Priority = 20;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("joueur"))
        {
            Debug.Log("Joueur sorti de la zone : activation de " + cameraAllumee.name, cameraAllumee);
            cameraAllumee.Priority = 20;
            cameraDesactivee.Priority = 10;
        }
    }
}
