using System;

[Serializable]
public class intrebare
{
    public string id;
    public string regiune;
    public string categorie;
    public string dificultate;
    public string enunt;
    public string[] variante;
    public int raspuns_corect;
    public string explicatie;
}

[Serializable]
public class baza_intrebari
{
    public intrebare[] intrebari;
}
