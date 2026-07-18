using UnityEngine;

public class gameManager : MonoBehaviour
{
    public static gameManager instance;
    public int puntajeTotal = 0;
    public bool juegoTerminado = false;
    // Configuracion de temporizadores
    public float tiempoNivel = 30f;   // 1 minutos de juego
    public float tiempoParaSiguienteCucaracha = 2f;
    private float cuentaRegresivaTiempo; // privado temporizador para fin de nivel
    private float cuentaRegresivaSpawn; // privado spawn tempo
    // Configuración de spawn de enemigos
    public GameObject cucarachaPrefab; // Cucaracha
    public GameObject moscaPrefab; // Mosca
    public Transform jugador; // Referencia al jugador para spawn de enemigos
    // Ajuste de distancia de spawn
    public float distanciaMinimaSpawn = 5f;
    public float distanciaMaximaSpawn = 12f;
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
        cuentaRegresivaTiempo = tiempoNivel;
        cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha;
    }

    void Update()
    {
        if (juegoTerminado) return; // Si el juego ha terminado, no hacemos nada más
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
            // Elegimos aleatoriamente entre cucaracha o mosca
            GameObject enemigo = (Random.Range(0, 2) == 0) ? cucarachaPrefab : moscaPrefab;

            // Calculamos un punto aleatorio alrededor de Sapolio (X, Z)
            Vector2 direccion = Random.insideUnitCircle.normalized * Random.Range(distanciaMinimaSpawn, distanciaMaximaSpawn);

            // Creamos la posición 3D. Le sumamos 3.5f en el eje Y para que AMBOS vuelen.
            Vector3 posicionFinal = jugador.position + new Vector3(direccion.x, 3.5f, direccion.y);

            // Calculamos la rotación para que miren hacia el jugador
            Vector3 mirarA = jugador.position - posicionFinal;
            mirarA.y = 0;

            // Aparecemos al enemigo y reiniciamos el reloj
            Instantiate(enemigo, posicionFinal, Quaternion.LookRotation(mirarA));
            cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha;
        }
    }
    public void SumarPunto()
    {
        if (juegoTerminado) return; // Evita sumar puntos si ya ganaste

        puntajeTotal += 1;
        // Rúbrica: "mostrar el nuevo puntaje en consola"
        print("Mi puntaje es: " + puntajeTotal);
    }

    public void LlegarAMeta()
    {
        if (juegoTerminado) return;

        juegoTerminado = true;
        // Rúbrica: "Al llegar al objeto Meta deberá mostrarse..."
        print("Has Ganado");
        Time.timeScale = 0; // Congela el juego al ganar
    }
}