using UnityEngine;

public class jefeRebotador : MonoBehaviour
{
    public float velocidad = 8f;
    public float danoImpacto = 30f;
    private Vector3 direccion;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Transform jugador = GameObject.FindGameObjectWithTag("Player").transform;
        if (jugador != null)
        {
            direccion = (jugador.position - transform.position).normalized;
            direccion.y = 0;
        }
    }
    void FixedUpdate()
    {
        rb.linearVelocity = direccion * velocidad;
        if (direccion != Vector3.zero) transform.forward = direccion;
    }

    private void OnCollisionEnter(Collision choque)
    {
        if (choque.gameObject.CompareTag("Player"))
        {
            choque.gameObject.GetComponent<sistemaVida>()?.RecibirDmg(danoImpacto);
        }
        else
        {
            direccion = Vector3.Reflect(direccion, choque.contacts[0].normal);
            direccion.y = 0;
        }
    }
}