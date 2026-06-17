using System.Collections;
using UnityEngine;
using TMPro;

// Atlas-themed HUD, built in code. Same public API as before: actualizeaza(...).
public class hud_manager : MonoBehaviour
{
    public static hud_manager instanta;

    TMP_Text txt_scor;
    TMP_Text txt_teritorii;
    TMP_Text txt_lant;
    RectTransform chip_scor;
    RectTransform chip_lant;

    int scor_afisat;
    int scor_tinta;
    int scor_adversar_curent;
    int tinta_castig;
    Coroutine numarare;

    void Awake()
    {
        instanta = this;
        construieste();
    }

    void construieste()
    {
        RectTransform root = terra_ui_kit.Root();

        RectTransform face_scor = terra_ui_kit.Card("hud_scor", root, 480f, 96f, 0f, 0f, terra_ui_kit.parchment, 5f);
        chip_scor = (RectTransform)face_scor.parent;
        ancoreaza(chip_scor, new Vector2(0f, 1f), new Vector2(40f, -34f));
        txt_scor = terra_ui_kit.LabelOver(face_scor, "", 30, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold);

        RectTransform face_lant = terra_ui_kit.Card("hud_lant", root, 380f, 84f, 0f, 0f, terra_ui_kit.parchment, 5f);
        chip_lant = (RectTransform)face_lant.parent;
        ancoreaza(chip_lant, new Vector2(0.5f, 1f), new Vector2(0f, -34f));
        txt_lant = terra_ui_kit.LabelOver(face_lant, "", 28, terra_ui_kit.sepia, TextAnchor.MiddleCenter, FontStyle.Bold);

        RectTransform face_ter = terra_ui_kit.Card("hud_teritorii", root, 480f, 96f, 0f, 0f, terra_ui_kit.parchment, 5f);
        RectTransform chip_ter = (RectTransform)face_ter.parent;
        ancoreaza(chip_ter, new Vector2(1f, 1f), new Vector2(-40f, -34f));
        txt_teritorii = terra_ui_kit.LabelOver(face_ter, "", 30, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold);
    }

    static void ancoreaza(RectTransform card, Vector2 anchor, Vector2 pos)
    {
        card.anchorMin = card.anchorMax = card.pivot = anchor;
        card.anchoredPosition = pos;
    }

    public void seteaza_tinta(int tinta)
    {
        tinta_castig = tinta;
        seteaza_scor(scor_afisat);
    }

    public void actualizeaza(int scor_jucator, int scor_adversar, int teritorii_jucator, int teritorii_adversar, int lant_corect)
    {
        scor_adversar_curent = scor_adversar;

        if (txt_teritorii != null)
            txt_teritorii.text = "<size=70%>TERITORII</size>\n" + teritorii_jucator + "  :  " + teritorii_adversar;

        if (txt_lant != null)
        {
            txt_lant.color = lant_corect > 1 ? terra_ui_kit.gold : terra_ui_kit.sepia;
            txt_lant.text = "COMBO  x" + Mathf.Max(0, lant_corect);
            pulse(chip_lant);
        }

        if (scor_jucator != scor_tinta)
        {
            scor_tinta = scor_jucator;
            if (numarare != null) StopCoroutine(numarare);
            numarare = StartCoroutine(numara());
            pulse(chip_scor);
        }
        else
        {
            seteaza_scor(scor_afisat);
        }
    }

    void seteaza_scor(int valoare)
    {
        if (txt_scor == null) return;
        string tu = tinta_castig > 0 ? "TU " + valoare + "/" + tinta_castig : "TU " + valoare;
        txt_scor.text = "<size=70%>SCOR</size>\n" + tu + "   <color=#A8362B>ADV " + scor_adversar_curent + "</color>";
    }

    IEnumerator numara()
    {
        float t = 0f;
        float dur = 0.45f;
        int start = scor_afisat;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / dur);
            scor_afisat = Mathf.RoundToInt(Mathf.Lerp(start, scor_tinta, k));
            seteaza_scor(scor_afisat);
            yield return null;
        }
        scor_afisat = scor_tinta;
        seteaza_scor(scor_afisat);
        numarare = null;
    }

    void pulse(RectTransform card)
    {
        if (card == null) return;
        StartCoroutine(ruleaza_pulse(card));
    }

    IEnumerator ruleaza_pulse(RectTransform card)
    {
        float t = 0f;
        float dur = 0.25f;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / dur);
            float s = 1f + 0.10f * Mathf.Sin(k * Mathf.PI);
            card.localScale = Vector3.one * s;
            yield return null;
        }
        card.localScale = Vector3.one;
    }
}
