using UnityEngine;

public class gameManager : MonoBehaviour
{
    public static gameManager instance; // Singleton
    public int puntajeTotal = 0;
    public bool juegoTerminado = false;
    public int jefesDerrotados = 0;
    [Header("Sistema de Niveles")]
    public int nivelActual = 1;
    public int enemigosDerrotados = 0;
    public Transform jugadorObj; // El Transform de Sapolio
    public Transform inicioNivel2; // tp a nivel 2
    public Transform inicioNivel3; // tp a nivel 3

    [Header("Configuración")]
    public GameObject cucarachaPrefab;
    public GameObject moscaPrefab;
    public Transform jugador;
    public float distanciaMinimaSpawn = 5f;
    public float distanciaMaximaSpawn = 12f;
    public float tiempoNivel = 120f; // 120 seg termina el juego
    public float tiempoParaSiguienteCucaracha = 2f;

    private float cuentaRegresivaTiempo;
    private float cuentaRegresivaSpawn;

    void Awake()
    {
        if (instance == null) { instance = this; }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        cuentaRegresivaTiempo = tiempoNivel;
        cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha;
    }

    void Update()
    {
        if (juegoTerminado) return;

        cuentaRegresivaTiempo = cuentaRegresivaTiempo - Time.deltaTime;

        if (cuentaRegresivaTiempo <= 0)
        {
            print("¡SE ACABÓ EL TIEMPO!");
            Time.timeScale = 0;
            juegoTerminado = true;
            return;
        }

        cuentaRegresivaSpawn = cuentaRegresivaSpawn - Time.deltaTime;

        if (cuentaRegresivaSpawn <= 0)
        {
            GameObject enemigo = (Random.Range(0, 2) == 0) ? cucarachaPrefab : moscaPrefab;
            Vector2 direccion = Random.insideUnitCircle.normalized * Random.Range(distanciaMinimaSpawn, distanciaMaximaSpawn);
            Vector3 posicionFinal = jugador.position + new Vector3(direccion.x, 3.5f, direccion.y);

            Vector3 mirarA = jugador.position - posicionFinal; // que mire al jugador cuando haga spawn
            mirarA.y = 0;

            Instantiate(enemigo, posicionFinal, Quaternion.LookRotation(mirarA));
            cuentaRegresivaSpawn = tiempoParaSiguienteCucaracha; // cada 2 seg
        }
    }

    public void SumarPunto() // Método para sumar puntos al puntaje total
    {
        if (juegoTerminado) return;
        puntajeTotal += 1;
        print("Mi puntaje es: " + puntajeTotal);
    }

    public void LlegarAMeta() // Método para indicar que el jugador ha ganado el juego
    {
        if (juegoTerminado) return;
        juegoTerminado = true;
        print("Has Ganado");
        Time.timeScale = 0;
    }
    public void EnemigoDerrotado() // Método para avanzar de nivel al derrotar 10 enemigos
    {
        if (juegoTerminado) return;

        enemigosDerrotados++;
        print("Enemigo eliminado. Llevas: " + enemigosDerrotados + " / 10");

        if (enemigosDerrotados >= 10)
        {
            AvanzarDeNivel();
        }
    }

    private void AvanzarDeNivel() // Método para avanzar al siguiente nivel
    {
        if (nivelActual == 1)
        {
            print("¡Avanzando al Nivel 2 (Cocina)!");
            jugadorObj.position = inicioNivel2.position;
            nivelActual = 2;
            enemigosDerrotados = 0; // Reiniciamos la cuenta para el siguiente nivel
        }
        else if (nivelActual == 2)
        {
            print("¡Avanzando al Nivel 3 (Baño)!");
            jugadorObj.position = inicioNivel3.position;
            nivelActual = 3;
            enemigosDerrotados = 0; // Reiniciamos la cuenta
        }
    }
    public void JefeDerrotado()
    {
        jefesDerrotados++;

        if (jefesDerrotados >= 2)
        {
            Debug.Log("¡Felicidades, has ganado el juego!");

            // Congelamos el tiempo para detener toda la acción
            Time.timeScale = 0;

            // Opcional: Si tienes una variable de estado, actualízala
            juegoTerminado = true;
        }
    }
}