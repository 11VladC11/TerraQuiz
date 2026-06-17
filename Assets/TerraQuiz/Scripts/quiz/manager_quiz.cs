using UnityEngine;

public class manager_quiz : MonoBehaviour
{
    public static manager_quiz instanta;

    public manager_intrebari baza_intrebari;
    public ui_manager ui;
    public float durata_intrebare = 10f;
    public string categorie_curenta = "";
    public string dificultate_curenta = "";

    private teritoriu teritoriu_curent;
    private intrebare intrebare_curenta;
    private float timp_ramas;
    private bool quiz_activ;

    private void Awake()
    {
        instanta = this;
    }

    private void Start()
    {
        if (baza_intrebari == null)
        {
            baza_intrebari = manager_intrebari.instanta;
        }

        if (ui == null)
        {
            ui = ui_manager.instanta;
        }
    }

    private void Update()
    {
        if (!quiz_activ)
        {
            return;
        }

        timp_ramas -= Time.deltaTime;

        if (ui != null)
        {
            ui.actualizeaza_timer(timp_ramas, durata_intrebare);
        }

        if (timp_ramas <= 0f)
        {
            alege_raspuns(-1);
        }
    }

    public void porneste(teritoriu zona)
    {
        if (zona == null || baza_intrebari == null)
        {
            return;
        }

        teritoriu_curent = zona;
        intrebare_curenta = baza_intrebari.alege_intrebare(
            zona.id_regiune,
            categorie_curenta,
            dificultate_curenta
        );

        if (intrebare_curenta == null)
        {
            if (ui_manager.instanta != null)
            {
                ui_manager.instanta.afiseaza_epuizat(nume_tari.nume(zona.id_regiune));
            }
            return;
        }

        timp_ramas = durata_intrebare;
        quiz_activ = true;

        if (manager_joc.instanta != null)
        {
            manager_joc.instanta.stare = stare_joc.quiz;
        }

        camera_focus.Focus(zona);

        if (ui != null)
        {
            ui.afiseaza_quiz(intrebare_curenta, zona);
            ui.actualizeaza_timer(timp_ramas, durata_intrebare);
        }
    }

    public void alege_raspuns(int index_raspuns)
    {
        if (!quiz_activ)
        {
            return;
        }

        quiz_activ = false;

        bool corect = intrebare_curenta != null && index_raspuns == intrebare_curenta.raspuns_corect;
        float timp_folosit = Mathf.Clamp(durata_intrebare - timp_ramas, 0f, durata_intrebare);

        if (manager_joc.instanta != null)
        {
            manager_joc.instanta.aplica_rezultat(
                teritoriu_curent,
                intrebare_curenta,
                index_raspuns,
                corect,
                timp_folosit
            );
        }
    }

    public void continua()
    {
        if (manager_joc.instanta != null)
        {
            manager_joc.instanta.revino_la_harta();
        }
    }
}
