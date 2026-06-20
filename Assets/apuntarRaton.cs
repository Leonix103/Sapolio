using UnityEngine;
using UnityEngine.InputSystem; // Necesario para usar el teclado y mouse en Unity

public class apuntarRaton : MonoBehaviour
{
    public Camera camaraPrincipal;
    public float profundidadEnemigos = 8f;

    void Update()
    {
        Apuntar();
    }

    private void Apuntar()
    {
        ///
        /// Este apartado se complico muchisimo por la rotacion del player.
        /// buscando por internet esta solucion fue la que dio mejores resultados
        ///

        // Obtenemos la posición actual del mouse
        Vector2 posicionRaton = Mouse.current.position.ReadValue();

        // Trazamos un rayo matemático desde la cámara pasando por el cursor
        Ray rayo = camaraPrincipal.ScreenPointToRay(posicionRaton);

        // Creamos un plano matemático invisible mirando hacia nosotros (Vector3.back)
        // a la profundidad donde spawnearán las bacterias y virus.
        Plane planoPunteria = new Plane(Vector3.back, new Vector3(0, 0, profundidadEnemigos));

        // Calculamos exactamente en qué punto el rayo del mouse cruza ese plano invisible
        if (planoPunteria.Raycast(rayo, out float distanciaAlPlano))
        {
            // Obtenemos las coordenadas 3D exactas de ese impacto
            Vector3 puntoDeMira = rayo.GetPoint(distanciaAlPlano);

            // Calculamos la dirección hacia la que debe rotar Sapolio
            Vector3 direccionMirada = puntoDeMira - transform.position;

            // Importante, anulamos el eje Y de la dirección.
            // Para que Sapolio no se caiga de boca si apuntamos muy arriba o muy abajo.
            direccionMirada.y = 0f;

            // Aplicamos la rotación
            if (direccionMirada != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direccionMirada);
            }

            // Debug, Dibuja una línea cyan a donde apuntas
            Debug.DrawRay(transform.position, puntoDeMira - transform.position, Color.cyan);
        }
    }
}