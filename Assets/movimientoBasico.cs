using UnityEngine;
using UnityEngine.InputSystem; // Necesario para usar el teclado

public class movimientoBasico : MonoBehaviour
{
    [Header("Configuración de Movimiento")] // Organiza las variables en el Inspector
    public float velocidad = 8f; // Velocidad a la que se moverá el personaje

    void Update() // Método que se llama una vez cada frame sin parar
    {
        // --------------------------------------------------------
        // REGLA DEL JUEGO: Moverse horizontalmente con A y D
        // --------------------------------------------------------
        // Moverse a la izquierda
        if (Keyboard.current.aKey.isPressed)
        {
            // Sumamos un Vector3 negativo en X
            transform.position = transform.position + new Vector3(-velocidad * Time.deltaTime, 0, 0); // Vector3(x, y, z) -velocidad en X, 0 en Y y Z
        }
        // Moverse a la derecha
        if (Keyboard.current.dKey.isPressed)
        {
            // Sumamos un Vector3 positivo en X
            transform.position = transform.position + new Vector3(velocidad * Time.deltaTime, 0, 0); // Vector3(x, y, z) +velocidad en X, 0 en Y y Z
        }
    }
}