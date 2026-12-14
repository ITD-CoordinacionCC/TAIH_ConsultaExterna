namespace ConsultaExterna.Api.Domain.Constantes;

public static class MensajesError
{
    public const string Requerido = "El campo {0} es obligatorio.";
    public const string LongitudMaxima = "El campo {0} admite como máximo {1} caracteres.";
    public const string LongitudMinima = "El campo {0} debe tener al menos {1} caracteres.";
    public const string CredencialesInvalidas = "Usuario o contraseña incorrectos.";
    public const string TokenRequerido = "Se requiere un token válido.";
    public const string SinPermiso = "No tienes permiso para esta operación.";
    public const string LimiteExcedido = "Se superó el límite de solicitudes. Intenta más tarde.";
    public const string ErrorInesperado = "Ocurrió un error inesperado.";
    public const string Rango = "El campo {0} debe estar entre {1} y {2}.";
    public const string CantidadElementos = "El campo {0} debe tener entre {1} y {2} elementos.";
    public const string HorarioPasado = "La fecha y la hora de inicio ya pasaron.";
    public const string HoraFinNoPosterior = "La hora de fin debe ser posterior a la hora de inicio.";
    public const string DuracionNoDivide = "La duración de cada espacio debe dividir exacto el horario.";
    public const string MedicoNoEncontrado = "El médico no existe.";
    public const string ConsultorioNoEncontrado = "El consultorio no existe.";
    public const string MedicoConTraslape = "El médico ya tiene un horario que se traslapa con el solicitado.";
    public const string ConsultorioConTraslape = "El consultorio ya tiene un horario que se traslapa con el solicitado.";
    public const string CurpInvalida = "La CURP no tiene un formato válido.";
    public const string PacienteNoEncontrado = "Trabajo Social no tiene registrada a una persona con esa CURP.";
    public const string TrabajoSocialNoDisponible = "Trabajo Social no está disponible. Intenta más tarde.";
    public const string PacienteNoRegistrado = "Trabajo Social no tiene registrado al paciente.";
    public const string PacienteSinVigencia = "El paciente no tiene vigencia de derechos.";
    public const string EspacioNoEncontrado = "El espacio no existe.";
    public const string EspacioPasado = "La fecha y la hora del espacio ya pasaron.";
    public const string EspacioOcupado = "El espacio ya está ocupado.";
    public const string CitaNoEncontrada = "La cita no existe.";
    public const string CitaNoAgendada = "La cita no está agendada.";
    public const string CitaNoEsDeHoy = "La cita no es de hoy.";
    public const string FarmaciaNoDisponible = "Farmacia no está disponible. Intenta más tarde.";
    public const string RecetaDuplicada = "La consulta ya tiene receta.";

    /// <summary><c>{0}</c> es el motivo que dio Farmacia.</summary>
    public const string RecetaRechazada = "Farmacia rechazó la receta: {0}";
    public const string ImagenologiaNoDisponible = "Imagenología no está disponible. Intenta más tarde.";
    public const string EstudioNoEncontrado = "El estudio no existe.";
    public const string EstudioRechazado = "Imagenología rechazó la solicitud: {0}";
    public const string DiagnosticoAjeno = "El diagnóstico no pertenece a la consulta.";
    public const string CirugiaRequerida = "Para referir a Quirófano captura los datos de la cirugía.";
    public const string SangreIncompleta = "Si la cirugía requiere sangre, indica el componente y las unidades.";
    public const string QuirofanoNoDisponible = "Quirófano no está disponible. Intenta más tarde.";
    public const string PisoHospitalarioNoDisponible = "Piso Hospitalario no está disponible. Intenta más tarde.";
    public const string UrgenciasNoDisponible = "Urgencias no está disponible. Intenta más tarde.";

    /// <summary><c>{0}</c> es el servicio destino y <c>{1}</c> sus motivos.</summary>
    public const string ReferenciaRechazada = "{0} rechazó la referencia: {1}";
    public const string ValorNoPermitido = "El campo {0} no tiene un valor permitido.";
    public const string DiastolicaNoMenor = "La tensión arterial diastólica debe ser menor que la sistólica.";
    public const string CitaDeOtroMedico = "La cita es de otro médico.";
    public const string CitaNoEnEspera = "La cita no está en espera.";
    public const string CitaConConsulta = "La cita ya tiene una consulta.";
    public const string ConsultaNoEncontrada = "La consulta no existe.";
    public const string ConsultaDeOtroMedico = "La consulta es de otro médico.";
    public const string ConsultaCerrada = "La consulta está cerrada.";
    public const string ConsultaSinCerrar = "La consulta sigue abierta; la hoja de indicaciones está disponible al cerrarla.";
    public const string CodigoCie10NoEncontrado = "El código CIE-10 no existe.";
    public const string DiagnosticoDuplicado = "Ese código ya está registrado en la consulta.";
    public const string PrincipalDuplicado = "La consulta ya tiene un diagnóstico principal.";
    public const string ConsultaNoSubsecuente = "La nota de evolución solo se registra en una consulta subsecuente.";
    public const string NotaEvolucionDuplicada = "La consulta ya tiene nota de evolución.";
    public const string DeteccionSinResultado = "La detección requiere un resultado.";
    public const string PaginaInvalida = "El campo {0} debe ser 1 o mayor.";
    public const string ValorInvalido = "El campo {0} no tiene un valor válido.";
    public const string SinDiagnosticoPrincipal = "La consulta no tiene diagnóstico principal.";
    public const string RangoInvertido = "La fecha desde no puede ser posterior a la fecha hasta.";
    public const string RangoExcedido = "El rango de fechas no puede pasar de 31 días.";
    public const string SeguimientoNoFuturo = "La fecha sugerida de seguimiento debe ser posterior a hoy.";
    public const string PacienteSinExpediente = "Expediente Clínico no tiene expediente del paciente.";
    public const string PacienteFallecido = "Expediente Clínico tiene registrado al paciente como fallecido.";
    public const string ExpedienteNoDisponible = "Expediente Clínico no está disponible. Intenta más tarde.";
    public const string EspecialidadNoEnCatalogo = "La especialidad no está en el catálogo de Consulta Externa.";
    public const string FechaSugeridaPasada = "La fecha sugerida ya pasó.";
    public const string SolicitudCitaDuplicada = "El módulo de origen ya mandó una solicitud con ese folioReferencia.";
    public const string SolicitudCitaNoEncontrada = "La solicitud de cita no existe.";
    public const string SolicitudCitaProgramada = "La solicitud de cita ya tiene una cita.";
    public const string SolicitudCitaNoCorresponde = "La solicitud de cita es de otro paciente o de otra especialidad.";
}
