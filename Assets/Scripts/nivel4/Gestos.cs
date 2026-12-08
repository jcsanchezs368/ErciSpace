using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using HandForge.HandTracking;
using Mediapipe.Tasks.Vision.GestureRecognizer;

public class Gestos : MonoBehaviour
{
    public HandTrackingManager tracker;
    public TMP_Text textoGestos;

    public GestorHangar gestorHangar;
    public float cooldownGestos = 0.6f;

    private FieldInfo campo;
    private float ultimoGestoTiempo = -999f;

    void Start()
    {
        SpeechToText.Initialize("es-ES");

        if (gestorHangar == null)
            gestorHangar = FindAnyObjectByType<GestorHangar>();

        campo = typeof(MediaPipeHandProvider).GetField(
            "_result", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    void Update()
    {
        if (ProcesarTeclasTesteo())
            return;

        if (tracker == null || !tracker.IsReady)
        {
            if (textoGestos != null)
                textoGestos.text = "Detector no iniciado";
            return;
        }

        if (!tracker.RightHand.IsTracked && !tracker.LeftHand.IsTracked)
        {
            if (textoGestos != null)
                textoGestos.text = "No se detecta ninguna mano";
            return;
        }

        var detector = tracker.Subsystem.Provider as MediaPipeHandProvider;
        if (detector == null || campo == null)
            return;

        var resultado = (GestureRecognizerResult)campo.GetValue(detector);

        if (textoGestos != null)
            textoGestos.text = "Gesto no reconocido";

        if (resultado.gestures == null)
            return;

        bool puedeEnviarGesto = Time.time - ultimoGestoTiempo >= cooldownGestos;

        foreach (var mano in resultado.gestures)
        {
            if (mano.categories == null)
                continue;

            foreach (var categoria in mano.categories)
            {
                if (categoria.score < 0.7f)
                    continue;

                if (categoria.categoryName == "Open_Palm")
                {
                    if (textoGestos != null) textoGestos.text = "MANO ABIERTA (DEJAR PASAR)";
                    if (puedeEnviarGesto && gestorHangar != null)
                    {
                        ultimoGestoTiempo = Time.time;
                        gestorHangar.GestoDejarPasar();
                        return;
                    }
                }
                else if (categoria.categoryName == "Thumb_Up")
                {
                    if (textoGestos != null) textoGestos.text = "PULGAR ARRIBA (DEJAR PASAR)";
                    if (puedeEnviarGesto && gestorHangar != null)
                    {
                        ultimoGestoTiempo = Time.time;
                        gestorHangar.GestoDejarPasar();
                        return;
                    }
                }
                else if (categoria.categoryName == "Closed_Fist")
                {
                    if (textoGestos != null) textoGestos.text = "PUÑO CERRADO (RECHAZAR)";
                    if (puedeEnviarGesto && gestorHangar != null)
                    {
                        ultimoGestoTiempo = Time.time;
                        gestorHangar.GestoNoDejarPasar();
                        return;
                    }
                }
                else if (categoria.categoryName == "Thumb_Down")
                {
                    if (textoGestos != null) textoGestos.text = "PULGAR ABAJO (RECHAZAR)";
                    if (puedeEnviarGesto && gestorHangar != null)
                    {
                        ultimoGestoTiempo = Time.time;
                        gestorHangar.GestoNoDejarPasar();
                        return;
                    }
                }
            }
        }
    }

    private bool ProcesarTeclasTesteo()
    {
        if (Keyboard.current == null || gestorHangar == null)
            return false;

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            if (textoGestos != null) textoGestos.text = "TEST [A]: ABRIR HANGAR";
            gestorHangar.GestoDejarPasar();
            return true;
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            if (textoGestos != null) textoGestos.text = "TEST [D]: CERRAR HANGAR";
            gestorHangar.GestoNoDejarPasar();
            return true;
        }

        return false;
    }
}