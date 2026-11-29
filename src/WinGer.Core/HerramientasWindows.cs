namespace WinGer.Core;

internal static class HerramientasWindows
{
    // Se aplica dentro del proceso, antes de que cualquier cmdlet pueda cargar módulos.
    internal const string ModulosSistema = "$env:PSModulePath=[IO.Path]::Combine($PSHOME,'Modules'); ";
    private static string? rutaWinGet;

    internal static async Task<string> WinGetAsync(CancellationToken cancelacion)
    {
        if (rutaWinGet is { } instalada && File.Exists(instalada)) return instalada;
        const string consulta = """
            $ErrorActionPreference='Stop'; $ProgressPreference='SilentlyContinue'
            [Console]::OutputEncoding=[Text.UTF8Encoding]::new($false)
            $p=Appx\Get-AppxPackage -Name Microsoft.DesktopAppInstaller
            if ($p.PackageFamilyName -cne 'Microsoft.DesktopAppInstaller_8wekyb3d8bbwe' -or
                $p.IsDevelopmentMode -or $p.SignatureKind -notin 'Store','System') { exit 1 }
            [Console]::Write([IO.Path]::Combine($p.InstallLocation, 'winget.exe'))
            """;
        var resultado = await new EjecutorProcesos().EjecutarAsync(ProteccionDefender.PowerShell,
            ["-NoProfile", "-NonInteractive", "-Command", ModulosSistema + consulta], cancelacion);
        if (resultado.Codigo != 0 || !Path.IsPathFullyQualified(resultado.Salida) || !File.Exists(resultado.Salida))
            throw new InvalidOperationException("Instalá o repará el Instalador de aplicaciones de Microsoft para usar WinGet.");
        return rutaWinGet = resultado.Salida;
    }

    internal static string VirusTotal()
    {
        const string paquete = "VirusTotal.vt-cli_Microsoft.Winget.Source_8wekyb3d8bbwe";
        var equipo = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var usuario = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var rutas = new[] {
            Path.Combine(equipo, "WinGet", "Packages", paquete, "vt.exe"),
            Path.Combine(usuario, "Microsoft", "WinGet", "Packages", paquete, "vt.exe")
        };
        return rutas.FirstOrDefault(File.Exists)
            ?? throw new InvalidOperationException("Instalá VirusTotal.vt-cli con WinGet en la ubicación predeterminada.");
    }
}
