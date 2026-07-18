using UnityEngine;

public class objetoColeccionable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Buscamos el script de disparo de Sapolio y le sumamos 1 carga
            disparoLejia armaSapolio = other.GetComponent<disparoLejia>();
            if (armaSapolio != null)
            {
                armaSapolio.AñadirCargaAerosol(1);
            }

            // Sumar puntos al GameManager
            if (gameManager.instance != null)
            {
                gameManager.instance.SumarPunto();
            }
            Destroy(gameObject);
        }
    }
}