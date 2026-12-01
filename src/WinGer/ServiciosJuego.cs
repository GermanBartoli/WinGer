using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using WinGer.Core;

namespace WinGer;

internal sealed record ServicioJuego(string Nombre, string Funcion);

internal static class ServiciosJuego
{
    // Funciones documentadas en la guía de servicios de Windows IoT Enterprise de Microsoft.
    internal static readonly IReadOnlyList<ServicioJuego> Catalogo = Array.AsReadOnly<ServicioJuego>([
        new("agent_ovpnconnect", "Agente de OpenVPN Connect · detenerlo puede cortar la VPN y el acceso a la red privada."),
        new("chromoting", "Escritorio remoto de Chrome · detenerlo puede desconectar a quien controla esta PC e impedir nuevas conexiones."),
        new("Spooler", "Cola de impresión · recibe los documentos y los envía a la impresora. Detenerla interrumpe también la impresión a PDF."),
        new("StiSvc", "Escáner y cámaras · permite importar imágenes desde dispositivos compatibles. Detenerlo interrumpe esa función."),
        new("WSearch", "Búsqueda · se interrumpen la indexación y las consultas al índice."),
        new("MapsBroker", "Mapas descargados · las aplicaciones pierden acceso a mapas sin conexión."),
        new("Fax", "Fax · se interrumpen el envío y la recepción de faxes."),
        new("WMPNetworkSvc", "Biblioteca multimedia · se interrumpe el uso compartido en la red."),
        new("PrintNotify", "Notificaciones de impresora · se interrumpen avisos y extensiones de impresión.")
    ]);

    internal static ServiceControllerStatus? Estado(string nombre)
    {
        using var servicio = new ServiceController(nombre);
        try { return servicio.Status; }
        catch (InvalidOperationException) { return null; }
        catch (Win32Exception) { return null; }
    }

    internal static async Task<string> Cambiar(string nombre, bool restaurar, AlmacenLocal almacen)
    {
        if (!Catalogo.Any(s => s.Nombre == nombre)) throw new ArgumentException("Servicio fuera del catálogo.");
        var pendientes = almacen.LeerServiciosPausados();
        var origen = restaurar ? ServiceControllerStatus.Stopped : ServiceControllerStatus.Running;
        var destino = restaurar ? ServiceControllerStatus.Running : ServiceControllerStatus.Stopped;
        var estado = Estado(nombre);
        if (restaurar && !pendientes.Contains(nombre)) return "sin restauración pendiente";
        if (estado != origen)
        {
            if (restaurar && estado == destino)
            {
                pendientes.Remove(nombre);
                almacen.GuardarServiciosPausados(pendientes);
                return "ya estaba activo";
            }
            return "omitido por cambio de estado";
        }

        // Registrar antes de solicitar el cierre permite recuperar la sesión si WinGer se interrumpe.
        var nuevo = !restaurar && pendientes.Add(nombre);
        if (nuevo) almacen.GuardarServiciosPausados(pendientes);
        var aceptado = false;
        try
        {
            var inicio = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"))
            {
                UseShellExecute = true, Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden
            };
            inicio.ArgumentList.Add(restaurar ? "start" : "stop");
            inicio.ArgumentList.Add(nombre);
            using var orden = Process.Start(inicio) ?? throw new InvalidOperationException("No se pudo iniciar el control de servicios.");
            await orden.WaitForExitAsync();
            if (orden.ExitCode != 0) return new Win32Exception(orden.ExitCode).Message;
            aceptado = true;
            using var servicio = new ServiceController(nombre);
            await Task.Run(() => servicio.WaitForStatus(destino, TimeSpan.FromSeconds(15)));
            if (restaurar)
            {
                pendientes.Remove(nombre);
                almacen.GuardarServiciosPausados(pendientes);
            }
            return restaurar ? "restaurado" : "detenido";
        }
        catch (Win32Exception error) { return error.Message; }
        catch (System.ServiceProcess.TimeoutException) { return "Windows todavía está procesando la solicitud"; }
        finally
        {
            if (!aceptado && nuevo)
            {
                pendientes.Remove(nombre);
                almacen.GuardarServiciosPausados(pendientes);
            }
        }
    }
}
