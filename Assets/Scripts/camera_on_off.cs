using Unity.Cinemachine;
using UnityEngine;

public class camera : MonoBehaviour
{
    public CinemachineCamera cameraAllumee;
    public CinemachineCamera cameraDesactivee;
    [SerializeField] bool joueurDansZoneAuDepart;

   public void ChangementOrdreCam(Camera newCamera)
    {
         GameObject MainCam = GameObject.FindGameObjectWithTag("MainCamera");
         if(MainCam != null)
        {
            MainCam.tag = "Untagged";
            MainCam.SetActive(false);
        }

        newCamera.gameObject.tag = "MainCamera";
        newCamera.gameObject.SetActive(true);
    }

    void Start()
    {
        cameraAllumee.gameObject.SetActive(cameraAllumee.gameObject.CompareTag("MainCamera"));
        cameraDesactivee.gameObject.SetActive(cameraDesactivee.gameObject.CompareTag("MainCamera"));
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("joueur") && !joueurDansZoneAuDepart)
        {
            InverserCamera();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("joueur") && joueurDansZoneAuDepart)
        {
            joueurDansZoneAuDepart = false;
            InverserCamera();
        }
    }

    void InverserCamera()
    {
        if (cameraAllumee.gameObject.CompareTag("MainCamera"))
        {
            cameraAllumee.gameObject.tag = "Untagged";
            cameraAllumee.gameObject.SetActive(false);
            cameraDesactivee.gameObject.tag = "MainCamera";
            cameraDesactivee.gameObject.SetActive(true);
        }
        else
        {
            cameraDesactivee.gameObject.tag = "Untagged";
            cameraDesactivee.gameObject.SetActive(false);
            cameraAllumee.gameObject.tag = "MainCamera";
            cameraAllumee.gameObject.SetActive(true);
        }
    }
}
