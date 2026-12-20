using TMPro;
using UnityEngine;

public class AffichageFin : MonoBehaviour
{
    [SerializeField] TMP_Text texteMessage;
    [SerializeField] TMP_Text texteTemps;
    [SerializeField] TMP_Text texteTempsRecord;

    void Start()
    {
        float tempsEcoule = PlayerPrefs.GetFloat("TempsFin");
        bool victoire = PlayerPrefs.GetInt("Victoire") == 1;

        if (victoire && (!PlayerPrefs.HasKey("TempsRecord") ||
            tempsEcoule < PlayerPrefs.GetFloat("TempsRecord")))
        {
            PlayerPrefs.SetFloat("TempsRecord", tempsEcoule);
        }

        if (tempsEcoule < 8f * 60f)
        {
            PlayerPrefs.SetString("MessageFin", "Vous êtes sortis du manoir!");
        }
        else if (tempsEcoule <= 10f * 60f)
        {
            PlayerPrefs.SetString("MessageFin", "Bravo !");
        }
        else
        {
            PlayerPrefs.SetString("MessageFin", "Vous auriez pu faire mieux...");
        }

        PlayerPrefs.Save();

        int minutes = Mathf.FloorToInt(tempsEcoule / 60f);
        int secondes = Mathf.FloorToInt(tempsEcoule % 60f);
        texteMessage.text = PlayerPrefs.GetString("MessageFin");
        texteTemps.text = $"Temps : {minutes:00}:{secondes:00}";

        if (PlayerPrefs.HasKey("TempsRecord"))
        {
            float tempsRecord = PlayerPrefs.GetFloat("TempsRecord");
            minutes = Mathf.FloorToInt(tempsRecord / 60f);
            secondes = Mathf.FloorToInt(tempsRecord % 60f);
            texteTempsRecord.text = $"Temps record : {minutes:00}:{secondes:00}";
        }
        else
        {
            texteTempsRecord.text = "Temps record : ....";
        }
    }
}
