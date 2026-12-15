# Guía de uso de WinGer

1. Descargá el ZIP **win-x64** desde [Releases](https://github.com/GermanBartoli/WinGer/releases).
2. Extraé **todo el contenido** en una carpeta permanente y abrí `WinGer.exe`. La distribución incluye .NET y Windows App SDK.
3. Pulsá **Buscar actualizaciones**. WinGer solo consulta WinGet y conserva los informes guardados cuando coinciden las versiones.
4. Para renovar informes, seleccioná los programas y elegí **Consultar API**, **Consultar VTAI** o **Leer Web**.
5. Al pulsar **Actualizar** o **Actualizar programas seleccionados**, WinGer verifica los instaladores e inicia la actualización sin pedir otra confirmación general. Las advertencias y los errores aparecen en pantalla.
6. Podés pulsar **Actualizar** en otras tarjetas mientras se instala un programa. WinGer muestra la posición en la cola y procesa los programas de a uno, en orden y sin duplicados. **Cancelar** solicita detener la operación actual y vacía la cola.

**Requisitos:** Windows 10 1809 o posterior / Windows 11, x64. WinGer usa el Instalador de aplicaciones firmado de Microsoft para WinGet y busca VirusTotal.vt-cli en la carpeta predeterminada de paquetes de WinGet, de equipo o de usuario. Reiniciá WinGer si los instalaste mientras estaba abierto. Las funciones de Microsoft Store requieren una versión compatible de la tienda.

La consulta API y la actualización verificada requieren tu clave clásica de VirusTotal en **Configuración**. VTAI usa su propio token, que WinGer registra una sola vez y protege en Windows; también admite importar uno existente. El repositorio no incluye credenciales.

Para actualizar WinGer, cerralo desde **bandeja → Salir** y reemplazá los archivos de su carpeta. La configuración vive fuera de esa carpeta. El ejecutable de esta vista previa no tiene firma de editor; cada release incluye el SHA-256 del ZIP.

[Preguntas frecuentes](PREGUNTAS_FRECUENTES.md) · [Documentación completa](README.md)
