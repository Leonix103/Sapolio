using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        // Verifica que exista un objetivo asignado, porsiacaso
        if (target == null) return;

        // Mueve la cámara siguiendo al personaje.
        // La posición X se multiplica por 0.4 para que la cámara se desplace más lento y genere un efecto de profundidad. SE NOTA MUCHO
        // En Y se añade 2.5 para mantener la cámara más arriba. Altura del personaje
        // En Z se resta 2 para colocar la cámara detrás del personaje. Camara al hombro
        transform.position = new Vector3(
            target.position.x * 0.4f,
            target.position.y + 2.5f,
            target.position.z - 2f
        );

        // Inclina la cámara 15 grados hacia abajo.
        // Esto crea una sensación de profundidad, se nota mucho
        transform.rotation = Quaternion.Euler(15f, 0f, 0f);
    }
}