using UnityEngine;

public class JefeInvocador : MonoBehaviour
{
    [Header("Configuración de Invocación")]
    public float tiempoEntreOlas = 4f;
    public int bichosPorOla = 3;
    private float temporizador = 0f;

    [Header("Configuración de Movimiento")]
    public float velocidad = 5f;
    [Tooltip("Distancia máxima en metros hacia la izquierda y derecha desde el punto de inicio")]
    public float distanciaPatrullaje = 10f;

    private float posicionInicialX;
    private bool moviendoseDerecha = false;

    void Start()
    {
        // Guardamos la coordenada X exacta donde fue colocado el jefe en la escena
        posicionInicialX = transform.position.x;
    }

    void Update()
    {
        // 1. Lógica de Invocación
        temporizador += Time.deltaTime;
        if (temporizador >= tiempoEntreOlas)
        {
            InvocarHorda();
            temporizador = 0f;
        }

        // 2. Lógica de Patrullaje
        Patrullar();
    }

    private void Patrullar()
    {
        // Calcular dirección (1 para derecha, -1 para izquierda)
        float direccion = moviendoseDerecha ? 1 : -1;

        // Mover el objeto en el eje X global
        Vector3 movimiento = Vector3.right * direccion * velocidad * Time.deltaTime;
        transform.position += movimiento;

        // Hacer que el modelo 3D mire hacia donde camina
        if (movimiento != Vector3.zero)
        {
            transform.forward = Vector3.right * direccion;
        }

        // Verificar límites dinámicos para invertir dirección
        if (transform.position.x >= posicionInicialX + distanciaPatrullaje)
        {
            moviendoseDerecha = false; // Alcanzó el límite derecho, cambiar a izquierda
        }
        else if (transform.position.x <= posicionInicialX - distanciaPatrullaje)
        {
            moviendoseDerecha = true; // Alcanzó el límite izquierdo, cambiar a derecha
        }
    }

    private void InvocarHorda()
    {
        for (int i = 0; i < bichosPorOla; i++)
        {
            GameObject bicho = (Random.Range(0, 2) == 0) ? gameManager.instance.cucarachaPrefab : gameManager.instance.moscaPrefab;

            // Generar posición aleatoria en un círculo plano
            Vector2 circulo = Random.insideUnitCircle.normalized * 3f;
            Vector3 posicionSpawn = transform.position + new Vector3(circulo.x, 0, circulo.y);

            Instantiate(bicho, posicionSpawn, Quaternion.identity);
        }
    }
}