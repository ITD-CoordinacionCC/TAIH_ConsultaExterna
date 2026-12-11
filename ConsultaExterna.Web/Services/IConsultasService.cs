using ConsultaExterna.Web.Models;

namespace ConsultaExterna.Web.Services;

public interface IConsultasService
{
    Task<ResultadoApi<ConsultaIniciadaModel>> IniciarAsync(IniciarConsultaModel consulta, CancellationToken cancellationToken);

    Task<ResultadoApi<DiagnosticoRegistradoModel>> RegistrarDiagnosticoAsync(
        Guid claveConsulta,
        RegistrarDiagnosticoModel diagnostico,
        CancellationToken cancellationToken);

    Task<ResultadoApi<NotaEvolucionRegistradaModel>> RegistrarNotaEvolucionAsync(
        Guid claveConsulta,
        RegistrarNotaEvolucionModel nota,
        CancellationToken cancellationToken);

    Task<ResultadoApi<AccionPreventivaRegistradaModel>> RegistrarAccionPreventivaAsync(
        Guid claveConsulta,
        RegistrarAccionPreventivaModel accion,
        CancellationToken cancellationToken);

    Task<ResultadoApi<ConsultaCerradaModel>> CerrarAsync(Guid claveConsulta, CerrarConsultaModel cierre, CancellationToken cancellationToken);

    Task<ResultadoApi<RecetaModel>> EmitirRecetaAsync(Guid claveConsulta, EmitirRecetaModel receta, CancellationToken cancellationToken);

    Task<ResultadoApi<SolicitudEstudioModel>> SolicitarEstudioAsync(
        Guid claveConsulta,
        SolicitarEstudioModel estudio,
        CancellationToken cancellationToken);

    Task<ResultadoApi<ReferenciaModel>> ReferirPacienteAsync(
        Guid claveConsulta,
        ReferirPacienteModel referencia,
        CancellationToken cancellationToken);

    Task<ResultadoApi<HojaIndicacionesModel>> ConsultarHojaIndicacionesAsync(Guid claveConsulta, CancellationToken cancellationToken);

    Task<ResultadoApi<List<ConsultaHistorialModel>>> ConsultarHistorialAsync(
        Guid clavePaciente,
        int pagina,
        CancellationToken cancellationToken);
}
