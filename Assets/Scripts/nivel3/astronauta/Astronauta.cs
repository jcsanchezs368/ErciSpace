using UnityEngine;
using UnityEngine.SceneManagement;

public class Astronauta : MonoBehaviour
{
    public GestorCanvas canvas;
    public AudioClip sonidoMuerte;

    private bool terminado;

    private void OnTriggerEnter(Collider other)
    {
        if (terminado)
            return;

        if (other.CompareTag("Obstaculo"))
        {
            terminado = true;

            canvas.ActivarInterfazMuerte();

            transform.position += Vector3.up * 0.5f;

            transform.rotation = Quaternion.AngleAxis(
                90f, transform.right) * transform.rotation;

            AudioSource.PlayClipAtPoint(sonidoMuerte, transform.position);
        }
        else if (other.CompareTag("Meta"))
        {
            terminado = true;
            canvas.ActivarInterfazVictoria();
        }
    }
}