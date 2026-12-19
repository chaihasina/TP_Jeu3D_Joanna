using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class inventaire : MonoBehaviour
{
    public List<GameObject> cranes = new List<GameObject>();
    public List<GameObject> fioles = new List<GameObject>();
    public List<GameObject> pocketwatches = new List<GameObject>();

    public TMP_Text texteCranes;
    public TMP_Text texteFioles;
    public TMP_Text textePocketwatches;

    int cranesRamasses;
    int fiolesRamassees;
    int pocketwatchesRamasses;

    void Start()
    {
        if (cranes.Count != 3 || fioles.Count != 4 || pocketwatches.Count != 3)
        {
            Debug.LogError("Mets 3 cranes, 4 fioles et 3 pocketwatches dans leurs listes.", this);
        }

        AfficherCompteurs();
    }

    void OnControllerColliderHit(ControllerColliderHit collision)
    {
        if (cranes.Remove(collision.gameObject))
        {
            cranesRamasses++;
            Destroy(collision.gameObject);
        }
        else if (fioles.Remove(collision.gameObject))
        {
            fiolesRamassees++;
            Destroy(collision.gameObject);
        }
        else if (pocketwatches.Remove(collision.gameObject))
        {
            pocketwatchesRamasses++;
            Destroy(collision.gameObject);
        }

        AfficherCompteurs();

        if (cranesRamasses >= 3 && fiolesRamassees >= 4 && pocketwatchesRamasses >= 3)
        {
            gestion_scene.instance.TerminerJeu();
        }
    }

    void AfficherCompteurs()
    {
        texteCranes.text = "Cranes : " + cranesRamasses + "/3";
        texteFioles.text = "Fioles : " + fiolesRamassees + "/4";
        textePocketwatches.text = "Pocketwatches : " + pocketwatchesRamasses + "/3";
    }
}
