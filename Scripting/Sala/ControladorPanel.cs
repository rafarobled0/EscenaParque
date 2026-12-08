using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorPanel : MonoBehaviour
{
    [SerializeField] private GameObject panelDialogo;
    [SerializeField] private TextMeshProUGUI textoDialogo;
    [SerializeField] private string[] lineas;

    private int indice = 0;
    private bool activo = false;

    public bool EstaActivo => activo;

    void Start()
    {
        
        if (panelDialogo == null || textoDialogo == null || lineas.Length == 0)
        {
            if (panelDialogo != null) panelDialogo.SetActive(false);
            return;
        }

        indice = 0;
        activo = true;
        panelDialogo.SetActive(true);
        textoDialogo.text = lineas[indice];
    }

    void Update()
    {
        if (!activo) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.E))
        {
            indice++;

            if (indice < lineas.Length)
            {
                textoDialogo.text = lineas[indice];
            }
            else
            {
                activo = false;
                panelDialogo.SetActive(false);
                CambiarEscenaAlTerminar();
            }
        }
    }

    void CambiarEscenaAlTerminar()
    {
        int escenaActual = SceneManager.GetActiveScene().buildIndex;

        if (escenaActual == 9)
            SceneManager.LoadScene(0);
        else if (escenaActual == 7)
            SceneManager.LoadScene(12);
        
    }
}
