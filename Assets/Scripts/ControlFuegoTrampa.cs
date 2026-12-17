using UnityEngine;

public class HitboxFuego : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player") &&
            !otro.transform.root.CompareTag("Player"))
            return;

        MovimientoJugador jugador =
            otro.GetComponentInParent<MovimientoJugador>();

        if (jugador != null)
        {
            jugador.quitarVida();
        }
        else
        {
            Debug.LogError(
                "No se encontró MovimientoJugador en el jugador ni en sus padres."
            );
        }
    }
}