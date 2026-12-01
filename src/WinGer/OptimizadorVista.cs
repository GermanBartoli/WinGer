using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using System.ServiceProcess;
using WinGer.Core;

namespace WinGer;

public sealed partial class MainWindow
{
    private HashSet<string> aplicacionesParaCerrar = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string> serviciosParaPausar = [];
    private string ultimoCierre = "";

    private void MostrarOptimizador()
    {
        Encabezado("Optimizador", "Guardá tu trabajo antes de jugar. WinGer cierra las aplicaciones marcadas y detiene los servicios elegidos hasta que los restaures o Windows vuelva a iniciarlos.");
        var inventario = Optimizador.Detectar();
        var grupos = inventario.Where(p => p.Seleccionable).GroupBy(p => p.Nombre, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase).ToArray();
        var servicios = ServiciosJuego.Catalogo.Select(s => (Servicio: s, Estado: ServiciosJuego.Estado(s.Nombre)))
            .Where(s => s.Estado.HasValue).ToArray();
        var pendientes = almacen.LeerServiciosPausados();
        var paraRestaurar = ServiciosJuego.Catalogo.Where(s => pendientes.Contains(s.Nombre)).ToArray();
        string[] ServiciosElegidos() => servicios.Where(s => s.Estado == ServiceControllerStatus.Running &&
            serviciosParaPausar.Contains(s.Servicio.Nombre)).Select(s => s.Servicio.Nombre).ToArray();

        var acciones = Fila();
        var opciones = new StackPanel();
        var resumen = Texto("");
        resumen.Opacity = 0.65;
        var cohete = Texto("🚀");
        cohete.FontSize = 26;
        cohete.VerticalAlignment = VerticalAlignment.Bottom;
        cohete.RenderTransform = new TranslateTransform();
        var vuelo = new DoubleAnimation { From = 0, To = -28, Duration = TimeSpan.FromMilliseconds(650),
            RepeatBehavior = RepeatBehavior.Forever, EnableDependentAnimation = true };
        Storyboard.SetTarget(vuelo, cohete.RenderTransform);
        Storyboard.SetTargetProperty(vuelo, "Y");
        var animacion = new Storyboard();
        animacion.Children.Add(vuelo);
        var pista = new Grid { Height = 64 };
        pista.Children.Add(cohete);
        var informe = Texto(ultimoCierre);
        var cerrar = Boton("Activar optimizador", () => Ejecutar("Optimizador", async token =>
        {
            var salirAlTerminar = configuracion.CerrarWinGerAlOptimizar;
            var serviciosElegidos = ServiciosElegidos();
            var objetivos = grupos.Where(g => aplicacionesParaCerrar.Contains(g.Key)).SelectMany(g => g).ToArray();
            foreach (var control in acciones.Children.Concat(opciones.Children).OfType<Control>())
                control.IsEnabled = false;
            animacion.Begin();
            var primerVuelo = Task.Delay(650, token);
            var resultadosCierre = new List<string>();
            try
            {
                foreach (var grupo in objetivos.GroupBy(p => p.Nombre))
                {
                    token.ThrowIfCancellationRequested();
                    informe.Text = "Cerrando " + grupo.Key + "…";
                    var estados = await Task.WhenAll(grupo.Select(p => Task.Run(() => Optimizador.Cerrar(p, token), token)));
                    resultadosCierre.Add("→ " + grupo.Key + " · " + string.Join(", ", estados.GroupBy(e => e).Select(g => $"{g.Count()} {g.Key}")));
                }
                foreach (var nombre in serviciosElegidos)
                {
                    token.ThrowIfCancellationRequested();
                    informe.Text = "Deteniendo " + nombre + "…";
                    resultadosCierre.Add($"→ {nombre} · {await ServiciosJuego.Cambiar(nombre, false, almacen)}");
                }
                await primerVuelo;
            }
            finally
            {
                animacion.Stop();
                ultimoCierre = string.Join(Environment.NewLine, resultadosCierre);
                if ((Navegacion.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "optimizador")
                    MostrarOptimizador();
            }
            token.ThrowIfCancellationRequested();
            if (salirAlTerminar)
            {
                almacen.Registrar("Detalle del optimizador", ultimoCierre);
                DispatcherQueue.TryEnqueue(Salir);
            }
        }));
        cerrar.Style = (Style)Application.Current.Resources["AccentButtonStyle"];
        void ActualizarResumen()
        {
            var elegidos = grupos.Where(g => aplicacionesParaCerrar.Contains(g.Key)).ToArray();
            var lineas = elegidos.Select(g => $"→ Cerrar {g.Key} ({g.Count()})")
                .Concat(ServiciosElegidos().Select(n => $"→ Detener {n}")).ToArray();
            cerrar.IsEnabled = lineas.Length > 0;
            resumen.Text = lineas.Length == 0 ? "Sin selección." : string.Join(Environment.NewLine, lineas);
        }
        acciones.Children.Add(cerrar);
        acciones.Children.Add(Boton("Actualizar lista", () => { MostrarOptimizador(); return Task.CompletedTask; }));
        if (paraRestaurar.Length > 0)
            acciones.Children.Add(Boton("Restaurar servicios", () => Ejecutar("Restaurar servicios", async token =>
            {
                var resultados = new List<string>();
                try
                {
                    foreach (var servicio in paraRestaurar)
                    {
                        token.ThrowIfCancellationRequested();
                        resultados.Add($"→ {servicio.Nombre} · {await ServiciosJuego.Cambiar(servicio.Nombre, true, almacen)}");
                    }
                }
                finally
                {
                    ultimoCierre = string.Join(Environment.NewLine, resultados);
                    if ((Navegacion.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "optimizador")
                        MostrarOptimizador();
                }
            })));
        acciones.Children.Add(pista);
        Contenido.Children.Add(acciones);
        var salida = new CheckBox { Content = "Cerrar WinGer al terminar", IsChecked = configuracion.CerrarWinGerAlOptimizar };
        salida.Click += (_, _) => GuardarAjuste(() => configuracion.CerrarWinGerAlOptimizar = salida.IsChecked == true);
        ToolTipService.SetToolTip(salida, "Al finalizar, WinGer sale también de la bandeja. Podés volver a abrirlo para restaurar servicios.");
        opciones.Children.Add(salida);
        opciones.Children.Add(Texto("Aplicaciones que podés cerrar"));
        foreach (var grupo in grupos)
        {
            var casilla = new CheckBox { Content = $"{grupo.Key} ({grupo.Count()})", IsChecked = aplicacionesParaCerrar.Contains(grupo.Key) };
            ToolTipService.SetToolTip(casilla, AyudaProcesos.Describir(grupo.Key));
            casilla.Click += (_, _) =>
            {
                if (casilla.IsChecked == true) aplicacionesParaCerrar.Add(grupo.Key);
                else aplicacionesParaCerrar.Remove(grupo.Key);
                GuardarCache();
                ActualizarResumen();
            };
            opciones.Children.Add(casilla);
        }
        if (grupos.Length == 0) opciones.Children.Add(Texto("No hay aplicaciones compatibles abiertas en tu sesión."));
        opciones.Children.Add(Texto("Servicios opcionales · Windows puede pedir permiso de administrador"));
        foreach (var (servicio, estado) in servicios)
        {
            var activo = estado == ServiceControllerStatus.Running;
            var etiqueta = activo ? "activo" : estado == ServiceControllerStatus.Stopped ? "detenido" : "en transición o pausado";
            var titulo = servicio.Funcion.Split(" · ")[0];
            var casilla = new CheckBox { Content = $"{titulo} ({servicio.Nombre}, {etiqueta})",
                IsChecked = serviciosParaPausar.Contains(servicio.Nombre) };
            ToolTipService.SetToolTip(casilla, servicio.Funcion +
                (activo ? "" : " Podés guardar tu elección. Solo se detendrá cuando esté activo al analizar."));
            casilla.Click += (_, _) =>
            {
                if (casilla.IsChecked == true) serviciosParaPausar.Add(servicio.Nombre);
                else serviciosParaPausar.Remove(servicio.Nombre);
                GuardarCache();
                ActualizarResumen();
            };
            opciones.Children.Add(casilla);
        }
        Contenido.Children.Add(opciones);
        Contenido.Children.Add(Texto("Selección para jugar"));
        ActualizarResumen();
        Contenido.Children.Add(resumen);
        Contenido.Children.Add(informe);
        Contenido.Children.Add(Texto("Otros procesos detectados · sin cierre directo"));
        var lista = new ListView { SelectionMode = ListViewSelectionMode.None, MaxHeight = 360 };
        foreach (var grupo in inventario.Where(p => !p.Seleccionable).GroupBy(p => p.Nombre).OrderBy(g => g.Key))
        {
            var fila = new ListViewItem { Content = $"{grupo.Key} ({grupo.Count()})", MinHeight = 32 };
            ToolTipService.SetToolTip(fila, AyudaProcesos.Describir(grupo.Key));
            lista.Items.Add(fila);
        }
        Contenido.Children.Add(lista);
    }
}
