using UnityEngine;

public class pregateste_teritorii : MonoBehaviour
{
    public Transform radacina_harta;
    public bool pregateste_la_start = true;
    public bool adauga_coliziuni = true;
    public bool genereaza_adversari_demo = true;
    public int pas_adversari = 9;

    private void Start()
    {
        if (pregateste_la_start)
        {
            pregateste();
        }
    }

    [ContextMenu("pregateste")]
    public void pregateste()
    {
        Transform radacina = radacina_harta != null ? radacina_harta : transform;
        Renderer[] randari = radacina.GetComponentsInChildren<Renderer>(true);

        int index = 0;

        foreach (Renderer randare in randari)
        {
            GameObject obiect = randare.gameObject;
            string id = teritoriu.curata_id(obiect.name);

            if (id == "plane" || id == "ocean" || id == "background")
            {
                continue;
            }

            if (adauga_coliziuni && obiect.GetComponent<Collider>() == null)
            {
                MeshFilter filtru = obiect.GetComponent<MeshFilter>();
                if (filtru != null && filtru.sharedMesh != null)
                {
                    MeshCollider coliziune = obiect.AddComponent<MeshCollider>();
                    coliziune.sharedMesh = filtru.sharedMesh;
                    coliziune.convex = false;
                }
            }

            teritoriu zona = obiect.GetComponent<teritoriu>();
            if (zona == null)
            {
                zona = obiect.AddComponent<teritoriu>();
            }

            zona.id_regiune = id;
            zona.nume_afisat = id.ToUpperInvariant();

            if (genereaza_adversari_demo && index % pas_adversari == 0)
            {
                zona.stare = stare_teritoriu.adversar;
            }
            else
            {
                zona.stare = stare_teritoriu.neutru;
            }

            zona.aplica_culoare_din_stare();
            index++;
        }

        Debug.Log("terraquiz: teritorii pregatite = " + index);
    }
}
