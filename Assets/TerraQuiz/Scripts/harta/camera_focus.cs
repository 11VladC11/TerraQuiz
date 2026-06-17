using System.Collections;
using UnityEngine;

// Smoothly zooms the main camera onto a selected territory and back, without changing the view angle.
// Self-bootstrapping (camera_focus.Focus / camera_focus.Inapoi). camera_harta yields control while active.
public class camera_focus : MonoBehaviour
{
    public static camera_focus instanta;
    public bool activ { get; private set; }

    Camera cam;
    Vector3 acasa_pozitie;
    float acasa_ortho;
    bool are_acasa;
    Coroutine rutina;

    public static camera_focus Get()
    {
        if (instanta != null) return instanta;

        instanta = FindObjectOfType<camera_focus>();
        if (instanta == null)
        {
            GameObject go = new GameObject("camera_focus");
            instanta = go.AddComponent<camera_focus>();
        }
        return instanta;
    }

    void Awake()
    {
        if (instanta == null) instanta = this;
    }

    Camera camera_curenta()
    {
        if (cam == null) cam = Camera.main;
        return cam;
    }

    public static void Focus(teritoriu zona) { Get().focus_intern(zona); }
    public static void Inapoi() { if (instanta != null) instanta.inapoi_intern(); }

    void focus_intern(teritoriu zona)
    {
        Camera c = camera_curenta();
        if (c == null || zona == null) return;

        Bounds b;
        if (!bounds_teritoriu(zona, out b)) return;

        // Reținem poziția "de acasă" doar dacă nu suntem deja focusați,
        // ca să revenim exact unde se uita jucătorul.
        if (!activ)
        {
            acasa_pozitie = c.transform.position;
            acasa_ortho = c.orthographicSize;
            are_acasa = true;
        }

        Vector3 centru = b.center;
        Vector3 f = c.transform.forward;
        float raza = Mathf.Max(0.01f, b.extents.magnitude);
        float distantaAcasa = Mathf.Max(0.01f, Vector3.Dot(acasa_pozitie - centru, -f));

        Vector3 pozTinta;
        float orthoTinta = acasa_ortho;

        if (c.orthographic)
        {
            orthoTinta = Mathf.Clamp(raza * 1.7f, acasa_ortho * 0.2f, acasa_ortho * 0.85f);
            pozTinta = centru - f * distantaAcasa;
        }
        else
        {
            float jumatateFov = c.fieldOfView * 0.5f * Mathf.Deg2Rad;
            float d = (raza * 2.4f) / Mathf.Max(0.001f, Mathf.Tan(jumatateFov));
            d = Mathf.Clamp(d, distantaAcasa * 0.2f, distantaAcasa * 0.85f);
            pozTinta = centru - f * d;
        }

        activ = true;
        porneste_rutina(pozTinta, orthoTinta, 0.5f, false);
    }

    void inapoi_intern()
    {
        Camera c = camera_curenta();
        if (c == null || !are_acasa)
        {
            activ = false;
            return;
        }
        porneste_rutina(acasa_pozitie, acasa_ortho, 0.45f, true);
    }

    void porneste_rutina(Vector3 poz, float ortho, float durata, bool elibereaza)
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(animeaza(poz, ortho, durata, elibereaza));
    }

    IEnumerator animeaza(Vector3 poz, float ortho, float durata, bool elibereaza)
    {
        Camera c = camera_curenta();
        if (c == null) yield break;

        Vector3 p0 = c.transform.position;
        float o0 = c.orthographicSize;
        float t = 0f;
        while (t < durata)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.Clamp01(t / durata);
            float e = 1f - (1f - k) * (1f - k); // ease-out
            c.transform.position = Vector3.Lerp(p0, poz, e);
            if (c.orthographic) c.orthographicSize = Mathf.Lerp(o0, ortho, e);
            yield return null;
        }

        c.transform.position = poz;
        if (c.orthographic) c.orthographicSize = ortho;
        if (elibereaza) activ = false;
        rutina = null;
    }

    bool bounds_teritoriu(teritoriu zona, out Bounds b)
    {
        b = new Bounds();
        Renderer[] rends = zona.GetComponentsInChildren<Renderer>();
        bool gasit = false;
        foreach (Renderer r in rends)
        {
            if (r == null) continue;
            if (!gasit) { b = r.bounds; gasit = true; }
            else b.Encapsulate(r.bounds);
        }
        return gasit;
    }
}
