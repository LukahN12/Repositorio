using UnityEngine;

public class ControlPowerup : MonoBehaviour
{

    [SerializeField, Range(1, 10)] private int cantidad = 2;

    [SerializeField] private AudioClip sonidoPowerUp;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
        {
            return;
        }

        if (collision.gameObject.TryGetComponent(out MovimientoJugador movimientoJugador))
        {
            movimientoJugador.incrementarPuntos(cantidad);
            bool ultimoPowerup = GameObject.FindGameObjectsWithTag("PowerUp").Length == 0; 
            AudioSource audioSource = GetComponent<AudioSource>();

            Destroy(gameObject);

            if (sonidoPowerUp != null && audioSource != null)
            {
                audioSource.PlayOneShot(sonidoPowerUp);
            }

            if (ultimoPowerup)
            {
                movimientoJugador.Victoria();
            }
        } else
        {
            Debug.LogWarning("El objeto que colisionó no tiene el componente MovimientoJugador.");
        }
    }
}
