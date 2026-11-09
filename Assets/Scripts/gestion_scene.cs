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

    public void CommencerJeu()
    {
        etat = EtatJeu.jeu;
        SceneManager.LoadScene("J_1");
    }

    public void TerminerJeu()
    {
        etat = EtatJeu.fin;
        SceneManager.LoadScene("Intro");
    }
}
