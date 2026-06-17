using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class teritoriu : MonoBehaviour
{
    public string id_regiune;
    public string nume_afisat;
    public stare_teritoriu stare = stare_teritoriu.neutru;

    public Color culoare_neutru = Color.white;
    public Color culoare_jucator = new Color(0.25f, 1f, 0.35f, 1f);
    public Color culoare_adversar = new Color(1f, 0.2f, 0.15f, 1f);
    public Color culoare_selectie = new Color(1f, 0.85f, 0.05f, 1f);

    private Renderer randare;
    private bool este_selectat;

    private void Awake()
    {
        randare = GetComponent<Renderer>();

        if (string.IsNullOrWhiteSpace(id_regiune))
        {
            id_regiune = curata_id(gameObject.name);
        }

        if (string.IsNullOrWhiteSpace(nume_afisat))
        {
            nume_afisat = id_regiune.ToUpperInvariant();
        }

        randare.materials = randare.materials;
        aplica_culoare_din_stare();
    }

    public void seteaza_stare(stare_teritoriu stare_noua)
    {
        bool cucerit = stare_noua != stare &&
            (stare_noua == stare_teritoriu.jucator || stare_noua == stare_teritoriu.adversar);

        stare = stare_noua;

        if (cucerit && isActiveAndEnabled && gameObject.activeInHierarchy)
        {
            StopAllCoroutines();
            StartCoroutine(flash());
        }
        else
        {
            aplica_culoare_din_stare();
        }
    }

    private Color culoare_stare()
    {
        if (stare == stare_teritoriu.jucator) return culoare_jucator;
        if (stare == stare_teritoriu.adversar) return culoare_adversar;
        return culoare_neutru;
    }

    private void seteaza_culoare(Color culoare)
    {
        if (randare == null) randare = GetComponent<Renderer>();
        Material[] materiale = randare.materials;
        for (int i = 0; i < materiale.Length; i++)
        {
            aplica_culoare_material(materiale[i], culoare);
        }
    }

    private IEnumerator flash()
    {
        Color tinta = culoare_stare();
        Color start = Color.Lerp(tinta, Color.white, 0.85f);

        float t = 0f;
        float dur = 0.55f;
        while (t < dur)
        {
            t += Time.deltaTime;
            seteaza_culoare(Color.Lerp(start, tinta, t / dur));
            yield return null;
        }

        aplica_culoare_din_stare();
    }

    public void seteaza_selectat(bool valoare)
    {
        este_selectat = valoare;
        aplica_culoare_din_stare();
    }

    public void aplica_culoare_din_stare()
    {
        if (randare == null)
        {
            randare = GetComponent<Renderer>();
        }

        Color culoare = culoare_neutru;

        if (este_selectat)
        {
            culoare = culoare_selectie;
        }
        else if (stare == stare_teritoriu.jucator)
        {
            culoare = culoare_jucator;
        }
        else if (stare == stare_teritoriu.adversar)
        {
            culoare = culoare_adversar;
        }

        Material[] materiale = randare.materials;

        for (int i = 0; i < materiale.Length; i++)
        {
            aplica_culoare_material(materiale[i], culoare);
        }
    }

    private void aplica_culoare_material(Material material, Color culoare)
    {
        if (material == null)
        {
            return;
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", culoare);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", culoare);
        }
    }

    public static string curata_id(string nume)
    {
        if (string.IsNullOrWhiteSpace(nume))
        {
            return "regiune";
        }

        string rezultat = nume.Trim().ToLowerInvariant();
        int punct = rezultat.IndexOf('.');

        if (punct >= 0)
        {
            rezultat = rezultat.Substring(0, punct);
        }

        rezultat = rezultat.Replace(" ", "_");
        return rezultat;
    }
}