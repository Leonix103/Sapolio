using UnityEngine;

public class ObjetoColeccionable : MonoBehaviour
{
    // OnTriggerEnter es una función de Unity que se dispara automáticamente
    // cuando un objeto entra en el espacio físico de este Collider.
    private void OnTriggerEnter(Collider other)
    {
        // Verificamos que el objeto que nos chocó sea Sapolio (el jugador)
        // y no una cucaracha o una pared por accidente.
        if (other.CompareTag("Player"))
        {
            // Llamamos al gameManager
            if (gameManager.instance != null)
            {
                gameManager.instance.SumarPunto();

                // Destruimos este objeto 3D para que desaparezca del mapa
                // simulando que Sapolio lo recogió.
                Destroy(gameObject);
            }
        }
    }
}