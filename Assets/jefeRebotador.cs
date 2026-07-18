using UnityEngine;

public class JefeRebotador : MonoBehaviour
{
    public float velocidad = 8f;
    public float danoImpacto = 30f;
    private Vector3 direccion;

    // Añadimos la referencia al motor de físicas
    private Rigidbody rb;

    void Start()
    {
        // El script atrapa el Rigidbody automáticamente
        rb = GetComponent<Rigidbody>();

        Transform jugador = GameObject.FindGameObjectWithTag("Player").transform;
        if (jugador != null)
        {
            direccion = (jugador.position - transform.position).normalized;
            direccion.y = 0;
        }
    }

    // CAMBIO IMPORTANTE: Usamos FixedUpdate en lugar de Update para todo lo que tenga físicas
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
            // El rebote matemático se mantiene igual
            direccion = Vector3.Reflect(direccion, choque.contacts[0].normal);
            direccion.y = 0;
        }
    }
}