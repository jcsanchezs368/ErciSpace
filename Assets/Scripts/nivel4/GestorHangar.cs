using System.Collections;
using TMPro;
using UnityEngine;

public class GestorHangar : MonoBehaviour
{
    public int navesBuenasParaGanar = 5;

    public GameObject prefabNaveBuenaA;
    public GameObject prefabNaveBuenaB;
    public GameObject prefabNaveMalvada;

    public Transform posicionAparicion;

    public float retrasoSiguienteNave = 0.5f;

    public AudioSource audioSource;
    public AudioClip sonidoAciertoPaso;
    public AudioClip sonidoError;
    public float volumenAcierto = 1f;
    public float volumenError = 1f;

    public TMP_Text textoNavesAutorizadasTMP;
    public string formatoContador = "Naves autorizadas: {0}/5";
    public GestorCanvas gestorCanvas;

    private int navesAutorizadas = 0;
    private bool partidaTerminada = false;
    private bool esperandoRespuesta = false;
    private NaveHangar naveActual;

    void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
        }
    }

    void Start()
    {
        if (gestorCanvas == null)
            gestorCanvas = FindAnyObjectByType<GestorCanvas>();

        ActualizarContadorUI();
        MostrarSiguienteNaveAleatoria();
    }

    public void GestoDejarPasar()
    {
        if (partidaTerminada || !esperandoRespuesta || naveActual == null) return;

        esperandoRespuesta = false;
        NaveHangar naveProcesada = naveActual;
        naveActual = null;
        naveProcesada.DejarPasar();
    }

    public void GestoNoDejarPasar()
    {
        if (partidaTerminada || !esperandoRespuesta || naveActual == null) return;

        esperandoRespuesta = false;
        NaveHangar naveProcesada = naveActual;
        naveActual = null;
        naveProcesada.RechazarNave();
    }

    public void CompletarEntradaNave(NaveHangar nave)
    {
        if (partidaTerminada || nave == null) return;

        if (nave.tipoNave == NaveHangar.TipoNave.Malvada)
        {
            ReproducirSonido(sonidoError, volumenError);
            Derrota();
            return;
        }

        navesAutorizadas++;
        ActualizarContadorUI();
        ReproducirSonido(sonidoAciertoPaso, volumenAcierto);

        if (navesAutorizadas >= navesBuenasParaGanar)
        {
            Victoria();
            return;
        }

        StartCoroutine(SiguienteNaveTrasPausa());
    }

    public void NaveRechazada(NaveHangar nave)
    {
        if (partidaTerminada || nave == null) return;

        if (nave.tipoNave == NaveHangar.TipoNave.Buena)
        {
            ReproducirSonido(sonidoError, volumenError);
            Derrota();
            return;
        }

        // Bloqueaste bien una nave malvada
        ReproducirSonido(sonidoAciertoPaso, volumenAcierto);
        StartCoroutine(SiguienteNaveTrasPausa());
    }

    private IEnumerator SiguienteNaveTrasPausa()
    {
        yield return new WaitForSeconds(retrasoSiguienteNave);
        if (!partidaTerminada)
            MostrarSiguienteNaveAleatoria();
    }

    private void MostrarSiguienteNaveAleatoria()
    {
        if (partidaTerminada || posicionAparicion == null) return;

        int indice = Random.Range(0, 3);
        GameObject prefabElegido = null;
        NaveHangar.TipoNave tipo = NaveHangar.TipoNave.Buena;

        switch (indice)
        {
            case 0:
                prefabElegido = prefabNaveBuenaA;
                tipo = NaveHangar.TipoNave.Buena;
                break;
            case 1:
                prefabElegido = prefabNaveBuenaB;
                tipo = NaveHangar.TipoNave.Buena;
                break;
            case 2:
                prefabElegido = prefabNaveMalvada;
                tipo = NaveHangar.TipoNave.Malvada;
                break;
        }

        if (prefabElegido == null) return;

        GameObject instancia = Instantiate(prefabElegido, posicionAparicion.position, posicionAparicion.rotation);
        naveActual = instancia.GetComponent<NaveHangar>();

        if (naveActual != null)
        {
            naveActual.Inicializar(tipo, this);
            esperandoRespuesta = true;
        }
    }

    private void Victoria()
    {
        partidaTerminada = true;
        esperandoRespuesta = false;
        gestorCanvas?.ActivarInterfazVictoria();
    }

    private void Derrota()
    {
        partidaTerminada = true;
        esperandoRespuesta = false;
        gestorCanvas?.ActivarInterfazMuerte();
    }

    private void ReproducirSonido(AudioClip clip, float volumen)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip, volumen);
    }

    private void ActualizarContadorUI()
    {
        string mensaje = string.Format(formatoContador, navesAutorizadas);

        if (textoNavesAutorizadasTMP != null)
            textoNavesAutorizadasTMP.text = mensaje;
    }
}