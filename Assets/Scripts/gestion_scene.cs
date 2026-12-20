using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EtatJeu
{
    menu,
    jeu,
    fin
}

public class gestion_scene : MonoBehaviour
{
    
    public static gestion_scene instance;
    public EtatJeu etat;
    [SerializeField] TMP_Text texteTempsRecord;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

    }

    void Start()
    {
        if (texteTempsRecord != null && PlayerPrefs.HasKey("TempsRecord"))
        {
            float temps = PlayerPrefs.GetFloat("TempsRecord");
            int minutes = Mathf.FloorToInt(temps / 60f);
            int secondes = Mathf.FloorToInt(temps % 60f);
            texteTempsRecord.text = $"Temps record : {minutes:00}:{secondes:00}";
        }
    }

    public void CommencerJeu()
    {
        etat = EtatJeu.jeu;
        SceneManager.LoadScene("J_1");
    }

    public void RetourIntro()
    {
        etat = EtatJeu.menu;
        SceneManager.LoadScene("Intro");
    }

    public void TerminerJeu(bool victoire = true)
    {
        float tempsEcoule = Time.timeSinceLevelLoad;
        etat = EtatJeu.fin;
        PlayerPrefs.SetFloat("TempsFin", tempsEcoule);
        PlayerPrefs.SetInt("Victoire", victoire ? 1 : 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("Fin");
    }

}
