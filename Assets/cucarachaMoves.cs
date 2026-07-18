using UnityEngine;

public class cucarachaMoves : MonoBehaviour
{
    public float velocidadCorrer = 5f;
    public float danoQueHace = 10f;
    public float velocidadGiro = 100f;
    private float temporizador = 0f;
    private float direccionGiro = 1f;
    private Vector3 trayectoriaAtaque;

    void Start()
    {
        trayectoriaAtaque = transform.forward;
    }
    void Update()
    {
        transform.position += trayectoriaAtaque * velocidadCorrer * Time.deltaTime;
        // Tambaleo
        temporizador = temporizador + Time.deltaTime;
        if (temporizador >= 0.15f)
        {
            direccionGiro = direccionGiro * -1f;
            temporizador = 0f;
        }

        transform.Rotate(0, 0, velocidadGiro * direccionGiro * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision choque)
    {
        if (choque.gameObject.CompareTag("Player"))
        {
            sistemaVida vidaSapolio = choque.gameObject.GetComponent<sistemaVida>();

            if (vidaSapolio != null)
            {
                vidaSapolio.RecibirDmg(danoQueHace);
                print("¡La cucaracha golpeó a Sapolio y le hizo daño!");
            }

            Destroy(gameObject);
        }
    }
}