using ConsultaExterna.Api.Domain.Constantes;
using Npgsql;

namespace ConsultaExterna.Api.Test.BaseDatos;

/// <summary>Un usuario por escenario, para que el orden de ejecución no importe.</summary>
public static class UsuariosPrueba
{
    public const string Contrasena = "Contrasena.Pruebas.2026";
    public const string ContrasenaIncorrecta = "contrasena-incorrecta";
    public const string NoExiste = "usuario.inexistente";

    public const string MedicoToken = "medico.token";
    public const string ServicioToken = "servicio.token";
    public const string RecepcionIncorrecta = "recepcion.incorrecta";
    public const string JefeLimite = "jefe.limite";
    public const string MedicoSinBaseDatos = "medico.sin.base";

    public const string JefeHorarios = "jefe.horarios";
    public const string MedicoHorarios = "medico.horarios";
    public const string JefeSocket = "jefe.socket";
    public const string RecepcionSocket = "recepcion.socket";
    public const string JefeRollback = "jefe.rollback";
    public const string RecepcionCatalogos = "recepcion.catalogos";
    public const string ServicioCatalogos = "servicio.catalogos";
    public const string RecepcionDisponibilidad = "recepcion.disponibilidad";
    public const string MedicoDisponibilidad = "medico.disponibilidad";
    public const string RecepcionPacientes = "recepcion.pacientes";
    public const string MedicoPacientes = "medico.pacientes";
    public const string RecepcionTokenRechazadoTrabajoSocial = "recepcion.token.rechazado.ts";
    public const string RecepcionCitas = "recepcion.citas";
    public const string MedicoSinPermisoCitas = "medico.sin.permiso.citas";
    public const string RecepcionRollbackCita = "recepcion.rollback.cita";
    public const string RecepcionSocketCita = "recepcion.socket.cita";
    public const string RecepcionReprogramar = "recepcion.reprogramar";
    public const string RecepcionRollbackReprogramar = "recepcion.rollback.reprogramar";
    public const string RecepcionSocketReprogramar = "recepcion.socket.reprogramar";
    public const string RecepcionLlegada = "recepcion.llegada";
    public const string MedicoAgendaDia = "medico.agenda.dia";
    public const string RecepcionAgenda = "recepcion.agenda";
    public const string MedicoMedicamentos = "medico.medicamentos";
    public const string MedicoConsultas = "medico.consultas";
    public const string RecepcionConsultas = "recepcion.consultas";
    public const string RecepcionWebConsultas = "recepcion.web.consultas";
    public const string MedicoDiagnosticos = "medico.diagnosticos";
    public const string RecepcionDiagnosticos = "recepcion.diagnosticos";
    public const string RecepcionWebDiagnosticos = "recepcion.web.diagnosticos";
    public const string MedicoNotas = "medico.notas";
    public const string RecepcionNotas = "recepcion.notas";
    public const string RecepcionWebNotas = "recepcion.web.notas";
    public const string MedicoPreventivas = "medico.preventivas";
    public const string RecepcionPreventivas = "recepcion.preventivas";
    public const string RecepcionWebPreventivas = "recepcion.web.preventivas";
    public const string MedicoHistorial = "medico.historial";
    public const string RecepcionHistorial = "recepcion.historial";
    public const string RecepcionWebHistorial = "recepcion.web.historial";
    public const string MedicoCancelaciones = "medico.cancelaciones";
    public const string RecepcionCancelar = "recepcion.cancelar";
    public const string RecepcionRollbackCancelar = "recepcion.rollback.cancelar";
    public const string RecepcionSocketCancelar = "recepcion.socket.cancelar";
    public const string RecepcionWebCancelar = "recepcion.web.cancelar";
    public const string JefeWebCancelar = "jefe.web.cancelar";
    public const string MedicoCierre = "medico.cierre";
    public const string RecepcionCierre = "recepcion.cierre";
    public const string RecepcionWebCierre = "recepcion.web.cierre";
    public const string MedicoHoja = "medico.hoja";
    public const string RecepcionHoja = "recepcion.hoja";
    public const string RecepcionWebHoja = "recepcion.web.hoja";
    public const string JefeIndicadores = "jefe.indicadores";
    public const string JefeWebIndicadores = "jefe.web.indicadores";
    public const string RecepcionIndicadores = "recepcion.indicadores";
    public const string RecepcionWebIndicadores = "recepcion.web.indicadores";
    public const string MedicoIndicadoresPediatria = "medico.indicadores.pediatria";
    public const string MedicoIndicadoresTrauma = "medico.indicadores.trauma";
    public const string MedicoReceta = "medico.receta";
    public const string RecepcionReceta = "recepcion.receta";
    public const string RecepcionWebReceta = "recepcion.web.receta";
    public const string MedicoEstudio = "medico.estudio";
    public const string RecepcionEstudio = "recepcion.estudio";
    public const string RecepcionWebEstudio = "recepcion.web.estudio";
    public const string MedicoReferencia = "medico.referencia";
    public const string RecepcionReferencia = "recepcion.referencia";
    public const string RecepcionWebReferencia = "recepcion.web.referencia";
    public const string ServicioCitasPaciente = "servicio.citas.paciente";
    public const string MedicoProcedimientos = "medico.procedimientos";
    public const string RecepcionProcedimientos = "recepcion.procedimientos";
    public const string RecepcionCitasPaciente = "recepcion.citas.paciente";
    public const string RecepcionMedicamentos = "recepcion.medicamentos";

    public const string RecepcionWeb = "recepcion.web";
    public const string MedicoWebIncorrecta = "medico.web.incorrecta";
    public const string JefeWebCerrarSesion = "jefe.web.cerrar";
    public const string JefeWebHorarios = "jefe.web.horarios";
    public const string RecepcionWebHorarios = "recepcion.web.horarios";
    public const string RecepcionWebDisponibilidad = "recepcion.web.disponibilidad";
    public const string JefeWebDisponibilidad = "jefe.web.disponibilidad";
    public const string RecepcionWebSocket = "recepcion.web.socket";
    public const string JefeWebSocket = "jefe.web.socket";
    public const string RecepcionWebPacientes = "recepcion.web.pacientes";
    public const string JefeWebPacientes = "jefe.web.pacientes";
    public const string RecepcionWebCitas = "recepcion.web.citas";
    public const string JefeWebCitas = "jefe.web.citas";
    public const string RecepcionWebReprogramar = "recepcion.web.reprogramar";
    public const string JefeWebReprogramar = "jefe.web.reprogramar";
    public const string RecepcionWebLlegada = "recepcion.web.llegada";
    public const string JefeWebLlegada = "jefe.web.llegada";
    public const string RecepcionWebAgenda = "recepcion.web.agenda";
    public const string MedicoWebMedicamentos = "medico.web.medicamentos";
    public const string RecepcionWebMedicamentos = "recepcion.web.medicamentos";
    public const string ServicioSolicitudes = "servicio.solicitudes";
    public const string RecepcionSolicitudes = "recepcion.solicitudes";
    public const string RecepcionRollbackSolicitud = "recepcion.rollback.solicitud";
    public const string RecepcionWebSolicitudes = "recepcion.web.solicitudes";
    public const string JefeWebSolicitudes = "jefe.web.solicitudes";
    public const string MedicoSolicitudes = "medico.solicitudes";

    public const string NombreMedicoToken = "Laura Méndez Ruiz";
    public const string NombreServicioToken = "Farmacia";
    public const string NombreRecepcionWeb = "Rosa Torres Gil";

    /// <summary>Médicos del catálogo: programan horarios en las pruebas.</summary>
    public const string MedicoAgenda = "Elena Campos Ruiz";
    public const string MedicoOcupado = "Raúl Ortiz Vega";
    public const string MedicoConsultorioOcupado = "Sofía Lara Paz";
    public const string MedicoSocket = "Hugo Pardo Sosa";
    public const string MedicoRollback = "Inés Vidal Ríos";
    public const string MedicoWeb = "Marta Solís Gil";
    public const string MedicoTraumaManana = "Pablo Ríos Luna";
    public const string MedicoTraumaTarde = "Nora Gil Ochoa";
    public const string MedicoWebSocket = "Lucía Mora Díaz";
    public const string MedicoCitas = "Diego Salas Rey";
    public const string MedicoReprogramacion = "Elena Vargas Ruiz";
    public const string MedicoLlegada = "Ramiro Lugo Paz";
    public const string MedicaAgendaDia = "Sara Núñez Ortiz";
    public const string MedicoConsulta = "Mario Robles Vega";
    public const string MedicoDiagnostico = "Ulises Zamora Gil";
    public const string MedicaNotas = "Yara Fuentes Lara";
    public const string MedicaPreventivas = "Zoe Andrade Cruz";
    public const string MedicoDelHistorial = "Ramón Beltrán Solís";
    public const string MedicoDeCancelaciones = "Sergio Treviño Ugalde";
    public const string MedicoDelCierre = "Gerardo Luna Ibarra";
    public const string MedicaDeLaHoja = "Irene Ocampo Pineda";
    public const string MedicaIndicadoresPediatria = "Inés Robles Tapia";
    public const string MedicoIndicadoresTraumaNombre = "Jorge Salas Ugalde";
    public const string MedicoDeLaReceta = "Hugo Prieto Salas";
    public const string CedulaMedicoReceta = "1000022";
    public const string MedicoDelEstudio = "Iván Quintero Rojas";
    public const string CedulaMedicoEstudio = "1000025";
    public const string MedicoDeLaReferencia = "Julián Reyes Soto";
    public const string CedulaMedicoReferencia = "1000026";
    public const string MedicoDeLasSolicitudes = "Rafael Ochoa Bravo";

    private static readonly List<(string Usuario, string Rol, string Nombre)> Usuarios =
    [
        (MedicoToken, Roles.Medico, NombreMedicoToken),
        (ServicioToken, Roles.Servicio, NombreServicioToken),
        (RecepcionIncorrecta, Roles.Recepcion, "Carmen Díaz Luna"),
        (JefeLimite, Roles.JefeServicio, "Jorge Salas Peña"),
        (JefeHorarios, Roles.JefeServicio, "Patricia Núñez Oro"),
        (MedicoHorarios, Roles.Medico, "Diego Fuentes Paz"),
        (JefeSocket, Roles.JefeServicio, "Andrés Mora Leal"),
        (RecepcionSocket, Roles.Recepcion, "Lucía Reyes Soto"),
        (JefeRollback, Roles.JefeServicio, "Óscar Medina Gil"),
        (RecepcionCatalogos, Roles.Recepcion, "Beatriz Luna Paz"),
        (ServicioCatalogos, Roles.Servicio, "Imagenología"),
        (RecepcionWeb, Roles.Recepcion, NombreRecepcionWeb),
        (MedicoWebIncorrecta, Roles.Medico, "Ana Ríos Cano"),
        (JefeWebCerrarSesion, Roles.JefeServicio, "Luis Vega Mora"),
        (JefeWebHorarios, Roles.JefeServicio, "Teresa Ibarra Sol"),
        (RecepcionWebHorarios, Roles.Recepcion, "Mario Cruz Lima"),
        (RecepcionDisponibilidad, Roles.Recepcion, "Elsa Rangel Paz"),
        (MedicoDisponibilidad, Roles.Medico, "Iván Soto Leal"),
        (RecepcionPacientes, Roles.Recepcion, "Rosa Medina Paz"),
        (MedicoPacientes, Roles.Medico, "Óscar Luna Vela"),
        (RecepcionTokenRechazadoTrabajoSocial, Roles.Recepcion, "Irene Campos Vera"),
        (RecepcionCitas, Roles.Recepcion, "Paula Ríos Mena"),
        (MedicoSinPermisoCitas, Roles.Medico, "Julio Vera Sáenz"),
        (RecepcionRollbackCita, Roles.Recepcion, "Marcos Gil Torres"),
        (RecepcionSocketCita, Roles.Recepcion, "Noemí Cruz Peña"),
        (RecepcionReprogramar, Roles.Recepcion, "Sonia Paredes Lugo"),
        (RecepcionRollbackReprogramar, Roles.Recepcion, "Rubén Ochoa Mena"),
        (RecepcionSocketReprogramar, Roles.Recepcion, "Clara Ibáñez Soto"),
        (RecepcionWebDisponibilidad, Roles.Recepcion, "Gloria Peña Ruiz"),
        (JefeWebDisponibilidad, Roles.JefeServicio, "Ramón Ayala Gil"),
        (RecepcionWebSocket, Roles.Recepcion, "Clara Ortiz Mena"),
        (JefeWebSocket, Roles.JefeServicio, "Emilio Ruiz Soto"),
        (RecepcionWebPacientes, Roles.Recepcion, "Sofía Navarro Gil"),
        (JefeWebPacientes, Roles.JefeServicio, "Arturo Bravo Lara"),
        (RecepcionWebCitas, Roles.Recepcion, "Lidia Mora Salas"),
        (JefeWebCitas, Roles.JefeServicio, "Tomás Ibarra Luna"),
        (RecepcionWebReprogramar, Roles.Recepcion, "Inés Duarte Rojas"),
        (JefeWebReprogramar, Roles.JefeServicio, "Hernán Solís Vega"),
        ("medico.agenda", Roles.Medico, MedicoAgenda),
        ("medico.ocupado", Roles.Medico, MedicoOcupado),
        ("medico.consultorio.ocupado", Roles.Medico, MedicoConsultorioOcupado),
        ("medico.socket", Roles.Medico, MedicoSocket),
        ("medico.rollback", Roles.Medico, MedicoRollback),
        ("medico.web", Roles.Medico, MedicoWeb),
        ("medico.trauma.manana", Roles.Medico, MedicoTraumaManana),
        ("medico.trauma.tarde", Roles.Medico, MedicoTraumaTarde),
        ("medico.web.socket", Roles.Medico, MedicoWebSocket),
        ("medico.agenda.citas", Roles.Medico, MedicoCitas),
        ("medico.agenda.reprogramar", Roles.Medico, MedicoReprogramacion),
        ("medico.agenda.llegada", Roles.Medico, MedicoLlegada),
        (RecepcionLlegada, Roles.Recepcion, "Alma Rosas Vidal"),
        (RecepcionWebLlegada, Roles.Recepcion, "Berta Lozano Gil"),
        (JefeWebLlegada, Roles.JefeServicio, "Ciro Méndez Paz"),
        (MedicoAgendaDia, Roles.Medico, MedicaAgendaDia),
        (RecepcionAgenda, Roles.Recepcion, "Delia Ortega Luna"),
        (RecepcionWebAgenda, Roles.Recepcion, "Emma Salinas Rey"),
        (MedicoMedicamentos, Roles.Medico, "Iván Soto Mena"),
        (MedicoConsultas, Roles.Medico, MedicoConsulta),
        (RecepcionConsultas, Roles.Recepcion, "Irma Duarte Paz"),
        (RecepcionWebConsultas, Roles.Recepcion, "Jorge Nava Luna"),
        (MedicoDiagnosticos, Roles.Medico, MedicoDiagnostico),
        (RecepcionDiagnosticos, Roles.Recepcion, "Karla Ochoa Ríos"),
        (RecepcionWebDiagnosticos, Roles.Recepcion, "Luis Peña Soto"),
        (MedicoNotas, Roles.Medico, MedicaNotas),
        (RecepcionNotas, Roles.Recepcion, "Mónica Quiroz Paz"),
        (RecepcionWebNotas, Roles.Recepcion, "Nicolás Rubio Gil"),
        (MedicoPreventivas, Roles.Medico, MedicaPreventivas),
        (RecepcionPreventivas, Roles.Recepcion, "Octavio Sáenz Rivas"),
        (RecepcionWebPreventivas, Roles.Recepcion, "Paula Tapia Ochoa"),
        (MedicoHistorial, Roles.Medico, MedicoDelHistorial),
        (RecepcionHistorial, Roles.Recepcion, "Quetzal Uribe Leal"),
        (RecepcionWebHistorial, Roles.Recepcion, "Rocío Valdez Mena"),
        (MedicoCancelaciones, Roles.Medico, MedicoDeCancelaciones),
        (RecepcionCancelar, Roles.Recepcion, "Tania Urías Vela"),
        (RecepcionRollbackCancelar, Roles.Recepcion, "Ulises Varela Wong"),
        (RecepcionSocketCancelar, Roles.Recepcion, "Vanesa Yáñez Zúñiga"),
        (RecepcionWebCancelar, Roles.Recepcion, "Walter Zamudio Arce"),
        (JefeWebCancelar, Roles.JefeServicio, "Ximena Abad Bernal"),
        (MedicoCierre, Roles.Medico, MedicoDelCierre),
        (RecepcionCierre, Roles.Recepcion, "Yolanda Bravo Cano"),
        (RecepcionWebCierre, Roles.Recepcion, "Zacarías Cuevas Dávila"),
        (MedicoHoja, Roles.Medico, MedicaDeLaHoja),
        (RecepcionHoja, Roles.Recepcion, "Abril Cortés Duarte"),
        (RecepcionWebHoja, Roles.Recepcion, "Bruno Delgado Esquivel"),
        (JefeIndicadores, Roles.JefeServicio, "Elena Gaxiola Haro"),
        (JefeWebIndicadores, Roles.JefeServicio, "Fabián Ibarra Jáuregui"),
        (RecepcionIndicadores, Roles.Recepcion, "Gisela Lerma Montes"),
        (RecepcionWebIndicadores, Roles.Recepcion, "Hilda Nava Orozco"),
        (MedicoIndicadoresPediatria, Roles.Medico, MedicaIndicadoresPediatria),
        (MedicoIndicadoresTrauma, Roles.Medico, MedicoIndicadoresTraumaNombre),
        (MedicoReceta, Roles.Medico, MedicoDeLaReceta),
        (RecepcionReceta, Roles.Recepcion, "Carmen Esparza Fierro"),
        (RecepcionWebReceta, Roles.Recepcion, "Daniel Fuentes Galindo"),
        (MedicoEstudio, Roles.Medico, MedicoDelEstudio),
        (RecepcionEstudio, Roles.Recepcion, "Ernesto Gálvez Hinojosa"),
        (RecepcionWebEstudio, Roles.Recepcion, "Fernanda Hurtado Ibarra"),
        (MedicoReferencia, Roles.Medico, MedicoDeLaReferencia),
        (RecepcionReferencia, Roles.Recepcion, "Gerardo Ibáñez Juárez"),
        (RecepcionWebReferencia, Roles.Recepcion, "Helena Jiménez Kuri"),
        (ServicioCitasPaciente, Roles.Servicio, "Trabajo Social"),
        (MedicoProcedimientos, Roles.Medico, "Lorena Castro Vidal"),
        (RecepcionProcedimientos, Roles.Recepcion, "Mónica Treviño Sáenz"),
        (RecepcionCitasPaciente, Roles.Recepcion, "Irma Lozano Peña"),
        (RecepcionMedicamentos, Roles.Recepcion, "Fátima Lugo Ríos"),
        (MedicoWebMedicamentos, Roles.Medico, "Gael Ponce Vidal"),
        (RecepcionWebMedicamentos, Roles.Recepcion, "Hilda Cano Ruiz"),
        (ServicioSolicitudes, Roles.Servicio, "Piso Hospitalario"),
        (RecepcionSolicitudes, Roles.Recepcion, "Itzel Mora Cárdenas"),
        (RecepcionRollbackSolicitud, Roles.Recepcion, "Joel Nájera Ponce"),
        (RecepcionWebSolicitudes, Roles.Recepcion, "Karen Ochoa Rentería"),
        (JefeWebSolicitudes, Roles.JefeServicio, "Leonel Pérez Quiroga"),
        (MedicoSolicitudes, Roles.Medico, MedicoDeLasSolicitudes),
    ];

    private static readonly List<(string Usuario, string Cedula, string Especialidad)> Medicos =
    [
        ("medico.agenda", "1000001", "Medicina General"),
        ("medico.ocupado", "1000002", "Pediatría"),
        ("medico.consultorio.ocupado", "1000003", "Cardiología"),
        ("medico.socket", "1000004", "Medicina Interna"),
        ("medico.rollback", "1000005", "Medicina General"),
        ("medico.web", "1000006", "Ginecología y Obstetricia"),
        ("medico.trauma.manana", "1000007", "Traumatología y Ortopedia"),
        ("medico.trauma.tarde", "1000008", "Traumatología y Ortopedia"),
        ("medico.web.socket", "1000009", "Medicina General"),
        ("medico.agenda.citas", "1000010", "Medicina Interna"),
        ("medico.agenda.reprogramar", "1000011", "Medicina Interna"),
        ("medico.agenda.llegada", "1000012", "Medicina General"),
        (MedicoAgendaDia, "1000013", "Medicina General"),
        (MedicoConsultas, "1000014", "Medicina General"),
        (MedicoDiagnosticos, "1000015", "Medicina General"),
        (MedicoNotas, "1000016", "Medicina General"),
        (MedicoPreventivas, "1000017", "Medicina General"),
        (MedicoHistorial, "1000018", "Medicina General"),
        (MedicoCancelaciones, "1000019", "Medicina General"),
        (MedicoCierre, "1000020", "Medicina General"),
        (MedicoHoja, "1000021", "Cardiología"),
        (MedicoIndicadoresPediatria, "1000023", "Pediatría"),
        (MedicoIndicadoresTrauma, "1000024", "Traumatología y Ortopedia"),
        (MedicoReceta, CedulaMedicoReceta, "Medicina General"),
        (MedicoEstudio, CedulaMedicoEstudio, "Medicina General"),
        (MedicoReferencia, CedulaMedicoReferencia, "Medicina General"),
        (MedicoSolicitudes, "1000027", "Medicina Interna"),
    ];

    public static async Task InsertarAsync(NpgsqlConnection conexion)
    {
        foreach (var (usuario, rol, nombre) in Usuarios)
        {
            await using var comando = new NpgsqlCommand(
                "INSERT INTO usuarios (nombre_usuario, contrasena_hash, nombre, rol) " +
                "VALUES (@usuario, crypt(@contrasena, gen_salt('bf', 4)), @nombre, @rol)",
                conexion);
            comando.Parameters.AddWithValue("usuario", usuario);
            comando.Parameters.AddWithValue("contrasena", Contrasena);
            comando.Parameters.AddWithValue("nombre", nombre);
            comando.Parameters.AddWithValue("rol", rol);
            await comando.ExecuteNonQueryAsync();
        }

        foreach (var (usuario, cedula, especialidad) in Medicos)
        {
            await using var comando = new NpgsqlCommand(
                "INSERT INTO medicos (usuario_id, cedula_profesional, especialidad_id) VALUES (" +
                "(SELECT id FROM usuarios WHERE nombre_usuario = @usuario), @cedula, " +
                "(SELECT id FROM especialidades WHERE nombre = @especialidad))",
                conexion);
            comando.Parameters.AddWithValue("usuario", usuario);
            comando.Parameters.AddWithValue("cedula", cedula);
            comando.Parameters.AddWithValue("especialidad", especialidad);
            await comando.ExecuteNonQueryAsync();
        }
    }
}
