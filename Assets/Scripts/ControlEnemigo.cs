using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
public class ControlEnemigo : MonoBehaviour
{
    private Rigidbody2D fisica;

    private SpriteRenderer sprite;

    private Animator animador;

    private Boolean moviendose = true;

    private Boolean moviendoserRoutine = false;

    private Boolean quieto = true;

    [Header("Posiciones de desplazamiento")]

    public float velocidad = 1.2f;

    [SerializeField] private Vector2 posicionOriginal;

    [SerializeField] private Vector2 posicionFinal;

    [SerializeField] private float tolerancia = 0.01f;

    [SerializeField, UnityEngine.Min(1), Max(3)] private int tipo = 0;

    void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
    }

    private void Start()
    {
        fisica.position = posicionOriginal;
    }

    void FixedUpdate()
    {
        if(velocidad <= 0)
        {
            return;
        }

        SelectorPatrulla(tipo);
        animarEnemigo();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.quitarVida();
        } else
        {
            Debug.LogError("El objeto Player necesita MovimientoJugador para poder reaparecer");
        }
    }

    private void animarEnemigo()
    {
        if (animador == null)
        {
            return;
        }

        if (quieto)
        {
            animador.Play("EnemigoQuieto");
        }
        else
        {
            if (posicionOriginal.x != posicionFinal.x)
            {
                animador.Play("EnemigoAndar");
            }
            else if (posicionOriginal.y != posicionFinal.y)
            {
                animador.Play("EnemigoQuieto");
            }
        }
    }

    private void OrientarSprite()
    {
        if (sprite == null)
        {
            return;
        }

        if (posicionOriginal.x != posicionFinal.x) {
            if (moviendose)
            {
                sprite.flipX = false;
            }
            else
            {
                sprite.flipX = true;
            }
        } else if (posicionOriginal.y != posicionFinal.y){
            if (moviendose) {

                sprite.flipY = false;
            } else
            {
                sprite.flipY = true;
            }
        }

        
    }

    private void SelectorPatrulla(int tipoPatrulla)
    {
        if (tipoPatrulla == 1)
        {
            PatrullaBasica();
        }
        if (tipoPatrulla == 2)
        {
            PatrullaEspera();
        }
        if (tipoPatrulla == 3)
        {
            PatrullaParedBorde();
        }
    }

    private void PatrullaBasica()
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
        OrientarSprite();
        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
    }

    private void PatrullaEspera()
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

        if (!moviendoserRoutine)
        {
            moviendoserRoutine = true;
            StartCoroutine(EsperarYPatrullar(posicionObjetivo));
        }
       
    }

    private System.Collections.IEnumerator EsperarYPatrullar(Vector2 posicionObjetivo)
    {
        float tiempoDesdePausa = 0f;
        float pausaCada = UnityEngine.Random.Range(1f, 3f);      // se interrumpe cada 1 - 3 s
        float duracionPausa = UnityEngine.Random.Range(5f,10f);

        while (Vector2.Distance(fisica.position, posicionObjetivo) > tolerancia)
        {
            quieto = false;
            if (tiempoDesdePausa >= pausaCada)
            {
                tiempoDesdePausa = 0f;
                quieto = true;
                yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
                sprite.flipX = !sprite.flipX;
                yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
                sprite.flipX = !sprite.flipX;
                quieto = false;
                continue;
            }

            OrientarSprite();
            fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
            tiempoDesdePausa += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        // Espera aleatoria al llegar al destino
        quieto = true;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        sprite.flipX = !sprite.flipX;
        yield return new WaitForSeconds(UnityEngine.Random.Range(1f, 2f));
        quieto = false;
        moviendoserRoutine = false;
    }

    private void PatrullaParedBorde()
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
        OrientarSprite();
        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.fixedDeltaTime));
    }
}
