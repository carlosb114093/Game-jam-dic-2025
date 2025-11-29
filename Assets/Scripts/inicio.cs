using Unity.VisualScripting;
using UnityEngine;

public class inicio : MonoBehaviour
{
    [SerializeField] private ControladorJuego controladorJuego;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controladorJuego.ActivarTemportizador();
        }
    }
}
