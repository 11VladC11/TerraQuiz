using UnityEngine;
using UnityEngine.EventSystems;

public class selector_teritoriu : MonoBehaviour
{
    public Camera camera_principala;
    public LayerMask masca_teritorii = ~0;
    public float distanta_selectie = 5000f;

    private teritoriu teritoriu_hover;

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

        actualizeaza_hover();

        if (Input.GetMouseButtonDown(0))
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

    private void actualizeaza_hover()
    {
        teritoriu zona = citeste_teritoriu_sub_mouse();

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
