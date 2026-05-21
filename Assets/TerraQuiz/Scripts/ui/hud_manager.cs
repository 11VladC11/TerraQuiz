using UnityEngine;
using UnityEngine.UI;

public class hud_manager : MonoBehaviour
{
    public static hud_manager instanta;

    public Text text_scor;
    public Text text_teritorii;
    public Text text_lant;

    private void Awake()
    {
        instanta = this;
    }

    public void actualizeaza(int scor_jucator, int scor_adversar, int teritorii_jucator, int teritorii_adversar, int lant_corect)
    {
        if (text_scor != null)
        {
            text_scor.text = "scor: " + scor_jucator + " | adversar: " + scor_adversar;
        }

        if (text_teritorii != null)
        {
            text_teritorii.text = "teritorii: " + teritorii_jucator + " | adversar: " + teritorii_adversar;
        }

        if (text_lant != null)
        {
            text_lant.text = "lant corect: " + lant_corect;
        }
    }
}
