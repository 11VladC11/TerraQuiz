using UnityEngine;

public class manager_joc : MonoBehaviour
{
    public static manager_joc instanta;

    public stare_joc stare = stare_joc.harta;
    public manager_quiz quiz;
    public hud_manager hud;
    public raport_manager raport;

    public int scor_jucator;
    public int scor_adversar;
    public int teritorii_jucator;
    public int teritorii_adversar;
    public int lant_corect;

    private void Awake()
    {
        instanta = this;
    }

    private void Start()
    {
        if (quiz == null)
        {
            quiz = manager_quiz.instanta;
        }

        if (hud == null)
        {
            hud = hud_manager.instanta;
        }

        if (raport == null)
        {
            raport = raport_manager.instanta;
        }

        recalculeaza_teritorii();
        actualizeaza_hud();
    }

    public void selecteaza_teritoriu(teritoriu zona)
    {
        if (stare != stare_joc.harta)
        {
            return;
        }

        if (zona == null || quiz == null)
        {
            return;
        }

        quiz.porneste(zona);
    }

    public void aplica_rezultat(teritoriu zona, intrebare intrebare_curenta, int index_raspuns, bool corect, float timp_folosit)
    {
        if (zona == null || intrebare_curenta == null)
        {
            return;
        }

        stare = stare_joc.feedback;

        stare_teritoriu stare_initiala = zona.stare;
        int puncte = 0;

        if (corect)
        {
            lant_corect += 1;
            puncte = 10 + Mathf.Min(lant_corect * 2, 10);

            if (stare_initiala == stare_teritoriu.adversar)
            {
                puncte += 5;
            }

            zona.seteaza_stare(stare_teritoriu.jucator);
            scor_jucator += puncte;
        }
        else
        {
            lant_corect = 0;
            puncte = -2;
            scor_jucator = Mathf.Max(0, scor_jucator + puncte);
            scor_adversar += 5;

            if (stare_initiala == stare_teritoriu.jucator)
            {
                zona.seteaza_stare(stare_teritoriu.adversar);
            }
        }

        recalculeaza_teritorii();
        actualizeaza_hud();

        string raspuns_dat = index_raspuns >= 0 && intrebare_curenta.variante != null && index_raspuns < intrebare_curenta.variante.Length
            ? intrebare_curenta.variante[index_raspuns]
            : "timp expirat";

        string raspuns_corect = intrebare_curenta.variante != null && intrebare_curenta.raspuns_corect >= 0 && intrebare_curenta.raspuns_corect < intrebare_curenta.variante.Length
            ? intrebare_curenta.variante[intrebare_curenta.raspuns_corect]
            : "";

        if (raport != null)
        {
            raport.inregistreaza(new rezultat_runda
            {
                regiune = zona.nume_afisat,
                enunt = intrebare_curenta.enunt,
                categorie = intrebare_curenta.categorie,
                corect = corect,
                raspuns_dat = raspuns_dat,
                raspuns_corect = raspuns_corect,
                timp_folosit = timp_folosit,
                puncte = puncte
            });
        }

        if (ui_manager.instanta != null)
        {
            string titlu = corect
                ? "ai cucerit " + zona.nume_afisat
                : "ai pierdut runda";

            string detalii = "raspuns corect: " + raspuns_corect
                + "\n" + intrebare_curenta.explicatie
                + "\npuncte: " + puncte;

            ui_manager.instanta.afiseaza_feedback(titlu, detalii, corect);
        }
    }

    public void revino_la_harta()
    {
        stare = stare_joc.harta;

        if (ui_manager.instanta != null)
        {
            ui_manager.instanta.ascunde_toate();
        }

        actualizeaza_hud();
    }

    public void recalculeaza_teritorii()
    {
        teritorii_jucator = 0;
        teritorii_adversar = 0;

        teritoriu[] toate = FindObjectsOfType<teritoriu>();

        foreach (teritoriu zona in toate)
        {
            if (zona.stare == stare_teritoriu.jucator)
            {
                teritorii_jucator++;
            }
            else if (zona.stare == stare_teritoriu.adversar)
            {
                teritorii_adversar++;
            }
        }
    }

    private void actualizeaza_hud()
    {
        if (hud != null)
        {
            hud.actualizeaza(
                scor_jucator,
                scor_adversar,
                teritorii_jucator,
                teritorii_adversar,
                lant_corect
            );
        }
    }
}
