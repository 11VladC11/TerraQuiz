using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class manager_intrebari : MonoBehaviour
{
    public static manager_intrebari instanta;

    public TextAsset fisier_intrebari;
    public List<intrebare> intrebari = new List<intrebare>();

    private void Awake()
    {
        instanta = this;
        incarca_intrebari();
    }

    public void incarca_intrebari()
    {
        TextAsset sursa = fisier_intrebari;

        if (sursa == null)
        {
            sursa = Resources.Load<TextAsset>("intrebari");
        }

        if (sursa == null)
        {
            Debug.LogError("terraquiz: lipseste Assets/TerraQuiz/Resources/intrebari.json");
            return;
        }

        baza_intrebari baza = JsonUtility.FromJson<baza_intrebari>(sursa.text);

        if (baza == null || baza.intrebari == null)
        {
            Debug.LogError("terraquiz: fisier intrebari invalid");
            return;
        }

        intrebari = baza.intrebari.ToList();
        Debug.Log("terraquiz: intrebari incarcate = " + intrebari.Count);
    }

    public intrebare alege_intrebare(string regiune, string categorie = "", string dificultate = "")
    {
        string cod = curata(regiune);
        List<intrebare> potrivite = intrebari
            .Where(x => curata(x.regiune) == cod)
            .ToList();

        if (!string.IsNullOrWhiteSpace(categorie))
        {
            List<intrebare> filtrate = potrivite
                .Where(x => curata(x.categorie) == curata(categorie))
                .ToList();

            if (filtrate.Count > 0)
            {
                potrivite = filtrate;
            }
        }

        if (!string.IsNullOrWhiteSpace(dificultate))
        {
            List<intrebare> filtrate = potrivite
                .Where(x => curata(x.dificultate) == curata(dificultate))
                .ToList();

            if (filtrate.Count > 0)
            {
                potrivite = filtrate;
            }
        }

        if (potrivite.Count == 0)
        {
            potrivite = intrebari;
        }

        if (potrivite.Count == 0)
        {
            return null;
        }

        int index = Random.Range(0, potrivite.Count);
        return potrivite[index];
    }

    private string curata(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "";
        }

        string rezultat = text.Trim().ToLowerInvariant();
        int punct = rezultat.IndexOf('.');
        if (punct >= 0)
        {
            rezultat = rezultat.Substring(0, punct);
        }

        return rezultat;
    }
}
