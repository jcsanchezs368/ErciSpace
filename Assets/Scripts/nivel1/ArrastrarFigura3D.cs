
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody))]
public class ArrastrarFigura3D : MonoBehaviour
{
    public MonoBehaviour movimientoAutomatico;
    public bool usarAnimaciones = false;
    public AudioClip sonidoInsertar;
    [Header("Elevación")]
    public float alturaElevacion = 0.5f;

    [Header("Destino")]
    public GameObject destino;

    [Header("Límites de la habitación")]
    public float limiteMinX = -10f;
    public float limiteMaxX = 10f;
    public float limiteMinZ = -10f;
    public float limiteMaxZ = 10f;

    [Header("Controlador")]
    public FigurasControlador controlador;
    public TipoFigura tipoFigura;

    private Camera camara;
    private Rigidbody rb;
    private Animator animator;

    private Plane plano;
    private Vector3 desplazamiento;
    private bool arrastrando;
    private bool tactil;
    private bool insertada;

    public bool Insertada => insertada;

    void Start()
    {
        camara = Camera.main;
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (insertada)
            return;

        if (!arrastrando)
        {
            if (Touchscreen.current != null &&
                Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            {
                if (PulsandoInterfaz(true))
                    return;

                Coger(Touchscreen.current.primaryTouch.position.ReadValue(), true);
            }
            else if (Mouse.current != null &&
                     Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (PulsandoInterfaz(false))
                    return;

                Coger(Mouse.current.position.ReadValue(), false);
            }

            return;
        }

        if (tactil)
        {
            if (Touchscreen.current == null ||
                !Touchscreen.current.primaryTouch.press.isPressed)
                Soltar();
            else
                Mover(Touchscreen.current.primaryTouch.position.ReadValue());
        }
        else
        {
            if (Mouse.current == null || !Mouse.current.leftButton.isPressed)
                Soltar();
            else
                Mover(Mouse.current.position.ReadValue());
        }
    }

    private bool PulsandoInterfaz(bool esTactil)
    {
        if (EventSystem.current == null)
            return false;

        if (esTactil && Touchscreen.current != null)
        {
            int id = Touchscreen.current.primaryTouch.touchId.ReadValue();
            return EventSystem.current.IsPointerOverGameObject(id);
        }

        if (!esTactil)
            return EventSystem.current.IsPointerOverGameObject();

        return false;
    }

    void Coger(Vector2 posicion, bool esTactil)
    {
        Ray rayo = camara.ScreenPointToRay(posicion);

        if (!Physics.Raycast(rayo, out RaycastHit hit) ||
            (hit.collider.transform != transform &&
             !hit.collider.transform.IsChildOf(transform)))
            return;

        arrastrando = true;
        tactil = esTactil;

        if (movimientoAutomatico != null)
            movimientoAutomatico.enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.position += Vector3.up * alturaElevacion;

        plano = new Plane(Vector3.up, transform.position);
        plano.Raycast(rayo, out float distancia);

        desplazamiento = transform.position - rayo.GetPoint(distancia);

        if (usarAnimaciones && animator != null)
        {
            animator.ResetTrigger("Idle");
            animator.SetTrigger("Run");
        }
    }

    void Mover(Vector2 posicion)
    {
        Ray rayo = camara.ScreenPointToRay(posicion);

        if (plano.Raycast(rayo, out float distancia))
        {
            Vector3 nuevaPosicion = rayo.GetPoint(distancia) + desplazamiento;

            nuevaPosicion.x = Mathf.Clamp(
                nuevaPosicion.x, limiteMinX, limiteMaxX);

            nuevaPosicion.z = Mathf.Clamp(
                nuevaPosicion.z, limiteMinZ, limiteMaxZ);

            transform.position = nuevaPosicion;
        }
    }

    void Soltar()
    {
        arrastrando = false;

        rb.isKinematic = false;

        if (movimientoAutomatico != null)
            movimientoAutomatico.enabled = true;

        if (usarAnimaciones && animator != null)
        {
            animator.ResetTrigger("Run");
            animator.ResetTrigger("Idle");

            animator.SetTrigger(movimientoAutomatico != null ? "Run" : "Idle");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (insertada || destino == null)
            return;

        if (other.transform == destino.transform ||
            other.transform.IsChildOf(destino.transform))
        {
            insertada = true;

            controlador.MarcarFiguraColocada(tipoFigura);
            AudioSource.PlayClipAtPoint(sonidoInsertar, transform.position);
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;

            if (movimientoAutomatico != null)
                movimientoAutomatico.enabled = false;

            Debug.Log("¡Figura insertada correctamente: " + gameObject.name + "!");
        }
    }
}
