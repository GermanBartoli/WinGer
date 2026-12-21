<p align="center">
  <img src="src/WinGer/Assets/WinGer.png" alt="Icono de WinGer" width="112" />
</p>

<h1 align="center">WinGer</h1>
<p align="center"><strong>Actualizá Windows con información, a tu ritmo.</strong><br />WinGet · Microsoft Store · VirusTotal</p>

<p align="center">
  <a href="https://github.com/GermanBartoli/WinGer/releases"><img src="https://img.shields.io/badge/versi%C3%B3n-0.10.21-43dfbf?style=flat-square" alt="Versión 0.10.21" /></a>
  <img src="https://img.shields.io/badge/Tecnolog%C3%ADa-C%23%20%2B%20.NET%2011-34465A?style=flat-square" alt="Tecnología · C# + .NET 11" />
  <img src="https://img.shields.io/badge/Windows-x64-0078D4?style=flat-square" alt="Windows x64" />
  <img src="https://img.shields.io/badge/interfaz-WinUI_3-102a43?style=flat-square" alt="WinUI 3" />
</p>

<p align="center">
  <a href="https://github.com/GermanBartoli/WinGer/releases">Descargar</a> ·
  <a href="#primeros-pasos">Primeros pasos</a> ·
  <a href="#qué-conviene-consultar">API, VTAI o Web</a> ·
  <a href="#cómo-leer-las-tarjetas">Resultados</a> ·
  <a href="#desarrollo">Desarrollo</a>
</p>

![Guía visual de WinGer](docs/portada.svg)

*Esquema de orientación; no es una captura de la aplicación. N/a significa que esa fuente todavía no tiene un resultado registrado.*

## Limpieza

En **Limpieza → Analizar** podés revisar temporales de más de siete días y cachés de Windows, navegadores y aplicaciones. Marcá categorías completas o abrí sus pestañas para elegir archivos individuales por nombre, ruta y tamaño. WinGer pide confirmación antes del borrado permanente y muestra cuántos archivos pudo eliminar. En **Configuración → Apariencia** podés cambiar el tema de toda la aplicación.

## Gráficos

Buscá una aplicación por nombre o ruta. Marcá tus favoritas para verlas primero o elegí **Mostrar → Favoritos**. Podés aplicar alto rendimiento a las seleccionadas, completar todas las que todavía no tienen preferencia y limpiar entradas cuyo ejecutable desapareció de un disco local disponible.

**Detectar aplicaciones** revisa el catálogo de Windows, el escritorio y las bibliotecas Steam disponibles. Si un juego usa un ejecutable especial, elegilo con **Agregar ejecutable**. **Recordar alto rendimiento** revisa carpetas de versión como las de Discord al abrir WinGer y cada cinco minutos mientras esté abierto, incluso en la bandeja.

## Qué podés hacer

| Actualizaciones | Información | Tu escritorio |
| --- | --- | --- |
| Buscar programas con WinGet y seleccionar varios. | Consultar el hash publicado antes de descargar. | Icono propio en EXE, ventana, bandeja y acceso directo. |
| Verificar el instalador y actualizar con avisos claros. | Conservar resultados separados de API/vt-cli, VTAI y Web. | Recordar filtros, selección y consultas entre sesiones. |
| Consultar Microsoft Store y abrir su página de descargas. | Ver el motivo de cada bloqueo y sus detalles. | Usar tema claro, oscuro o del sistema. |

> **Cero detecciones no garantiza seguridad.** Consultar un informe existente tampoco significa que se haya analizado de nuevo el archivo.

WinGer mantiene una única instancia: volver a abrirlo muestra la ventana existente, incluso si está minimizada u oculta en la bandeja.

## Primeros pasos

1. Descargá el ZIP **WinGer-`versión`-win-x64.zip** de la [última release](https://github.com/GermanBartoli/WinGer/releases/latest) y elegí **Extraer todo**.
2. Abrí **WinGer-Setup.exe** junto a la carpeta **App** y elegí **Instalar**. El asistente agrega WinGer a Inicio y a **Aplicaciones instaladas**. La descarga incluye .NET y Windows App SDK.
3. Para actualizar, terminá las operaciones en curso, extraé el nuevo ZIP y abrí el asistente. Si la copia instalada está abierta, aceptá su cierre automático. Si venís de la versión portable, elegí **Instalar** la primera vez. WinGer reutiliza tus preferencias e historial del perfil de Windows.

Para usar la versión portable, extraé la carpeta completa **App** y abrí **App/WinGer.exe**. Para actualizarla, cerrá la copia portable y usá la carpeta completa de la nueva versión.

**Firma e integridad.** El asistente comprueba la huella SHA-256 de cada archivo de la carpeta App antes de copiarlo. El ejecutable del asistente se distribuye sin firma Authenticode. Windows puede mostrar «Editor desconocido». Descargá el ZIP desde la release oficial. El SHA-256 publicado permite comprobar que recibiste exactamente ese archivo. Una firma de editor permite verificar además quién lo publicó.

1. Pulsá **Buscar actualizaciones**. WinGer solo consulta WinGet y conserva los informes guardados cuando coinciden las versiones.
2. Para renovar informes, seleccioná los programas y elegí **Consultar API**, **Consultar VTAI** o **Leer Web**.
3. Al pulsar **Actualizar** o **Actualizar programas seleccionados**, WinGer verifica los instaladores e inicia la actualización sin pedir otra confirmación general. Las advertencias y los errores aparecen en pantalla.
4. Podés pulsar **Actualizar** en otras tarjetas mientras se instala un programa. WinGer muestra la posición en la cola y procesa los programas de a uno, en orden y sin duplicados. **Cancelar** solicita detener la operación actual y vacía la cola.

**Requisitos:** Windows 10 1809 o posterior / Windows 11, x64. WinGer usa el Instalador de aplicaciones firmado de Microsoft para WinGet y busca VirusTotal.vt-cli en la carpeta predeterminada de paquetes de WinGet, de equipo o de usuario. Reiniciá WinGer si los instalaste mientras estaba abierto. Las funciones de Microsoft Store requieren una versión compatible de la tienda.

La consulta API y la actualización verificada requieren tu clave clásica de VirusTotal en **Configuración**. VTAI usa su propio token, que WinGer registra una sola vez y protege en Windows; también admite importar uno existente. El repositorio no incluye credenciales.

Para actualizar WinGer, cerralo desde **bandeja → Salir** y reemplazá los archivos de su carpeta. La configuración vive fuera de esa carpeta. El ejecutable de esta vista previa no tiene firma de editor; cada release incluye el SHA-256 del ZIP.

## Explorar aplicaciones y reparar PC

**Explorar aplicaciones** incluye una selección de 23 aplicaciones conocidas por categoría y búsqueda en WinGet. No representa un ranking de descargas. **Descargar y comprobar** obtiene el instalador, comprueba su SHA-256 contra el manifiesto y muestra su firma. No ejecuta el instalador ni consulta automáticamente VirusTotal: el botón correspondiente abre el informe del hash descargado.

En **Reparar PC → Solución de problemas** podés abrir AMD Adrenalin, revisar únicamente la caché de iconos o miniaturas del Explorador y acceder a DISM y SFC. El análisis de una caché te muestra sus archivos y te permite elegir cuáles borrar.

**Reparar PC → Comandos de Windows** ofrece diez acciones de diagnóstico y reparación: DISM, SFC, CHKDSK, configuración de red, caché DNS e información del sistema. Cada acción describe su efecto y pide confirmación antes de abrir la consola; solicita elevación cuando corresponde. La consola conserva el resultado para leerlo. El check **Cerrar la consola automáticamente al terminar** permite omitir la espera de Enter y se recuerda entre sesiones. El último resultado presenta los acentos corregidos, el progreso compacto y un cuadro más amplio. SFC sin infracciones queda verde; DISM distingue una recomendación de limpieza de un error. Para reparar archivos de Windows, ejecutá DISM RestoreHealth antes de SFC scannow. No se ejecutan reparaciones automáticamente.

**Reparar PC → Solución de problemas → Cámara** permite reiniciar una cámara por comandos y consultar el resultado. Si hay varias, elegí la que querés reparar. Después del reinicio, WinGer muestra tres segundos de video y guarda el resultado en **Ver último resultado**. También podés abrir el solucionador de cámara de **Obtener ayuda de Windows**.

**Mis herramientas** muestra los accesos de `C:\Cosas\Reparar PC`, con búsqueda e iconos del Shell de Windows. Abre los accesos originales conservando sus opciones; reconoce también los ejecutables de las carpetas Everything y ProcessExplorer. **Actualizar accesos** vuelve a leer la carpeta. La extracción de iconos serializa las consultas al Shell y usa hilos STA con COM inicializado para resolver accesos `.lnk` y `.url` sin bloquear la interfaz. Si Windows no proporciona un icono, se muestra uno genérico.

## Historial y aplicaciones pendientes

Las actualizaciones confirmadas por WinGet salen del listado sin desmarcar las demás. La barra inferior muestra cuántas aplicaciones quedan pendientes. Las tarjetas usan los iconos locales de Windows, con un icono genérico cuando no hay uno disponible.

Para **Google Play Games** desde la versión 26.12.154.0, WinGer descarta el aviso 160.0.8193.0 al buscar y al restaurar la sesión. Ese número corresponde al instalador de Google. Las demás ofertas siguen visibles y el descarte no registra una instalación en el historial.

**Historial de mis actualizaciones** muestra fecha y versiones; **Registro de operaciones** conserva la vista anterior. Los informes de más de 30 días indican **Análisis antiguo · más de 30 días**.

Si una consulta confirma **Sin informe**, **Subir instalador a VirusTotal…** descarga el archivo y comprueba su SHA-256 y firma. Abre la página de subida en el navegador integrado; **Seleccionar este instalador en VirusTotal** pide confirmar que se compartirá con terceros antes de seleccionar el archivo. Completá cualquier confirmación del sitio y, al terminar, usá **Leer web** para guardar el resultado. No instala ni declara seguro el archivo; la carga web depende del selector de VirusTotal y no elude sus límites.

## Protección con Microsoft Defender

La sección **Protección** del menú izquierdo consulta el estado real de Defender al abrirse y cada 30 segundos mientras está visible. Ofrece tarjetas para análisis rápido, completo y de una carpeta, junto con actualización de definiciones. Muestra las fechas de inicio y fin registradas por Windows, incluso para análisis hechos fuera de WinGer.

También informa el estado del antivirus, tiempo real, comportamiento, protección contra alteraciones, definiciones y amenazas conocidas. El registro de amenazas no corresponde necesariamente al último análisis. Las fechas ausentes se muestran como sin registro; Windows no expone aquí una fecha global del análisis personalizado. **Abrir Seguridad de Windows** permite revisar el historial completo.

Las acciones requieren confirmación y pueden solicitar administrador. Respetan las políticas de protección de Windows; WinGer no modifica exclusiones ni desactiva defensas. No se inicia ningún análisis automáticamente. Si Defender está deshabilitado o en modo pasivo, se informa y se deshabilitan las acciones.

Fuentes: [estado de Defender](https://learn.microsoft.com/powershell/module/defender/get-mpcomputerstatus), [análisis](https://learn.microsoft.com/powershell/module/defender/start-mpscan) y [definiciones](https://learn.microsoft.com/powershell/module/defender/update-mpsignature).

## Qué conviene consultar

**La recomendación para WinGer:** VTAI para revisar las aplicaciones seleccionadas, Web para inspeccionar detalles a mano y API/vt-cli para el flujo de actualización verificada.

| Opción | Para qué sirve | Acceso y límites | En WinGer |
| --- | --- | --- | --- |
| **API / vt-cli** | Respuestas estructuradas y comprobación del hash antes de instalar. | Usan la misma clave clásica y su cuota. vt-cli no agrega otro motor antivirus. | **Consultar API** actualiza esta fila; al instalar, vt-cli revalida el informe y queda identificado en los detalles. |
| **VTAI** | Consultar la reputación sin configurar una clave clásica. | Token propio reutilizable y cuotas propias; no es ilimitado ni un antivirus independiente. | Usá **Consultar VTAI**. Conserva su resultado en una fila separada. |
| **Web** | Revisar manualmente motores, fechas y detalles del informe. | Abrir la página no utiliza tu clave API; la web puede pedir verificaciones. | **Ver web** solo abre el informe. **Leer web · experimental** intenta importar la evidencia visible y actualiza la fila Web. |

La [API pública](https://docs.virustotal.com/docs/difference-public-private) publica un límite de cuatro interacciones por minuto. [vt-cli](https://virustotal.github.io/vt-cli/) utiliza una clave de esa API. [VTAI](https://docs.virustotal.com/docs/vtai-overview) ofrece acceso mediante su propia conexión y cuotas. Son vías de acceso a VirusTotal: no conviene contar tres consultas como tres análisis independientes.

WinGer reutiliza informes API y VTAI durante una hora y espacia solicitudes. Las consultas externas hechas fuera de WinGer también pueden consumir la cuota de tu clave. Ante errores de cuota, la aplicación no cambia automáticamente de fuente para eludir el límite.

## Cómo leer las tarjetas

Cada tarjeta conserva tres renglones pequeños:

```text
API / vt-cli: N/a
VTAI:         N/a
Web:          N/a
```

Arriba tenés **Consultar API**, **Consultar VTAI**, **Leer Web** y **Consultar las 3**. Actúan sobre las aplicaciones seleccionadas; usá **Seleccionar visibles** para incluir todas las que muestra el filtro. **Consultar las 3** recorre las fuentes en orden, renueva los informes sin usar caché y no instala programas. La lectura Web puede requerir intervención. La instalación sigue en **Actualizar programas seleccionados…**.

Después de consultar aparecen las detecciones, las sospechas y la fecha/hora de consulta. **Ver detalles / error** muestra el método, el hash, la fecha del informe y el resultado de cada fuente, además de la última operación.

- **Buscar actualizaciones no borra la fila API.** Una consulta VTAI o Web modifica únicamente su propio resultado.
- Un intento fallido conserva la evidencia anterior y agrega **último intento falló**; el motivo se puede leer en los detalles.
- Los resultados sobreviven al reinicio y se conservan al buscar la misma aplicación y versiones. Si cambia la versión o el hash, no se reutiliza evidencia de otro instalador.
- **N/a** significa que no hay resultado registrado; **Sin informe** significa que la consulta no devolvió un informe existente. Ninguno significa “seguro”.
- La caché anterior puede recuperar API y VTAI por hash. Un informe Web antiguo no se reconstruye a partir de un mensaje: hay que leerlo de nuevo.

| Color | Cómo interpretarlo |
| --- | --- |
| 🟢 Verde | Informe completo y reciente sin detecciones ni sospechas. Antes de instalar aún se verifica el archivo real. |
| 🟡 Amarillo | Falta información, el informe es antiguo, hubo un error o hay una advertencia. Web sin informe, con error o sin motores también queda amarillo. |
| 🔴 Rojo | Hay detecciones, sospechas o un bloqueo de integridad. |
| ⚪ Gris | Todavía no hay consulta registrada. |

El estado principal de la tarjeta describe la **última operación**; las tres filas conservan la evidencia de cada fuente. La fecha de consulta puede ser posterior a la del análisis de VirusTotal y puede corresponder a una lectura desde caché.

## Actualizar con advertencias claras

1. WinGer consulta la versión instalada antes de descargar. Si coincide con la solicitada, retira la tarjeta sin reinstalar. Las versiones numéricas como 15.84.8 y 15.84.8.0 se consideran equivalentes. Si sigue pendiente, WinGet descarga el instalador y su manifiesto.
2. WinGer calcula el SHA-256 del archivo real y lo compara con el manifiesto.
3. Comprueba la firma digital y consulta el informe de VirusTotal.
4. Antes de ejecutar, vuelve a verificar el hash, la firma y el informe mediante vt-cli.
5. Ejecuta el archivo local comprobado y consulta la versión instalada.

Una firma ausente o no comprobable puede mostrar **Actualizar igualmente**. La aceptación se aplica a ese instalador y conserva una advertencia amarilla al terminar. **No permite omitir un hash incorrecto, detecciones, una firma no confiable ni la falta de un informe admisible.**

Los errores se muestran automáticamente con su motivo. Siempre podés volver a abrir **Ver detalles / error**. Cancelar detiene la cola; no interrumpe un instalador que ya comenzó.

<details>
<summary><strong>Formatos y límites de instalación</strong></summary>

- ZIP con un único MSI/WiX o EXE declarado en el manifiesto. WinGer consulta VirusTotal por el ZIP verificado y extrae solo el instalador indicado (hasta 1 GiB). Comprueba la firma y el SHA-256 del instalador antes de ejecutarlo.
- MSI/WiX y EXE/Inno/Nullsoft/Burn: WinGer comprueba los paquetes requeridos del manifiesto mediante WinGet, con su ID exacto y versión mínima cuando se declara. La comprobación se repite antes de instalar o quitar una versión anterior.
- Las dependencias ya instaladas permiten continuar. Si falta un paquete, su versión no alcanza o no puede confirmarse, los detalles muestran su ID, versión mínima y motivo. No se descargan ni instalan componentes adicionales automáticamente. Las características de Windows y dependencias externas siguen requiriendo revisión manual.
- Un bloque de dependencias vacío no impide actualizar. Los requisitos del instalador elegido prevalecen sobre los de la raíz del manifiesto.
- Si el manifiesto requiere desinstalar la versión anterior, WinGer usa la casilla **Permitir reemplazar la versión anterior cuando sea necesario**, marcada por defecto debajo de los botones de actualización al abrir WinGer. Desmarcala para omitir esos paquetes. En los lotes, los bloqueos y las advertencias de firma se muestran en un resumen al final. Revalida el archivo y VirusTotal antes de quitar nada, identifica la versión instalada y usa [WinGet uninstall](https://learn.microsoft.com/en-us/windows/package-manager/winget/uninstall) con ID y versión exactos. Después ejecuta el instalador local comprobado.
- Si la desinstalación falla o pide reiniciar, no se ejecuta el nuevo instalador. Si la instalación posterior falla, la aplicación puede quedar desinstalada; se conserva la ruta del archivo para recuperarla. Cancelar la cola no interrumpe el reemplazo iniciado.
- MSIX/AppX: instalación mediante [Add-AppxPackage](https://learn.microsoft.com/en-us/powershell/module/appx/add-appxpackage?view=windows-11). Windows valida su firma y las dependencias presentes; si faltan, la operación se rechaza.
- El informe debe tener motores analizados, cero detecciones, cero sospechas y una fecha dentro de los últimos 30 días. La comprobación local vence después de una hora.
- Se mantiene el archivo abierto con bloqueo de escritura durante la instalación; no se vuelve a descargar mediante WinGet.
- EXE y MSI pueden mostrar asistentes. Los MSI se abren en modo interactivo para aceptar licencias y opciones propias del editor; no solicitan un reinicio automático. Windows puede pedir permisos.
- Un instalador puede descargar componentes adicionales fuera del análisis del archivo inicial.
- La lectura Web es informativa y no habilita la instalación. Una versión final que no coincida exactamente queda pendiente de confirmar.
- Se omiten versiones desconocidas e identificadores truncados. No hay actualizaciones programadas.

</details>

## Microsoft Store

La sección **Microsoft Store** consulta actualizaciones e inventario mediante la herramienta oficial [Store CLI](https://blogs.windows.com/windowsdeveloper/2026/02/11/enhanced-developer-tools-on-the-microsoft-store/).

La consulta muestra la salida mientras trabaja y ejecuta Store con entrada redirigida y respuesta negativa a la instalación. Cuando Store devuelve la lista correctamente pero omite su confirmación interactiva, WinGer aclara que no se instalaron actualizaciones. Los errores sin resultado confirmado se conservan. Si la consulta vence o se cancela, conserva la salida parcial y distingue ambos motivos.

Abrí WinGer sin forzar «Ejecutar como administrador» para consultar la tienda con tu sesión normal. Las reparaciones y las instalaciones de ámbito equipo solicitan elevación por separado cuando corresponde.

**Abrir Store para actualizar** lleva a la página de descargas de la tienda. La instalación se completa allí; después podés volver a consultar desde WinGer. Esta sección no analiza esos archivos con VirusTotal ni consume tu cuota API. Si `store.exe` no está disponible, aparece el motivo y se conserva el acceso a la tienda.

## Privacidad y datos locales

| Dato | Dónde queda |
| --- | --- |
| Clave clásica y token VTAI | Administrador de credenciales de Windows. |
| Ajustes, caché e historial | `%LOCALAPPDATA%\WinGer`. |
| Instaladores descargados | `%LOCALAPPDATA%\WinGer\Descargas`. |
| Historial | Últimas 200 operaciones locales. |

Consultar un hash no sube el archivo. Las subidas desde el centro VirusTotal requieren confirmación porque pueden compartir el contenido con terceros. La clave de vt-cli se entrega en el entorno de su proceso, no en los argumentos ni en el historial.

**Borrar caché** elimina búsquedas e informes reutilizables; conserva ajustes, credenciales, historial e instaladores. Los archivos descargados pueden borrarse cuando no haya operaciones en curso y deberán comprobarse de nuevo antes de instalar.

## Novedades de 0.3.12

- Botones Actualizar destacados con el acento de Windows.
- Orden por resultados: sin detecciones, pendientes (incluye sin consultar), rojos de menor a mayor detecciones y sospechas. Se usa el máximo entre fuentes.
- Orden alternativo por nombre y filtro Solo seleccionadas. Búsqueda, orden y filtro se conservan en caché.

## Novedades de 0.3.11

- Comprobación general de dependencias de paquetes ya instalados, con versiones mínimas y revalidación antes de modificar la instalación.
- Corrige el bloqueo de OLE DB cuando Visual C++ x86 y x64 ya están presentes; aplica a cualquier paquete que declare requisitos compatibles.
- Los errores identifican el requisito que falta o no se pudo comprobar.
- Asistente MSI interactivo para que el usuario pueda aceptar licencias como la de OLE DB, sin aceptar términos automáticamente.

## Novedades de 0.3.10

- Actualización de Java y otros manifiestos con `uninstallPrevious`, según la opción de reemplazo de **Tus actualizaciones**.
- Avisos separados para dependencias adicionales y desinstalación previa.
- Se mantienen las comprobaciones de hash, firma e informe y el bloqueo de dependencias sin gestionar.

## Novedades de 0.3.9

- La consulta web individual y la última de una selección muestran Cerrar y volver a WinGer después de guardar el resultado.
- Los mensajes y controles distinguen entre continuar la cola y cerrar el último informe.
- Al terminar se vuelve a la ventana principal conservando el resultado.

## Novedades de 0.3.8

- Consulta VTAI individual en cada tarjeta.
- Las consultas manuales API y VTAI omiten la caché.
- Tarjetas de altura flexible y barras de botones que se ajustan al ancho disponible.

## Novedades de 0.3.7

- La instancia única se comprueba antes de iniciar WinUI. Las aperturas adicionales muestran la ventana existente y restauran su estado si estaba minimizada.

## Novedades de 0.3.6

- El navegador de VirusTotal recuerda **posición, tamaño y estado maximizado** entre aplicaciones y al reiniciar WinGer, tanto en lecturas como en Mi cuenta.
- Si se desconecta un monitor o cambia el espacio disponible, la ventana se ajusta a una pantalla visible. Minimizar no reemplaza la posición guardada.

## Novedades de 0.3.4

- **Web en verde** cuando el informe tiene motores analizados, cero detecciones y cero sospechas. Sin informe o con error sigue amarillo; detecciones y sospechas siguen rojas. Verde no habilita la instalación ni verifica el archivo real.
- Navegador en una **ventana grande y redimensionable**, con Atrás, Recargar, Mi cuenta y Volver al informe. Podés interactuar con la página y votar manualmente desde tu cuenta.
- **Pasar automáticamente**, entre los dos botones inferiores, comienza marcado. Al desmarcarlo se guarda el resultado y la página permanece abierta; la pausa no vence por tiempo. La preferencia queda guardada. Entrar a Mi cuenta desde una lectura pausa el avance.
- En **Configuración → Iniciar sesión en VirusTotal / Mi cuenta web** ingresás usuario, contraseña y verificaciones en la página oficial. Se comparte el perfil persistente con las lecturas; WinGer no captura la contraseña. La conservación del acceso depende de la vigencia de las cookies de VirusTotal.
- [WebView2 y persistencia del perfil](https://learn.microsoft.com/en-us/windows/apps/develop/ui/controls/webview2).

## Novedades de 0.3.3

- **Consultar API faltantes** actúa solo sobre las seleccionadas sin informe API/vt-cli para su hash actual o con error. Si ya consultaste seis, conserva esas seis y consulta las restantes.
- No renueva los informes existentes, aunque sean antiguos o tengan detecciones; para renovarlos usá **Consultar API**. Al instalar se siguen comprobando vigencia, hash y firma.
- El renglón Web aclara **lectura informativa** cuando tiene cero detecciones y sospechas: desde 0.3.4 se muestra verde cuando hay motores sin detecciones ni sospechas. La lectura web no verifica el instalador.

## Novedades de 0.3.2

- **Leer Web** reconoce «Item not found», muestra **Sin informe** en amarillo y continúa automáticamente.
- **Dejar pendiente y seguir** salta la aplicación actual; **Dejar pendientes todas** evita abrir las lecturas restantes y conserva resultados anteriores.


- Suite ampliada ejecutable sin cursor con `./scripts/Probar.ps1` e informe Markdown.
- Rechazo de estadísticas API incompletas o inválidas, informes con otro hash y cache fechada en el futuro.
- [Cobertura y límites de las pruebas](docs/PRUEBAS.md): las pruebas automáticas no reemplazan la validación visual ni ejecutan instaladores.

## Novedades de 0.3.0

- Tres resultados persistentes por aplicación: **API/vt-cli · VTAI · Web**.
- Conservación de evidencia al buscar actualizaciones o fallar una nueva consulta.
- Icono propio multirresolución para EXE, ventana, bandeja y escritorio.
- README visual con guía de consulta, estados, instalación y Microsoft Store.

Incluye las correcciones de 0.2.1 y la conexión con Microsoft Store de 0.2.2. [Ver versiones publicadas](https://github.com/GermanBartoli/WinGer/releases).

## Desarrollo

Con .NET SDK 10 y herramientas de compilación de Windows:

```powershell
dotnet build src/WinGer/WinGer.csproj -c Release -p:Platform=x64
dotnet run --project tests/WinGer.Pruebas -c Release
./scripts/Publicar.ps1
```

Para generar la release, instalá Inno Setup 6.5 o posterior de la serie 6 en el equipo de compilación. `Publicar.ps1` genera el ZIP versionado junto a la carpeta `App`. Publicá ese ZIP en GitHub Releases.

Cada release debe dejar la última versión local en `C:\Cosas\Proyectos\release\WinGer\App\WinGer.exe`. Es el destino predeterminado de `Publicar.ps1`.

Las pruebas cubren la independencia y persistencia de fuentes, caché, manifiestos, aprobación, parsing de vt-cli y errores HTTP simulados. Para comprobar firmas y la lista real sin instalar ni subir archivos:

```powershell
dotnet run --project tests/WinGer.Pruebas -c Release -- --integracion-winget --integracion-firma
```

Las instalaciones completas y la lectura Web requieren validación manual. El proyecto usa WinUI 3; NotifyIcon de Windows Forms gestiona la bandeja y YamlDotNet interpreta los manifiestos. Los originales del icono se conservan como SVG y PNG sin pérdida; el ICO contiene tamaños de 16 a 256 píxeles.

## Mapa del repositorio

| Ruta | Contenido |
| --- | --- |
| [src/WinGer](src/WinGer) | Ventanas, tarjetas, Microsoft Store y configuración. |
| [src/WinGer.Core](src/WinGer.Core) | Consultas, resultados, caché, procesos y verificaciones. |
| [tests/WinGer.Pruebas](tests/WinGer.Pruebas) | Pruebas sin dependencias adicionales de testing. |
| [src/WinGer/Assets](src/WinGer/Assets) | Icono de la aplicación en ICO, PNG y SVG. |
| [scripts/Publicar.ps1](scripts/Publicar.ps1) | Distribución autónoma para Windows x64. |

## Autoría

Creado y mantenido por **[Germán Bartoli](https://github.com/GermanBartoli)**, con colaboración de **Codex**. Proyecto independiente inspirado en el tipo de experiencia de [UniGetUI](https://github.com/Devolutions/UniGetUI); no incorpora su código ni sus recursos. Sin afiliación con Microsoft ni VirusTotal.

<!-- firma-german-bartoli -->
<p align="center">
  <a href="https://germanbartoli.pages.dev/">
    <img src="docs/autor/german-bartoli.webp" alt="German Bartoli — Developer" width="96" height="96" /><br />
    Hecho por Germán Bartoli · Ver portfolio
  </a>
</p>

## Resultados de reparación y backup (0.5.0)

Reparar PC agrupa análisis, reparación e información. Cada comando conserva su última fecha, duración, código y salida completa. Verde indica un éxito reconocido, amarillo pide revisar el resultado o reiniciar y rojo indica un error. Una salida desconocida no se presenta como un diagnóstico correcto. El resultado aparece al terminar el comando, antes de cerrar la consola. Los resultados anteriores a esta versión no incluyen salida recuperable.

Configuración muestra la carpeta de datos (%LOCALAPPDATA%\WinGer) y permite abrirla. Crear backup guarda configuración, caché e historial en un único JSON; Importar restaura ese archivo tras confirmar el reemplazo. No incluye credenciales de Windows, sesiones web, iconos regenerables ni instaladores. Borrar caché conserva ajustes e historial de reparaciones. Los ajustes continúan guardándose automáticamente.

## Novedades de 0.6.1

- Colores por antigüedad del último análisis terminado: completo verde antes de 15 días, amarillo desde 15 y rojo desde 30; rápido verde antes de 5 días, amarillo desde 5 y rojo desde 7. Sin fecha o fecha futura: gris. Son recordatorios de WinGer, no una evaluación de amenazas ni una recomendación oficial de periodicidad.
- Tarjeta **Microsoft Defender sin conexión**: solicita confirmar que guardaste el trabajo antes de reiniciar. Comprueba BitLocker y bloquea la solicitud si está protegido o no puede consultarlo; no suspende el cifrado. Requiere el entorno de recuperación de Windows. El resultado se consulta después en Seguridad de Windows.
- Si falla la sincronización, se retiran las tarjetas anteriores para no presentar colores desactualizados.

Fuente: [Microsoft Defender sin conexión](https://learn.microsoft.com/en-us/defender-endpoint/microsoft-defender-offline).

## Novedades de 0.6.0

- Nueva sección Protección con estado de Microsoft Defender y sincronización automática.
- Tarjetas de análisis rápido, completo y personalizado; fechas registradas y actualización de definiciones.
- Consulta de amenazas conocidas y acceso a Seguridad de Windows.

## Novedades de 0.5.4

- El análisis de componentes completado correctamente aparece verde aunque Windows recomiende limpieza; la recomendación se conserva como información.
- Ver último resultado permite copiar el informe completo junto a Cerrar y aclara que muestra la última ejecución guardada en WinGer.

## Guías y comunidad

[Guía de uso](GUIA_DE_USO.md) · [Preguntas frecuentes](PREGUNTAS_FRECUENTES.md) · [Cómo colaborar](CONTRIBUTING.md) · [Código de conducta](CODE_OF_CONDUCT.md)
