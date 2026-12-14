# Casos de uso · Consulta Externa

> **Fuente:** `ModulosHospital/Consulta Externa.md` (objetivo, 10 actividades y 8 departamentos relacionados).
> **Versión:** 1 · 2026-12-09.
> Cada caso de uso se trabaja como un issue de GitHub; la asignación vive en el issue y sigue la
> rotación del equipo.

---

## 1. Glosario

| Término | Significado |
|---|---|
| **Paciente** | Persona atendida. Sus datos viven en Trabajo Social, que guarda a todas las personas del hospital (pacientes y personal). Aquí guardamos su `clavePaciente`. |
| **Derechohabiente** | Paciente con vigencia de derechos activa, según Trabajo Social. |
| **Expediente** | Registro clínico del paciente en Expediente Clínico. Recibe la nota de cada consulta. |
| **Horario de atención** | Bloque en que un médico atiende en un consultorio en una fecha, dividido en espacios. |
| **Espacio** | Intervalo de un horario de atención (por ejemplo, 20 min) que puede ocuparse con una cita. |
| **Cita** | Reserva de un espacio para un paciente. Es lo programado. |
| **Consulta** | La atención médica que ocurre a partir de una cita. Es lo realizado. |
| **Consulta de primera vez / subsecuente** | La primera atención de un padecimiento y las de seguimiento. |
| **Diagnóstico** | Condición identificada, con código CIE-10. |
| **Nota de evolución** | Registro del seguimiento en una consulta subsecuente. |
| **Acción preventiva** | Orientación, vacunación o detección realizada en la consulta. |
| **Receta** | Tratamiento farmacológico enviado a Farmacia, con folio. |
| **Solicitud de estudio** | Petición de un estudio de imagen a Imagenología. |
| **Referencia** | Canalización del paciente a otro servicio del hospital. |
| **Plan de manejo** | Indicaciones y recomendaciones no farmacológicas con que se cierra la consulta. |
| **Hoja de indicaciones** | Resumen para el paciente y su familia: plan, receta y próxima cita. |

## 2. Roles

| Rol (claim `rol`) | Qué hace |
|---|---|
| **Recepción** (`CE_RECEPCION`) | Agenda, reprograma y cancela citas; registra la llegada; busca pacientes. |
| **Médico** (`CE_MEDICO`) | Atiende consultas, diagnostica, prescribe, solicita estudios, refiere y cierra consultas. |
| **Jefe de servicio** (`CE_JEFE_SERVICIO`) | Programa horarios de atención y consulta los indicadores de oportunidad. |

## 3. Catálogos propios

El módulo define y carga sus catálogos con los scripts SQL de `database/scripts/`, sin caso de uso
de administración:

- Especialidades (incluye Medicina General).
- Consultorios.
- Médicos: usuarios del módulo con rol Médico, cédula profesional y especialidad. Farmacia pide
  la cédula al validar la receta.
- CIE-10 reducido para diagnósticos.

Cuando un caso de uso necesita información de otro módulo, se pide con una petición
(`peticiones-modulos-enviadas.md`); nunca se copia su base de datos.

## 4. Estados

**Cita:** `Agendada` → `EnEspera` (llegada) → `EnConsulta` (consulta iniciada) → `Atendida`
(consulta cerrada). También `Agendada` → `Cancelada`.

**Consulta:** `Abierta` → `Cerrada`. Una consulta cerrada ya no acepta cambios.

## 5. Socket de disponibilidad

| Mensaje | Lo emiten | Payload | Lo escucha |
|---|---|---|---|
| `DisponibilidadAgendaCambiada` | CU-01, CU-04, CU-05 y CU-06, después de confirmar la transacción | Lista con los espacios que cambiaron en esa transacción; de cada uno: clave del espacio, clave del médico, clave del consultorio, especialidad, fecha, hora y si está libre | La página del CU-02 |

Se envía un solo mensaje por transacción: el CU-01 avisa de todos los espacios que generó, y el
CU-05, del espacio que se libera y del que se ocupa. El hub está en `/hubs/disponibilidad`, exige
un token de usuario del módulo y lo recibe en el parámetro `access_token` del query string.

Como la cookie de la Web es `HttpOnly`, el JavaScript no puede leer el token. Por eso la página
se conecta al hub en su propio origen: la Web lo reenvía a la API con un proxy (YARP), solo para
recepción, y agrega el token de la sesión en el encabezado `Authorization`. El token nunca llega
al navegador, la `Content-Security-Policy` sigue en `'self'` y la API no necesita CORS. Si otro
módulo pide más notificaciones, entran como petición recibida.

## 6. Catálogo de casos de uso

| CU | Caso de uso | Actor | Tipo | Actividad | Módulo externo | Issue |
|---|---|---|---|---|---|---|
| 01 | Programar horario de atención | Jefe de servicio | Command | 8 | — | #4 |
| 02 | Consultar disponibilidad de citas | Recepción | Query | 8 | — | #5 |
| 03 | Buscar paciente derechohabiente | Recepción | Query | 8 | Trabajo Social | #6 |
| 04 | Agendar cita | Recepción | Command | 8 | Trabajo Social | #7 |
| 05 | Reprogramar cita | Recepción | Command | 8 | — | #8 |
| 06 | Cancelar cita | Recepción | Command | 8 | — | #9 |
| 07 | Registrar llegada del paciente | Recepción | Command | 8, 10 | — | #10 |
| 08 | Consultar agenda del médico | Médico | Query | 8 | — | #11 |
| 09 | Iniciar consulta | Médico | Command | 1, 2 | — | #12 |
| 10 | Registrar diagnóstico | Médico | Command | 2 | — | #13 |
| 11 | Registrar nota de evolución | Médico | Command | 4 | — | #14 |
| 12 | Registrar acción preventiva | Médico | Command | 5 | — | #15 |
| 13 | Consultar historial de consultas del paciente | Médico | Query | 4, 7 | — | #16 |
| 14 | Solicitar estudio de imagen | Médico | Command | 2, 6 | Imagenología | #17 |
| 15 | Consultar resultado de estudio | Médico | Query | 4 | Imagenología | #18 |
| 16 | Buscar medicamento del cuadro básico | Médico | Query | 3 | Farmacia | #19 |
| 17 | Emitir receta | Médico | Command | 3 | Farmacia | #20 |
| 18 | Referir paciente a otro servicio | Médico | Command | 6 | Quirófano, Piso Hospitalario, Urgencias, Trabajo Social | #21 |
| 19 | Cerrar consulta y enviarla al expediente | Médico | Command | 3, 7 | Expediente Clínico | #22 |
| 20 | Consultar hoja de indicaciones | Médico | Query | 9 | — | #23 |
| 21 | Consultar indicadores de oportunidad | Jefe de servicio | Query | 10 | — | #24 |

### Cobertura del requerimiento

| Actividad | Casos de uso |
|---|---|
| 1. Brindar atención médica | 09 |
| 2. Realizar diagnósticos | 09, 10, 14 |
| 3. Establecer tratamientos | 16, 17, 19 (plan de manejo) |
| 4. Seguimiento clínico | 11, 13, 15 |
| 5. Promover la prevención | 12 |
| 6. Canalización de pacientes | 14, 18 |
| 7. Integración de información clínica | 13, 19 |
| 8. Coordinar citas médicas | 01 a 08 |
| 9. Orientar a pacientes y familiares | 20 |
| 10. Garantizar la calidad del servicio | 07, 21 y transversal: roles, JWT y confidencialidad |

| Departamento relacionado | Casos de uso |
|---|---|
| Expediente Clínico | 19 |
| Imagenología | 14, 15 |
| Farmacia | 16, 17 |
| Trabajo Social | 03, 04, 18 |
| Quirófano | 18 |
| Urgencias | 18 |
| Piso Hospitalización | 18 |
| Banco de Sangre | Ninguno. Su requerimiento no menciona a Consulta Externa y no se conocen sus casos de uso. Si alguno de los dos equipos identifica una necesidad, entra como petición. |

---

## 7. Detalle de cada caso de uso

Reglas comunes a todos:

- Sin token responde 401; con un rol no permitido, 403.
- Todo rechazo responde con el formato de errores y no guarda nada.
- Si otro módulo no responde o falla, se responde 503 y no se guarda nada.

### CU-01 · Programar horario de atención

| Actividad | Actor | Tipo | Módulo externo | Socket |
|---|---|---|---|---|
| 8 | Jefe de servicio | Command | — | Emite `DisponibilidadAgendaCambiada` |

**Objetivo.** Definir en qué fecha y horario atiende un médico en un consultorio, para ofrecer esos
espacios como citas.

**Entradas.** Médico, consultorio, fecha, hora de inicio, hora de fin, duración de cada espacio
(minutos).

**Flujo principal.**
1. El jefe de servicio elige médico y consultorio, y captura fecha, horario y duración.
2. El sistema valida los datos y que no haya traslapes.
3. Guarda el horario y genera sus espacios en una sola transacción.
4. Notifica por el socket que hay nueva disponibilidad.

**Criterios de aceptación.**
- [ ] 201 con el horario y la cantidad de espacios generados.
- [ ] 400 si la fecha ya pasó, si la hora de fin no es posterior a la de inicio o si la duración no
  divide exacto el bloque.
- [ ] 404 si el médico o el consultorio no existen.
- [ ] 409 si el médico o el consultorio ya tienen un horario que se traslapa.
- [ ] Si falla a mitad del guardado, hay rollback y no queda ni el horario ni sus espacios.

### CU-02 · Consultar disponibilidad de citas

| Actividad | Actor | Tipo | Módulo externo | Socket |
|---|---|---|---|---|
| 8 | Recepción | Query | — | Escucha `DisponibilidadAgendaCambiada` |

**Objetivo.** Ver los espacios libres para ofrecer una cita.

**Entradas.** Especialidad y fecha (obligatorias); médico (opcional).

**Flujo principal.**
1. Recepción elige especialidad y fecha.
2. El sistema regresa los espacios libres con médico, consultorio y hora.
3. La página se actualiza sola cuando el socket avisa de un cambio de disponibilidad.

**Criterios de aceptación.**
- [ ] 200 con la lista de espacios libres, sin los ocupados ni los de horas ya pasadas.
- [ ] 400 si falta la especialidad o la fecha.

### CU-03 · Buscar paciente derechohabiente

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 8 | Recepción | Query | Trabajo Social |

**Objetivo.** Identificar al paciente y saber si tiene derecho al servicio antes de agendar.

**Entradas.** CURP.

**Flujo principal.**
1. Recepción captura la CURP.
2. El sistema pide a Trabajo Social los datos del paciente (clave, nombre, fecha de nacimiento y
   sexo) y su vigencia de derechos.
3. Regresa los datos del paciente y si su vigencia está activa.

**Criterios de aceptación.**
- [ ] 200 con la clave, el nombre y la vigencia del paciente.
- [ ] 400 si la CURP no tiene un formato válido.
- [ ] 404 si Trabajo Social no conoce a la persona.
- [ ] 503 si Trabajo Social no responde.

### CU-04 · Agendar cita

| Actividad | Actor | Tipo | Módulo externo | Socket |
|---|---|---|---|---|
| 8 | Recepción | Command | Trabajo Social | Emite `DisponibilidadAgendaCambiada` |

**Objetivo.** Reservar un espacio para un paciente derechohabiente.

**Entradas.** Clave del paciente, clave del espacio, motivo breve y, si la cita atiende una solicitud
de otro módulo (REC-003), la clave de la solicitud.

**Flujo principal.**
1. Recepción elige un espacio libre para el paciente.
2. El sistema confirma con Trabajo Social que la vigencia sigue activa. No confía en lo que mostró
   la pantalla.
3. Guarda la cita como `Agendada`, con la clave y el nombre del paciente, y marca el espacio como
   ocupado, en una sola transacción.
4. Notifica por el socket que el espacio se ocupó.

**Criterios de aceptación.**
- [ ] 201 con la clave de la cita, fecha, hora, médico y consultorio.
- [ ] 400 si el paciente no tiene vigencia activa o si el espacio ya pasó.
- [ ] 404 si el espacio no existe.
- [ ] 409 si el espacio ya está ocupado.
- [ ] 503 si Trabajo Social no responde.
- [ ] Si falla a mitad del guardado, hay rollback y el espacio sigue libre.
- [ ] Con una solicitud de otro módulo (REC-003): 404 si no existe, 409 si ya tiene una cita que no
  se canceló y 400 si es de otro paciente o de otra especialidad que la del espacio. La solicitud
  queda ligada a la cita en la misma transacción.

### CU-05 · Reprogramar cita

| Actividad | Actor | Tipo | Módulo externo | Socket |
|---|---|---|---|---|
| 8 | Recepción | Command | — | Emite `DisponibilidadAgendaCambiada` |

**Objetivo.** Mover una cita a otro espacio libre.

**Entradas.** Clave de la cita, clave del nuevo espacio.

**Flujo principal.**
1. Recepción elige la cita y el nuevo espacio.
2. El sistema libera el espacio anterior, ocupa el nuevo y actualiza la cita, en una sola
   transacción.
3. Notifica por el socket ambos cambios.

**Criterios de aceptación.**
- [ ] 200 con la cita en su nuevo horario.
- [ ] 400 si la cita no está `Agendada` o si el nuevo espacio ya pasó.
- [ ] 404 si la cita o el espacio no existen.
- [ ] 409 si el nuevo espacio está ocupado.
- [ ] Si falla a mitad, hay rollback y la cita queda en su espacio original.

### CU-06 · Cancelar cita

| Actividad | Actor | Tipo | Módulo externo | Socket |
|---|---|---|---|---|
| 8 | Recepción | Command | — | Emite `DisponibilidadAgendaCambiada` |

**Objetivo.** Cancelar una cita y liberar su espacio.

**Entradas.** Clave de la cita, motivo de cancelación.

**Flujo principal.**
1. Recepción elige la cita y captura el motivo.
2. El sistema marca la cita como `Cancelada` y libera el espacio, en una sola transacción.
3. Notifica por el socket que el espacio quedó libre.

**Criterios de aceptación.**
- [ ] 200 con la cita cancelada.
- [ ] 400 si falta el motivo o si la cita no está `Agendada`.
- [ ] 404 si la cita no existe.
- [ ] Si falla a mitad, hay rollback y la cita sigue `Agendada`.

### CU-07 · Registrar llegada del paciente

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 8, 10 | Recepción | Command | — |

**Objetivo.** Controlar la asistencia y medir el tiempo de espera.

**Entradas.** Clave de la cita.

**Flujo principal.**
1. El paciente llega y recepción busca su cita.
2. El sistema guarda la hora de llegada (del reloj inyectado) y pasa la cita a `EnEspera`.

**Criterios de aceptación.**
- [ ] 200 con la cita en `EnEspera` y su hora de llegada.
- [ ] 400 si la cita no es de hoy o no está `Agendada`.
- [ ] 404 si la cita no existe.

### CU-08 · Consultar agenda del médico

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 8 | Médico | Query | — |

**Objetivo.** Que el médico vea sus citas del día y quién está en espera.

**Entradas.** Fecha. El médico es el usuario del token.

**Flujo principal.**
1. El médico abre su agenda.
2. El sistema regresa sus citas de esa fecha con el nombre del paciente (guardado al agendar),
   hora y estado.

**Criterios de aceptación.**
- [ ] 200 solo con las citas del médico autenticado.
- [ ] 400 si falta la fecha.

### CU-09 · Iniciar consulta

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 1, 2 | Médico | Command | — |

**Objetivo.** Registrar la valoración clínica con que empieza la atención.

**Entradas.**
- Clave de la cita.
- Tipo de consulta: primera vez o subsecuente.
- Motivo de consulta y padecimiento actual.
- Signos vitales: tensión arterial, frecuencia cardiaca, frecuencia respiratoria, temperatura,
  saturación de oxígeno, peso y talla.
- Exploración física.

**Flujo principal.**
1. El médico elige un paciente en espera de su agenda.
2. Captura la valoración.
3. El sistema crea la consulta `Abierta` con su hora de inicio y pasa la cita a `EnConsulta`, en
   una sola transacción.

**Criterios de aceptación.**
- [ ] 201 con la clave de la consulta.
- [ ] 400 si un signo vital está fuera de rango, si la cita no está `EnEspera` o si es de otro
  médico.
- [ ] 404 si la cita no existe.
- [ ] 409 si la cita ya tiene una consulta.
- [ ] Si falla a mitad, hay rollback y la cita sigue `EnEspera`.

### CU-10 · Registrar diagnóstico

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 2 | Médico | Command | — |

**Objetivo.** Registrar las condiciones identificadas en la consulta.

**Entradas.** Clave de la consulta, código CIE-10, tipo (principal o secundario), certeza
(presuntivo o definitivo), observaciones.

**Criterios de aceptación.**
- [ ] 201 con el diagnóstico registrado.
- [ ] 400 si la consulta está cerrada, o si ya tiene diagnóstico principal y se manda otro
  principal.
- [ ] 404 si la consulta o el código CIE-10 no existen.
- [ ] 409 si ese código ya está registrado en la consulta.

### CU-11 · Registrar nota de evolución

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 4 | Médico | Command | — |

**Objetivo.** Documentar la evolución del paciente y el ajuste de su tratamiento.

**Entradas.** Clave de la consulta, evolución, respuesta al tratamiento (mejoría, sin cambios o
empeoramiento), ajuste del tratamiento.

**Criterios de aceptación.**
- [ ] 201 con la nota registrada.
- [ ] 400 si la consulta no es subsecuente o está cerrada.
- [ ] 404 si la consulta no existe.
- [ ] 409 si la consulta ya tiene nota de evolución.

### CU-12 · Registrar acción preventiva

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 5 | Médico | Command | — |

**Objetivo.** Registrar la orientación, vacunación o detección hecha en la consulta.

**Entradas.** Clave de la consulta, tipo (orientación, vacunación o detección), descripción,
resultado (solo en detección).

**Criterios de aceptación.**
- [ ] 201 con la acción registrada.
- [ ] 400 si la consulta está cerrada, si falta la descripción o si es una detección sin
  resultado.
- [ ] 404 si la consulta no existe.

### CU-13 · Consultar historial de consultas del paciente

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 4, 7 | Médico | Query | — |

**Objetivo.** Ver las consultas previas del paciente en este módulo para dar seguimiento.

**Entradas.** Clave del paciente y número de página (las páginas tienen un tamaño fijo).

**Criterios de aceptación.**
- [ ] 200 con las consultas ordenadas de la más reciente a la más antigua, con fecha, médico,
  diagnósticos, receta y estado.
- [ ] 200 con una lista vacía si el paciente no tiene consultas.
- [ ] 400 si la página no es válida.

### CU-14 · Solicitar estudio de imagen

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 2, 6 | Médico | Command | Imagenología |

**Objetivo.** Pedir un estudio complementario para apoyar el diagnóstico.

**Entradas.** Clave de la consulta, tipo de estudio (radiografía, ultrasonido, tomografía o
resonancia), región anatómica, justificación clínica, prioridad.

**Flujo principal.**
1. El médico captura la solicitud.
2. El sistema la envía a Imagenología con la clave de la solicitud, para que un reintento no la
   duplique.
3. Guarda la solicitud con el folio que regresa Imagenología.

**Criterios de aceptación.**
- [ ] 201 con la clave de la solicitud y el folio de Imagenología.
- [ ] 400 si la consulta está cerrada o faltan datos.
- [ ] 404 si la consulta no existe.
- [ ] 503 si Imagenología no responde.

### CU-15 · Consultar resultado de estudio

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 4 | Médico | Query | Imagenología |

**Objetivo.** Revisar el resultado de un estudio para evaluar la evolución y ajustar el
tratamiento.

**Entradas.** Clave de la solicitud de estudio.

**Criterios de aceptación.**
- [ ] 200 con el estado del estudio y, si ya existe, el informe de Imagenología.
- [ ] 404 si la solicitud no existe.
- [ ] 503 si Imagenología no responde.

### CU-16 · Buscar medicamento del cuadro básico

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 3 | Médico | Query | Farmacia |

**Objetivo.** Encontrar el medicamento correcto para prescribirlo.

**Entradas.** Texto de búsqueda (nombre genérico), mínimo 3 caracteres.

**Criterios de aceptación.**
- [ ] 200 con la clave del cuadro básico, el nombre, la presentación, la vía y si hay existencia.
- [ ] 400 si el texto tiene menos de 3 caracteres.
- [ ] 503 si Farmacia no responde.

### CU-17 · Emitir receta

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 3 | Médico | Command | Farmacia |

**Objetivo.** Indicar el tratamiento farmacológico y enviarlo a Farmacia.

**Entradas.** Clave de la consulta y partidas. Cada partida lleva clave del medicamento, dosis, vía,
frecuencia, duración en días y cantidad.

**Flujo principal.**
1. El médico arma la receta con medicamentos del cuadro básico.
2. El sistema genera el folio de la receta.
3. La envía a Farmacia con el folio, el paciente, la cédula profesional del médico y las partidas.
4. Farmacia responde el estado de la receta.
5. El sistema guarda la receta y sus partidas en una sola transacción.

**Criterios de aceptación.**
- [ ] 201 con el folio de la receta y el estado que regresó Farmacia.
- [ ] 400 si no hay partidas, si una cantidad o duración no es válida, o si Farmacia rechaza la
  receta (se muestra su motivo).
- [ ] 404 si la consulta no existe.
- [ ] 409 si la consulta ya tiene receta.
- [ ] 503 si Farmacia no responde.
- [ ] Si falla a mitad, hay rollback y no queda ni la receta ni sus partidas.

### CU-18 · Referir paciente a otro servicio

| Actividad | Actor | Tipo | Módulos externos |
|---|---|---|---|
| 6 | Médico | Command | Quirófano, Piso Hospitalario, Urgencias, Trabajo Social |

**Objetivo.** Canalizar al paciente cuando requiere cirugía, hospitalización, atención urgente o
apoyo social.

**Entradas.** Clave de la consulta, servicio destino (Quirófano, Piso Hospitalario, Urgencias o
Trabajo Social), motivo, diagnóstico que la justifica, prioridad. Para Quirófano, además, el
procedimiento de su catálogo, el tipo de cirugía y si requiere sangre, con su componente y sus
unidades.

**Flujo principal.**
1. El médico elige el servicio destino y captura el motivo.
2. El sistema envía la referencia al módulo destino con la clave de la referencia.
3. Guarda la referencia con el folio que regresa el módulo destino.

**Criterios de aceptación.**
- [ ] 201 con la clave de la referencia y el folio del servicio destino.
- [ ] 400 si la consulta está cerrada, si falta el motivo, si el diagnóstico no pertenece a la
  consulta o si van a Quirófano sin los datos de la cirugía.
- [ ] 404 si la consulta no existe.
- [ ] 503 si el módulo destino no responde. Se prueba con cada destino.

### CU-19 · Cerrar consulta y enviarla al expediente

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 3, 7 | Médico | Command | Expediente Clínico |

**Objetivo.** Terminar la atención con el plan de manejo e integrar la consulta al expediente
clínico.

**Entradas.** Clave de la consulta, plan de manejo (indicaciones y recomendaciones no
farmacológicas), fecha sugerida para la cita de seguimiento (opcional).

**Flujo principal.**
1. El médico captura el plan de manejo.
2. El sistema arma la nota de la consulta: valoración, diagnósticos, nota de evolución, acciones
   preventivas, receta, estudios, referencias y plan.
3. La envía a Expediente Clínico con la clave de la consulta, para que un reintento no la
   duplique. Primero se envía y después se guarda: si Expediente falla, no se guarda nada.
4. Pasa la consulta a `Cerrada` y la cita a `Atendida`, en una sola transacción.

**Criterios de aceptación.**
- [ ] 200 con la consulta cerrada y el folio que regresó Expediente Clínico.
- [ ] 400 si la consulta ya está cerrada, si no tiene diagnóstico principal o si falta el plan de
  manejo.
- [ ] 404 si la consulta no existe.
- [ ] 503 si Expediente Clínico no responde, y la consulta sigue `Abierta`.
- [ ] Si falla a mitad del guardado, hay rollback.

### CU-20 · Consultar hoja de indicaciones

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 9 | Médico | Query | — |

**Objetivo.** Entregar al paciente y su familia la información para continuar su atención.

**Entradas.** Clave de la consulta.

**Criterios de aceptación.**
- [ ] 200 con los diagnósticos, el plan de manejo, la receta (folio y estado en Farmacia), los
  estudios solicitados, las referencias y la fecha sugerida de seguimiento.
- [ ] 400 si la consulta todavía está abierta.
- [ ] 404 si la consulta no existe.
- [ ] La página permite imprimirla.

### CU-21 · Consultar indicadores de oportunidad

| Actividad | Actor | Tipo | Módulo externo |
|---|---|---|---|
| 10 | Jefe de servicio | Query | — |

**Objetivo.** Vigilar que la atención sea oportuna.

**Entradas.** Rango de fechas (obligatorio, máximo 31 días); especialidad (opcional).

**Criterios de aceptación.**
- [ ] 200 con, por especialidad:
  - Tiempo promedio de espera, de la llegada al inicio de la consulta.
  - Días promedio entre que se agenda la cita y la fecha de la cita.
  - Número de citas atendidas y canceladas.
- [ ] 400 si falta el rango, si el inicio es posterior al fin o si el rango pasa de 31 días.

---

## 8. Peticiones que se derivan

Se registran en `peticiones-modulos-enviadas.md` con su contrato propuesto.

| Módulo destino | Qué necesitamos | CU |
|---|---|---|
| Trabajo Social | Buscar un paciente por CURP, con su vigencia de derechos | 03, 04 |
| Trabajo Social | Recibir una canalización | 18 |
| Expediente Clínico | Recibir la nota de la consulta | 19 |
| Farmacia | Buscar medicamentos del cuadro básico | 16 |
| Farmacia | Recibir una receta por HTTP. Su CDU-04 la espera "por evento", y la comunicación entre módulos es solo por API | 17 |
| Imagenología | Recibir una solicitud de estudio | 14 |
| Imagenología | Consultar el estado y el resultado de un estudio | 15 |
| Quirófano | Recibir una referencia quirúrgica | 18 |
| Piso Hospitalario | Recibir una solicitud de hospitalización | 18 |
| Urgencias | Recibir una referencia a urgencias | 18 |

## 9. Decisiones

**Tomadas por el equipo (2026-12-09):**
- Trabajo Social es la fuente de los datos de las personas (pacientes y personal), y Expediente
  Clínico guarda el expediente del paciente.
- El módulo define sus propios catálogos; lo que haga falta de otro módulo se pide con una
  petición.
- El socket se implementa donde sea posible y útil (sección 5).
- Banco de Sangre no tiene caso de uso.
- Las referencias son un solo caso de uso (CU-18) con servicio destino.
- La actividad 10 se cubre con el CU-07, el CU-21 y los controles transversales.
- Los médicos son un catálogo propio: son los usuarios que inician sesión en el módulo.
- Al agendar (CU-04) se guarda el nombre del paciente que regresa Trabajo Social, para mostrar la
  agenda (CU-08) sin consultarlo por cada cita.
- El historial (CU-13) se pagina por número de página. Cada consulta lleva sus estudios solicitados
  (CU-14), para abrir su resultado (CU-15).
- Al cerrar la consulta (CU-19) primero se envía al Expediente y después se guarda.

**Tomadas por el equipo (2026-12-10):**
- Recepción encuentra la cita por la CURP del paciente: `GET api/interna/citas?clavePaciente=`
  regresa sus citas `Agendada` en orden de fecha y hora. La usa el CU-05, y la pueden reutilizar el
  CU-06 y el CU-07.
- Las acciones sobre una cita son subrecursos: `POST api/interna/citas/{clave}/reprogramacion`
  (CU-05).
- Reprogramar a un espacio ocupado responde 409, aunque sea el mismo espacio de la cita. El nuevo
  espacio puede ser de cualquier especialidad.
- La llegada (CU-07) es `POST api/interna/citas/{clave}/llegada`, sin cuerpo. Responde 200 con la
  clave de la cita, su estado (`EN_ESPERA`) y `llegadaEn` en UTC. La hora de llegada se guarda en
  `citas.llegada_en`.
- La llegada se acepta a cualquier hora del día de la cita, según el reloj local del hospital,
  aunque el paciente llegue antes o después de su horario.
- La página del CU-07 solo ofrece las citas agendadas de hoy:
  `GET api/interna/citas?clavePaciente=&soloHoy=true`.
- La llegada no cambia la disponibilidad de ningún espacio, así que no emite por el socket.
- La agenda del médico (CU-08) es `GET api/interna/agenda?fecha=`. El médico es el usuario del
  token, así que la ruta no lleva su clave. Sin fecha responde 400.
- La agenda muestra las citas del día en orden de hora, sin las canceladas: agendadas, en espera,
  en consulta y atendidas. Cada cita lleva su clave, horario, nombre del paciente, consultorio,
  estado y `llegadaEn` en UTC (nula si el paciente no ha llegado).
- La página de la agenda abre con la fecha de hoy del reloj del hospital, se puede cambiar de
  fecha y muestra la llegada en hora local.
- La búsqueda de medicamentos (CU-16) es `GET api/interna/medicamentos?busqueda=`, solo para
  médicos. Busca en Farmacia con FAR-1 y, por cada resultado, consulta su existencia con FAR-2 en
  paralelo. Toma como máximo los primeros 20 resultados.
- Si Farmacia no responde la búsqueda (FAR-1), el CU-16 responde 503. Si solo falla la existencia
  de un medicamento (FAR-2), la búsqueda sigue y su `hayExistencia` queda nula ("no disponible"),
  como pide la sección 7 del contrato del hospital.
- El cliente y su simulador siguen el JSON que Farmacia implementó (ENV-004): FAR-1 trae la lista
  en `data.attributes`, con la concentración y la lista de vías de cada medicamento. La clave del medicamento se llama `claveMedicamento`, igual que
  el parámetro de FAR-2.
- Iniciar consulta (CU-09) es `POST api/interna/consultas`, solo para médicos, con `claveCita` en
  el cuerpo. Responde 201 con la clave de la consulta, la de su cita, su estado (`ABIERTA`) e
  `inicioEn` en UTC. Los casos de uso que trabajan sobre la consulta (CU-10 a CU-20) cuelgan de
  `consultas/{clave}`.
- La consulta vive en la tabla `consultas`, con una columna por signo vital en las unidades de
  ENV-003. Una cita tiene a lo más una consulta (`cita_id` único).
- El tipo de consulta viaja como `PRIMERA_VEZ` o `SUBSECUENTE`, igual que en ENV-003.
- Todos los campos de la valoración son obligatorios. El motivo admite hasta 500 caracteres; el
  padecimiento y la exploración, hasta 2000.
- Los signos vitales tienen límites de captura, para rechazar errores de dedo, no valores
  normales: tensión arterial sistólica de 50 a 260 mmHg y diastólica de 30 a 160 mmHg, con la
  diastólica menor que la sistólica; frecuencia cardiaca de 20 a 250 lpm; frecuencia respiratoria
  de 5 a 60 rpm; temperatura de 30.0 a 45.0 °C; saturación de 50 a 100 %; peso de 0.5 a 350 kg y
  talla de 30 a 250 cm.
- Si la cita ya tiene consulta responde 409 antes de revisar su estado, porque una cita con
  consulta ya no está en espera.
- La consulta se inicia desde la agenda: cada cita en espera tiene el botón "Iniciar consulta".
  Al guardar, la página regresa a la agenda con el mensaje "Consulta iniciada".
- Iniciar la consulta no cambia la disponibilidad de ningún espacio, así que no emite por el
  socket.
- Registrar diagnóstico (CU-10) es `POST api/interna/consultas/{clave}/diagnosticos`, solo para el
  médico de la consulta; si es de otro médico responde 400, como en el CU-09. Responde 201 con la
  clave del diagnóstico, la de la consulta, el código, su descripción, el tipo y la certeza.
- El tipo viaja como `PRINCIPAL` o `SECUNDARIO` y la certeza como `PRESUNTIVO` o `DEFINITIVO`,
  igual que en ENV-003. Las observaciones son opcionales, de hasta 500 caracteres; en blanco se
  guardan nulas.
- El catálogo CIE-10 reducido tiene 43 códigos frecuentes del primer nivel de atención y se carga
  con el script `011-diagnosticos.sql`. `GET api/interna/cie10`, solo para médicos, lo regresa en
  orden de código; el código es su identificador.
- Las reglas se revisan en este orden: la consulta existe (404), es del médico (400), está abierta
  (400), el código existe (404), no está registrado en la consulta (409) y, si es principal, la
  consulta no tiene otro principal (400). Los índices de la tabla `diagnosticos` garantizan las dos
  últimas.
- La agenda regresa también `claveConsulta` (nula si la cita no tiene consulta). Cada cita en
  consulta tiene el botón "Registrar diagnóstico", que abre la página del CU-10; después de cada
  registro la página muestra la confirmación y deja el formulario vacío para el siguiente.
- Registrar un diagnóstico no cambia la disponibilidad de ningún espacio, así que no emite por el
  socket.
- Registrar nota de evolución (CU-11) es `POST api/interna/consultas/{clave}/nota-evolucion`, solo
  para el médico de la consulta. Responde 201 con la clave de la nota, la de la consulta, la
  evolución, la respuesta al tratamiento y el ajuste. La respuesta viaja como `MEJORIA`,
  `SIN_CAMBIOS` o `EMPEORAMIENTO`, igual que en ENV-003.
- La evolución y el ajuste del tratamiento son obligatorios, de hasta 2000 caracteres cada uno; si
  no hay ajuste, el médico lo escribe ("Sin ajuste"). La nota se guarda en la tabla
  `notas_evolucion` (script `012-notas-evolucion.sql`), con `consulta_id` único: una nota por
  consulta.
- Las reglas se revisan en este orden: la consulta existe (404), es del médico (400), está abierta
  (400), es subsecuente (400) y no tiene nota (409). Las tres primeras son las mismas del CU-10.
- La agenda regresa también `tipoConsulta` (`PRIMERA_VEZ` o `SUBSECUENTE`, nulo si la cita no tiene
  consulta). Solo las citas en consulta subsecuente tienen el botón "Nota de evolución"; al guardar,
  la página regresa a la agenda con el mensaje "Nota de evolución registrada".
- Registrar la nota no cambia la disponibilidad de ningún espacio, así que no emite por el socket.
- Registrar acción preventiva (CU-12) es `POST api/interna/consultas/{clave}/acciones-preventivas`,
  solo para el médico de la consulta. Responde 201 con la clave de la acción, la de la consulta, el
  tipo, la descripción y el resultado. El tipo viaja como `ORIENTACION`, `VACUNACION` o `DETECCION`,
  igual que en ENV-003. Una consulta admite varias acciones, así que no hay 409.
- La descripción es obligatoria, de hasta 500 caracteres; el resultado, de hasta 200, es
  obligatorio en la detección (400 sin él). En la orientación y la vacunación el resultado no se
  guarda: queda nulo. La tabla `acciones_preventivas` (script `013-acciones-preventivas.sql`) lo
  garantiza con un `CHECK`.
- Las reglas de la consulta son las mismas del CU-10: existe (404), es del médico (400) y está
  abierta (400).
- Cada cita en consulta tiene el botón "Acción preventiva", que abre la página del CU-12; después de
  cada registro la página muestra la confirmación y deja el formulario vacío para la siguiente. El
  campo del resultado siempre se ve, con la indicación "solo en detección".
- Registrar una acción preventiva no cambia la disponibilidad de ningún espacio, así que no emite por
  el socket.
- El historial del paciente (CU-13) es `GET api/interna/pacientes/{clavePaciente}/consultas?pagina=`,
  para cualquier médico, porque sirve para dar seguimiento aunque al paciente lo haya visto otro
  médico. Regresa las consultas abiertas y cerradas, de la más reciente a la más antigua, con su
  clave, `inicioEn` en UTC, el nombre del médico, el estado y sus diagnósticos (código, descripción
  y tipo, el principal primero).
- Las páginas son de 10 consultas y empiezan en 1. Si la página falta, es menor que 1 o no es un
  número, responde 400; una página después de la última responde 200 con la lista vacía. Un valor
  que no se puede convertir responde con el mensaje común "El campo ... no tiene un valor válido.".
- Cada consulta del historial lleva su receta (CU-17): folio, folio de Farmacia y estado, o `null`
  si no tiene.
- La agenda regresa también `clavePaciente`. Toda cita tiene el botón "Historial", que abre la
  página del historial de su paciente; la página muestra la fecha en hora local y ofrece "Anterior"
  desde la página 2 y "Siguiente" cuando la página vino llena.
- La cancelación (CU-06) es `POST api/interna/citas/{clave}/cancelacion` con `{ motivo }`, solo para
  recepción. Responde 200 con la clave de la cita, su estado (`CANCELADA`), el motivo y
  `canceladaEn` en UTC. El motivo, de hasta 200 caracteres, se guarda sin espacios a los lados en
  `citas.motivo_cancelacion`, y el momento en `citas.cancelada_en` (script
  `014-cancelacion-cita.sql`).
- Se puede cancelar cualquier cita `Agendada`, de cualquier fecha; una cita en otro estado responde
  400. La cita y su espacio se bloquean, la cita pasa a `Cancelada` y el espacio queda libre en una
  sola transacción; después de confirmarla se emite `DisponibilidadAgendaCambiada` con el espacio
  libre.
- La página "Cancelar cita" del menú de recepción busca al paciente por su CURP y ofrece todas sus
  citas agendadas, con el campo del motivo. Después de cancelar muestra la confirmación y vuelve a
  cargar la lista, ya sin la cita cancelada.
- El cierre (CU-19) es `POST api/interna/consultas/{clave}/cierre` con `{ planManejo, fechaSeguimiento }`,
  solo para el médico de la consulta. El plan de manejo es obligatorio, de hasta 2000 caracteres, y
  se guarda sin espacios a los lados; la fecha de seguimiento es opcional y debe ser posterior a hoy
  (400). Responde 200 con la clave, el estado (`CERRADA`), el folio del documento que dio Expediente
  Clínico y `cerradaEn` en UTC.
- Cada consulta recibe al iniciarse (CU-09) el folio de su nota, como `CE-NOTA-2026-000001`
  (`consultas.folio_nota`, script `015-folio-nota.sql`), y el cierre lo manda siempre como
  `folioReferencia`. Así, si el guardado falla después del envío, el reintento no duplica la nota en
  Expediente.
- El cierre bloquea la consulta, revisa sus reglas (existe, es del médico, está abierta, tiene
  diagnóstico principal y la fecha es válida), envía la nota y, solo si Expediente la acepta, guarda
  el plan, la fecha, el folio de Expediente y `cerrada_en` (script `016-cierre-consulta.sql`), y pasa
  la cita a `Atendida`, en una sola transacción.
- La nota sigue el contrato acordado de ENV-003. Mientras Trabajo Social no dé el `personalUuid` de
  los médicos, `autorPersonalUuid` lleva la clave pública del médico. La receta viaja con su folio y
  sus partidas, o `null` si la consulta no tiene; los estudios (CU-14) viajan con su folio de
  Imagenología, su tipo y su región, y las referencias (CU-18) con el folio del destino, el destino y
  el motivo, como copia informativa. La fecha de seguimiento no
  viaja en la nota, porque el contrato no la incluye; se guarda para la hoja de indicaciones (CU-20).
- Si Expediente responde 404 (el paciente no tiene expediente) o 409 (está registrado como
  fallecido), el cierre responde 400 con ese motivo; si no responde, se pasa del tiempo de espera o
  falla de otra forma, 503. En todos esos casos la consulta sigue abierta.
- Toda cita en consulta tiene el botón "Cerrar consulta", que abre la página del CU-19; al cerrar,
  regresa a la agenda con el folio de Expediente.
- La hoja de indicaciones (CU-20) es `GET api/interna/consultas/{clave}/hoja-indicaciones`. Como el
  historial, la consulta cualquier médico. Solo existe para una consulta cerrada (400 si sigue
  abierta, 404 si no existe), porque el plan de manejo se captura al cerrarla. Además de lo que
  piden los criterios, lleva un encabezado para identificarla impresa: el paciente, el médico, su
  especialidad y el inicio de la consulta en UTC.
- La hoja lleva la receta de la consulta (CU-17) con su folio, su folio de Farmacia y su estado, o
  `null` si no tiene. Los estudios solicitados (CU-14) llegan con su clave, tipo, región, prioridad y
  folio de Imagenología; las referencias (CU-18), con su destino, motivo, prioridad y folio del
  destino.
- La página de la hoja se abre desde las citas atendidas de la agenda y desde las consultas
  cerradas del historial. El botón "Imprimir" usa `wwwroot/js/imprimir.js`, porque la CSP no
  permite JavaScript en línea, y al imprimir se ocultan el menú y los botones.
- La receta (CU-17) es `POST api/interna/consultas/{clave}/receta` con `{ partidas }`, solo para el
  médico de la consulta y mientras está abierta (404 si no existe; 400 si es de otro médico o está
  cerrada; 409 si ya tiene receta: una por consulta). Responde 201 con la clave de la receta, la de la
  consulta, el folio, el folio de Farmacia y el estado (`LISTA_PARA_RECOGER` o `PARCIAL_CON_VALE`).
- La receta lleva de 1 a 5 partidas. Cada una tiene la clave del medicamento (hasta 20 caracteres),
  la dosis (hasta 50), la vía de un catálogo de 12 (`ORAL`, `SUBLINGUAL`, `INTRAVENOSA`,
  `INTRAMUSCULAR`, `SUBCUTANEA`, `TOPICA`, `INHALADA`, `OFTALMICA`, `OTICA`, `NASAL`, `RECTAL`,
  `VAGINAL`), la frecuencia de 1 a 24 horas, la duración de 1 a 365 días y la cantidad de 1 a 99.
  La clave y la dosis se guardan sin espacios a los lados.
- El folio de la receta se deriva del de la nota, con el mismo número: la consulta
  `CE-NOTA-2026-000001` tiene la receta `CE-REC-2026-000001`. Siempre se manda el mismo folio, así
  que si el guardado falla después del envío, el reintento no duplica la receta en Farmacia.
- La receta sigue el contrato acordado de ENV-005 (FAR-3). Mientras los pendientes de ENV-005 no se
  resuelvan, `medicoPersonalUuid` lleva la clave pública del médico, `alergiasValidadasExpediente`
  va en `false` y `tipoReceta` en `ORDINARIA`. `fechaEmision` va en hora local, sin zona.
- La consulta se bloquea, se revisan sus reglas, se envía la receta y, solo si Farmacia la acepta, se
  guardan la receta (folio, folio de Farmacia, estado y `emitida_en`) y sus partidas en una sola
  transacción (script `017-recetas.sql`). Los folios de los vales no se guardan. Si Farmacia la
  rechaza (400 o 404), responde 400 con el motivo que dio Farmacia; si no responde, se pasa del
  tiempo de espera o falla de otra forma, 503. En todos esos casos no se guarda nada.
- Toda cita en consulta tiene el botón "Emitir receta". La página ofrece cinco renglones: los vacíos
  no se envían y uno con algún dato exige todos. La clave se escribe a mano, con un enlace a "Buscar
  medicamento" (CU-16) en otra pestaña. Al emitirla regresa a la agenda con los folios y el estado.
- Los indicadores de oportunidad (CU-21) son `GET api/interna/indicadores-oportunidad?desde&hasta`
  con `claveEspecialidad` opcional, solo para el jefe de servicio. El rango se aplica a la fecha de
  las citas, cuenta el inicio y el fin, y abarca hasta 31 días: 400 si falta una fecha, si `desde`
  es posterior a `hasta` o si el rango pasa de 31 días. Una especialidad que no existe regresa la
  lista vacía, como en el CU-02.
- Regresa una fila por cada especialidad con citas en el rango, en orden alfabético: la espera
  promedio en minutos, de la llegada al inicio de la consulta, de las citas cuya consulta se inició;
  los días promedio entre la fecha local en que se agendó cada cita del rango, de cualquier estado, y
  su fecha; y las citas atendidas y canceladas. Los promedios van con un decimal y son `null` si no
  hay con qué calcularlos. La consulta lee de la réplica.
- La página "Indicadores de oportunidad" está en el menú del jefe de servicio, con las fechas y la
  especialidad como filtros de un formulario GET; un promedio sin datos se muestra con una raya.
- La solicitud de estudio (CU-14) es `POST api/interna/consultas/{clave}/estudios` con
  `{ tipoEstudio, regionAnatomica, justificacionClinica, prioridad }`, solo para el médico de la
  consulta y mientras está abierta (404 si no existe; 400 si es de otro médico o está cerrada). Una
  consulta puede tener varios estudios. Responde 201 con la clave de la solicitud, la de la consulta y
  el folio de Imagenología.
- El tipo es `RADIOGRAFIA`, `ULTRASONIDO`, `TOMOGRAFIA` o `RESONANCIA`, y la prioridad, `ORDINARIA` o
  `PREFERENTE`; la región admite hasta 100 caracteres y la justificación hasta 500, y se guardan sin
  espacios a los lados.
- La API genera la clave de la solicitud (UUIDv7) antes del envío y la manda a Imagenología, para
  que un reintento con la misma clave no la duplique. Se bloquea la consulta, se revisan sus reglas,
  se envía y, solo si Imagenología la acepta, se guarda con su folio (script
  `018-solicitudes-estudio.sql`). Si Imagenología la rechaza (400), responde 400 con su motivo; si no
  responde, se pasa del tiempo de espera o falla de otra forma, 503. En esos casos no se guarda nada.
- La solicitud sigue la API que implementó Imagenología (ver ENV-006): la clave viaja como
  `claveOrigen`, la prioridad preferente como `URGENTE`, y la región, la justificación, el médico y
  su cédula en las indicaciones.
- Toda cita en consulta tiene el botón "Solicitar estudio". La página muestra el folio de cada
  solicitud y deja el formulario vacío para el siguiente estudio.
- El resultado de un estudio (CU-15) es `GET api/interna/estudios/{clave}`. Como el historial, lo
  consulta cualquier médico. Responde 200 con los datos guardados del estudio (clave, tipo, región,
  prioridad y folio de Imagenología) más lo que informa Imagenología: el estado (`SOLICITADA`,
  `PROGRAMADA`, `EN_SALA`, `REALIZADA`, `INTERPRETADA`, `RECHAZADA` o `CANCELADA`), la fecha
  programada, la de realización y el informe (hallazgos, conclusión y fecha de interpretación), con
  las fechas en UTC y lo que aún no existe en `null`. 404 si el estudio no existe.
- El estado y el informe no se guardan: se consultan a Imagenología por el folio en cada lectura,
  con la API que implementó Imagenología (ver ENV-007). Si Imagenología no responde,
  falla, se pasa del tiempo de espera o no encuentra un folio que ella misma dio (404), responde 503.
  La consulta lee de la réplica.
- El historial (CU-13) y la hoja de indicaciones (CU-20) llevan los estudios de cada consulta con su
  clave. La página "Resultado de estudio" se abre con "Ver resultado" desde cada estudio de la hoja
  (el enlace se oculta al imprimir) y del historial; muestra las fechas en hora local y, mientras no
  haya informe, avisa que aún no está disponible.
- La referencia a otro servicio (CU-18) es `POST api/interna/consultas/{clave}/referencias` con
  `{ servicioDestino, motivo, codigoCie10, prioridad }`, solo para el médico de la consulta y
  mientras está abierta (404 si no existe; 400 si es de otro médico o está cerrada). Una consulta
  puede tener varias. Responde 201 con la clave de la referencia, la de la consulta, su folio, el
  destino y el folio que le dio el destino.
- El destino es `QUIROFANO`, `PISO_HOSPITALARIO`, `URGENCIAS` o `TRABAJO_SOCIAL`, y la prioridad,
  `ORDINARIA`, `PREFERENTE` o `URGENTE`. El motivo admite hasta 500 caracteres y se guarda sin
  espacios a los lados. El diagnóstico se indica con el código CIE-10 de uno registrado en la
  consulta (CU-10); si la consulta no lo tiene, responde 400.
- La API genera antes del envío la clave (UUIDv7) y un folio `CE-REF-AAAA-NNNNNN` con el año local
  y un número de la secuencia `referencias_folio` (script `019-referencias.sql`), porque viajan al
  destino para que un reintento no duplique la referencia. Se bloquea la consulta, se revisan sus
  reglas y el diagnóstico, se envía y, solo si el destino la acepta, se guarda con el folio del
  destino. Si el destino la rechaza (400), responde 400 con su motivo; si no responde, se pasa del
  tiempo de espera o falla de otra forma, 503 con el mensaje de ese destino. En esos casos no se
  guarda nada; el número de folio tomado queda sin usar.
- Quirófano sigue el contrato acordado de ENV-008: la solicitud de cirugía va en `data.attributes`
  con el folio y la clave de la referencia (`claveOrigen`, para que un reenvío no la duplique), el
  paciente, el procedimiento, el diagnóstico, el tipo de cirugía y la sangre; sus rechazos traen
  cada motivo en `detail`. `GET api/interna/procedimientos-quirurgicos` (médicos) le pregunta su
  catálogo cada vez, sin guardarlo, y responde 503 si Quirófano no responde.
- Piso Hospitalario (ENV-009) y Trabajo Social (ENV-002) reciben el mismo cuerpo propuesto: la
  clave, el paciente, el servicio de origen, el motivo, el diagnóstico con su código y su
  descripción, la prioridad, el médico con su nombre y su cédula, y la fecha en UTC.
  Urgencias sigue el contrato acordado de ENV-010: la referencia va en `data.attributes` con el
  folio de Consulta Externa, el diagnóstico como objeto (`codigoCie10` y `descripcion`), la
  prioridad `URGENTE` o, para ordinaria y preferente, `NORMAL`, y el médico con su clave pública
  como `personalUuid`. Su respuesta trae el folio en `data.attributes`, como los demás destinos.
- Toda cita en consulta tiene el botón "Referir paciente". La página pide el destino, el código
  CIE-10, la prioridad y el motivo, y para Quirófano el procedimiento (lista del catálogo de
  Quirófano), el tipo de cirugía y la sangre; si el catálogo no carga, lo avisa sin impedir referir
  a otro destino. Muestra el folio del destino y el de Consulta Externa de cada referencia, y deja
  el formulario vacío para la siguiente.

**Tomadas por el equipo (2026-12-13), REC-003 de Piso Hospitalario:**
- Piso Hospitalario pide la cita de seguimiento después del alta (su CU 47) con
  `POST api/externa/v1/solicitudes-cita`, en `data.attributes`, y la consulta con
  `GET api/externa/v1/solicitudes-cita/{folio}`. El contrato está en
  `peticiones-modulos-recibidas.md`.
- `pacienteUuid` es la clave del paciente en Trabajo Social, como en REC-001: al agendar, el CU-04
  confirma con Trabajo Social la vigencia con esa clave. `medicoSolicitanteUuid` se acepta, pero no
  se guarda, porque ningún caso de uso lo usa.
- La solicitud se guarda con un folio `CE-SC-AAAA-NNNNNN` (secuencia `solicitudes_cita_folio`,
  script `020-solicitudes-cita.sql`). Un módulo no puede repetir su `folioReferencia` (409).
- El estado no se guarda: la solicitud está `PROGRAMADA` mientras tiene una cita que no se canceló,
  y si no, `SOLICITADA`. Así, si la cita se reprograma, el GET regresa la nueva fecha; si se cancela,
  la solicitud vuelve a `SOLICITADA` y reaparece a recepción. No hay rechazo de solicitudes.
- La fecha de la cita (`fechaCita`) va en hora local del hospital y sin zona, como la pidió Piso.
- Recepción ve las pendientes en `GET api/interna/solicitudes-cita` (página
  "Solicitudes de otros módulos"), elige una, busca los espacios libres de su especialidad en la
  fecha sugerida u otra, y la agenda con el CU-04 enviando `claveSolicitud`. El paciente y el motivo
  salen de la solicitud. Agendarla no notifica nada nuevo por el socket, aparte de lo que ya emite
  el CU-04.
