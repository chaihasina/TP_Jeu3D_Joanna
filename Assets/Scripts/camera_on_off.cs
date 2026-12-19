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
            cameraAllumee.gameObject.tag = "Untagged";
            cameraAllumee.gameObject.SetActive(false);
            cameraDesactivee.gameObject.tag = "MainCamera";
            cameraDesactivee.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("joueur") && joueurDansZoneAuDepart)
        {
            joueurDansZoneAuDepart = false;
            cameraAllumee.gameObject.tag = "Untagged";
            cameraAllumee.gameObject.SetActive(false);
            cameraDesactivee.gameObject.tag = "MainCamera";
            cameraDesactivee.gameObject.SetActive(true);
        }
    }
}
