using System.Collections.Generic;

// ISO-2 (or mesh-id) -> Romanian country name. Used for the hover label on the map.
// Unknown codes fall back to the raw id (uppercased) so nothing breaks.
public static class nume_tari
{
    static readonly Dictionary<string, string> harta = new Dictionary<string, string>
    {
        { "fr", "Franța" }, { "it", "Italia" }, { "de", "Germania" }, { "ro", "România" },
        { "md", "Republica Moldova" }, { "uk", "Regatul Unit" }, { "gb", "Regatul Unit" },
        { "us", "Statele Unite" }, { "usa", "Statele Unite" }, { "ca", "Canada" },
        { "br", "Brazilia" }, { "cn", "China" }, { "jp", "Japonia" }, { "au", "Australia" },
        { "tr", "Turcia" }, { "gr", "Grecia" }, { "eg", "Egipt" }, { "in", "India" },
        { "ru", "Rusia" }, { "es", "Spania" }, { "pt", "Portugalia" }, { "nl", "Țările de Jos" },
        { "be", "Belgia" }, { "ch", "Elveția" }, { "at", "Austria" }, { "pl", "Polonia" },
        { "ua", "Ucraina" }, { "cz", "Cehia" }, { "sk", "Slovacia" }, { "hu", "Ungaria" },
        { "bg", "Bulgaria" }, { "rs", "Serbia" }, { "hr", "Croația" }, { "ba", "Bosnia și Herțegovina" },
        { "al", "Albania" }, { "mk", "Macedonia de Nord" }, { "si", "Slovenia" }, { "me", "Muntenegru" },
        { "se", "Suedia" }, { "no", "Norvegia" }, { "fi", "Finlanda" }, { "dk", "Danemarca" },
        { "is", "Islanda" }, { "ie", "Irlanda" }, { "ee", "Estonia" }, { "lv", "Letonia" },
        { "lt", "Lituania" }, { "by", "Belarus" }, { "gl", "Groenlanda" }, { "mx", "Mexic" },
        { "ar", "Argentina" }, { "cl", "Chile" }, { "pe", "Peru" }, { "co", "Columbia" },
        { "ve", "Venezuela" }, { "bo", "Bolivia" }, { "py", "Paraguay" }, { "uy", "Uruguay" },
        { "ec", "Ecuador" }, { "kr", "Coreea de Sud" }, { "kp", "Coreea de Nord" }, { "vn", "Vietnam" },
        { "th", "Thailanda" }, { "id", "Indonezia" }, { "ph", "Filipine" }, { "my", "Malaezia" },
        { "pk", "Pakistan" }, { "ir", "Iran" }, { "iq", "Irak" }, { "sa", "Arabia Saudită" },
        { "ae", "Emiratele Arabe Unite" }, { "il", "Israel" }, { "sy", "Siria" }, { "af", "Afganistan" },
        { "kz", "Kazahstan" }, { "za", "Africa de Sud" }, { "ng", "Nigeria" }, { "ke", "Kenya" },
        { "et", "Etiopia" }, { "ma", "Maroc" }, { "dz", "Algeria" }, { "tn", "Tunisia" },
        { "ly", "Libia" }, { "sd", "Sudan" }, { "nz", "Noua Zeelandă" }, { "cu", "Cuba" },
        { "gt", "Guatemala" }, { "pa", "Panama" }, { "lu", "Luxemburg" }, { "cy", "Cipru" },
    };

    public static string nume(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return "";
        if (harta.TryGetValue(id.Trim().ToLowerInvariant(), out string n)) return n;
        return id.ToUpperInvariant();
    }
}
