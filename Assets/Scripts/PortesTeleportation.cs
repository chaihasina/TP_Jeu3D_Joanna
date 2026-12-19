using UnityEngine;

public class PortesTeleportation : MonoBehaviour
{
    Animator animatorPorte;

    void Awake()
    {
        animatorPorte = GetComponent<Animator>();

        if (animatorPorte == null)
        {
            return;
        }

        animatorPorte.enabled = false;
    }

    public bool DeclencherAnimation()
    {
        if (animatorPorte == null)
        {
            return false;
        }

        animatorPorte.enabled = true;
        animatorPorte.Rebind();
        animatorPorte.Play("porte", 0, 0f);
        return true;
    }
}