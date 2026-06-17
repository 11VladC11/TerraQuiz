using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// Atlas-themed UI, built entirely in code (no editor wiring).
// Panels: start menu, quiz, feedback, results. Keeps the game's call sites working.
public class ui_manager : MonoBehaviour
{
    public static ui_manager instanta;

    // start menu
    CanvasGroup meniu_group;
    RectTransform meniu_card;
    string dificultate_aleasa = "";
    int tinta_aleasa = 100;
    readonly string[] dif_etichete = { "Toate", "Ușor", "Mediu", "Greu" };
    readonly string[] dif_valori = { "", "usor", "mediu", "greu" };
    readonly int[] tinta_valori = { 50, 100, 150 };

    // quiz panel
    CanvasGroup quiz_group;
    RectTransform quiz_card;
    TMP_Text txt_regiune;
    TMP_Text txt_categorie;
    TMP_Text txt_intrebare;
    TMP_Text txt_timer;
    Image timer_fill;
    Button[] btn_raspuns = new Button[4];
    Image[] img_raspuns = new Image[4];
    TMP_Text[] lbl_raspuns = new TMP_Text[4];

    // feedback panel
    CanvasGroup fb_group;
    RectTransform fb_card;
    TMP_Text fb_titlu;
    Image fb_pila_img;
    TMP_Text fb_pila_txt;
    Image[] fb_row_img = new Image[4];
    TMP_Text[] fb_row_txt = new TMP_Text[4];
    TMP_Text fb_explicatie;

    // results panel
    CanvasGroup rez_group;
    RectTransform rez_card;
    TMP_Text rez_titlu;
    TMP_Text rez_detalii;

    // exhausted-country notice
    CanvasGroup ep_group;
    RectTransform ep_card;
    TMP_Text ep_text;

    intrebare intrebare_curenta;
    int index_ales = -1;
    bool a_raspuns;
    int ultim_sec = -1;
    readonly int[] ordine = new int[4];
    int nr_variante;

    void Awake()
    {
        instanta = this;
        construieste_meniu();
        construieste_quiz();
        construieste_feedback();
        construieste_rezultat();
        construieste_epuizat();
        ascunde_imediat(meniu_group);
        ascunde_imediat(quiz_group);
        ascunde_imediat(fb_group);
        ascunde_imediat(rez_group);
        ascunde_imediat(ep_group);
    }

    // ---------------------------------------------------------------- build: menu
    void construieste_meniu()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform panou = terra_ui_kit.Rect("panou_meniu", root);
        terra_ui_kit.Stretch(panou);
        meniu_group = panou.gameObject.AddComponent<CanvasGroup>();

        RectTransform fundal = terra_ui_kit.Rect("fundal", panou);
        terra_ui_kit.Stretch(fundal);
        terra_ui_kit.Img(fundal, new Color(0.05f, 0.04f, 0.03f, 0.7f), false);

        RectTransform face = terra_ui_kit.Card("card", panou, 1120f, 860f, 0f, 0f, terra_ui_kit.parchment, 7f);
        meniu_card = (RectTransform)face.parent;

        terra_ui_kit.Label(terra_ui_kit.Center("titlu", face, 1000f, 130f, 0f, 308f),
            "TerraQuiz", 112, terra_ui_kit.gold, TextAnchor.MiddleCenter, FontStyle.Bold);
        terra_ui_kit.Label(terra_ui_kit.Center("tagline", face, 960f, 50f, 0f, 214f),
            "Cucerește lumea, o întrebare pe rând", 32, terra_ui_kit.sepia, TextAnchor.MiddleCenter);

        segment(face, 96f, "Dificultate", dif_etichete, 0, i => dificultate_aleasa = dif_valori[i]);

        string[] tinta_et = { "50", "100", "150" };
        segment(face, -44f, "Țintă scor", tinta_et, 1, i => tinta_aleasa = tinta_valori[i]);

        RectTransform joaca = terra_ui_kit.Center("buton_joaca", face, 400f, 96f, 0f, -176f);
        Image joaca_img = terra_ui_kit.Img(joaca, terra_ui_kit.gold);
        Button joaca_btn = joaca.gameObject.AddComponent<Button>();
        joaca_btn.targetGraphic = joaca_img;
        joaca_btn.transition = Selectable.Transition.None;
        joaca.gameObject.AddComponent<ui_hover_pop>();
        terra_ui_kit.LabelOver(joaca, "Joacă", 38, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
        joaca_btn.onClick.AddListener(() =>
        {
            terra_audio.Click();
            ascunde_imediat(meniu_group);
            if (manager_joc.instanta != null) manager_joc.instanta.incepe_joc(dificultate_aleasa, tinta_aleasa);
        });

        RectTransform iesi = terra_ui_kit.Center("buton_iesi", face, 280f, 74f, 0f, -296f);
        Image iesi_img = terra_ui_kit.Img(iesi, terra_ui_kit.sepia_soft);
        Button iesi_btn = iesi.gameObject.AddComponent<Button>();
        iesi_btn.targetGraphic = iesi_img;
        iesi_btn.transition = Selectable.Transition.None;
        iesi.gameObject.AddComponent<ui_hover_pop>();
        terra_ui_kit.LabelOver(iesi, "Ieși", 30, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
        iesi_btn.onClick.AddListener(iesi_din_joc);
    }

    void segment(RectTransform parent, float y, string titlu, string[] etichete, int implicit_index, System.Action<int> la_alegere)
    {
        terra_ui_kit.Label(terra_ui_kit.Center(titlu + "_t", parent, 820f, 36f, 0f, y + 50f),
            titlu, 26, terra_ui_kit.sepia, TextAnchor.MiddleCenter, FontStyle.Bold);

        int n = etichete.Length;
        float total = 820f;
        float gap = 14f;
        float bw = (total - gap * (n - 1)) / n;
        Image[] imgs = new Image[n];

        for (int i = 0; i < n; i++)
        {
            float x = -total / 2f + bw / 2f + i * (bw + gap);
            RectTransform b = terra_ui_kit.Center("opt_" + i, parent, bw, 64f, x, y);
            imgs[i] = terra_ui_kit.Img(b, i == implicit_index ? terra_ui_kit.gold : terra_ui_kit.parchment_2);
            Button btn = b.gameObject.AddComponent<Button>();
            btn.targetGraphic = imgs[i];
            btn.transition = Selectable.Transition.None;
            b.gameObject.AddComponent<ui_hover_pop>();
            terra_ui_kit.LabelOver(b, etichete[i], 26, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold);

            int idx = i;
            btn.onClick.AddListener(() =>
            {
                terra_audio.Click();
                for (int j = 0; j < imgs.Length; j++) imgs[j].color = terra_ui_kit.parchment_2;
                imgs[idx].color = terra_ui_kit.gold;
                la_alegere(idx);
            });
        }
    }

    void iesi_din_joc()
    {
        terra_audio.Click();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void afiseaza_meniu()
    {
        arata(meniu_group, meniu_card);
    }

    // ---------------------------------------------------------------- build: quiz
    void construieste_quiz()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform panou = terra_ui_kit.Rect("panou_quiz", root);
        terra_ui_kit.Stretch(panou);
        quiz_group = panou.gameObject.AddComponent<CanvasGroup>();

        RectTransform fundal = terra_ui_kit.Rect("fundal", panou);
        terra_ui_kit.Stretch(fundal);
        terra_ui_kit.Img(fundal, terra_ui_kit.dim, false);

        RectTransform face = terra_ui_kit.Card("card", panou, 1160f, 800f, 0f, 0f, terra_ui_kit.parchment, 7f);
        quiz_card = (RectTransform)face.parent;

        txt_regiune = terra_ui_kit.Label(
            terra_ui_kit.Center("regiune", face, 760f, 70f, -160f, 312f),
            "", 46, terra_ui_kit.sepia, TextAnchor.MiddleLeft, FontStyle.Bold);

        RectTransform chip = terra_ui_kit.Center("categorie", face, 320f, 60f, 360f, 314f);
        terra_ui_kit.Img(chip, terra_ui_kit.gold);
        txt_categorie = terra_ui_kit.LabelOver(chip, "", 26, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);

        RectTransform bar = terra_ui_kit.Center("timer_bg", face, 1000f, 26f, 0f, 256f);
        terra_ui_kit.Img(bar, terra_ui_kit.sepia_soft);
        RectTransform fill = terra_ui_kit.Rect("timer_fill", bar);
        terra_ui_kit.Stretch(fill, 4f);
        timer_fill = terra_ui_kit.Img(fill, terra_ui_kit.verde);
        timer_fill.type = Image.Type.Filled;
        timer_fill.fillMethod = Image.FillMethod.Horizontal;
        timer_fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        timer_fill.fillAmount = 1f;
        txt_timer = terra_ui_kit.Label(
            terra_ui_kit.Center("timer_num", face, 120f, 50f, 470f, 256f),
            "", 30, terra_ui_kit.ink, TextAnchor.MiddleRight, FontStyle.Bold);

        txt_intrebare = terra_ui_kit.Label(
            terra_ui_kit.Center("intrebare", face, 1000f, 210f, 0f, 118f),
            "", 42, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold);

        float[] xs = { -260f, 260f, -260f, 260f };
        float[] ys = { -64f, -64f, -236f, -236f };
        for (int i = 0; i < 4; i++)
        {
            RectTransform b = terra_ui_kit.Center("buton_" + i, face, 492f, 150f, xs[i], ys[i]);
            img_raspuns[i] = terra_ui_kit.Img(b, terra_ui_kit.parchment_2);
            Button btn = b.gameObject.AddComponent<Button>();
            btn.targetGraphic = img_raspuns[i];
            btn.transition = Selectable.Transition.None;
            b.gameObject.AddComponent<ui_hover_pop>();
            btn_raspuns[i] = btn;

            RectTransform inner = terra_ui_kit.Rect("eticheta", b);
            terra_ui_kit.Stretch(inner, 22f);
            lbl_raspuns[i] = terra_ui_kit.Label(inner, "", 30, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold, true);

            int index = i;
            btn.onClick.AddListener(() => raspunde(index));
        }
    }

    // ---------------------------------------------------------------- build: feedback
    void construieste_feedback()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform panou = terra_ui_kit.Rect("panou_feedback", root);
        terra_ui_kit.Stretch(panou);
        fb_group = panou.gameObject.AddComponent<CanvasGroup>();

        RectTransform fundal = terra_ui_kit.Rect("fundal", panou);
        terra_ui_kit.Stretch(fundal);
        terra_ui_kit.Img(fundal, terra_ui_kit.dim, false);

        RectTransform face = terra_ui_kit.Card("card", panou, 1020f, 820f, 0f, 0f, terra_ui_kit.parchment, 7f);
        fb_card = (RectTransform)face.parent;

        fb_titlu = terra_ui_kit.Label(
            terra_ui_kit.Center("titlu", face, 920f, 80f, 0f, 318f),
            "", 50, terra_ui_kit.verde, TextAnchor.MiddleCenter, FontStyle.Bold);

        RectTransform pila = terra_ui_kit.Center("pila", face, 220f, 64f, 0f, 236f);
        fb_pila_img = terra_ui_kit.Img(pila, terra_ui_kit.verde);
        fb_pila_txt = terra_ui_kit.LabelOver(pila, "", 34, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);

        float[] ry = { 160f, 82f, 4f, -74f };
        for (int i = 0; i < 4; i++)
        {
            RectTransform row = terra_ui_kit.Center("row_" + i, face, 880f, 66f, 0f, ry[i]);
            fb_row_img[i] = terra_ui_kit.Img(row, terra_ui_kit.parchment_2);
            RectTransform inner = terra_ui_kit.Rect("t", row);
            terra_ui_kit.Stretch(inner, 22f);
            fb_row_txt[i] = terra_ui_kit.Label(inner, "", 31, terra_ui_kit.ink, TextAnchor.MiddleLeft, FontStyle.Bold, true);
        }

        RectTransform box = terra_ui_kit.Center("expl_box", face, 880f, 112f, 0f, -176f);
        terra_ui_kit.Img(box, new Color(0.86f, 0.78f, 0.61f, 1f));
        terra_ui_kit.Label(terra_ui_kit.Center("expl_titlu", box, 820f, 26f, 0f, 34f),
            "Explicație", 21, terra_ui_kit.sepia, TextAnchor.MiddleLeft, FontStyle.Bold);
        fb_explicatie = terra_ui_kit.Label(terra_ui_kit.Center("expl_text", box, 820f, 64f, 0f, -14f),
            "", 23, terra_ui_kit.ink, TextAnchor.UpperLeft, FontStyle.Normal, true);

        RectTransform cont = terra_ui_kit.Center("buton_continua", face, 340f, 76f, 0f, -330f);
        Image cont_img = terra_ui_kit.Img(cont, terra_ui_kit.gold);
        Button cont_btn = cont.gameObject.AddComponent<Button>();
        cont_btn.targetGraphic = cont_img;
        cont_btn.transition = Selectable.Transition.None;
        cont.gameObject.AddComponent<ui_hover_pop>();
        terra_ui_kit.LabelOver(cont, "Continuă", 30, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
        cont_btn.onClick.AddListener(() =>
        {
            if (manager_quiz.instanta != null) manager_quiz.instanta.continua();
        });
    }

    // ---------------------------------------------------------------- build: results
    void construieste_rezultat()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform panou = terra_ui_kit.Rect("panou_rezultat", root);
        terra_ui_kit.Stretch(panou);
        rez_group = panou.gameObject.AddComponent<CanvasGroup>();

        RectTransform fundal = terra_ui_kit.Rect("fundal", panou);
        terra_ui_kit.Stretch(fundal);
        terra_ui_kit.Img(fundal, new Color(0.05f, 0.04f, 0.03f, 0.72f), false);

        RectTransform face = terra_ui_kit.Card("card", panou, 1000f, 640f, 0f, 0f, terra_ui_kit.parchment, 7f);
        rez_card = (RectTransform)face.parent;

        rez_titlu = terra_ui_kit.Label(
            terra_ui_kit.Center("titlu", face, 900f, 110f, 0f, 220f),
            "", 64, terra_ui_kit.verde, TextAnchor.MiddleCenter, FontStyle.Bold);

        rez_detalii = terra_ui_kit.Label(
            terra_ui_kit.Center("detalii", face, 880f, 280f, 0f, 0f),
            "", 32, terra_ui_kit.ink, TextAnchor.UpperCenter);

        RectTransform replay = terra_ui_kit.Center("buton_replay", face, 420f, 84f, 0f, -230f);
        Image replay_img = terra_ui_kit.Img(replay, terra_ui_kit.gold);
        Button replay_btn = replay.gameObject.AddComponent<Button>();
        replay_btn.targetGraphic = replay_img;
        replay_btn.transition = Selectable.Transition.None;
        replay.gameObject.AddComponent<ui_hover_pop>();
        terra_ui_kit.LabelOver(replay, "Joacă din nou", 32, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
        replay_btn.onClick.AddListener(() =>
        {
            terra_audio.Click();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });
    }

    // ---------------------------------------------------------------- build: exhausted notice
    void construieste_epuizat()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform panou = terra_ui_kit.Rect("panou_epuizat", root);
        terra_ui_kit.Stretch(panou);
        ep_group = panou.gameObject.AddComponent<CanvasGroup>();

        RectTransform fundal = terra_ui_kit.Rect("fundal", panou);
        terra_ui_kit.Stretch(fundal);
        terra_ui_kit.Img(fundal, new Color(0.05f, 0.04f, 0.03f, 0.45f), false);

        RectTransform face = terra_ui_kit.Card("card", panou, 920f, 440f, 0f, 0f, terra_ui_kit.parchment, 7f);
        ep_card = (RectTransform)face.parent;

        terra_ui_kit.Label(terra_ui_kit.Center("titlu", face, 840f, 70f, 0f, 130f),
            "Țară terminată", 46, terra_ui_kit.sepia, TextAnchor.MiddleCenter, FontStyle.Bold);

        ep_text = terra_ui_kit.Label(terra_ui_kit.Center("text", face, 820f, 150f, 0f, 10f),
            "", 30, terra_ui_kit.ink, TextAnchor.UpperCenter);

        RectTransform ok = terra_ui_kit.Center("buton_ok", face, 320f, 76f, 0f, -130f);
        Image ok_img = terra_ui_kit.Img(ok, terra_ui_kit.gold);
        Button ok_btn = ok.gameObject.AddComponent<Button>();
        ok_btn.targetGraphic = ok_img;
        ok_btn.transition = Selectable.Transition.None;
        ok.gameObject.AddComponent<ui_hover_pop>();
        terra_ui_kit.LabelOver(ok, "Am înțeles", 30, terra_ui_kit.parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
        ok_btn.onClick.AddListener(() =>
        {
            terra_audio.Click();
            ascunde_imediat(ep_group);
        });
    }

    public void afiseaza_epuizat(string numeTara)
    {
        terra_audio.Click();
        if (ep_text != null)
        {
            ep_text.text = "Ai răspuns la toate întrebările din " + numeTara + ".\nAlege altă țară de pe hartă!";
        }
        arata(ep_group, ep_card);
    }

    // ---------------------------------------------------------------- API
    public void ascunde_toate()
    {
        ascunde_imediat(quiz_group);
        ascunde_imediat(fb_group);
    }

    public void afiseaza_quiz(intrebare intrebare_curenta, teritoriu zona)
    {
        ascunde_imediat(fb_group);

        this.intrebare_curenta = intrebare_curenta;
        index_ales = -1;
        a_raspuns = false;
        ultim_sec = -1;

        if (txt_regiune != null) txt_regiune.text = zona != null ? nume_tari.nume(zona.id_regiune) : "";
        if (txt_categorie != null) txt_categorie.text = (intrebare_curenta.categorie ?? "").ToUpperInvariant();
        if (txt_intrebare != null) txt_intrebare.text = intrebare_curenta.enunt;

        nr_variante = intrebare_curenta.variante != null ? Mathf.Min(4, intrebare_curenta.variante.Length) : 0;
        for (int i = 0; i < nr_variante; i++) ordine[i] = i;
        for (int i = nr_variante - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (ordine[i], ordine[j]) = (ordine[j], ordine[i]);
        }

        for (int i = 0; i < btn_raspuns.Length; i++)
        {
            bool exista = i < nr_variante;
            btn_raspuns[i].gameObject.SetActive(exista);
            if (!exista) continue;

            lbl_raspuns[i].text = intrebare_curenta.variante[ordine[i]];
            img_raspuns[i].color = terra_ui_kit.parchment_2;
            btn_raspuns[i].interactable = true;
            btn_raspuns[i].transform.localScale = Vector3.one;
        }

        arata(quiz_group, quiz_card);
    }

    void raspunde(int buton)
    {
        if (a_raspuns) return;
        a_raspuns = true;

        int original = (buton >= 0 && buton < nr_variante) ? ordine[buton] : -1;
        index_ales = original;

        for (int i = 0; i < btn_raspuns.Length; i++) btn_raspuns[i].interactable = false;
        if (buton >= 0 && buton < img_raspuns.Length) img_raspuns[buton].color = terra_ui_kit.gold;

        if (manager_quiz.instanta != null) manager_quiz.instanta.alege_raspuns(original);
    }

    public void actualizeaza_timer(float timp_ramas, float durata)
    {
        float timp = Mathf.Max(0f, timp_ramas);
        int sec = Mathf.CeilToInt(timp);

        if (txt_timer != null) txt_timer.text = sec.ToString();

        if (sec != ultim_sec)
        {
            if (sec > 0 && sec <= 5) terra_audio.Tic();
            ultim_sec = sec;
        }

        if (timer_fill == null) return;
        float f = durata > 0f ? Mathf.Clamp01(timp / durata) : 0f;
        timer_fill.fillAmount = f;
        timer_fill.color = terra_ui_kit.TimerColor(f);
    }

    public void afiseaza_feedback(string titlu, bool corect, string explicatie, int puncte)
    {
        ascunde_imediat(quiz_group);

        if (corect) terra_audio.Corect(); else terra_audio.Gresit();

        if (fb_titlu != null)
        {
            fb_titlu.text = titlu;
            fb_titlu.color = corect ? terra_ui_kit.verde : terra_ui_kit.rosu;
        }

        if (fb_pila_img != null)
        {
            fb_pila_img.color = puncte >= 0 ? terra_ui_kit.verde : terra_ui_kit.rosu;
            fb_pila_txt.text = (puncte >= 0 ? "+" : "") + puncte;
        }

        int corect_idx = intrebare_curenta != null ? intrebare_curenta.raspuns_corect : -1;
        for (int i = 0; i < 4; i++)
        {
            bool exista = i < nr_variante;
            fb_row_img[i].gameObject.SetActive(exista);
            if (!exista) continue;

            int original = ordine[i];
            fb_row_txt[i].text = intrebare_curenta.variante[original];
            if (original == corect_idx)
            {
                fb_row_img[i].color = terra_ui_kit.verde;
                fb_row_txt[i].color = terra_ui_kit.parchment;
            }
            else if (original == index_ales)
            {
                fb_row_img[i].color = terra_ui_kit.rosu;
                fb_row_txt[i].color = terra_ui_kit.parchment;
            }
            else
            {
                fb_row_img[i].color = terra_ui_kit.parchment_2;
                fb_row_txt[i].color = terra_ui_kit.ink;
            }
        }

        if (fb_explicatie != null) fb_explicatie.text = explicatie;

        arata(fb_group, fb_card);
    }

    public void afiseaza_rezultat(bool castigat, string titlu, string detalii)
    {
        ascunde_imediat(quiz_group);
        ascunde_imediat(fb_group);

        if (castigat) terra_audio.Cucerire(); else terra_audio.Gresit();

        if (rez_titlu != null)
        {
            rez_titlu.text = titlu;
            rez_titlu.color = castigat ? terra_ui_kit.verde : terra_ui_kit.rosu;
        }
        if (rez_detalii != null) rez_detalii.text = detalii;

        arata(rez_group, rez_card);
    }

    // ---------------------------------------------------------------- anim
    void arata(CanvasGroup group, RectTransform card)
    {
        if (group == null) return;
        group.gameObject.SetActive(true);
        group.interactable = true;
        group.blocksRaycasts = true;
        StartCoroutine(intrare(group, card));
    }

    IEnumerator intrare(CanvasGroup group, RectTransform card)
    {
        float t = 0f;
        float dur = 0.22f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / dur);
            float e = 1f - (1f - k) * (1f - k);
            group.alpha = e;
            if (card != null) card.localScale = Vector3.one * Mathf.Lerp(0.9f, 1f, e);
            yield return null;
        }
        group.alpha = 1f;
        if (card != null) card.localScale = Vector3.one;
    }

    void ascunde_imediat(CanvasGroup group)
    {
        if (group == null) return;
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;
        group.gameObject.SetActive(false);
    }
}
