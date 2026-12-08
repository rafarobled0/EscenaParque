using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonCelular : MonoBehaviour
{
    public void IrAEscena(string nombreEscena)
    {
        SceneManager.LoadScene(nombreEscena);
    }
}