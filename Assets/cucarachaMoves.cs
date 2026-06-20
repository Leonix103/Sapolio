using UnityEngine;

public class comportamientoCucaracha : MonoBehaviour
{
    public float velocidadCorrer = 5f;
    public float danoQueHace = 10f;
    public float velocidadGiro = 100f;
    private float temporizador = 0f; // privado, temporizador
    private float direccionGiro = 1f; // privado, direccion de giro del modelo 3d

    // Las cucarachas deben atacar defrente,
    // y buscamos que su modelo se tambalee, para dar la sensacion de vuelo
    void Update()
    {
        // Mueve la cucaracha constantemente hacia adelante usando transform.position
        transform.position = transform.position + new Vector3(0, 0, -velocidadCorrer * Time.deltaTime);

        // El cronómetro del tambaleo
        temporizador = temporizador + Time.deltaTime;
        if (temporizador >= 0.15f) //Cada 0.15 seg
        {
            direccionGiro = direccionGiro * -1f; // Invierte la dirección del giro
            temporizador = 0f; // reiniciamos el temporizador
        }
        // Aplicar el giro
        transform.Rotate(0, 0, velocidadGiro * direccionGiro * Time.deltaTime);
    }
    private void OnCollisionEnter(Collision choque) //Script de DA;O
    {
        if (choque.gameObject.name == "Sapolio") // Si el objeto se llama Sapolio
        {
            // Le pedimos a Sapolio su script de vida (el mismo componente que usamos en el disparo)
            sistemaVida vidaSapolio = choque.gameObject.GetComponent<sistemaVida>();

            if (vidaSapolio != null) //Ultima comprobacion si Sapolio tiene script Vida
            {
                vidaSapolio.RecibirDmg(danoQueHace); // Llamamos a su función pública para restarle salud
                print("¡La cucaracha golpeó a Sapolio y le hizo daño!"); // Imprimimos en consola
            }
            // Destruimos la cucaracha después del golpe, importante.
            Destroy(gameObject);
        }
    }
}