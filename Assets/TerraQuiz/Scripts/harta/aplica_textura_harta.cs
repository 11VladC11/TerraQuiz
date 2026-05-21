using UnityEngine;

public class aplica_textura_harta : MonoBehaviour
{
    public Transform radacina_harta;
    public Material material_harta;
    public bool aplica_la_start = false;

    private void Start()
    {
        if (aplica_la_start)
        {
            aplica();
        }
    }

    [ContextMenu("aplica textura")]
    public void aplica()
    {
        if (radacina_harta == null)
        {
            Debug.LogWarning("lipseste radacina_harta");
            return;
        }

        if (material_harta == null)
        {
            Debug.LogWarning("lipseste material_harta");
            return;
        }

        Renderer[] randari = radacina_harta.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer randare in randari)
        {
            Material[] materiale_noi = new Material[randare.sharedMaterials.Length];

            if (materiale_noi.Length == 0)
            {
                materiale_noi = new Material[1];
            }

            for (int i = 0; i < materiale_noi.Length; i++)
            {
                materiale_noi[i] = material_harta;
            }

            randare.sharedMaterials = materiale_noi;
        }

        Debug.Log("textura aplicata pe " + randari.Length + " obiecte");
    }
}