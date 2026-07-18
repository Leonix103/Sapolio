using UnityEngine;

public class objetoColeccionable : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            disparoLejia armaSapolio = other.GetComponent<disparoLejia>();
            if (armaSapolio != null)
            {
                armaSapolio.AñadirCargaAerosol(1);
            }
            if (gameManager.instance != null)
            {
                gameManager.instance.SumarPunto();
            }
            Destroy(gameObject);
        }
    }
}