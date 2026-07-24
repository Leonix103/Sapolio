using UnityEngine;

public class sistemaVida : MonoBehaviour
{
    [Header("Configuración de Salud")] // Solo para organizar en el inspector
    [Tooltip("La cantidad máxima de vida que este objeto puede tener.")]
    public float vidaMaxima = 100f;
    private float vidaActual; //Variable privada importante para llevar el conteo de la vida actual del objeto

    void Start()
    {
        vidaActual = vidaMaxima; // Al iniciar el juego, la vida actual es igual a la máxima
    }

    public void RecibirDmg(float cantidad) // Método público para que el disparo de lejía pueda restar vida
    {
        vidaActual -= cantidad; // Restamos la cantidad de daño recibida a la vida actual.
        print(gameObject.name + " recibió " + cantidad + " de daño. Vida restante: " + vidaActual); // Usamos un print para mostrar en la consola cuánto daño se recibió y cuánta vida queda

        if (vidaActual <= 0) // Si la vida llega a cero o menos, el objeto muere
        {
            vidaActual = 0; // Aseguramos que la vida no sea negativa porsiaca
            Morir();
        }
    }

    private void Morir()
    {
        print(gameObject.name + " ha sido eliminado.");

        // Si es enemigo común
        if (gameObject.CompareTag("Enemigo"))
        {
            if (gameManager.instance != null) gameManager.instance.EnemigoDerrotado();
            Destroy(gameObject);
        }
        // NUEVO: Si es un Jefe, notificamos la victoria
        else if (gameObject.CompareTag("Jefe"))
        {
            if (gameManager.instance != null)
            {
                gameManager.instance.JefeDerrotado(); // Avisamos al manager
            }
            Destroy(gameObject);
        }
        // Si es Sapolio
        else if (gameObject.CompareTag("Player"))
        {
            print("¡Sapolio ha sido derrotado! Game Over.");
            Time.timeScale = 0;
            if (gameManager.instance != null) gameManager.instance.juegoTerminado = true;
        }
    }
}