using UnityEngine;
using UnityEngine.InputSystem;

public class disparoLejia : MonoBehaviour
{
    public float dmg = 25f;
    public float rango = 100f;
    public Transform puntoDeDisparo;
    public Camera camaraPrincipal;

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame) // Al principio quise poner un temporizador entre cada disparo, pero no supe como.
        // wasPressedThisFrame hace el trabajo bien para un arma rapida.
        {
            Disparar();
        }
    }

    private void Disparar()
    {
        // Capturamos la posición del mouse usando InputSystem
        Vector2 posicionRaton = Mouse.current.position.ReadValue();

        // Trazamos un rayo matemático desde la cámara pasando por el cursor
        Ray rayoCamara = camaraPrincipal.ScreenPointToRay(posicionRaton);

        // Usamos Raycast en ese rayo para verificar si chocó con algo
        if (Physics.Raycast(rayoCamara, out RaycastHit impacto, rango))
        {
            // Verificamos si tocaste una cucaracha pidiendo el script Vida
            sistemaVida vidaObjetivo = impacto.collider.GetComponent<sistemaVida>();
            // Si es diferente de null, entonces recibe dmg
            if (vidaObjetivo != null)
            {
                vidaObjetivo.RecibirDmg(dmg);
            }

            // Debug linea amarilla
            Debug.DrawLine(puntoDeDisparo.position, impacto.point, Color.yellow, 0.5f);
        }
        else
        {
            // Si disparas al cielo o fuera del mapa, dibujamos una línea al infinito
            Vector3 puntoLejano = rayoCamara.GetPoint(rango);
            Debug.DrawLine(puntoDeDisparo.position, puntoLejano, Color.yellow, 1.5f);
        }
    }
}