using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class Lumiere_Clignote : MonoBehaviour
{
    private Light lumiere;
    
    public float minIntens = 2f;
    public float maxIntens = 5f;
    public float rapidClign = 0.2f;
    void Start()
    {
        lumiere = GetComponent<Light>();
        InvokeRepeating("Clignote", 0f, rapidClign);
        
    }

    private void Cignote()
    {
        float IntensAleatoire = Random.Range(minIntens, maxIntens);
        lumiere.intensity = IntensAleatoire;
        
    }
}
