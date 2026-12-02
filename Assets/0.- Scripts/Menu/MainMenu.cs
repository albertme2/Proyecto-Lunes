using UnityEngine;
using UnityEngine.SceneManagement;

// Gestiona el menú principal: enseña un panel u otro y carga la escena de juego.
// Cada botón llama a uno de estos métodos desde su evento OnClick (asignado en el Inspector).
public class MainMenu : MonoBehaviour
{
    [Header("Escena que se carga al pulsar Jugar")]
    [SerializeField] private string escenaJuego = "Juego";

    [Header("Paneles del menú")]
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelCreditos;
    [SerializeField] private GameObject panelPersonalizar;

   
    
    private void Start()
    {
        MostrarPanel(panelPrincipal);
    }

    public void Jugar()
    {
        SceneManager.LoadScene(escenaJuego);
    }

    public void Personalizar()
    {
        MostrarPanel(panelPersonalizar);
    }

    public void Creditos()
    {
        MostrarPanel(panelCreditos);
    }

    public void Volver()
    {
        MostrarPanel(panelPrincipal);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void MostrarPanel(GameObject panel)
    {
        panelPrincipal.SetActive(panel == panelPrincipal);
        panelCreditos.SetActive(panel == panelCreditos);
        panelPersonalizar.SetActive(panel == panelPersonalizar);
    }
}
