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
    [SerializeField] GameObject blocage;
    [SerializeField] TMP_Text texteMessageBlocage;

    int cranesRamasses;
    int fiolesRamassees;
    int pocketwatchesRamasses;

    void Start()
    {
        AfficherCompteurs();
    }

    void OnControllerColliderHit(ControllerColliderHit collision)
    {
        if (collision.transform.root.CompareTag("fantome"))
        {
            if (PerdreUnObjet())
            {
                AfficherCompteurs();
            }

            collision.transform.root.gameObject.SetActive(false);
            Destroy(collision.transform.root.gameObject);
            return;
        }

        if (cranes.Remove(collision.gameObject))
        {
            if (cranesRamasses < 3)
            {
                cranesRamasses++;
            }

            if (cranesRamasses == 3)
            {
                blocage.SetActive(false);
                texteMessageBlocage.text = "Vous pouvez passer en bas au stage 2.";
                texteMessageBlocage.gameObject.SetActive(true);
            }

            Destroy(collision.gameObject);
        }
        else if (fioles.Remove(collision.gameObject))
        {
            if (fiolesRamassees < 4)
            {
                fiolesRamassees++;
            }

            Destroy(collision.gameObject);
        }
        else if (pocketwatches.Remove(collision.gameObject))
        {
            if (pocketwatchesRamasses < 3)
            {
                pocketwatchesRamasses++;
            }

            Destroy(collision.gameObject);
        }

        AfficherCompteurs();

        if (cranesRamasses >= 3 && fiolesRamassees >= 4 && pocketwatchesRamasses >= 3)
        {
            gestion_scene.instance.TerminerJeu();
        }
    }

    bool PerdreUnObjet()
    {
        List<int> categories = new List<int>();

        if (cranesRamasses > 0) categories.Add(0);
        if (fiolesRamassees > 0) categories.Add(1);
        if (pocketwatchesRamasses > 0) categories.Add(2);
        if (categories.Count == 0) return false;

        int categorie = categories[Random.Range(0, categories.Count)];

        if (categorie == 0) cranesRamasses--;
        else if (categorie == 1) fiolesRamassees--;
        else pocketwatchesRamasses--;

        return true;
    }

    void AfficherCompteurs()
    {
        texteCranes.text = "Cranes : " + cranesRamasses + "/3";
        texteFioles.text = "Fioles : " + fiolesRamassees + "/4";
        textePocketwatches.text = "Pocketwatches : " + pocketwatchesRamasses + "/3";
    }
}
