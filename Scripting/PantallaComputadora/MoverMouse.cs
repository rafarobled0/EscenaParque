using UnityEngine;

public class MoverMouse : MonoBehaviour
{
    public bool ocultarCursorDelSistema = true;
    Camera cam;

    void Start()
    {
        cam = Camera.main;
        Cursor.visible = !ocultarCursorDelSistema;
    }

    void Update()
    {
        Vector3 pos = cam.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0f;
        transform.position = pos;
    }
}