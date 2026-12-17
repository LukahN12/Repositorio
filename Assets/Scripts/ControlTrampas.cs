 using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI;

public class ControlTrampas : MonoBehaviour
{
    [SerializeField] private GameObject hijo;

    private Boolean activada = false;

    private Boolean disparando = false;

    [Header("Detectores")]

    public float longitudRaycastDown = 1.5f;

    public float longitudRaycastUp = 1.8f;

    private bool tocandoJugador;
    private Animator animadorTrampa;

    [Header("Tiempo")]

    [SerializeField, Min(1)] private float intervaloEspera = 20f;

    [SerializeField] private float duracionDisaparo = 10f;

    [Header("tipo")]

    [SerializeField] private int tipo;

    void Awake()
    {
        animadorTrampa = GetComponent<Animator>();
    }

    private void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (tipo == 1)
        {
            trampaFuego();
            animarTrampaFuego();
        }
    }

    private void trampaFuego()
    {
        if (!disparando)
        {
            disparando = true;
            StartCoroutine(DispararRoutine(intervaloEspera, duracionDisaparo));
        }
    }

    private System.Collections.IEnumerator DispararRoutine(
        float pausaCada,
        float duracionPausa)
    {

        float tiempoDesdePausa = 0f;
        while (SceneManager.GetActiveScene().name == "Nivel1")
        {
            if (tiempoDesdePausa >= pausaCada)
            {
                activada = true;

               

                tiempoDesdePausa = 0f;

                yield return new WaitForSeconds(duracionPausa);

                activada = false;
                disparando = false;

                yield break;
            }

            tiempoDesdePausa += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    private void animarTrampaFuego()
    {
        if (animadorTrampa == null)
        {
            return;
        }

        if(activada)
        {
            animadorTrampa.Play("TrampaFuegoAnim");

            hijo.SetActive(true);

        } else
        {
            animadorTrampa.Play("TrampaFuegoIdle");

            hijo.SetActive(false);
        }
    }
}
