using UnityEngine;
using TMPro;

public class PanelUI : MonoBehaviour
{
    public GameObject panel;          
    public TextMeshProUGUI texto;     

    [TextArea(3, 10)]
    public string mensaje;            

    void Start()
    {
        panel.SetActive(false);       
    }

    public void AbrirPanel()
    {
        if (texto != null && !string.IsNullOrEmpty(mensaje))
            texto.text = mensaje;

        panel.SetActive(true);
    }

    public void CerrarPanel()
    {
        panel.SetActive(false);
    }

    public void AlternarPanel()
    {
        panel.SetActive(!panel.activeSelf);
    }
}