using UnityEngine;
using UnityEngine.UI;

public class ui_manager : MonoBehaviour
{
    public static ui_manager instanta;

    public GameObject panou_quiz;
    public GameObject panou_feedback;

    public Text text_regiune;
    public Text text_categorie;
    public Text text_intrebare;
    public Text text_timer;

    public Button[] butoane_raspuns;

    public Text text_feedback_titlu;
    public Text text_feedback_detalii;
    public Button buton_continua;

    private void Awake()
    {
        instanta = this;

        if (buton_continua != null)
        {
            buton_continua.onClick.RemoveAllListeners();
            buton_continua.onClick.AddListener(() =>
            {
                if (manager_quiz.instanta != null)
                {
                    manager_quiz.instanta.continua();
                }
            });
        }
    }

    private void Start()
    {
        ascunde_toate();
    }

    public void ascunde_toate()
    {
        if (panou_quiz != null)
        {
            panou_quiz.SetActive(false);
        }

        if (panou_feedback != null)
        {
            panou_feedback.SetActive(false);
        }
    }

    public void afiseaza_quiz(intrebare intrebare_curenta, teritoriu zona)
    {
        ascunde_toate();

        if (panou_quiz != null)
        {
            panou_quiz.SetActive(true);
        }

        if (text_regiune != null)
        {
            text_regiune.text = zona != null ? zona.nume_afisat : "";
        }

        if (text_categorie != null)
        {
            text_categorie.text = intrebare_curenta.categorie;
        }

        if (text_intrebare != null)
        {
            text_intrebare.text = intrebare_curenta.enunt;
        }

        for (int i = 0; i < butoane_raspuns.Length; i++)
        {
            Button buton = butoane_raspuns[i];
            if (buton == null)
            {
                continue;
            }

            bool exista_varianta = intrebare_curenta.variante != null && i < intrebare_curenta.variante.Length;
            buton.gameObject.SetActive(exista_varianta);

            if (!exista_varianta)
            {
                continue;
            }

            Text text_buton = buton.GetComponentInChildren<Text>();
            if (text_buton != null)
            {
                text_buton.text = intrebare_curenta.variante[i];
            }

            int index = i;
            buton.onClick.RemoveAllListeners();
            buton.onClick.AddListener(() =>
            {
                if (manager_quiz.instanta != null)
                {
                    manager_quiz.instanta.alege_raspuns(index);
                }
            });
        }
    }

    public void actualizeaza_timer(float timp_ramas, float durata)
    {
        if (text_timer == null)
        {
            return;
        }

        float timp = Mathf.Max(0f, timp_ramas);
        text_timer.text = Mathf.CeilToInt(timp).ToString();
    }

    public void afiseaza_feedback(string titlu, string detalii, bool corect)
    {
        ascunde_toate();

        if (panou_feedback != null)
        {
            panou_feedback.SetActive(true);
        }

        if (text_feedback_titlu != null)
        {
            text_feedback_titlu.text = titlu;
        }

        if (text_feedback_detalii != null)
        {
            text_feedback_detalii.text = detalii;
        }
    }
}
