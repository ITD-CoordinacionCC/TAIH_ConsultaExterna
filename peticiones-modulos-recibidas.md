# Peticiones recibidas de otros módulos

Lo que **otros módulos necesitan** de este módulo: endpoints en la API externa
(`/api/externa/v1/...`), notificaciones del socket o cuentas de servicio.

## Reglas

- Una sección por petición, con ID consecutivo: `REC-001`, `REC-002`, …
- Solo se implementa lo que está `Aceptada`. Al aceptarla se crea su issue y se asigna según la
  rotación del equipo.
- La API externa expone únicamente los endpoints aceptados en este archivo.
- Las credenciales de las cuentas de servicio que se entregan a otros módulos nunca se escriben
  aquí.

### Estados

| Estado | Significado |
|---|---|
| `Recibida` | Llegó y aún no se analiza |
| `En análisis` | El equipo revisa si es viable y cómo sería el contrato |
| `Aceptada` | El equipo la hará; el contrato acordado está escrito abajo |
| `Rechazada` | No se hará; se anota el motivo |
| `Implementada` | Ya está en `main`; se anota el PR |

## Formato

Copiar esta plantilla para cada petición nueva:

```markdown
## REC-000 · <título corto>

- **Módulo solicitante:**
- **Contacto del otro equipo:**
- **Tipo:** Endpoint de API externa | Notificación del socket | Cuenta de servicio
- **Qué necesitan y para qué:**
- **Contrato propuesto por ellos:**
- **Estado:** Recibida
- **Fecha de recepción:**
- **Decisión del equipo y motivo:**
- **Contrato acordado:**
  - Endpoint: método, ruta, request, response y códigos de error
  - Socket: nombre del mensaje y payload
- **Issue:** #
- **PR:** #
```

---

<!-- Las peticiones van debajo de esta línea. -->

## REC-001 · Consultar las citas de un paciente

- **Módulo solicitante:** Trabajo Social
- **Contacto del otro equipo:**
- **Tipo:** Endpoint de API externa
- **Qué necesitan y para qué:** consultar las citas de un paciente para el seguimiento social
  (su CU-35).
- **Contrato propuesto por ellos:**
  - `GET /api/pacientes/{uuid}/citas`: lista de citas con fecha, especialidad y si el paciente
    asistió.
  - La llave es el UUID del paciente de Expediente Clínico.
  - Piden la URL base y el formato JSON.
- **Estado:** Implementada
- **Fecha de recepción:** 2026-12-10
- **Decisión del equipo y motivo:** aceptada el 2026-12-10, con estas respuestas a lo pendiente:
  - "Asistió" es `true` si recepción registró la llegada del paciente (CU-07); además se manda el
    estado de la cita, para que Trabajo Social distinga una cita cancelada de una que aún no ocurre.
  - La clave es la del paciente en Trabajo Social, la misma que Trabajo Social entrega en ENV-001:
    Consulta Externa no guarda el UUID de Expediente Clínico.
  - La ruta sigue la API externa versionada del módulo, `/api/externa/v1/`.
  - Los errores usan el formato de todo el módulo, `{ "errors": [ "..." ] }`.
  - La URL base es la del contrato de integración, `http://localhost:5103`.
- **Contrato acordado:**
  - Endpoint: `GET /api/externa/v1/pacientes/{clavePaciente}/citas`, con el token de una cuenta de
    servicio (rol `SERVICIO`) en `Authorization: Bearer`.
  - Request: `clavePaciente` (UUID) en la ruta; sin cuerpo.
  - Response 200, todas las citas del paciente en orden de fecha y hora (lista vacía si no tiene):
    ```json
    {
      "data": [
        {
          "type": "cita",
          "attributes": {
            "clave": "019b...",
            "fecha": "2026-12-10",
            "horaInicio": "08:00:00",
            "especialidad": "Medicina General",
            "estado": "ATENDIDA",
            "asistio": true
          }
        }
      ]
    }
    ```
    `estado`: `AGENDADA`, `EN_ESPERA`, `EN_CONSULTA`, `ATENDIDA` o `CANCELADA`. La fecha y la hora
    son las locales del hospital.
  - Errores: 401 sin token o con un token inválido; 403 si el token no es de una cuenta de servicio;
    404 si la clave no es un UUID.
- **Issue:** #54
- **PR:** #55

## REC-002 · Solicitudes de material e insumos

- **Módulo solicitante:** Almacén
- **Contacto del otro equipo:**
- **Tipo:** Endpoint de API externa
- **Qué necesitan y para qué:** planear el surtido de Consulta Externa. Preguntan:
  - Qué materiales se pedirían por consultorio o especialidad: clave, presentación, unidad de
    medida y cantidad habitual.
  - Qué código de área se usaría, si hay un UUID oficial asignado por Seguridad Informática y si
    las solicitudes salen de un área central o de cada consultorio.
  - Si sirve consultar el faltante por folio cuando el surtido es parcial, y confirmar la entrega
    con un acuse por folio de salida.
  - Estimaciones de consumo de insumos o del número de consultas por especialidad y periodo.
- **Contrato propuesto por ellos:** ninguno todavía; son preguntas para definirlo.
- **Estado:** Rechazada
- **Fecha de recepción:** 2026-12-10
- **Decisión del equipo y motivo:** el requerimiento de Consulta Externa no incluye a Almacén entre
  sus departamentos relacionados, y ningún caso de uso pide material o insumos ni lleva
  estimaciones de consumo. Según el contrato de integración (sección 2, reglas 1 y 6), nadie está
  obligado a agregar casos de uso. El código de Consulta Externa en el hospital es `CE`.
- **Contrato acordado:**
- **Issue:** #
- **PR:** #

## REC-003 · Solicitar la cita de seguimiento después del alta

- **Módulo solicitante:** Piso Hospitalario
- **Contacto del otro equipo:**
- **Tipo:** Endpoint de API externa
- **Qué necesitan y para qué:** pedir a Consulta Externa la cita de seguimiento de un paciente
  dado de alta (su CU 47) y consultar después si ya quedó y cuándo es. Les basta con que la
  solicitud le aparezca a recepción para agendarla y que el GET regrese la fecha cuando ya quede.
- **Contrato propuesto por ellos:**
  - `POST /api/solicitudes-cita` con el token de su cuenta de servicio (rol `SERVICIO`) y el cuerpo
    `{ "data": { "type": "solicitudCita", "attributes": { "moduloOrigen", "folioReferencia",
    "pacienteUuid", "medicoSolicitanteUuid", "especialidad", "fechaSugerida", "motivo" } } }`.
    Respuesta 201 con `folioSolicitud` (`CE-SC-2026-000001`) y `estado` (`SOLICITADA`).
  - `GET /api/solicitudes-cita/{folio}`: 200 con `estado` y `fechaCita`
    (`2026-12-21T10:30:00`). Estados: `SOLICITADA`, `PROGRAMADA` o `RECHAZADA`.
  - La especialidad usa los nombres del catálogo de Consulta Externa.
- **Estado:** Aceptada
- **Fecha de recepción:** 2026-12-13
- **Decisión del equipo y motivo:** aceptada el 2026-12-13, con estos ajustes:
  - La ruta sigue la API externa versionada del módulo, `/api/externa/v1/`, como en REC-001.
  - Los errores usan el formato de todo el módulo, `{ "errors": [ "..." ] }`.
  - `pacienteUuid` es la clave del paciente en Trabajo Social, como en REC-001, porque al agendar
    Consulta Externa confirma con Trabajo Social la vigencia de derechos con esa clave.
  - `medicoSolicitanteUuid` se acepta, pero no se guarda: ningún caso de uso lo usa.
  - No hay rechazo de solicitudes: los estados son `SOLICITADA` y `PROGRAMADA`. Si la cita se
    cancela, la solicitud vuelve a `SOLICITADA` y reaparece a recepción; si se reprograma, el GET
    regresa la nueva fecha.
- **Contrato acordado:**
  - Endpoint: `POST /api/externa/v1/solicitudes-cita`, con el token de una cuenta de servicio (rol
    `SERVICIO`) en `Authorization: Bearer`.
    ```json
    {
      "data": {
        "type": "solicitudCita",
        "attributes": {
          "moduloOrigen": "HOS",
          "folioReferencia": "HOS-CE-2026-000001",
          "pacienteUuid": "019b0a3c-6a10-7b21-8c32-4d5e6f708192",
          "medicoSolicitanteUuid": "019b...",
          "especialidad": "Medicina Interna",
          "fechaSugerida": "2026-12-21",
          "motivo": "Seguimiento después del alta"
        }
      }
    }
    ```
    Obligatorios: `moduloOrigen` (máximo 10), `folioReferencia` (máximo 30), `pacienteUuid`,
    `especialidad` (un nombre del catálogo: Medicina General, Pediatría, Ginecología y Obstetricia,
    Medicina Interna, Cardiología, o Traumatología y Ortopedia), `fechaSugerida` (hoy o después) y
    `motivo` (máximo 200). La clave del ejemplo es de una paciente de demostración que conoce el
    simulador de Trabajo Social.
  - Response 201:
    ```json
    { "data": { "type": "solicitudCita", "attributes": { "folioSolicitud": "CE-SC-2026-000001", "estado": "SOLICITADA", "fechaCita": null } } }
    ```
  - Endpoint: `GET /api/externa/v1/solicitudes-cita/{folioSolicitud}`, con el mismo token.
  - Response 200:
    ```json
    { "data": { "type": "solicitudCita", "attributes": { "folioSolicitud": "CE-SC-2026-000001", "estado": "PROGRAMADA", "fechaCita": "2026-12-21T10:30:00" } } }
    ```
    `estado`: `SOLICITADA` (sin cita, con `fechaCita` nula) o `PROGRAMADA`. `fechaCita` es la fecha
    y la hora locales del hospital, sin zona.
  - Errores: 400 si falta un dato, si la especialidad no está en el catálogo o si la fecha sugerida
    ya pasó; 401 sin token o con un token inválido; 403 si el token no es de una cuenta de servicio;
    404 si el folio no existe; 409 si el módulo ya mandó una solicitud con ese `folioReferencia`.
- **Issue:** #76
- **PR:** #77
