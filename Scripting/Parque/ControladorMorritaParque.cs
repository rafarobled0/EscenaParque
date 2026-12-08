using UnityEngine;

public class ControladorMorritaParque : MonoBehaviour
{
    Animator anim;

    void Start() => anim = GetComponent<Animator>();

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            anim.SetTrigger("activar");
    }
}

