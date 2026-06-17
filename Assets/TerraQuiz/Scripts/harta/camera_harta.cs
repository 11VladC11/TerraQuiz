using UnityEngine;

public class camera_harta : MonoBehaviour
{
    public float viteza_miscare = 28f;
    public float viteza_zoom = 700f;
    public float zoom_min = 18f;
    public float zoom_max = 160f;
    public bool blocheaza_y = false;

    private Camera camera_locala;
    private Vector3 pozitie_start;

    private void Start()
    {
        camera_locala = GetComponent<Camera>();
        pozitie_start = transform.position;
    }

    private void Update()
    {
        if (!control_permis())
        {
            return;
        }

        misca_camera();
        apropie_camera();
        reseteaza_camera();
    }

    private bool control_permis()
    {
        // Doar pe hartă și doar când camera nu este animată (zoom pe o țară).
        if (manager_joc.instanta != null && manager_joc.instanta.stare != stare_joc.harta)
        {
            return false;
        }

        if (camera_focus.instanta != null && camera_focus.instanta.activ)
        {
            return false;
        }

        return true;
    }

    private void misca_camera()
    {
        float orizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            orizontal -= 1f;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            orizontal += 1f;
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            vertical += 1f;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            vertical -= 1f;
        }

        if (Input.GetMouseButton(1))
        {
            orizontal -= Input.GetAxis("Mouse X") * 4f;
            vertical -= Input.GetAxis("Mouse Y") * 4f;
        }

        Vector3 directie = new Vector3(orizontal, 0f, vertical);
        transform.Translate(directie * viteza_miscare * Time.deltaTime, Space.Self);

        if (blocheaza_y)
        {
            Vector3 pozitie = transform.position;
            pozitie.y = pozitie_start.y;
            transform.position = pozitie;
        }
    }

    private void apropie_camera()
    {
        float rotita = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(rotita) < 0.001f)
        {
            return;
        }

        transform.Translate(Vector3.forward * rotita * viteza_zoom * Time.deltaTime, Space.Self);

        if (camera_locala != null && camera_locala.orthographic)
        {
            camera_locala.orthographicSize = Mathf.Clamp(camera_locala.orthographicSize - rotita * 15f, zoom_min, zoom_max);
        }
    }

    private void reseteaza_camera()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            transform.position = pozitie_start;
        }
    }
}
