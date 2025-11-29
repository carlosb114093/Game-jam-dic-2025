using UnityEngine;

public class DirectorJuego : MonoBehaviour
{
    [Header("Cámara y Posiciones")]
    public Transform camaraPrincipal;
    public Transform posicionJuego; // Arrastra aquí el objeto "PosicionInicioJuego"

    [Header("Interfaces (UI)")]
    public GameObject panelMenu; // Arrastra aquí el "Panel_Menu"
    public GameObject panelHUD;  // Arrastra aquí el "Panel_HUD"
    
    // Si tu personaje tiene físicas, arrástralo aquí para activarlo
    public GameObject personaje; 

    void Start()
    {
        // Al iniciar, asegurar que estamos en modo menú
        panelMenu.SetActive(true);
        panelHUD.SetActive(false);
        
        // Opcional: Desactivar al personaje para que no se mueva en el menú
        if(personaje != null) personaje.SetActive(false);
    }

    public void IniciarPartida()
    {
        // 1. Mover la cámara a la zona de juego
        // Mantenemos la Z en -10 para que no deje de ver los sprites
        camaraPrincipal.position = new Vector3(posicionJuego.position.x, posicionJuego.position.y, -10f);

        // 2. Cambiar la UI
        panelMenu.SetActive(false);
        panelHUD.SetActive(true);

        // 3. Activar personaje
        if(personaje != null) personaje.SetActive(true);
    }
}
