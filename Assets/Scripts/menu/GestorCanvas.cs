using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorCanvas : MonoBehaviour
{
    public GameObject interfazVictoria;
    public GameObject interfazMuerte;
    public GameObject interfazMenu;

    private void Start()
    {
        interfazVictoria.SetActive(false);
        interfazMuerte.SetActive(false);
        interfazMenu.SetActive(false);
    }

    public void ActivarInterfazVictoria()
    {
        interfazVictoria.SetActive(true);
    }

    public void ActivarInterfazMuerte()
    {
        interfazMuerte.SetActive(true);
    }

    public void ActivarInterfazMenu()
    {
        interfazMenu.SetActive(true);
    }

    public void DesactivarInterfazMenu()
    {
        interfazMenu.SetActive(false);
    }
    
    public void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverMenuPrincipal()
    {
        SceneManager.LoadScene("main-menu");
    }
}