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
        cameraAllumee.GetComponent<Camera>().targetDisplay = 0;
        cameraDesactivee.GetComponent<Camera>().targetDisplay = 0;
        cameraAllumee.GetComponent<Camera>().enabled = true;
        cameraDesactivee.GetComponent<Camera>().enabled = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "joueur")
        {
            cameraAllumee.GetComponent<Camera>().enabled = false;
            cameraDesactivee.GetComponent<Camera>().enabled = true;
        }
    }
}
