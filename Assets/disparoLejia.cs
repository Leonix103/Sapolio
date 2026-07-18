using UnityEngine;
using UnityEngine.InputSystem;

public class disparoLejia : MonoBehaviour
{
    public float dmgLejia = 25f;
    public float rangoLejia = 15f;

    public float dmgEscobilla = 50f;
    public float rangoEscobilla = 2.5f;
    public float cadenciaEscobilla = 0.8f;
    private float tiempoProximoGolpe = 0f;

    public float dmgAerosol = 500f;
    public float radioAerosol = 15f;
    public int cargasAerosol = 1;

    public Camera camaraPrincipal;
    public Transform puntoDeDisparo; // Debug, solo usamos el cubito del arma como punto de inicio del disparo

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null) return;
        ProcesarInputs();
    }

    private void ProcesarInputs()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            DispararLejia();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame && Time.time >= tiempoProximoGolpe)
        {
            tiempoProximoGolpe = Time.time + cadenciaEscobilla;
            AtacarEscobilla();
        }

        if (Keyboard.current.qKey.wasPressedThisFrame && cargasAerosol > 0)
        {
            UsarAerosol();
        }
    }

    private void DispararLejia()
    {
        Ray rayo = camaraPrincipal.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit impacto;

        // Si el rayo invisible choca con algo...
        if (Physics.Raycast(rayo, out impacto, rangoLejia))
        {
            // 1. DIBUJO VISUAL: Una línea desde la mano HASTA el punto exacto donde chocó la bala
            Debug.DrawLine(puntoDeDisparo.position, impacto.point, Color.red, 0.1f); // 0.1f dura un parpadeo

            sistemaVida vida = impacto.collider.GetComponent<sistemaVida>();
            if (vida != null)
            {
                vida.RecibirDmg(dmgLejia);
                print("¡Disparo acertado en: " + impacto.collider.name + "!");
            }
        }
        else
        {
            Vector3 finalDelRayo = rayo.origin + rayo.direction * rangoLejia;
            Debug.DrawLine(puntoDeDisparo.position, finalDelRayo, Color.red, 0.1f);
        }
    }

    private void AtacarEscobilla()
    {
        print("¡SWIPE! Ataque de Escobilla");
        Ray rayo = camaraPrincipal.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit impacto;

        // Visual del alcance cuerpo a cuerpo (0.2f de duración para que parezca un zarpazo)
        Debug.DrawRay(puntoDeDisparo.position, rayo.direction * rangoEscobilla, Color.blue, 0.2f);

        if (Physics.SphereCast(rayo, 1.5f, out impacto, rangoEscobilla))
        {
            sistemaVida vida = impacto.collider.GetComponent<sistemaVida>();
            if (vida != null)
            {
                vida.RecibirDmg(dmgEscobilla);
                print("¡Impacto cuerpo a cuerpo en: " + impacto.collider.name + "!");
            }
        }
    }

    private void UsarAerosol()
    {
        print("¡AEROSOL QUÍMICO LIBERADO! Daño masivo en área.");
        cargasAerosol--;

        VisualizarBombaAerosol();

        Collider[] objetosGolpeados = Physics.OverlapSphere(transform.position, radioAerosol);

        foreach (Collider obj in objetosGolpeados)
        {
            if (obj.CompareTag("Enemigo") || obj.CompareTag("Jefe"))
            {
                sistemaVida vida = obj.GetComponent<sistemaVida>();
                if (vida != null)
                {
                    vida.RecibirDmg(dmgAerosol);
                    print("¡La bomba desintegró a: " + obj.name + "!");
                }
            }
        }
    }

    private void VisualizarBombaAerosol()
    {
        int numeroDeRayos = 40;
        for (int i = 0; i < numeroDeRayos; i++)
        {
            Vector3 direccionAleatoria = Random.onUnitSphere;
            // Explosión verde que dura medio segundo (0.5f)
            Debug.DrawRay(transform.position, direccionAleatoria * radioAerosol, Color.green, 0.5f);
        }
    }

    public void AñadirCargaAerosol(int cantidad)
    {
        cargasAerosol += cantidad;
        print("¡Recarga recogida! Cargas de Aerosol: " + cargasAerosol);
    }
}