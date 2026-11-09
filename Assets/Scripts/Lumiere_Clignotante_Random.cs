using UnityEngine;

public class Lumiere_Clignotante_Random : MonoBehaviour
{
    //suivi tuto
    Light lumiere;
    float intensiteCible;
    float intensmin;
    float intensmax;

    public float minIntens = 0.2f;
    public float maxIntens = 5.0f;
    public float ClignRapidite = 1.5f;
    public float dureeTransition = 0.25f;

    void Start()
    {
        lumiere = GetComponent<Light>();
        float maxconf = Mathf.Max(maxIntens, 0.2f);
        float facteurEchelle = lumiere.intensity > maxconf
            ? lumiere.intensity / maxconf
            : 1f;
        intensmax = maxconf * facteurEchelle;
        intensmin = Mathf.Clamp(
            minIntens * facteurEchelle,
            intensmax * 0.75f,
            intensmax);
        intensiteCible = lumiere.intensity;
        InvokeRepeating(nameof(Clignote), 0f, Mathf.Max(ClignRapidite, 0.01f));
    }

    void Update()
    {
        float progression = Time.deltaTime / Mathf.Max(dureeTransition, 0.01f);
        lumiere.intensity = Mathf.Max(
            Mathf.Lerp(lumiere.intensity, intensiteCible, progression),
            intensmin);
    }

    void Clignote()
    {
        intensiteCible = Random.Range(intensmin, intensmax);
    }
}
