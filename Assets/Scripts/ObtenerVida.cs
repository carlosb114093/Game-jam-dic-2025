using TMPro;
using UnityEngine;
using UnityEngine.Audio;

public class ObtenerVida : MonoBehaviour

{
    public TMP_Text textCoins;           // Texto con las monedas
    public int objetivo = 5;             // Valor necesario
    [SerializeField] private int cantidadCuracion = 10;

    public VidaJugador vidaJugador;      // ← referencia al jugador
    private bool yaCurado = false;       // Para que solo ocurra una vez
    void Update()
    {
        if (yaCurado) return;            // Evitar repetirlo cada frame

        // Intentar convertir el texto a número
        if (int.TryParse(textCoins.text, out int coins))
        {
            // Si alcanzó el valor
            if (coins >= objetivo)
            {
                HacerAlgo();
            }
        }
    }

    void HacerAlgo()
    {
        vidaJugador.CurarVida(cantidadCuracion);
        yaCurado = true;                 // Evita que se repita
        Debug.Log("¡Vida curada!");
    }
}