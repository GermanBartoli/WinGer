using System.Text.Json;

namespace WinGer.Core;

public static class LecturaInformeWeb
{
    // Solo DOM renderizado: no se consultan API internas ni se sortean verificaciones del sitio.
    public const string Script = """
        (() => {
          const roots = [];
          function recorrer(root) {
            roots.push(root);
            for (const e of root.querySelectorAll('*')) if (e.shadowRoot) recorrer(e.shadowRoot);
          }
          recorrer(document);
          const filas = roots.flatMap(r => [...r.querySelectorAll('span.result.file[id^="engine-text-"]')]);
          // Las etiquetas accesibles se traducen. La clase de cada fila conserva la categoría del motor.
          const categorias = filas.map(e => {
            const clases = [...e.classList].filter(c => /^(malicious|suspicious|undetected|harmless|type-unsupported|failure|timeout|confirmed-timeout)$/.test(c));
            if (clases.length) return clases.length === 1 ? clases[0] : null;
            return e.querySelector('[role="img"][aria-label]')?.getAttribute('aria-label');
          });
          const fecha = roots.flatMap(r => [...r.querySelectorAll('.last-analysis-ago, vt-ui-time-ago[data-tooltip-text]')])
            .find(e => e.matches('.last-analysis-ago') || e.previousElementSibling?.textContent.trim() === 'Last Analysis Date')
            ?.getAttribute('data-tooltip-text');
          const texto = roots.map(r => r.textContent).join(' ');
          const hash = location.pathname.match(/^\/gui\/file\/([a-f0-9]{64})\/detection$/)?.[1];
          const noEncontrado = categorias.length === 0 && roots.some(r => [...r.querySelectorAll('*')].some(e => e.children.length === 0 && e.textContent.trim() === "Item not found"));
          return {url: location.href, noEncontrado, hash: hash && texto.includes(hash) ? hash : null, categorias, fecha};
        })()
        """;

    public static bool EsInformeAusente(string json, string hash)
    {
        using var documento = JsonDocument.Parse(json);
        var raiz = documento.RootElement;
        return raiz.ValueKind == JsonValueKind.Object &&
            raiz.TryGetProperty("url", out var url) && url.ValueKind == JsonValueKind.String &&
            url.GetString() == $"https://www.virustotal.com/gui/file/{hash}/detection" &&
            raiz.TryGetProperty("noEncontrado", out var ausente) && ausente.ValueKind == JsonValueKind.True &&
            raiz.TryGetProperty("categorias", out var categorias) && categorias.ValueKind == JsonValueKind.Array && categorias.GetArrayLength() == 0;
    }

    public static InformeVirusTotal? Interpretar(string json, string hash)
    {
        if (json == "null") return null;
        using var documento = JsonDocument.Parse(json);
        var raiz = documento.RootElement;
        if (!raiz.TryGetProperty("url", out var url) || url.GetString() != $"https://www.virustotal.com/gui/file/{hash}/detection" ||
            !raiz.TryGetProperty("hash", out var id) || id.GetString() != hash) return null;
        var categorias = raiz.GetProperty("categorias").EnumerateArray().Select(x =>
            x.GetString()?.Trim().ToLowerInvariant() switch
            {
                "unable to process file type" => "type-unsupported",
                var categoria => categoria
            }).ToArray();
        string[] conocidas = ["malicious", "suspicious", "undetected", "harmless", "type-unsupported", "failure", "timeout", "confirmed-timeout"];
        if (categorias.Length == 0 || categorias.Any(c => c is null || !conocidas.Contains(c))) return null;
        int Contar(string c) => categorias.Count(x => x == c);
        if (Contar("malicious") + Contar("suspicious") + Contar("undetected") + Contar("harmless") == 0) return null;
        DateTimeOffset? fecha = raiz.TryGetProperty("fecha", out var f) && f.ValueKind == JsonValueKind.String &&
            DateTimeOffset.TryParse(f.GetString()?.Replace(" UTC", "+00:00"), out var instante) ? instante : null;
        return new(hash, Contar("malicious"), Contar("suspicious"), Contar("undetected"), Contar("harmless"), fecha, json);
    }
}
