using System.Text.Json.Serialization;

namespace WinGer.Core;

public sealed partial class Paquete
{
    private int? posicion;
    internal int? Posicion
    {
        get => posicion;
        set
        {
            if (posicion == value) return;
            posicion = value;
            Notificar(nameof(TextoActualizar));
            Notificar(nameof(PuedeEncolar));
        }
    }
    [JsonIgnore] public bool PuedeEncolar => Posicion is null;
    [JsonIgnore] public string TextoActualizar => Posicion switch
    {
        null => "Actualizar",
        0 => "Actualizando…",
        _ => $"En cola · {Posicion}"
    };
}

public sealed class ColaActualizaciones
{
    private readonly Queue<(Paquete Paquete, bool Lote, bool PermitirReemplazo)> pendientes = new();
    private readonly HashSet<string> ids = new(StringComparer.OrdinalIgnoreCase);
    public int Cantidad => pendientes.Count;

    public void Agregar(Paquete[] seleccion, bool permitirReemplazo)
    {
        foreach (var paquete in seleccion)
        {
            if (!ids.Add(paquete.Id)) continue;
            pendientes.Enqueue((paquete, seleccion.Length > 1, permitirReemplazo));
        }
        Numerar();
    }

    public (Paquete Paquete, bool Lote, bool PermitirReemplazo) IniciarSiguiente()
    {
        var actual = pendientes.Peek();
        actual.Paquete.Posicion = 0;
        Numerar();
        return actual;
    }

    private void Numerar()
    {
        var turno = 0;
        foreach (var item in pendientes)
            if (item.Paquete.Posicion != 0) item.Paquete.Posicion = ++turno;
    }

    public void FinalizarActual()
    {
        var paquete = pendientes.Dequeue().Paquete;
        ids.Remove(paquete.Id);
        paquete.Posicion = null;
    }

    public void Vaciar()
    {
        while (Cantidad > 0) FinalizarActual();
    }
}