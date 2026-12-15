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

    [Header("ObjetosFamiliares")]

    [SerializeField] private GameObject padre;

    [SerializeField] private SpriteRenderer sprite;

    [SerializeField] private GameObject[] objetosHijos;

    [Header("Coordenadas de la plataforma")]

    private Vector2 posicionOriginal;

    private Vector2 posicionFinal;

    [SerializeField] private Vector2[] paradas;

    private Boolean moviendose = true;

    private Boolean activada = false;

    private Boolean subiendo = true;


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
        if (tipo == 1)
        {
            if (posicionOriginal == null || posicionFinal == null)
            {
                Debug.LogError("Ninguna de las posiciones de origen o destino pueden estar vacias!");
                return;
            }

        }
        else if (tipo == 2)
        {
            if (sprite == null)
            {
                Debug.LogError("No hay sprite asignado para la plataforma parpadeante!");
                return;
            }
        }
        else if (tipo == 3)
        {
            if (sprite == null)
            {
                Debug.LogError("No hay sprite asignado para la plataforma parpadeante!");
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
        if (tipo == 1)
        {
            PlataformaMovil();
        }
        else if (tipo == 2)
        {
            PlataformaDerrumbable();
        }
        else if (tipo == 3)
        {
            PlataformaParpadeante();
        }
        else if (tipo == 4)
        {
            PlataformaAscensor();
        }
    }

    private void PlataformaMovil()
    {
        Vector2 posicionObjetivo;
        if (moviendose)
        {
            posicionObjetivo = posicionFinal;
        }
        else
        {
            posicionObjetivo = posicionOriginal;
        }

        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            moviendose = !moviendose;
            posicionObjetivo = moviendose ? posicionFinal : posicionOriginal;

        }
        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
    }

    private void PlataformaDerrumbable()
    {
        if (activada)
        {
            StartCoroutine(ParpadearRoutine(0.1f, 2f));
            activada = false;
        }
    }

    public void Presionada()
    {
        if(tipo != 2)
        {
            return;
        }

        activada = true;
        return;
    }

    private void PlataformaParpadeante()
    {
        if (!activada)
        {
            activada = true;
            StartCoroutine(ParpadearRoutine(5f, 3f));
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
                sprite.enabled = false;
                yield return new WaitForSeconds(duracionPausa);
                hitbox.enabled = true;
                sprite.enabled = true;
                yield break;
            }
            tiempoDesdePausa += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    private void PlataformaAscensor()
    {
        int paradaActual = 1;

        if (Vector2.Distance(fisica.position, posicionFinal) <= tolerancia)
        {
            moviendose = false;
            do
            {
                if (tiempoEspera < 0f)
                {
                    if (subiendo)
                    {
                        if (paradaActual + 1 > paradas.Length)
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
                    tiempoEspera = 6f; // Reinicia el tiempo  de espera para la próxima parada
                }
                else
                {
                    tiempoEspera -= Time.fixedDeltaTime;
                }
            } while (!moviendose);
        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionFinal, velocidad * Time.fixedDeltaTime));
    }
}
