using System.ComponentModel;
using System.Diagnostics;

namespace WinGer.Core;

public sealed record ProcesoDetectado(string Nombre, int Id, long? Inicio, bool Seleccionable);

public static class Optimizador
{
    private static readonly HashSet<string> Aplicaciones = new(StringComparer.OrdinalIgnoreCase)
    {
        "chrome", "ChatGPT", "Teams", "ms-teams", "Zoom", "Discord", "Skype", "Slack",
        "Telegram", "WhatsApp", "obs64", "obs32", "ShareX", "Snagit32", "SnagitEditor",
        "CamtasiaStudio", "CamRecorder", "Claude", "Copilot", "wallpaper32", "wallpaper64",
        "Codex", "codex-app", "codex-desktop", "Spotify", "Dropbox", "OneDrive",
        "iisexpress", "WhatsApp.Root", "GermanPulso", "OpenRGB", "OpenVPNConnect", "remoting_native_messaging_host", "GameBar"
    };

    public static List<ProcesoDetectado> Detectar()
    {
        using var actual = Process.GetCurrentProcess();
        var sesion = actual.SessionId;
        var resultado = new List<ProcesoDetectado>();
        foreach (var proceso in Process.GetProcesses())
        {
            using (proceso)
            {
                try
                {
                    var nombre = proceso.ProcessName;
                    long? inicio = null;
                    if (Aplicaciones.Contains(nombre) && proceso.SessionId == sesion)
                        inicio = proceso.StartTime.ToFileTimeUtc();
                    resultado.Add(new(nombre, proceso.Id, inicio, inicio.HasValue));
                }
                catch (Exception error) when (error is Win32Exception or InvalidOperationException) { }
            }
        }
        return resultado;
    }

    public static async Task<string> Cerrar(ProcesoDetectado objetivo, CancellationToken token)
    {
        if (!objetivo.Seleccionable || !Aplicaciones.Contains(objetivo.Nombre)) return "excluido";
        try
        {
            using var actual = Process.GetCurrentProcess();
            using var proceso = Process.GetProcessById(objetivo.Id);
            // Mantener abierto el identificador de Windows mientras se valida y se cierra.
            _ = proceso.SafeHandle;
            if (proceso.SessionId != actual.SessionId || proceso.StartTime.ToFileTimeUtc() != objetivo.Inicio ||
                !string.Equals(proceso.ProcessName, objetivo.Nombre, StringComparison.OrdinalIgnoreCase))
                return "cambió desde el análisis";
            token.ThrowIfCancellationRequested();
            proceso.Kill();
            await proceso.WaitForExitAsync(token).WaitAsync(TimeSpan.FromSeconds(4), token);
            return "cerrado";
        }
        catch (ArgumentException) { return "ya finalizado"; }
        catch (InvalidOperationException) { return "ya finalizado"; }
        catch (Win32Exception error) { return error.Message; }
        catch (TimeoutException) { return "cierre pendiente"; }
    }
}
