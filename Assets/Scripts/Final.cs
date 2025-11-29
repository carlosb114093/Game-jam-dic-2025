using UnityEngine;

public class Final : MonoBehaviour
{
    [SerializeField] private ControladorJuego controladorJuego;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorJuego.DesactivarTemporizador();
        }
    }
}
