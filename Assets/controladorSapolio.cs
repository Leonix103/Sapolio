using UnityEngine;
using UnityEngine.InputSystem;

public class controladorSapolio : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public Transform puntoCamara;
    public float sensibilidadRaton = 0.5f;
    private float rotacionX = 0f;
    void Start()
    {
        // Bloquearemos al cursor en el centro de la pantalla y lo ocultamos
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        RotarCamara();
        MoverPersonaje();
        if (Mouse.current.leftButton.wasPressedThisFrame)
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    }

    private void RotarCamara()
    {
        // Capturamos el movimiento del ratón usando InputSystem, obtiene el movimiento del mouse (cuántos píxeles se ha desplazado) desde el cuadro (frame) anterior
        Vector2 deltaRaton = Mouse.current.delta.ReadValue();

        // Con esta línea giramos al personaje de izquierda a derecha (Eje Y) según el movimiento del ratón
        transform.Rotate(Vector3.up * deltaRaton.x * sensibilidadRaton);

        // Rotar la cámara de arriba a abajo (Eje X) para mirar hacia arriba y abajo
        if (puntoCamara != null)
        {
            rotacionX -= deltaRaton.y * sensibilidadRaton; // Invertimos el movimiento del ratón para que subir sea mirar hacia arriba
            rotacionX = Mathf.Clamp(rotacionX, -60f, 60f); // Limitamos para que no se rompa el cuello
            puntoCamara.localRotation = Quaternion.Euler(rotacionX, 0f, 0f); // Aplicamos la rotación a la cámara
        }
    }

    private void MoverPersonaje()
    {
        float movX = 0f;
        float movZ = 0f;

        // Leer teclado (puedes usar WASD)
        if (Keyboard.current.wKey.isPressed) movZ += 1f;
        if (Keyboard.current.sKey.isPressed) movZ -= 1f;
        if (Keyboard.current.aKey.isPressed) movX -= 1f;
        if (Keyboard.current.dKey.isPressed) movX += 1f;

        // Necesitamos que el movimiento sea relativo a la rotación del personaje, no al mundo
        Vector3 movimiento = transform.right * movX + transform.forward * movZ;

        // Normalizamos para que no se mueva más rápido en diagonal
        if (movimiento.magnitude > 1f) movimiento.Normalize();

        // Aplicar movimiento
        transform.position += movimiento * velocidadMovimiento * Time.deltaTime;
    }
}
