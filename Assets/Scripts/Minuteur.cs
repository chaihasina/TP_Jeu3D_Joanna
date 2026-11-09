using TMPro;
using UnityEngine;

public class Minuteur : MonoBehaviour
{
    float tempsEcoule;
    TextMeshProUGUI texte;

    void Start()
    {
        texte = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (texte == null)
        {
            return;
        }

        tempsEcoule += Time.deltaTime;
        int minutes = Mathf.FloorToInt(tempsEcoule / 60f);
        int secondes = Mathf.FloorToInt(tempsEcoule % 60f);
        texte.text = $"Temps : {minutes:00}:{secondes:00}";
    }
}
