using UnityEngine;

public class jefeInvocador : MonoBehaviour
{
    public float tiempoEntreOlas = 4f; // Cada cuántos segundos invoca
    public int bichosPorOla = 3;       // Cuántos invoca de golpe
    private float temporizador = 0f;

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= tiempoEntreOlas)
        {
            InvocarHorda();
            temporizador = 0f;
        }
    }

    private void InvocarHorda()
    {
        for (int i = 0; i < bichosPorOla; i++)
        {
            // Elige 50/50 entre cucaracha y mosca del GameManager
            GameObject bicho = (Random.Range(0, 2) == 0) ? gameManager.instance.cucarachaPrefab : gameManager.instance.moscaPrefab;
            // Aparecen en un radio de 3 metros alrededor del jefe
            Vector2 circulo = Random.insideUnitCircle.normalized * 3f;
            Vector3 posicionSpawn = transform.position + new Vector3(circulo.x, 0, circulo.y);
            Instantiate(bicho, posicionSpawn, Quaternion.identity);
        }
    }
}