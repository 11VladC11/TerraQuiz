using UnityEngine;

// Zero-asset audio: synthesizes all SFX + a soft ambient pad in code at runtime.
// Self-bootstrapping via terra_audio.Get(). Static one-liners: terra_audio.Click() / Correct() / ...
// Drop real AudioClips into the public slots (add this component manually) to override the generated ones.
public class terra_audio : MonoBehaviour
{
    static terra_audio _instanta;

    [Header("Optional overrides (leave empty to use generated sounds)")]
    public AudioClip clip_click;
    public AudioClip clip_corect;
    public AudioClip clip_gresit;
    public AudioClip clip_tic;
    public AudioClip clip_cucerire;
    public AudioClip clip_ambient;

    [Range(0f, 1f)] public float volum_sfx = 0.6f;
    [Range(0f, 1f)] public float volum_ambient = 0.25f;

    AudioSource sursa_sfx;
    AudioSource sursa_ambient;

    const int RATE = 44100;

    public static terra_audio Get()
    {
        if (_instanta != null) return _instanta;

        _instanta = FindObjectOfType<terra_audio>();
        if (_instanta == null)
        {
            GameObject go = new GameObject("terra_audio");
            _instanta = go.AddComponent<terra_audio>();
            DontDestroyOnLoad(go);
        }
        _instanta.pregateste();
        return _instanta;
    }

    void Awake()
    {
        if (_instanta == null) _instanta = this;
        pregateste();
    }

    bool gata;
    void pregateste()
    {
        if (gata) return;
        gata = true;

        sursa_sfx = gameObject.AddComponent<AudioSource>();
        sursa_sfx.playOnAwake = false;
        sursa_sfx.volume = volum_sfx;

        sursa_ambient = gameObject.AddComponent<AudioSource>();
        sursa_ambient.playOnAwake = false;
        sursa_ambient.loop = true;
        sursa_ambient.volume = volum_ambient;

        if (clip_click == null) clip_click = blip(0.06f, t => 0.5f * env(t, 40f) * Mathf.Sin(2f * Mathf.PI * 760f * t));
        if (clip_tic == null) clip_tic = blip(0.03f, t => 0.4f * env(t, 90f) * Mathf.Sin(2f * Mathf.PI * 1150f * t));
        if (clip_corect == null) clip_corect = blip(0.34f, corect_wave);
        if (clip_gresit == null) clip_gresit = blip(0.32f, gresit_wave);
        if (clip_cucerire == null) clip_cucerire = blip(0.40f, cucerire_wave);
        if (clip_ambient == null) clip_ambient = ambient_loop(4f);

        if (clip_ambient != null)
        {
            sursa_ambient.clip = clip_ambient;
            sursa_ambient.Play();
        }
    }

    // ---- static API ----
    public static void Click()    { var a = Get(); a.canta(a.clip_click); }
    public static void Corect()   { var a = Get(); a.canta(a.clip_corect); }
    public static void Gresit()   { var a = Get(); a.canta(a.clip_gresit); }
    public static void Tic()      { var a = Get(); a.canta(a.clip_tic); }
    public static void Cucerire() { var a = Get(); a.canta(a.clip_cucerire); }

    void canta(AudioClip c)
    {
        if (c == null || sursa_sfx == null) return;
        sursa_sfx.PlayOneShot(c, volum_sfx);
    }

    // ---- synthesis ----
    static float env(float t, float decay) { return Mathf.Exp(-decay * t); }

    static float corect_wave(float t)
    {
        // two ascending pleasant notes (C5 -> G5)
        float e = env(t, 6f);
        float f = t < 0.11f ? 523.25f : 783.99f;
        return 0.32f * e * Mathf.Sin(2f * Mathf.PI * f * t);
    }

    static float gresit_wave(float t)
    {
        // low, dull buzz
        float e = env(t, 7f);
        float saw = (2f * (110f * t - Mathf.Floor(0.5f + 110f * t)));
        return 0.30f * e * saw;
    }

    static float cucerire_wave(float t)
    {
        // upward whoosh sweep
        float p = Mathf.Clamp01(t / 0.40f);
        float e = Mathf.Sin(Mathf.PI * p);
        float f = Mathf.Lerp(280f, 880f, p);
        return 0.28f * e * Mathf.Sin(2f * Mathf.PI * f * t);
    }

    AudioClip blip(float dur, System.Func<float, float> wave)
    {
        int n = Mathf.Max(1, (int)(dur * RATE));
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / RATE;
            data[i] = Mathf.Clamp(wave(t), -1f, 1f);
        }
        AudioClip c = AudioClip.Create("sfx", n, 1, RATE, false);
        c.SetData(data, 0);
        return c;
    }

    AudioClip ambient_loop(float dur)
    {
        int n = Mathf.Max(1, (int)(dur * RATE));
        float[] data = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / RATE;
            float swell = 0.6f + 0.4f * Mathf.Sin(2f * Mathf.PI * t / dur);   // slow breathing
            float pad = Mathf.Sin(2f * Mathf.PI * 110f * t)                   // A2
                      + 0.6f * Mathf.Sin(2f * Mathf.PI * 146.83f * t)         // D3
                      + 0.4f * Mathf.Sin(2f * Mathf.PI * 220f * t);           // A3
            data[i] = 0.06f * swell * pad;
        }
        AudioClip c = AudioClip.Create("ambient", n, 1, RATE, false);
        c.SetData(data, 0);
        return c;
    }
}
