using UnityEngine;

public class gameManager : MonoBehaviour
{
    [Header("Configuración")]
    public GameObject cucarachaPrefab; // Cucarachon
    public float tiempoNivel = 120f;   // 2 minutos de juego
    public float tiempoParaSiguienteCucaracha = 2f;

    private float cuentaRegresivaTiempo; // privado temporizador para fin de nivel
    private float cuentaRegresivaSpawn; // privado spawn tempo

    void Start()
    {
        cuentaRegresivaTiempo = tiempoNivel;
        cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha;
    }

    void Update()
    {
        cuentaRegresivaTiempo = cuentaRegresivaTiempo - Time.deltaTime; //Cuenta regresiva usando time.deltaTime

        if (cuentaRegresivaTiempo <= 0)
        {
            print("¡SE ACABÓ EL TIEMPO!");
            Time.timeScale = 0;
            return; // Final
        }

        cuentaRegresivaSpawn = cuentaRegresivaSpawn - Time.deltaTime; // Spawn de cucarachas

        if (cuentaRegresivaSpawn <= 0)
        {
            // Creamos una posicion aleatoria ????
            float xAleatoria = Random.Range(-4f, 4f);
            Vector3 posicion = new Vector3(xAleatoria, 2f, 10f); // Altura

            // Rotacion
            Quaternion rotacionInicial = Quaternion.Euler(0, 90, 0);

            // Clonamos la cucaracha con la nueva rotación
            Instantiate(cucarachaPrefab, posicion, rotacionInicial);
            // Reiniciamos el reloj para que pasen otros 2 segundos
            cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha;
        }
    }
}