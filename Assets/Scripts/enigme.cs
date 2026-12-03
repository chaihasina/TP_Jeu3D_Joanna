using UnityEngine;

public class enigme : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     public void engimeFermer()
    {
       if (GameObject.FindGameObjectWithTag("fermer"))
        {
            // devrait fermer objet avec tag respectif de l'enigme 
        }
    }
}
