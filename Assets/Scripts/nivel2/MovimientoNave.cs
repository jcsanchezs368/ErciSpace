using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoNave : MonoBehaviour {
    public float velocidadAvance = 10f;
    public float velocidadMaximaLateral = 12f;
    public float zonaMuertaSensor = 0.15f;
    public bool usarSensorGravedad = false;

    public AudioClip sonidoChoque;
    public float volumenChoque = 1f;

    private GestorCanvas gestorCanvas;
    private AudioSource audioSource;

    private Rigidbody rb;
    private bool chocada = false;
    private bool pausa = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        gestorCanvas = FindAnyObjectByType<GestorCanvas>();

        if (usarSensorGravedad && GravitySensor.current != null)
            InputSystem.EnableDevice(GravitySensor.current);
    }

    void FixedUpdate()
    {
        pausa = gestorCanvas != null &&
                gestorCanvas.interfazMenu != null &&
                gestorCanvas.interfazMenu.activeSelf;

        if (chocada || pausa) return;

        float lateral = 0f;

        if (usarSensorGravedad && GravitySensor.current != null)
        {
            Vector3 gravedad = GravitySensor.current.gravity.ReadValue();
            if (Mathf.Abs(gravedad.x) > zonaMuertaSensor)
                lateral = gravedad.x;
        }
        else if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) lateral = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) lateral = 1f;
        }

        lateral = Mathf.Clamp(lateral, -1f, 1f);

        Vector3 desplazamiento = new Vector3(velocidadAvance, 0f, -lateral * velocidadMaximaLateral);
        Vector3 nuevaPos = rb.position + desplazamiento * Time.fixedDeltaTime;

        rb.MovePosition(nuevaPos);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (chocada) return;

        if (collision.gameObject.CompareTag("Pared"))
        {
            Debug.Log("La nave ha chocado contra una pared");
            chocada = true;

            if (sonidoChoque != null && audioSource != null)
                audioSource.PlayOneShot(sonidoChoque, volumenChoque);

            if (gestorCanvas != null)
                gestorCanvas.ActivarInterfazMuerte();
        }
    }

    public void ActivarVictoria()
    {
        chocada = true;
    }
}