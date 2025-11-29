using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // 1. IMPORTANTE: Agregamos esta librería

public class ControladorJuego : MonoBehaviour
{
    [SerializeField] private float tiempoMaximo;
    [SerializeField] private Slider slider;
    private float tiempoActual;

    private bool tiempoActivo = false;

    private void Start()
    {
        // Es mejor asignar el valor máximo al inicio, no cada frame
        slider.maxValue = tiempoMaximo;
        slider.value = tiempoMaximo;
        
        ActivarTemportizador();
    }

    private void Update()
    {
        if (tiempoActivo)
        {
            CambiarContador();
        }
    }

    private void CambiarContador()
    {
        tiempoActual -= Time.deltaTime;
        
        // Actualizamos la barra visualmente
        slider.value = tiempoActual;

        if (tiempoActual <= 0)
        {
            Debug.Log("Derrota - Tiempo Agotado");
            tiempoActivo = false;
            
            // 2. AQUÍ REINICIAMOS LA ESCENA
            // Esto obtiene el nombre de la escena actual y la vuelve a cargar
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void CambiarTemporizador(bool estado)
    {
        tiempoActivo = estado;
    }

    public void ActivarTemportizador()
    {
        tiempoActual = tiempoMaximo;
        CambiarTemporizador(true);
    }

    public void DesactivarTemporizador()
    {
        CambiarTemporizador(false);
    }
}
