using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class manager_intrebari : MonoBehaviour
{
    public static manager_intrebari instanta;

    public TextAsset fisier_intrebari;
    public List<intrebare> intrebari = new List<intrebare>();

    private readonly HashSet<intrebare> folosite = new HashSet<intrebare>();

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

    // Returns an unused question for this country, or null when the country's pool is exhausted.
    // A country with its own questions only ever draws from its own pool (never another country's);
    // a country with no specific questions draws from the shared "xx" fallback pool.
    public intrebare alege_intrebare(string regiune, string categorie = "", string dificultate = "")
    {
        string cod = curata(regiune);

        List<intrebare> bazin = intrebari.Where(x => curata(x.regiune) == cod).ToList();

        if (bazin.Count == 0)
        {
            bazin = intrebari.Where(x => curata(x.regiune) == "xx").ToList();
        }

        if (bazin.Count == 0)
        {
            bazin = new List<intrebare>(intrebari);
        }

        List<intrebare> disponibile = bazin.Where(x => !folosite.Contains(x)).ToList();

        if (disponibile.Count == 0)
        {
            return null;
        }

        // Dificultatea și categoria sunt doar preferințe: dacă nu mai există întrebări
        // disponibile de tipul cerut, alegem din tot ce a rămas pentru acea țară.
        // Astfel o țară este "terminată" doar când i-au fost folosite TOATE întrebările.
        List<intrebare> preferate = ingusteaza(disponibile, categorie, x => x.categorie);
        preferate = ingusteaza(preferate, dificultate, x => x.dificultate);

        intrebare aleasa = preferate[Random.Range(0, preferate.Count)];
        folosite.Add(aleasa);
        return aleasa;
    }

    private List<intrebare> ingusteaza(List<intrebare> sursa, string valoare, System.Func<intrebare, string> selector)
    {
        if (string.IsNullOrWhiteSpace(valoare))
        {
            return sursa;
        }

        List<intrebare> filtrate = sursa.Where(x => curata(selector(x)) == curata(valoare)).ToList();
        return filtrate.Count > 0 ? filtrate : sursa;
    }

    public void reseteaza_folosite()
    {
        folosite.Clear();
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
