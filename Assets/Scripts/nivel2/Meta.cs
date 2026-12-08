using UnityEngine;
using UnityEngine.SceneManagement;

public class Meta : MonoBehaviour
{
    private GestorCanvas gestorCanvas;
    private bool completado = false;

    private void Start()
    {
        if (gestorCanvas == null)
            gestorCanvas = FindAnyObjectByType<GestorCanvas>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (completado) return;

        if (other.CompareTag("Player"))
        {
            completado = true;

            MovimientoNave nave = other.GetComponent<MovimientoNave>();
            if (nave == null)
                nave = other.GetComponentInParent<MovimientoNave>();

            if (nave != null)
                nave.ActivarVictoria();

            if (gestorCanvas != null)
                gestorCanvas.ActivarInterfazVictoria();

            Debug.Log("¡Nivel completado!");
        }
    }

    public void ReiniciarNivel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}