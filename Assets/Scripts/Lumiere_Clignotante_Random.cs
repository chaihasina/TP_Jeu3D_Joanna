using UnityEngine;

public class Lumiere_Clignotante_Random : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Light lumiere;

    public float minIntens = 0.2f;
    public float maxIntens = 5.0f;
    public float ClignRapidite = 1.5f;

    void Start()
    {
        lumiere = GetComponent<Light>();
        InvokeRepeating(nameof(Clignote), 0f, ClignRapidite);
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void Clignote()
    {
        float IntensAleatoire = Random.Range(minIntens, maxIntens);
        lumiere.intensity = IntensAleatoire;
        
    }
}
