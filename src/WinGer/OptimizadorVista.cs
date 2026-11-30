using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using WinGer.Core;

namespace WinGer;

public sealed partial class MainWindow
{
    private HashSet<string> aplicacionesParaCerrar = new(StringComparer.OrdinalIgnoreCase);
    private string ultimoCierre = "";

    private void MostrarOptimizador()
    {
        Encabezado("Optimizador", "Elegí qué aplicaciones cerrar antes de jugar. Guardá tu trabajo: el botón finaliza los procesos seleccionados.");
        var inventario = Optimizador.Detectar();
        var grupos = inventario.Where(p => p.Seleccionable).GroupBy(p => p.Nombre, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase).ToArray();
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
        var cerrar = Boton("Cerrar selección", () => Ejecutar("Cierre de aplicaciones", async token =>
        {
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
                await primerVuelo;
            }
            finally
            {
                animacion.Stop();
                ultimoCierre = string.Join(Environment.NewLine, resultadosCierre);
                if ((Navegacion.SelectedItem as NavigationViewItem)?.Tag?.ToString() == "optimizador")
                    MostrarOptimizador();
            }
        }));
        cerrar.Style = (Style)Application.Current.Resources["AccentButtonStyle"];
        void ActualizarResumen()
        {
            var elegidos = grupos.Where(g => aplicacionesParaCerrar.Contains(g.Key)).ToArray();
            cerrar.IsEnabled = elegidos.Length > 0;
            resumen.Text = elegidos.Length == 0 ? "Sin aplicaciones seleccionadas." :
                string.Join(Environment.NewLine, elegidos.Select(g => $"→ {g.Key} ({g.Count()})"));
        }
        acciones.Children.Add(cerrar);
        acciones.Children.Add(Boton("Actualizar lista", () => { MostrarOptimizador(); return Task.CompletedTask; }));
        acciones.Children.Add(pista);
        Contenido.Children.Add(acciones);
        foreach (var grupo in grupos)
        {
            var casilla = new CheckBox { Content = $"{grupo.Key} ({grupo.Count()})", IsChecked = aplicacionesParaCerrar.Contains(grupo.Key) };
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
        Contenido.Children.Add(opciones);
        Contenido.Children.Add(Texto("Se van a cerrar"));
        ActualizarResumen();
        Contenido.Children.Add(resumen);
        Contenido.Children.Add(informe);
        var otros = inventario.Where(p => !p.Seleccionable).GroupBy(p => p.Nombre)
            .OrderBy(g => g.Key).Select(g => $"{g.Key} ({g.Count()})");
        Contenido.Children.Add(new Expander { Header = "Otros procesos detectados · solo lectura",
            Content = Texto(string.Join(Environment.NewLine, otros)) });
    }
}
