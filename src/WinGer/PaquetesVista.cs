using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using WinGer.Core;

namespace WinGer;

public sealed partial class MainWindow
{
    private IEnumerable<Paquete> Visibles()
    {
        var visibles = paquetes.Where(p => (!soloSeleccionados || p.Seleccionado) && (p.Nombre.Contains(filtroPaquetes, StringComparison.OrdinalIgnoreCase) || p.Id.Contains(filtroPaquetes, StringComparison.OrdinalIgnoreCase)));
        return ordenarPorDetecciones ? visibles.OrderBy(OrdenPaquetes.Grupo).ThenBy(OrdenPaquetes.Detecciones).ThenBy(p => p.Nombre, StringComparer.CurrentCultureIgnoreCase) : visibles.OrderBy(p => p.Nombre, StringComparer.CurrentCultureIgnoreCase);
    }
    private void ActualizarContador()
    {
        Modelo.Pendientes = cola.Cantidad > 0 ? $"{cola.Cantidad} por completar" : $"{paquetes.Count} apps pendientes";
        if (contadorPaquetes is not null) contadorPaquetes.Text = $"{paquetes.Count} disponibles · {paquetes.Count(p => p.Seleccionado)} seleccionados · Última búsqueda: {ultimaBusqueda?.ToLocalTime().ToString("g") ?? "sin realizar"}";
    }
    private void FiltrarPaquetes() { if (listaPaquetes is not null) listaPaquetes.ItemsSource = Visibles().ToArray(); ActualizarContador(); }
    private Task BuscarPaquetes() => Ejecutar("Consulta de WinGet", async token =>
    {
        var encontrados = await Gestor.BuscarAsync(token);
        foreach (var nuevo in encontrados)
        {
            var anterior = paquetes.FirstOrDefault(p => p.Id == nuevo.Id && p.Disponible == nuevo.Disponible && p.Instalada == nuevo.Instalada);
            if (anterior is null) continue;
            nuevo.Seleccionado = anterior.Seleccionado; nuevo.HashPublicado = anterior.HashPublicado;
            nuevo.Detalle = anterior.Detalle;
            nuevo.ConservarConsultas(anterior);
            nuevo.Estado = anterior.Estado; nuevo.Nivel = anterior.Nivel;
        }
        paquetes.Clear(); paquetes.AddRange(encontrados);
        ultimaBusqueda = DateTimeOffset.Now;
        VincularPaquetes();
        FiltrarPaquetes();
        GuardarCache();
    });
    private Task AnalizarGrupo(Paquete[] seleccion) => Ejecutar("Análisis de instaladores", async token =>
    {
        if (seleccion.Length == 0) throw new InvalidOperationException("Seleccioná al menos una aplicación.");
        var clave = LeerClave(); var fallos = 0;
        for (var i = 0; i < seleccion.Length; i++)
        {
            token.ThrowIfCancellationRequested();
            Modelo.Estado = $"Analizando {i + 1}/{seleccion.Length}: {seleccion[i].Nombre}";
            try { await Gestor.ConsultarPublicadoAsync(seleccion[i], clave, token, forzarConsulta: true); }
            catch (OperationCanceledException) { throw; }
            catch { fallos++; }
            almacen.Registrar("Análisis · " + seleccion[i].Id, seleccion[i].Estado);
            // Respetar la cuota pública habitual de cuatro consultas por minuto.
            if (i < seleccion.Length - 1) await Task.Delay(TimeSpan.FromSeconds(16), token);
        }
        if (fallos > 0) throw new InvalidOperationException($"Análisis finalizado con {fallos} errores. Consultá los detalles de cada tarjeta.");
    });
    private readonly ColaActualizaciones cola = new();

    private async Task ActualizarGrupo(Paquete[] seleccion)
    {
        if (seleccion.Length == 0) { Modelo.Estado = "Seleccioná al menos una aplicación."; return; }
        if (reparacionEnCurso || (Modelo.Ocupado && cola.Cantidad == 0) || cancelacion?.IsCancellationRequested == true)
        {
            Modelo.Estado = "Esperá a que termine la operación actual.";
            return;
        }
        var enCurso = cola.Cantidad > 0;
        cola.Agregar(seleccion, permitirReemplazos);
        if (enCurso) { ActualizarContador(); return; }

        var resultados = new List<string>();
        var confirmadas = 0;
        var pendientes = 0;
        await Ejecutar("Actualización verificada", async token =>
        {
            try
            {
                var clave = LeerClave();
                while (cola.Cantidad > 0)
                {
                    token.ThrowIfCancellationRequested();
                    var (paquete, lote, permitirReemplazo) = cola.IniciarSiguiente();
                    ActualizarContador();
                    Modelo.Estado = $"Actualizando {paquete.Nombre}";
                    string resultado;
                    try
                    {
                        var actualizacion = await ActualizarUno(paquete, clave, lote, permitirReemplazo, token);
                        resultado = actualizacion.Mensaje;
                        if (actualizacion.Confirmada) confirmadas++;
                    }
                    catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
                    catch (Exception error)
                    {
                        resultado = error.Message;
                        paquete.Detalle = resultado;
                        if (!lote && cola.Cantidad == 1) await MostrarMensajePaquete(paquete, resultado, false);
                    }
                    resultados.Add($"{paquete.Nombre} — {resultado}");
                    almacen.Registrar("Actualización · " + paquete.Id, resultado);
                    cola.FinalizarActual();
                    ActualizarContador();
                    if (cola.Cantidad > 0)
                    {
                        Modelo.Estado = "Esperando para iniciar la próxima actualización…";
                        await Task.Delay(TimeSpan.FromSeconds(16), token);
                    }
                }
            }
            finally
            {
                pendientes = cola.Cantidad;
                cola.Vaciar();
            }
        });
        if (resultados.Count + pendientes > 1)
        {
            var resumen = $"{confirmadas} actualizadas · {resultados.Count - confirmadas} sin confirmar · {pendientes} sin completar";
            if (pendientes > 0) resultados.Add(Modelo.Estado);
            await new ContentDialog { XamlRoot = Raiz.XamlRoot, Title = "Resumen de actualizaciones",
                Content = new ScrollViewer { MaxHeight = 420, Content = Texto(resumen + "\n\n" + string.Join("\n\n", resultados)) },
                CloseButtonText = "Cerrar" }.ShowAsync();
        }
        else if (resultados.Count == 1) Modelo.Estado = resultados[0];
    }
    private async Task<(bool Confirmada, string Mensaje)> ActualizarUno(Paquete paquete, string clave, bool lote, bool permitirReemplazo, CancellationToken token)
    {
        Modelo.Estado = $"Comprobando la versión instalada de {paquete.Nombre}…";
        if (await Gestor.ConfirmarVersionAsync(paquete, token))
        {
            RetirarActualizado(paquete);
            return (true, paquete.Estado + " · ya estaba instalado");
        }
        Modelo.Estado = $"Actualizando {paquete.Nombre}";
        if (!PoliticaInstalacion.PuedeInstalar(paquete.Descarga, DateTimeOffset.UtcNow))
            await Gestor.AnalizarAsync(paquete, clave, token);
        var aceptarFirma = false;
        if (!PoliticaInstalacion.PuedeInstalar(paquete.Descarga, DateTimeOffset.UtcNow))
        {
            var motivo = PoliticaInstalacion.Motivo(paquete.Descarga, DateTimeOffset.UtcNow);
            var puedeContinuar = PoliticaInstalacion.PuedeInstalar(paquete.Descarga, DateTimeOffset.UtcNow, true);
            if (lote || (!puedeContinuar && cola.Cantidad > 1)) return (false, puedeContinuar ? "Revisá la firma al actualizar individualmente. " + motivo : motivo);
            aceptarFirma = await MostrarMensajePaquete(paquete, motivo, puedeContinuar);
            if (!aceptarFirma) return (false, motivo);
        }
        if (paquete.Descarga?.DesinstalarAnterior == true && !permitirReemplazo)
            return (false, "Omitida porque requiere reemplazar la versión anterior.");
        await Gestor.ActualizarAsync(paquete, clave, token, aceptarFirma, permitirReemplazo);
        if (paquete.ActualizacionConfirmada) RetirarActualizado(paquete);
        return (paquete.ActualizacionConfirmada, paquete.Estado);
    }
    private void RetirarActualizado(Paquete paquete)
    {
        almacen.RegistrarActualizacion(paquete);
        paquetes.Remove(paquete);
        FiltrarPaquetes();
        GuardarCache();
    }
    private async Task<bool> MostrarMensajePaquete(Paquete paquete, string motivo, bool puedeContinuar)
    {
        var contenido = new StackPanel { Spacing = 12 };
        contenido.Children.Add(new InfoBar { IsOpen = true, IsClosable = false,
            Severity = puedeContinuar ? InfoBarSeverity.Warning : InfoBarSeverity.Error,
            Title = puedeContinuar ? "Advertencia de firma" : "No se pudo actualizar", Message = motivo });
        if (puedeContinuar) contenido.Children.Add(new TextBlock { Text = "Podés continuar con esta advertencia. El hash coincide y el informe no tiene detecciones, pero eso no garantiza seguridad. Windows mantiene sus comprobaciones al instalar paquetes MSIX.", TextWrapping = TextWrapping.Wrap });
        contenido.Children.Add(new Expander { Header = "Ver detalles técnicos", Content = new TextBlock { Text = paquete.Detalle, TextWrapping = TextWrapping.Wrap, IsTextSelectionEnabled = true } });
        return await new ContentDialog { XamlRoot = Raiz.XamlRoot, Title = paquete.Nombre,
            Content = new ScrollViewer { MaxHeight = 420, Content = contenido },
            PrimaryButtonText = puedeContinuar ? "Actualizar igualmente" : "",
            CloseButtonText = puedeContinuar ? "Cancelar" : "Cerrar", DefaultButton = ContentDialogButton.Close }.ShowAsync() == ContentDialogResult.Primary;
    }
    private async void AnalizarPaquete(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is Paquete p) await AnalizarGrupo([p]);
    }
    private async void AbrirInformeWeb(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Paquete p) return;
        await Ejecutar("Abrir informe en VirusTotal", async token =>
        {
            var hash = await Gestor.ObtenerHashAsync(p, token);
            await Windows.System.Launcher.LaunchUriAsync(new Uri($"https://www.virustotal.com/gui/file/{hash}/detection"));
            p.Detalle = $"Hash publicado por WinGet: {hash}\nInforme abierto en el navegador. No se usó la API ni se descargó el instalador. El resultado de la web no se importa automáticamente a WinGer.";
        });
    }
    private async void ActualizarPaquete(object sender, RoutedEventArgs e)
    {
        try { if ((sender as FrameworkElement)?.Tag is Paquete p) await ActualizarGrupo([p]); }
        catch (Exception error) { Modelo.Estado = error.Message; }
    }
    private async void DetallesPaquete(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.Tag is not Paquete p) return;
        try
        {
            await new ContentDialog { XamlRoot = Raiz.XamlRoot, Title = p.Nombre,
                Content = new ScrollViewer { MaxHeight = 400, Content = new TextBox { Text = p.DetallesConsultas + "\n\nÚltima operación\n" + p.Detalle, IsReadOnly = true, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true } },
                CloseButtonText = "Cerrar" }.ShowAsync();
        }
        catch (Exception error) { Modelo.Estado = error.Message; }
    }
}
