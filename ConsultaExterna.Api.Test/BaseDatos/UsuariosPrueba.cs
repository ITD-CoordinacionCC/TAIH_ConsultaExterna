using ConsultaExterna.Api.Domain.Enums;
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
    public const string RecepcionSinTokenTrabajoSocial = "recepcion.sin.token.ts";
    public const string RecepcionCitas = "recepcion.citas";
    public const string MedicoSinPermisoCitas = "medico.sin.permiso.citas";
    public const string RecepcionRollbackCita = "recepcion.rollback.cita";
    public const string RecepcionSocketCita = "recepcion.socket.cita";
    public const string RecepcionReprogramar = "recepcion.reprogramar";
    public const string RecepcionRollbackReprogramar = "recepcion.rollback.reprogramar";
    public const string RecepcionSocketReprogramar = "recepcion.socket.reprogramar";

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

    private static readonly List<(string Usuario, Rol Rol, string Nombre)> Usuarios =
    [
        (MedicoToken, Rol.Medico, NombreMedicoToken),
        (ServicioToken, Rol.ServicioExterno, NombreServicioToken),
        (RecepcionIncorrecta, Rol.Recepcion, "Carmen Díaz Luna"),
        (JefeLimite, Rol.JefeServicio, "Jorge Salas Peña"),
        (JefeHorarios, Rol.JefeServicio, "Patricia Núñez Oro"),
        (MedicoHorarios, Rol.Medico, "Diego Fuentes Paz"),
        (JefeSocket, Rol.JefeServicio, "Andrés Mora Leal"),
        (RecepcionSocket, Rol.Recepcion, "Lucía Reyes Soto"),
        (JefeRollback, Rol.JefeServicio, "Óscar Medina Gil"),
        (RecepcionCatalogos, Rol.Recepcion, "Beatriz Luna Paz"),
        (ServicioCatalogos, Rol.ServicioExterno, "Imagenología"),
        (RecepcionWeb, Rol.Recepcion, NombreRecepcionWeb),
        (MedicoWebIncorrecta, Rol.Medico, "Ana Ríos Cano"),
        (JefeWebCerrarSesion, Rol.JefeServicio, "Luis Vega Mora"),
        (JefeWebHorarios, Rol.JefeServicio, "Teresa Ibarra Sol"),
        (RecepcionWebHorarios, Rol.Recepcion, "Mario Cruz Lima"),
        (RecepcionDisponibilidad, Rol.Recepcion, "Elsa Rangel Paz"),
        (MedicoDisponibilidad, Rol.Medico, "Iván Soto Leal"),
        (RecepcionPacientes, Rol.Recepcion, "Rosa Medina Paz"),
        (MedicoPacientes, Rol.Medico, "Óscar Luna Vela"),
        (RecepcionSinTokenTrabajoSocial, Rol.Recepcion, "Irene Campos Vera"),
        (RecepcionCitas, Rol.Recepcion, "Paula Ríos Mena"),
        (MedicoSinPermisoCitas, Rol.Medico, "Julio Vera Sáenz"),
        (RecepcionRollbackCita, Rol.Recepcion, "Marcos Gil Torres"),
        (RecepcionSocketCita, Rol.Recepcion, "Noemí Cruz Peña"),
        (RecepcionReprogramar, Rol.Recepcion, "Sonia Paredes Lugo"),
        (RecepcionRollbackReprogramar, Rol.Recepcion, "Rubén Ochoa Mena"),
        (RecepcionSocketReprogramar, Rol.Recepcion, "Clara Ibáñez Soto"),
        (RecepcionWebDisponibilidad, Rol.Recepcion, "Gloria Peña Ruiz"),
        (JefeWebDisponibilidad, Rol.JefeServicio, "Ramón Ayala Gil"),
        (RecepcionWebSocket, Rol.Recepcion, "Clara Ortiz Mena"),
        (JefeWebSocket, Rol.JefeServicio, "Emilio Ruiz Soto"),
        (RecepcionWebPacientes, Rol.Recepcion, "Sofía Navarro Gil"),
        (JefeWebPacientes, Rol.JefeServicio, "Arturo Bravo Lara"),
        (RecepcionWebCitas, Rol.Recepcion, "Lidia Mora Salas"),
        (JefeWebCitas, Rol.JefeServicio, "Tomás Ibarra Luna"),
        (RecepcionWebReprogramar, Rol.Recepcion, "Inés Duarte Rojas"),
        (JefeWebReprogramar, Rol.JefeServicio, "Hernán Solís Vega"),
        ("medico.agenda", Rol.Medico, MedicoAgenda),
        ("medico.ocupado", Rol.Medico, MedicoOcupado),
        ("medico.consultorio.ocupado", Rol.Medico, MedicoConsultorioOcupado),
        ("medico.socket", Rol.Medico, MedicoSocket),
        ("medico.rollback", Rol.Medico, MedicoRollback),
        ("medico.web", Rol.Medico, MedicoWeb),
        ("medico.trauma.manana", Rol.Medico, MedicoTraumaManana),
        ("medico.trauma.tarde", Rol.Medico, MedicoTraumaTarde),
        ("medico.web.socket", Rol.Medico, MedicoWebSocket),
        ("medico.agenda.citas", Rol.Medico, MedicoCitas),
        ("medico.agenda.reprogramar", Rol.Medico, MedicoReprogramacion),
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
            comando.Parameters.AddWithValue("rol", rol.ToString());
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
