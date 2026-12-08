using UnityEngine;

public class LeoCaminata : MonoBehaviour
{
    public float speed = 5f;
    Animator anim;

    void Start() => anim = GetComponent<Animator>();

    void Update()
    {
        // Flechas izquierda/derecha (y también A/D)
        float h = Input.GetAxisRaw("Horizontal");

        transform.Translate(Vector3.right * h * speed * Time.deltaTime, Space.World);

        anim.SetBool("caminata", h != 0);

        // Voltear el sprite según la dirección
        if (h != 0)
        {
            Vector3 s = transform.localScale;
            s.x = Mathf.Abs(s.x) * Mathf.Sign(h);
            transform.localScale = s;
        }
    }
}