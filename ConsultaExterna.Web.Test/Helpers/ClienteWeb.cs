using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;
using ConsultaExterna.Api.Test.Helpers;

namespace ConsultaExterna.Web.Test.Helpers;

/// <summary>Navega la Web como un navegador: guarda cookies y envía el token antifalsificación.</summary>
public sealed partial class ClienteWeb(HttpClient http)
{
    private const string CampoAntifalsificacion = "__RequestVerificationToken";

    public Task<HttpResponseMessage> GetAsync(string ruta) => http.GetAsync(ruta);

    public async Task<HttpResponseMessage> IniciarSesionAsync(string usuario, string contrasena, string? returnUrl = null)
    {
        var campos = new Dictionary<string, string>
        {
            ["Entrada.Usuario"] = usuario,
            ["Entrada.Contrasena"] = contrasena,
            ["ReturnUrl"] = returnUrl ?? string.Empty,
            [CampoAntifalsificacion] = await ObtenerTokenAntifalsificacionAsync(RutasWeb.IniciarSesion),
        };
        return await PostFormularioAsync(RutasWeb.IniciarSesion, campos);
    }

    /// <summary>Envía el formulario de cierre de sesión con el token de la página indicada.</summary>
    public async Task<HttpResponseMessage> CerrarSesionAsync(string paginaConFormulario)
    {
        var campos = new Dictionary<string, string>
        {
            [CampoAntifalsificacion] = await ObtenerTokenAntifalsificacionAsync(paginaConFormulario),
        };
        return await PostFormularioAsync(RutasWeb.CerrarSesion, campos);
    }

    /// <summary>
    /// Llena el formulario del CU-01 eligiendo médico y consultorio por su nombre en las listas de la
    /// página. Un nombre que no aparece se envía con una clave que no existe.
    /// </summary>
    public async Task<HttpResponseMessage> ProgramarHorarioAsync(SolicitudHorario solicitud)
    {
        using var pagina = await http.GetAsync(RutasWeb.ProgramarHorario);
        var html = await pagina.Content.ReadAsStringAsync();
        var vacia = Guid.Empty.ToString();
        var campos = new Dictionary<string, string>
        {
            ["Entrada.ClaveMedico"] = Opciones(html, "Entrada_ClaveMedico").GetValueOrDefault(solicitud.Medico, vacia),
            ["Entrada.ClaveConsultorio"] = Opciones(html, "Entrada_ClaveConsultorio").GetValueOrDefault(solicitud.Consultorio, vacia),
            ["Entrada.Fecha"] = solicitud.Fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["Entrada.HoraInicio"] = solicitud.HoraInicio,
            ["Entrada.HoraFin"] = solicitud.HoraFin,
            ["Entrada.DuracionMinutos"] = solicitud.DuracionMinutos.ToString(CultureInfo.InvariantCulture),
            [CampoAntifalsificacion] = TokenAntifalsificacion().Match(html).Groups[1].Value,
        };
        return await PostFormularioAsync(RutasWeb.ProgramarHorario, campos);
    }

    /// <summary>
    /// Llena el formulario del CU-02 eligiendo especialidad y médico por su nombre en las listas de
    /// la página, y lo envía por GET como el navegador.
    /// </summary>
    public async Task<HttpResponseMessage> ConsultarDisponibilidadAsync(ConsultaDisponibilidad consulta)
    {
        using var pagina = await http.GetAsync(RutasWeb.ConsultarDisponibilidad);
        var html = await pagina.Content.ReadAsStringAsync();
        var especialidades = Claves(Opciones(html, "ClaveEspecialidad"));
        var medicos = Claves(Opciones(html, "ClaveMedico"));
        return await http.GetAsync(consulta.Ruta(RutasWeb.ConsultarDisponibilidad, especialidades, medicos));
    }

    /// <summary>CU-04: busca y envía el formulario con el espacio indicado (vacío si es nulo) y el motivo.</summary>
    public Task<HttpResponseMessage> AgendarCitaAsync(SolicitudAgenda solicitud, Guid? claveEspacio) =>
        BuscarYEnviarAsync(RutasWeb.AgendarCita, solicitud, new()
        {
            ["Entrada.ClaveEspacio"] = claveEspacio?.ToString() ?? string.Empty,
            ["Entrada.Motivo"] = solicitud.MotivoCompleto,
        });

    /// <summary>CU-05: busca y envía el formulario con la cita y el nuevo espacio indicados (vacíos si son nulos).</summary>
    public Task<HttpResponseMessage> ReprogramarCitaAsync(SolicitudAgenda solicitud, Guid? claveCita, Guid? claveEspacio) =>
        BuscarYEnviarAsync(RutasWeb.ReprogramarCita, solicitud, new()
        {
            ["Entrada.ClaveCita"] = claveCita?.ToString() ?? string.Empty,
            ["Entrada.ClaveEspacio"] = claveEspacio?.ToString() ?? string.Empty,
        });

    /// <summary>
    /// CU-07: busca al paciente por su CURP y envía el formulario con la cita indicada (vacía si es
    /// nula). Sin CURP solo abre la página, sin buscar.
    /// </summary>
    public async Task<HttpResponseMessage> RegistrarLlegadaAsync(string? curp, Guid? claveCita)
    {
        var busqueda = await http.GetAsync(
            curp is null ? RutasWeb.RegistrarLlegada : QueryHelpers.AddQueryString(RutasWeb.RegistrarLlegada, "Curp", curp));
        return await EnviarFormularioAsync(RutasWeb.RegistrarLlegada, busqueda, "Curp", new()
        {
            ["Entrada.ClaveCita"] = claveCita?.ToString() ?? string.Empty,
        });
    }

    /// <summary>CU-06: busca al paciente en la página de cancelación y envía la cita con su motivo.</summary>
    public async Task<HttpResponseMessage> CancelarCitaAsync(string? curp, Guid? claveCita, string motivo)
    {
        var busqueda = await http.GetAsync(
            curp is null ? RutasWeb.CancelarCita : QueryHelpers.AddQueryString(RutasWeb.CancelarCita, "Curp", curp));
        return await EnviarFormularioAsync(RutasWeb.CancelarCita, busqueda, "Curp", new()
        {
            ["Entrada.ClaveCita"] = claveCita?.ToString() ?? string.Empty,
            ["Entrada.Motivo"] = motivo,
        });
    }

    /// <summary>
    /// REC-003: elige la solicitud en la página de las solicitudes de otros módulos, busca los espacios en
    /// la fecha (sin fecha, la sugerida) y envía el formulario con los campos ocultos que renderiza más los
    /// elegidos. Si no hay espacios, la página no ofrece el formulario y regresa la búsqueda.
    /// </summary>
    public async Task<HttpResponseMessage> AgendarSolicitudAsync(Guid claveSolicitud, string fecha, Dictionary<string, string> elegidos)
    {
        var busqueda = await http.GetAsync(QueryHelpers.AddQueryString(RutasWeb.SolicitudesCita, new Dictionary<string, string?>
        {
            ["Clave"] = claveSolicitud.ToString(),
            ["Fecha"] = fecha.Length == 0 ? null : fecha,
        }));

        // Solo el formulario de la cita lleva la fecha en un campo oculto.
        return await EnviarFormularioAsync(RutasWeb.SolicitudesCita, busqueda, "Fecha", elegidos);
    }

    /// <summary>
    /// CU-09: abre la página de la cita y envía su formulario, con la cita y el token que renderiza,
    /// más los campos indicados. Si la API la acepta, sigue la redirección a la agenda.
    /// </summary>
    public Task<(HttpResponseMessage Pagina, HttpResponseMessage Respuesta)> IniciarConsultaAsync(
        Guid claveCita,
        Dictionary<string, string> campos) =>
        EnviarYSeguirAsync(RutasWeb.IniciarConsulta, "ClaveCita", claveCita, campos);

    /// <summary>CU-11: como <see cref="IniciarConsultaAsync"/>, con la página de la nota de evolución de la consulta.</summary>
    public Task<(HttpResponseMessage Pagina, HttpResponseMessage Respuesta)> RegistrarNotaEvolucionAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarYSeguirAsync(RutasWeb.NotaEvolucion, "ClaveConsulta", claveConsulta, campos);

    /// <summary>CU-19: como <see cref="IniciarConsultaAsync"/>, con la página del cierre de la consulta.</summary>
    public Task<(HttpResponseMessage Pagina, HttpResponseMessage Respuesta)> CerrarConsultaAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarYSeguirAsync(RutasWeb.CerrarConsulta, "ClaveConsulta", claveConsulta, campos);

    /// <summary>CU-17: como <see cref="IniciarConsultaAsync"/>, con la página de la receta de la consulta.</summary>
    public Task<(HttpResponseMessage Pagina, HttpResponseMessage Respuesta)> EmitirRecetaAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarYSeguirAsync(RutasWeb.EmitirReceta, "ClaveConsulta", claveConsulta, campos);

    /// <summary>
    /// Abre la página del recurso indicado, envía su formulario con la clave y el token que renderiza
    /// más los campos indicados y, si la página redirige, sigue la redirección.
    /// </summary>
    private async Task<(HttpResponseMessage Pagina, HttpResponseMessage Respuesta)> EnviarYSeguirAsync(
        string ruta,
        string campoClave,
        Guid clave,
        Dictionary<string, string> campos)
    {
        var pagina = await http.GetAsync(QueryHelpers.AddQueryString(ruta, campoClave, clave.ToString()));
        var html = await pagina.Content.ReadAsStringAsync();
        var formulario = new Dictionary<string, string>(campos)
        {
            [campoClave] = clave.ToString(),
            [CampoAntifalsificacion] = TokenAntifalsificacion().Match(html).Groups[1].Value,
        };
        var respuesta = await PostFormularioAsync(ruta, formulario);
        if (respuesta.StatusCode != HttpStatusCode.Redirect)
        {
            return (pagina, respuesta);
        }

        var destino = respuesta.Headers.Location!;
        respuesta.Dispose();
        return (pagina, await http.GetAsync(destino));
    }

    /// <summary>CU-10: envía el formulario de la página del diagnóstico (ver <see cref="EnviarEnConsultaAsync"/>).</summary>
    public Task<(string Pagina, HttpResponseMessage Respuesta)> RegistrarDiagnosticoAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarEnConsultaAsync(RutasWeb.RegistrarDiagnostico, claveConsulta, campos);

    /// <summary>CU-12: como <see cref="RegistrarDiagnosticoAsync"/>, con la página de las acciones preventivas.</summary>
    public Task<(string Pagina, HttpResponseMessage Respuesta)> RegistrarAccionPreventivaAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarEnConsultaAsync(RutasWeb.AccionPreventiva, claveConsulta, campos);

    /// <summary>CU-14: como <see cref="RegistrarDiagnosticoAsync"/>, con la página de la solicitud de estudio.</summary>
    public Task<(string Pagina, HttpResponseMessage Respuesta)> SolicitarEstudioAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarEnConsultaAsync(RutasWeb.SolicitarEstudio, claveConsulta, campos);

    public Task<(string Pagina, HttpResponseMessage Respuesta)> ReferirPacienteAsync(
        Guid claveConsulta,
        Dictionary<string, string> campos) =>
        EnviarEnConsultaAsync(RutasWeb.ReferirPaciente, claveConsulta, campos);

    /// <summary>
    /// Abre la página de la consulta y envía su formulario, con la consulta y el token que renderiza,
    /// más los campos indicados. Regresa el HTML de la página abierta y la respuesta del envío.
    /// </summary>
    private async Task<(string Pagina, HttpResponseMessage Respuesta)> EnviarEnConsultaAsync(
        string ruta,
        Guid claveConsulta,
        Dictionary<string, string> campos)
    {
        using var pagina = await http.GetAsync(QueryHelpers.AddQueryString(ruta, "ClaveConsulta", claveConsulta.ToString()));
        var html = await pagina.Content.ReadAsStringAsync();
        var formulario = new Dictionary<string, string>(campos)
        {
            ["ClaveConsulta"] = claveConsulta.ToString(),
            [CampoAntifalsificacion] = TokenAntifalsificacion().Match(html).Groups[1].Value,
        };
        return (html, await PostFormularioAsync(ruta, formulario));
    }

    /// <summary>Texto de cada celda de cada fila de la tabla, separadas por " · ", y las filas por "; ".</summary>
    public static string Filas(string html) => string.Join("; ", Fila().Matches(html)
        .Select(fila => string.Join(" · ", Celda().Matches(fila.Groups[1].Value)
            .Select(celda => WebUtility.HtmlDecode(Espacios().Replace(Etiqueta().Replace(celda.Groups[1].Value, string.Empty), " ").Trim())))));

    /// <summary>Datos de la ficha de la página: el texto de cada <c>dd</c>, separados por " · ".</summary>
    public static string Datos(string html) => string.Join(" · ", Dato().Matches(html)
        .Select(dato => WebUtility.HtmlDecode(Espacios().Replace(Etiqueta().Replace(dato.Groups[1].Value, " "), " ").Trim())));

    /// <summary>Texto de las opciones con valor de la lista con ese id, separadas por "; ".</summary>
    public static string TextoOpciones(string html, string id) => string.Join("; ", Opcion().Matches(Lista(id).Match(html).Groups[1].Value)
        .Where(opcion => opcion.Groups[1].Value.Length > 0)
        .Select(opcion => WebUtility.HtmlDecode(opcion.Groups[2].Value)));

    /// <summary>Mensajes de validación, de estado y del resumen de errores que muestra la página.</summary>
    public static string Mensajes(string html) =>
        string.Join(" ", Mensaje().Matches(html).Select(mensaje => WebUtility.HtmlDecode(mensaje.Groups[1].Value)));

    public Task<HttpResponseMessage> PostFormularioAsync(string ruta, Dictionary<string, string> campos) =>
        http.PostAsync(ruta, new FormUrlEncodedContent(campos));

    /// <summary>Busca al paciente y los espacios libres en una página de citas y envía su formulario.</summary>
    private async Task<HttpResponseMessage> BuscarYEnviarAsync(
        string ruta,
        SolicitudAgenda solicitud,
        Dictionary<string, string> elegidos)
    {
        using var pagina = await http.GetAsync(ruta);
        var filtro = solicitud.Filtro(Opciones(await pagina.Content.ReadAsStringAsync(), "Filtro_ClaveEspecialidad"));
        var busqueda = await http.GetAsync(QueryHelpers.AddQueryString(ruta, filtro!));
        return await EnviarFormularioAsync(ruta, busqueda, "Filtro.Curp", elegidos);
    }

    /// <summary>
    /// Envía el formulario de la página de búsqueda con los campos ocultos que renderiza (la búsqueda
    /// y el token) más los elegidos. Si la página no ofrece el formulario, el que lleva la búsqueda
    /// en el campo oculto indicado, regresa la búsqueda.
    /// </summary>
    private async Task<HttpResponseMessage> EnviarFormularioAsync(
        string ruta,
        HttpResponseMessage busqueda,
        string campoBusqueda,
        Dictionary<string, string> elegidos)
    {
        var campos = new Dictionary<string, string>();
        foreach (var oculto in CampoOculto().Matches(await busqueda.Content.ReadAsStringAsync()).Select(campo => campo.Value))
        {
            // El token aparece en cada formulario de la página; todos sirven.
            campos[Atributo(oculto, "name")] = WebUtility.HtmlDecode(Atributo(oculto, "value"));
        }

        // Solo el formulario de la cita lleva la búsqueda en campos ocultos.
        if (!campos.ContainsKey(campoBusqueda))
        {
            return busqueda;
        }

        busqueda.Dispose();
        foreach (var (campo, valor) in elegidos)
        {
            campos[campo] = valor;
        }

        return await PostFormularioAsync(ruta, campos);
    }

    private async Task<string> ObtenerTokenAntifalsificacionAsync(string ruta)
    {
        using var respuesta = await http.GetAsync(ruta);
        var html = await respuesta.Content.ReadAsStringAsync();
        return TokenAntifalsificacion().Match(html).Groups[1].Value;
    }

    /// <summary>Opciones de una lista: el nombre visible, sin la especialidad, y su valor.</summary>
    private static Dictionary<string, string> Opciones(string html, string id) =>
        Opcion().Matches(Lista(id).Match(html).Groups[1].Value)
            .Where(opcion => opcion.Groups[1].Value.Length > 0)
            .ToDictionary(
                opcion => WebUtility.HtmlDecode(opcion.Groups[2].Value).Split(" · ")[0],
                opcion => opcion.Groups[1].Value);

    private static Dictionary<string, Guid> Claves(Dictionary<string, string> opciones) =>
        opciones.ToDictionary(opcion => opcion.Key, opcion => Guid.Parse(opcion.Value));

    private static Regex Lista(string id) => new($"<select[^>]*id=\"{id}\"[^>]*>(.*?)</select>", RegexOptions.Singleline);

    [GeneratedRegex("name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"")]
    private static partial Regex TokenAntifalsificacion();

    [GeneratedRegex("<option value=\"([^\"]*)\">([^<]*)</option>")]
    private static partial Regex Opcion();

    [GeneratedRegex("<tr>\\s*(<td>.*?)</tr>", RegexOptions.Singleline)]
    private static partial Regex Fila();

    private static string Atributo(string etiqueta, string nombre) =>
        new Regex($" {nombre}=\"([^\"]*)\"").Match(etiqueta).Groups[1].Value;

    [GeneratedRegex("<input [^>]*type=\"hidden\"[^>]*>")]
    private static partial Regex CampoOculto();

    [GeneratedRegex("<td>(.*?)</td>", RegexOptions.Singleline)]
    private static partial Regex Celda();

    [GeneratedRegex("(?:(?:field-validation-error\"|role=\"status\")[^>]*>|<li>)([^<]+)<")]
    private static partial Regex Mensaje();

    [GeneratedRegex("<dd[^>]*>(.*?)</dd>", RegexOptions.Singleline)]
    private static partial Regex Dato();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex Etiqueta();

    [GeneratedRegex("\\s+")]
    private static partial Regex Espacios();
}
