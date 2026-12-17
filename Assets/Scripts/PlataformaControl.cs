using NUnit.Framework.Constraints;
using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using MinAttribute = UnityEngine.MinAttribute;
[RequireComponent(typeof(Rigidbody2D))]
public class PlataformaControl : MonoBehaviour
{
    private Rigidbody2D fisica;

    private BoxCollider2D hitbox;

    [SerializeField,Min(0.1f),Max(2f)] private float velocidad = 0.5f;

    [SerializeField] private float tolerancia = 0.01f;

    [SerializeField,Max(3),Min(1)] private int tipo;

    [SerializeField] private float tiempoEspera = 6f;

    [SerializeField] private float tiempoMedio = 3f;

    private float tiempoInicio;

    [Header("ObjetosFamiliares")]

    [SerializeField] private GameObject[] objetosHijos;

    [Header("Coordenadas de la plataforma")]

    private Vector2 posicionOriginal;

    private Vector2 posicionFinal;

    [SerializeField] private Vector2[] paradas;

    private Boolean moviendose = true;

    private Boolean activada = false;

    private Boolean subiendo = true;

    private int paradaActual = 1;

    void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
    }

    public Vector2 Velocidad
    {
        get; 
        private set;
    } 

    void Start()
    {
        if (tipo == 2)
        {
            if (objetosHijos == null || objetosHijos.Length == 0)
            {
                Debug.LogError("No hay objetos hijos asignados para la plataforma derrumbable!");
                return;
            }
        }
        else if (tipo == 3)
        {
            if (objetosHijos == null || objetosHijos.Length == 0)
            {
                Debug.LogError("No hay objetos hijos asignados para la plataforma parpadeante!");
                return;
            }
        }
        else if (tipo == 4)
        {
            posicionOriginal = paradas[0];
            posicionFinal = paradas[1];
            if (paradas == null || paradas.Length < 2)
            {
                Debug.LogError("La plataforma ascensor necesita al menos dos paradas!");
                return;
            }
        }
        else
        {
            Debug.LogError("Tipo de plataforma no válido!");
            return;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        tipador();
    }

    private void OnDrawGizmos()
    {
        if(posicionOriginal == null || posicionFinal == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Gizmos.DrawLine(posicionOriginal, posicionFinal);
    }

    private void tipador()
    {
        if (tipo == 3)
        {
            PlataformaParpadeante();
        }
        else if (tipo == 4)
        {
            PlataformaAscensor();
        }
    }

    private void PlataformaDerrumbable()
    {
        StartCoroutine(ParpadearRoutine(0.1f, 2f));
    }

    public void Presionada()
    {
        if(tipo != 2)
        {
            return;
        }

        PlataformaDerrumbable();
        return;
    }

    private void PlataformaParpadeante()
    {
        if (!activada)
        {
            Debug.Log("Iniciando parpadeo de la plataforma");
            activada = true;
            StartCoroutine(ParpadearRoutine(tiempoMedio, tiempoEspera));
        }
    }

    private System.Collections.IEnumerator ParpadearRoutine(float pausaCada,float duracionPausa)
    {
        float tiempoDesdePausa = 0f;

        while (SceneManager.GetActiveScene().name == "Nivel1")  // Reemplaza "Nivel1" con el nombre de tu escena
        {
            if (tiempoDesdePausa >= pausaCada)
            {
                tiempoDesdePausa = 0f;
                yield return new WaitForSeconds(duracionPausa);
                hitbox.enabled = false;
                DesaparecerHijos(false);
                yield return new WaitForSeconds(duracionPausa);
                hitbox.enabled = true;
                DesaparecerHijos(true);
                if (tipo == 3)
                {
                    activada = false;
                    yield break;
                }
                yield break;
            }
            tiempoDesdePausa += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    private void DesaparecerHijos(Boolean estado)
    {
        foreach (GameObject hijo in objetosHijos)
        {
            SpriteRenderer hijoSprite = hijo.GetComponent<SpriteRenderer>();
            hijoSprite.enabled = estado;
        }
    }

    private void PlataformaAscensor()
    {
        tiempoInicio = Time.time;

        if (Vector2.Distance(fisica.position, posicionFinal) <= tolerancia)
        {
            if (moviendose)
            {
                moviendose = false;
                Invoke(nameof(CalcularRuta), tiempoEspera);
            }
        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionFinal, velocidad * Time.fixedDeltaTime));
    }

    private void CalcularRuta()
    {

        Debug.Log("Cambiando de parada");
        if (subiendo)
        {
            if (paradaActual + 1 >= paradas.Length)
            {
                posicionOriginal = posicionFinal;
                posicionFinal = paradas[paradaActual--];
                subiendo = false;
            }
            else
            {
                posicionOriginal = posicionFinal;
                posicionFinal = paradas[paradaActual++];
            }
        }
        else
        {
            if (paradaActual - 1 < 0)
            {
                posicionOriginal = posicionFinal;
                posicionFinal = paradas[paradaActual++];
                subiendo = true;
            }
            else
            {
                posicionOriginal = posicionFinal;
                posicionFinal = paradas[paradaActual--];
            }
        }
        moviendose = true;
    }
}
