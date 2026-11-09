using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Minuteur : MonoBehaviour
{
    const float dureeMaximale = 12f * 60f;
    float tempsEcoule;
    TextMeshProUGUI texte;
    bool defaite;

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

        if (defaite)
        {
            return;
        }

        tempsEcoule += Time.deltaTime;
        if (tempsEcoule >= dureeMaximale)
        {
            defaite = true;
            texte.text = "T'as perdu";
            StartCoroutine(RetourIntro());
            return;
        }

        int minutes = Mathf.FloorToInt(tempsEcoule / 60f);
        int secondes = Mathf.FloorToInt(tempsEcoule % 60f);
        texte.text = $"Temps : {minutes:00}:{secondes:00}";
    }

    IEnumerator RetourIntro()
    {
        Perso_Controlleur personnage = FindAnyObjectByType<Perso_Controlleur>();
        yield return personnage.JouerDefaite();
        SceneManager.LoadScene("Intro");
    }
}
