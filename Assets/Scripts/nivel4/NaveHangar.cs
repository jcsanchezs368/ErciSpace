using UnityEngine;

public class NaveHangar : MonoBehaviour
{
    public enum TipoNave
    {
        Buena,
        Malvada
    }

    [Header("Identidad de la nave")]
    public TipoNave tipoNave = TipoNave.Buena;

    [Header("Movimiento al resolver")]
    public float velocidadSalida = 12f;
    public Vector3 desplazamientoEntradaHangar = new Vector3(15f, 0f, 0f);
    public Vector3 desplazamientoRechazo = new Vector3(-15f, 0f, -8f);

    private GestorHangar gestor;
    private bool esperandoRespuesta = false;
    private bool ejecutandoRespuesta = false;
    private bool aprobada = false;
    private Vector3 destinoActual;

    public void Inicializar(TipoNave tipo, GestorHangar gestorHangar)
    {
        tipoNave = tipo;
        gestor = gestorHangar;
        esperandoRespuesta = true;
        ejecutandoRespuesta = false;
        aprobada = false;
    }

    void Update()
    {
        if (!ejecutandoRespuesta) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            destinoActual,
            velocidadSalida * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, destinoActual) < 0.05f)
        {
            ejecutandoRespuesta = false;

            if (aprobada)
                gestor?.CompletarEntradaNave(this);
            else
                gestor?.NaveRechazada(this);

            Destroy(gameObject);
        }
    }

    public void DejarPasar()
    {
        if (!esperandoRespuesta || ejecutandoRespuesta) return;

        esperandoRespuesta = false;
        ejecutandoRespuesta = true;
        aprobada = true;
        destinoActual = transform.position + desplazamientoEntradaHangar;
    }

    public void RechazarNave()
    {
        if (!esperandoRespuesta || ejecutandoRespuesta) return;

        esperandoRespuesta = false;
        ejecutandoRespuesta = true;
        aprobada = false;
        destinoActual = transform.position + desplazamientoRechazo;
    }
}