using UnityEngine;

public class Lumiere_Clignotante_Random : MonoBehaviour
{
    Light lumiere;
    float intensiteCible;

    public float minIntens = 0.2f;
    public float maxIntens = 5.0f;
    public float ClignRapidite = 1.5f;
    public float dureeTransition = 0.25f;

    void Start()
    {
        lumiere = GetComponent<Light>();
        intensiteCible = lumiere.intensity;
        InvokeRepeating(nameof(Clignote), 0f, Mathf.Max(ClignRapidite, 0.01f));
    }

    void Update()
    {
        float progression = Time.deltaTime / Mathf.Max(dureeTransition, 0.01f);
        lumiere.intensity = Mathf.Lerp(lumiere.intensity, intensiteCible, progression);
    }

    void Clignote()
    {
        intensiteCible = Random.Range(minIntens, maxIntens);
    }
}
