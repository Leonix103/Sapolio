using UnityEngine;

public class JefeRebotador : MonoBehaviour
{
    public float velocidad = 10f;
    public float danoImpacto = 30f;

    private Vector3 direccion;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        // 1. Le damos una dirección aleatoria inicial (en X y Z)
        float randomX = Random.Range(-1f, 1f);
        float randomZ = Random.Range(-1f, 1f);

        // Prevención: si por mucha casualidad ambos son 0, le damos un empujón a la derecha
        if (randomX == 0 && randomZ == 0) randomX = 1f;

        direccion = new Vector3(randomX, 0, randomZ).normalized;
    }

    void FixedUpdate()
    {
        // 2. Aplicamos la velocidad constante en X y Z (respetando la gravedad en Y)
        rb.linearVelocity = new Vector3(direccion.x * velocidad, rb.linearVelocity.y, direccion.z * velocidad);

        // Nota: Si usas una versión anterior a Unity 2023.3, cambia 'rb.linearVelocity' por 'rb.velocity'

        // 3. Hacemos que el modelo mire hacia donde se está moviendo
        if (direccion != Vector3.zero)
        {
            transform.forward = direccion;
        }
    }

    private void OnCollisionEnter(Collision choque)
    {
        // 4. Si chocamos con el jugador, le hacemos daño
        if (choque.gameObject.CompareTag("Player"))
        {
            choque.gameObject.GetComponent<sistemaVida>()?.RecibirDmg(danoImpacto);
        }

        // 5. REBOTAR CONTRA TODO (Paredes, jugador, otros enemigos)
        // Tomamos el ángulo de la superficie contra la que chocamos
        Vector3 normalSuperficie = choque.contacts[0].normal;

        // Calculamos la nueva dirección del rebote
        direccion = Vector3.Reflect(direccion, normalSuperficie);

        // Aplanamos la Y a 0 para que no salga volando hacia el techo y normalizamos
        direccion.y = 0;
        direccion = direccion.normalized;
    }
}