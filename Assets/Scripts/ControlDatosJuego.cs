using System;
using UnityEngine;

public class ControlDatosJuego : MonoBehaviour
{

    public static ControlDatosJuego instance { get; private set;}

    private int puntuacion = 0;

    private Boolean haGanado;

    public int Puntuacion => puntuacion;

    public Boolean HaGanado => haGanado;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
           
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void reiniciarPartida()
    {
        puntuacion = 0;
        haGanado = false;

    }

    public void guardarResultado(bool gano, int puntos)
    {
        haGanado = gano;
        puntuacion = gano ? puntos : 0;

    }
}
