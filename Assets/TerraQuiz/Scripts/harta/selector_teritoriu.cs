using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class selector_teritoriu : MonoBehaviour
{
    public Camera camera_principala;
    public LayerMask masca_teritorii = ~0;
    public float distanta_selectie = 5000f;

    private teritoriu teritoriu_hover;

    private RectTransform eticheta;
    private Image eticheta_fundal;
    private TMP_Text eticheta_text;

    private void Start()
    {
        if (camera_principala == null)
        {
            camera_principala = Camera.main;
        }
    }

    private void Update()
    {
        if (camera_principala == null)
        {
            return;
        }

        bool pe_harta = manager_joc.instanta == null || manager_joc.instanta.stare == stare_joc.harta;

        actualizeaza_hover(pe_harta);
        actualizeaza_eticheta(pe_harta);

        if (pe_harta && Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            if (teritoriu_hover != null && manager_joc.instanta != null)
            {
                manager_joc.instanta.selecteaza_teritoriu(teritoriu_hover);
            }
        }
    }

    private void actualizeaza_hover(bool pe_harta)
    {
        teritoriu zona = pe_harta ? citeste_teritoriu_sub_mouse() : null;

        if (zona == teritoriu_hover)
        {
            return;
        }

        if (teritoriu_hover != null)
        {
            teritoriu_hover.seteaza_selectat(false);
        }

        teritoriu_hover = zona;

        if (teritoriu_hover != null)
        {
            teritoriu_hover.seteaza_selectat(true);
        }
    }

    private void actualizeaza_eticheta(bool pe_harta)
    {
        bool vizibil = pe_harta && teritoriu_hover != null;

        if (eticheta == null)
        {
            if (!vizibil) return;
            construieste_eticheta();
        }

        eticheta.gameObject.SetActive(vizibil);
        if (!vizibil) return;

        eticheta_text.text = nume_tari.nume(teritoriu_hover.id_regiune);
        eticheta.position = (Vector2)Input.mousePosition + new Vector2(22f, 26f);
    }

    private void construieste_eticheta()
    {
        RectTransform root = terra_ui_kit.Root();
        eticheta = terra_ui_kit.Rect("eticheta_hover", root);
        eticheta.pivot = new Vector2(0f, 0f);
        eticheta.sizeDelta = new Vector2(360f, 60f);

        eticheta_fundal = terra_ui_kit.Img(eticheta, terra_ui_kit.parchment);
        eticheta_fundal.raycastTarget = false;

        eticheta_text = terra_ui_kit.LabelOver(eticheta, "", 28, terra_ui_kit.ink, TextAnchor.MiddleCenter, FontStyle.Bold, true, 16f);
    }

    private teritoriu citeste_teritoriu_sub_mouse()
    {
        Ray raza = camera_principala.ScreenPointToRay(Input.mousePosition);
        int masca = masca_teritorii.value;

        if (Physics.Raycast(raza, out RaycastHit lovitura, distanta_selectie, masca))
        {
            return lovitura.collider.GetComponentInParent<teritoriu>();
        }

        return null;
    }
}
