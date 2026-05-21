using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class raport_manager : MonoBehaviour
{
    public static raport_manager instanta;

    public List<rezultat_runda> rezultate = new List<rezultat_runda>();
    public Text text_raport;

    private void Awake()
    {
        instanta = this;
    }

    public void inregistreaza(rezultat_runda rezultat)
    {
        rezultate.Add(rezultat);
        actualizeaza_raport();
    }

    public void actualizeaza_raport()
    {
        if (text_raport == null)
        {
            return;
        }

        int total = rezultate.Count;
        int corecte = 0;
        float timp_total = 0f;

        foreach (rezultat_runda rezultat in rezultate)
        {
            if (rezultat.corect)
            {
                corecte++;
            }

            timp_total += rezultat.timp_folosit;
        }

        float procent = total > 0 ? (corecte * 100f / total) : 0f;
        float timp_mediu = total > 0 ? (timp_total / total) : 0f;

        StringBuilder constructor = new StringBuilder();
        constructor.AppendLine("raport demo");
        constructor.AppendLine("intrebari: " + total);
        constructor.AppendLine("corecte: " + corecte + " (" + procent.ToString("0") + "%)");
        constructor.AppendLine("timp mediu: " + timp_mediu.ToString("0.0") + "s");

        int start = Mathf.Max(0, rezultate.Count - 5);
        for (int i = start; i < rezultate.Count; i++)
        {
            rezultat_runda r = rezultate[i];
            constructor.AppendLine("- " + r.regiune + " | " + (r.corect ? "corect" : "gresit") + " | " + r.raspuns_dat);
        }

        text_raport.text = constructor.ToString();
    }
}
