param([string]$Destino = "C:\Cosas\Proyectos\release\WinGer\App", [switch]$SoloAplicacion)
$ErrorActionPreference = 'Stop'

$rutaAbsoluta = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destino)
$rutaDestino = $rutaAbsoluta.TrimEnd('\', '/')
if ($rutaDestino -eq [IO.Path]::GetPathRoot($rutaAbsoluta).TrimEnd('\', '/')) {
    throw 'Elegí una carpeta de publicación distinta de la raíz.'
}
$carpetaPadre = [IO.Directory]::GetParent($rutaDestino)
$null = [IO.Directory]::CreateDirectory($carpetaPadre.FullName)

$sha = [Security.Cryptography.SHA256]::Create()
try {
    $nombreBloqueo = [BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($rutaDestino.ToUpperInvariant())))
} finally { $sha.Dispose() }
$bloqueo = [Threading.Mutex]::new($false, "WinGer.Publicar.$nombreBloqueo")
$trabajo = Join-Path $carpetaPadre.FullName ('.winger-publicar-' + [guid]::NewGuid().ToString('N'))
$distribucion = Join-Path $trabajo 'distribucion'
$salida = Join-Path $distribucion 'App'
$anterior = Join-Path $trabajo 'anterior'
$bloqueado = $false
$publicado = $false

try {
    try { $null = $bloqueo.WaitOne() } catch [Threading.AbandonedMutexException] { }
    $bloqueado = $true

    $existente = Get-Item -LiteralPath $rutaDestino -Force -ErrorAction SilentlyContinue
    if ($existente) {
        if (!$existente.PSIsContainer -or ($existente.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw "El destino debe ser una carpeta normal: $rutaDestino"
        }
        if ((Get-ChildItem -LiteralPath $rutaDestino -Force | Select-Object -First 1) -and
            !(Test-Path -LiteralPath (Join-Path $rutaDestino 'WinGer.exe') -PathType Leaf)) {
            throw "El destino contiene archivos y no es una publicación de WinGer: $rutaDestino"
        }
    }

    $null = [IO.Directory]::CreateDirectory($trabajo)
    dotnet publish "$PSScriptRoot\..\src\WinGer\WinGer.csproj" -c Release -p:Platform=x64 -r win-x64 --self-contained true -o $salida
    if ($LASTEXITCODE -ne 0) { throw 'Falló la publicación de WinGer.' }
    if (!(Test-Path -LiteralPath (Join-Path $salida 'WinGer.exe') -PathType Leaf)) {
        throw 'La publicación no produjo WinGer.exe.'
    }

    if (!$SoloAplicacion) {
        $iscc = @(
            (Get-Command ISCC.exe -ErrorAction SilentlyContinue).Source
            "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
            "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
        ) | Where-Object { $_ -and (Test-Path -LiteralPath $_) } | Select-Object -First 1
        if (!$iscc) { throw 'Para generar el asistente instalá Inno Setup 6.5 o posterior de la serie 6.' }
        $version = ([xml](Get-Content "$PSScriptRoot\..\src\WinGer\WinGer.csproj" -Raw)).Project.PropertyGroup.Version
        $lista = Join-Path $trabajo 'archivos.iss'
        $entradas = foreach ($archivo in Get-ChildItem -LiteralPath $salida -Recurse -File -Force) {
            $relativa = $archivo.FullName.Substring($salida.Length + 1)
            $directorio = Split-Path $relativa -Parent
            $huella = (Get-FileHash -LiteralPath $archivo.FullName -Algorithm SHA256).Hash
            'Source: "{{src}}\App\{0}"; DestDir: "{1}"; Hash: "{2}"; ExternalSize: {3}; Flags: external ignoreversion' -f $relativa, ('{app}\' + $directorio).TrimEnd('\'), $huella, $archivo.Length
        }
        [IO.File]::WriteAllLines($lista, [string[]]$entradas, [Text.UTF8Encoding]::new($true))
        & $iscc /Qp "/DVersionApp=$version" "/DListaArchivos=$lista" "/O$distribucion" "$PSScriptRoot\Instalador.iss"
        if ($LASTEXITCODE -ne 0) { throw 'Falló la compilación del asistente de WinGer.' }
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $zip = Join-Path $trabajo "WinGer-$version-win-x64.zip"
        [IO.Compression.ZipFile]::CreateFromDirectory($distribucion, $zip)
        Move-Item -LiteralPath $zip -Destination (Join-Path $carpetaPadre.FullName (Split-Path $zip -Leaf)) -Force
    }

    if ($existente) { [IO.Directory]::Move($rutaDestino, $anterior) }
    try {
        [IO.Directory]::Move($salida, $rutaDestino)
    } catch {
        if ($existente) { [IO.Directory]::Move($anterior, $rutaDestino) }
        throw
    }
    $publicado = $true
} finally {
    try {
        if (Test-Path -LiteralPath $trabajo) {
            if (!$publicado -and (Test-Path -LiteralPath $anterior)) {
                Write-Warning "La publicación anterior quedó guardada en $anterior."
            } else {
                $resuelto = Get-Item -LiteralPath $trabajo -Force
                if ($resuelto.FullName -ne $trabajo -or ($resuelto.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
                    throw "No se pudo verificar la carpeta temporal: $trabajo"
                }
                Remove-Item -LiteralPath $trabajo -Recurse -Force
            }
        }
    } finally {
        try {
            if ($bloqueado) { $bloqueo.ReleaseMutex() }
        } finally { $bloqueo.Dispose() }
    }
}

Write-Host "Ejecutable disponible en $rutaDestino\WinGer.exe"
