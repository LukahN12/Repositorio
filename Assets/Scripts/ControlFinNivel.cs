using TMPro;
using UnityEngine;

public class ControlFinNivel : MonoBehaviour
{

    [SerializeField] private TMP_Text mensajeFinal;

    private ControlDatosJuego controlDatosJuego = ControlDatosJuego.instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (mensajeFinal == null)
        {
            Debug.LogError("El TMP_Text para el mensaje final no está asignado en el inspector.");
            return;
        }

        mensajeFinal.text = controlDatosJuego.HaGanado ? $"¡Has ganado!\nPuntuación: {controlDatosJuego.Puntuacion}" : "¡Has perdido!"; 

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
