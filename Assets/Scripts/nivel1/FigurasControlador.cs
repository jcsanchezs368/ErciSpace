
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TipoFigura
{
    Reactor,
    Motor1,
    Motor2,
    Condensador,
    Generador1,
    Generador2,
    Generador3
}

public class FigurasControlador : MonoBehaviour
{
    public GestorCanvas gestorCanvas;
    public Toggle checkReactor;
    public Toggle checkMotor1;
    public Toggle checkMotor2;
    public Toggle checkCondensador;
    public Toggle checkGenerador1;
    public Toggle checkGenerador2;
    public Toggle checkGenerador3;

    public TMP_Text textoProgreso;

    public Color colorPendiente = Color.white;
    public Color colorCompletado = Color.green;

    private HashSet<TipoFigura> figurasColocadas = new HashSet<TipoFigura>();

    private const int TOTAL_FIGURAS = 7;

    private void Start()
    {
        ReiniciarChecks();
        ActualizarProgreso();
    }

    public void MarcarFiguraColocada(TipoFigura figura)
    {
        if (!figurasColocadas.Add(figura))
            return;

        Toggle toggle = ObtenerToggle(figura);

        if (toggle != null)
        {
            toggle.isOn = true;
            toggle.targetGraphic.color = colorCompletado;
        }

        ActualizarProgreso();
    }

    private Toggle ObtenerToggle(TipoFigura figura)
    {
        switch (figura)
        {
            case TipoFigura.Reactor:
                return checkReactor;

            case TipoFigura.Motor1:
                return checkMotor1;

            case TipoFigura.Motor2:
                return checkMotor2;

            case TipoFigura.Condensador:
                return checkCondensador;

            case TipoFigura.Generador1:
                return checkGenerador1;

            case TipoFigura.Generador2:
                return checkGenerador2;

            case TipoFigura.Generador3:
                return checkGenerador3;

            default:
                return null;
        }
    }

    private void ReiniciarChecks()
    {
        foreach (TipoFigura figura in System.Enum.GetValues(typeof(TipoFigura)))
        {
            Toggle toggle = ObtenerToggle(figura);

            if (toggle != null)
            {
                toggle.isOn = false;
                toggle.targetGraphic.color = colorPendiente;
            }
        }
    }

    private void ActualizarProgreso()
    {
        textoProgreso.text = $"{figurasColocadas.Count}/{TOTAL_FIGURAS} piezas colocadas";

        if (figurasColocadas.Count == TOTAL_FIGURAS)
        {
            gestorCanvas.ActivarInterfazVictoria();
        }
    }
}
