# Peticiones enviadas a otros módulos

Lo que **este módulo necesita** de otros módulos: endpoints de su API externa, notificaciones de
su socket o cuentas de servicio para consumirlos.

## Reglas

- Una sección por petición, con ID consecutivo: `ENV-001`, `ENV-002`, …
- Las credenciales de cuentas de servicio nunca se escriben aquí: se intercambian en privado y
  se guardan en `.env` y GitHub Secrets.
- El código que depende de una petición avanza con el contrato propuesto y un simulador
  de WireMock; cuando la petición pasa a `Aceptada`, se ajusta al contrato
  acordado.

### Estados

| Estado | Significado |
|---|---|
| `Borrador` | Redactada, aún no enviada al otro equipo |
| `Enviada` | El otro equipo ya la recibió |
| `Aceptada` | El otro equipo aceptó; el contrato acordado está escrito abajo |
| `Rechazada` | El otro equipo no la hará; se anota el motivo |
| `Disponible` | El otro módulo ya la implementó y se puede consumir |

## Formato

Copiar esta plantilla para cada petición nueva:

```markdown
## ENV-000 · <título corto>

- **Módulo destino:**
- **Contacto del otro equipo:**
- **Issue que la origina:** #
- **Tipo:** Endpoint de API externa | Notificación del socket | Cuenta de servicio
- **Qué necesitamos y para qué:**
- **Contrato propuesto:**
  - Endpoint: método, ruta, request, response y códigos de error
  - Socket: nombre del mensaje y payload
- **Estado:** Borrador
- **Fecha de envío:**
- **Respuesta del otro equipo:**
- **Contrato acordado:**
```

---

<!-- Las peticiones van debajo de esta línea. -->

## Convenciones de los contratos que proponemos

Aplican a todas las peticiones de abajo, salvo que el otro equipo acuerde algo distinto:

- **Rutas:** bajo `/api/externa/v1/` del módulo destino.
- **Autenticación:** JWT Bearer con la configuración común del contrato de integración del
  hospital (sección 4): HS256 con la llave común, emisor `hospital-seguridad` y audiencia
  `hospital-api`. Consulta Externa genera su propio token de servicio, con `sub`
  `consulta-externa`, `modulo` `CE` y `rol` `SERVICIO`; no pide cuenta a ningún módulo. La llave
  común se recibe en privado y vive solo en `.env` y en GitHub Secrets.
- **Respuesta de éxito:** `{ "data": { "type", "attributes" } }`. Las listas van como arreglo en
  `data`.
- **Errores:** `{ "errors": [ "..." ] }`, con 400 (datos inválidos o regla de negocio), 401 (sin
  token o token inválido), 404 (no existe) y 409 (duplicado).
- **Identificadores:** claves UUID y folios; nunca IDs de base de datos.
- **Fechas:** ISO 8601 en UTC con `Z` (por ejemplo, `2026-12-10T17:40:00Z`); las fechas sin hora,
  como `2026-12-10`.
- **Valores de catálogo** (estados, tipos, prioridades): en mayúsculas con guion bajo, como
  `SOLICITADA`.
- **Reintentos:** cada `POST` lleva la `clave` (UUID) que genera Consulta Externa. Si llega dos
  veces la misma clave, el módulo destino responde 200 con el recurso que ya existe, sin
  duplicarlo.

## ENV-001 · Consultar un paciente y su vigencia de derechos

- **Módulo destino:** Trabajo Social
- **Contacto del otro equipo:**
- **Issue que la origina:** #6 (CU-03), #7 (CU-04)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** Trabajo Social guarda los datos de las personas. Recepción
  identifica al paciente por su CURP antes de agendar (CU-03), y al agendar se confirma que su
  vigencia de derechos sigue activa (CU-04).
- **Contrato propuesto:**
  - `GET /api/externa/v1/pacientes?curp={curp}`: lista con cero o un paciente.
  - `GET /api/externa/v1/pacientes/{clavePaciente}`: un paciente. 404 si no existe.
  - Respuesta de cada paciente:
    ```json
    {
      "data": {
        "type": "paciente",
        "attributes": {
          "clave": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
          "curp": "PEGJ800101HDGRRN09",
          "nombre": "Juan",
          "primerApellido": "Pérez",
          "segundoApellido": "García",
          "fechaNacimiento": "1980-01-01",
          "sexo": "HOMBRE",
          "vigenciaDerechos": { "vigente": true, "vigenteHasta": "2027-06-30" }
        }
      }
    }
    ```
  - Errores: 400 si la CURP no tiene 18 caracteres válidos; 404 si la clave no existe.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** Trabajo Social la implementó en su repositorio
  (`ExternaPacientesController`, merge 81d297e del 2026-12-09). Cambia la búsqueda por CURP: regresa
  un solo paciente o 404, en lugar de una lista. Su 404 va sin cuerpo, y no valida el formato de la
  CURP. Por ahora el endpoint no exige token; su API valida los tokens de Seguridad Informática
  (emisor `hospital-seguridad`, audiencia `hospital-api`), no tokens propios (ver ENV-011).
- **Contrato acordado:**
  - `GET /api/externa/v1/pacientes?curp={curp}`: el paciente, o 404 si no existe.
  - `GET /api/externa/v1/pacientes/{clavePaciente}`: el paciente, o 404 si no existe.
  - La respuesta de cada paciente es la del contrato propuesto, con `data.type` igual a `paciente`.
    `segundoApellido` y `vigenteHasta` pueden ser `null`; `sexo` es `HOMBRE` o `MUJER`.
  - Consulta Externa valida el formato de la CURP antes de llamar. Cualquier respuesta distinta de
    200 o 404, o un cuerpo que no sigue el contrato, se trata como falla del módulo (503).

## ENV-002 · Recibir la canalización de un paciente

- **Módulo destino:** Trabajo Social
- **Contacto del otro equipo:**
- **Issue que la origina:** #21 (CU-18)
- **Tipo:** Endpoint de API externa
- **Qué necesitamos y para qué:** el médico canaliza a Trabajo Social a un paciente que requiere
  orientación o apoyo social.
- **Contrato propuesto:**
  - `POST /api/externa/v1/canalizaciones`
  - Request:
    ```json
    {
      "clave": "019b0a40-1a2b-7c3d-9e4f-5a6b7c8d9e0f",
      "clavePaciente": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
      "servicioOrigen": "CONSULTA_EXTERNA",
      "motivo": "Paciente sin red de apoyo para continuar su tratamiento",
      "diagnostico": { "codigoCie10": "E11.9", "descripcion": "Diabetes mellitus tipo 2" },
      "prioridad": "ORDINARIA",
      "medico": { "nombre": "Ana López Ruiz", "cedulaProfesional": "12345678" },
      "fechaReferencia": "2026-12-10T17:40:00Z"
    }
    ```
    `prioridad`: `ORDINARIA`, `PREFERENTE` o `URGENTE`.
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "canalizacion",
        "attributes": {
          "folioSolicitud": "TS-CAN-2026-000012",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T17:40:02Z"
        }
      }
    }
    ```
  - Errores: 400 si faltan datos; 404 si el paciente no existe.
- **Estado:** Borrador
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-11. Trabajo Social implementó
  `POST api/externa/v1/canalizaciones` con el cuerpo de esta petición, sin pedir token, pero con
  dos diferencias:
  - La respuesta 201 trae como `folioSolicitud` un UUID de 36 caracteres, y la columna
    `folio_destino` de Consulta Externa admite 30.
  - Espera en `clavePaciente` la clave del paciente de Expediente Clínico, y Consulta Externa
    manda la de Trabajo Social (ENV-001).

  El equipo decidió el 2026-12-11 mantener el simulador de Trabajo Social y no integrar el módulo
  real, para no arriesgar las integraciones que ya funcionan. Por eso la petición sigue en
  Borrador, y el cliente y el simulador siguen el contrato propuesto.
- **Contrato acordado:**

## ENV-003 · Recibir la nota de una consulta externa

- **Módulo destino:** Expediente Clínico
- **Contacto del otro equipo:**
- **Issue que la origina:** #22 (CU-19)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** al cerrar cada consulta, integrar al expediente del paciente la
  valoración, los diagnósticos, el tratamiento y la evolución (actividad 7 de nuestro
  requerimiento).
- **Contrato propuesto:**
  - `POST /api/externa/v1/pacientes/{clavePaciente}/notas-consulta-externa`
  - Request:
    ```json
    {
      "clave": "019b0a41-2b3c-7d4e-8f50-6a7b8c9d0e1f",
      "fechaInicio": "2026-12-10T17:00:00Z",
      "fechaCierre": "2026-12-10T17:35:00Z",
      "tipoConsulta": "SUBSECUENTE",
      "especialidad": "Medicina General",
      "medico": { "nombre": "Ana López Ruiz", "cedulaProfesional": "12345678" },
      "motivoConsulta": "Control de glucosa",
      "padecimientoActual": "Refiere sed y cansancio desde hace dos semanas",
      "signosVitales": {
        "tensionArterialSistolica": 130, "tensionArterialDiastolica": 85,
        "frecuenciaCardiaca": 78, "frecuenciaRespiratoria": 16, "temperatura": 36.6,
        "saturacionOxigeno": 97, "pesoKg": 82.5, "tallaCm": 170
      },
      "exploracionFisica": "Sin datos de alarma",
      "diagnosticos": [
        { "codigoCie10": "E11.9", "descripcion": "Diabetes mellitus tipo 2", "tipo": "PRINCIPAL", "certeza": "DEFINITIVO" }
      ],
      "notaEvolucion": {
        "evolucion": "Glucosa en ayuno mayor a la meta",
        "respuestaTratamiento": "SIN_CAMBIOS",
        "ajusteTratamiento": "Se aumenta la dosis de metformina"
      },
      "accionesPreventivas": [
        { "tipo": "ORIENTACION", "descripcion": "Plan de alimentación y actividad física", "resultado": null }
      ],
      "receta": {
        "folio": "CE-REC-2026-000123",
        "partidas": [
          { "claveCuadroBasico": "010.000.5165.00", "dosis": "850 mg", "viaAdministracion": "ORAL", "frecuencia": "Cada 12 horas", "duracionDias": 30, "cantidad": 2 }
        ]
      },
      "estudiosSolicitados": [],
      "referencias": [],
      "planManejo": "Dieta, ejercicio y control en 30 días"
    }
    ```
    - `notaEvolucion` y `receta` pueden ser `null`.
    - Valores de `tipo`: `PRINCIPAL` o `SECUNDARIO`.
    - Valores de `certeza`: `PRESUNTIVO` o `DEFINITIVO`.
    - Valores de `respuestaTratamiento`: `MEJORIA`, `SIN_CAMBIOS` o `EMPEORAMIENTO`.
    - Valores del `tipo` de acción preventiva: `ORIENTACION`, `VACUNACION` o `DETECCION`.
    - Cada estudio lleva `folioSolicitud`, `tipoEstudio` y `regionAnatomica`.
    - Cada referencia lleva `servicioDestino`, `folioSolicitud` y `motivo`.
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "notaConsultaExterna",
        "attributes": { "folio": "EC-NOTA-2026-000301", "fechaRegistro": "2026-12-10T17:35:03Z" }
      }
    }
    ```
  - Errores: 400 si faltan datos; 404 si el paciente no tiene expediente.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-10. Expediente Clínico acepta con los cambios de la
  sección 11.4 del contrato de integración: su ruta, `folioReferencia` en lugar de `clave`,
  `pacienteUuid` en el cuerpo, fechas sin zona y el médico como `autorPersonalUuid`. Receta,
  estudios y referencias solo se guardan como copia informativa; esas solicitudes se mandan
  directamente a Farmacia e Imagenología.
- **Contrato acordado:**
  - `POST http://localhost:5104/api/documentos-clinicos`, con el token de servicio de Consulta
    Externa (`rol` `SERVICIO`).
  - Request:
    ```json
    {
      "data": {
        "type": "documentoClinico",
        "attributes": {
          "moduloOrigen": "CE",
          "folioReferencia": "CE-NOTA-2026-000301",
          "pacienteUuid": "019b0a41-2b3c-7d4e-8f50-6a7b8c9d0e1f",
          "tipoDocumento": "NOTA_MEDICA",
          "tipoNota": "CONSULTA",
          "autorPersonalUuid": "<uuid del médico>",
          "fechaHora": "2026-12-10T17:35:00",
          "contenido": {
            "fechaInicio": "2026-12-10T17:00:00",
            "tipoConsulta": "SUBSECUENTE",
            "especialidad": "Medicina General",
            "motivoConsulta": "Control de glucosa",
            "padecimientoActual": "...",
            "signosVitales": { "tensionArterialSistolica": 130, "tensionArterialDiastolica": 85, "frecuenciaCardiaca": 78, "frecuenciaRespiratoria": 16, "temperatura": 36.6, "saturacionOxigeno": 97, "pesoKg": 82.5, "tallaCm": 170 },
            "exploracionFisica": "...",
            "diagnosticos": [ { "codigoCie10": "E11.9", "descripcion": "Diabetes mellitus tipo 2", "tipo": "PRINCIPAL", "certeza": "DEFINITIVO" } ],
            "notaEvolucion": null,
            "accionesPreventivas": [],
            "receta": null,
            "estudiosSolicitados": [],
            "referencias": [],
            "planManejo": "..."
          }
        }
      }
    }
    ```
    - `folioReferencia`: empieza con `CE-`, máximo 30 caracteres, uno por nota.
    - `pacienteUuid`: 36 caracteres en minúsculas.
    - `fechaHora` es el cierre de la consulta; las fechas van en hora local, sin zona.
    - `signosVitales` y `diagnosticos` llevan exactamente esos campos. Los valores de catálogo son
      los de nuestra propuesta.
  - Respuesta 201:
    ```json
    { "data": { "type": "documentoClinico", "attributes": { "folioDocumento": "EXP-DOC-2026-000301", "estado": "FIRMADO", "fechaRegistro": "2026-12-10T17:35:03" } } }
    ```
    Con el mismo `folioReferencia` responde 200 con el mismo `folioDocumento`, sin duplicar. Las
    correcciones se hacen con un addendum en Expediente.
  - Errores, como `errors` con `code`, `title`, `detail` y `status`:
    - 400 si falta `moduloOrigen`, `folioReferencia`, `pacienteUuid`, `tipoDocumento`,
      `autorPersonalUuid`, `fechaHora` o `contenido`.
    - 401 o 403 si el token no es válido o no tiene permiso.
    - 404 si el paciente no existe.
    - 409 si el paciente está registrado como fallecido.
  - **Pendientes por resolver:**
    - Los médicos de Consulta Externa no tienen hoy un `personalUuid` de Trabajo Social.
    - Ningún caso de uso de Consulta Externa abre expedientes con `POST /api/pacientes`, así que
      un 404 es un rechazo.
    - El CU-19 no contempla el 409 por paciente fallecido.
    - Falta confirmar si el `pacienteUuid` de Expediente es la misma clave que entrega Trabajo
      Social en ENV-001.

## ENV-004 · Buscar medicamentos del cuadro básico

- **Módulo destino:** Farmacia
- **Contacto del otro equipo:**
- **Issue que la origina:** #19 (CU-16)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** que el médico encuentre la clave correcta del medicamento antes
  de prescribirlo. Se relaciona con su catálogo y consulta de existencias.
- **Contrato propuesto:**
  - `GET /api/externa/v1/medicamentos?busqueda={texto}` (mínimo 3 caracteres, por nombre
    genérico).
  - Respuesta 200:
    ```json
    {
      "data": [
        {
          "type": "medicamento",
          "attributes": {
            "claveCuadroBasico": "010.000.0104.00",
            "nombreGenerico": "Paracetamol",
            "presentacion": "Tabletas 500 mg, caja con 10",
            "viaAdministracion": "ORAL",
            "hayExistencia": true
          }
        }
      ]
    }
    ```
  - Errores: 400 si el texto tiene menos de 3 caracteres.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-10. Farmacia pide usar sus endpoints oficiales de la
  sección 11.9 del contrato de integración (FAR-1 y FAR-2), que también usa Urgencias. Consulta
  Externa los usa tal cual.
- **Contrato acordado:**
  - FAR-1, buscar por nombre o clave: `GET /api/medicamentos?busqueda={texto}`. Acepta cualquier
    texto; Consulta Externa exige al menos 3 caracteres desde su vista.
  - FAR-2, existencia: `GET /api/existencias?claveMedicamento={clave}`. Regresa `disponible`
    (`true` o `false`) y `cantidadDisponible`.
  - Las claves son las del catálogo de Farmacia; por ejemplo, Paracetamol 500 mg es
    `010.000.0104.00` y Metformina 850 mg es `010.000.1042.00`.
  - **Resuelto (2026-12-11), prueba con el módulo real:** FAR-1 responde la lista dentro de un
    solo recurso, `{ "data": { "type": "medicamentos", "attributes": [ ... ] } }`, y cada
    medicamento trae `concentracion`, `presentacion` y la lista `viasAdministracion`. Consulta
    Externa muestra la presentación con su concentración y las vías separadas por coma. FAR-2 y
    FAR-3 coinciden con lo que sigue. Con el módulo real, la búsqueda respondió 200 y la receta
    201 con el folio `FAR-REC-261211-E769C92F` en `LISTA_PARA_RECOGER`.
  - ~~Pendiente por resolver: Farmacia no ha compartido el JSON de respuesta de FAR-1 ni de
    FAR-2.~~ Antes de la prueba, Consulta Externa programa su cliente y su simulador con este JSON
    supuesto, que sigue las reglas del contrato del hospital (sección 6), y le pide a Farmacia que
    lo confirme o lo corrija:
    - FAR-1, `GET /api/medicamentos?busqueda=paracetamol`, responde 200 (lista vacía si no hay
      coincidencias):
      ```json
      {
        "data": [
          {
            "type": "medicamento",
            "attributes": {
              "claveMedicamento": "010.000.0104.00",
              "nombreGenerico": "Paracetamol",
              "presentacion": "Tabletas 500 mg, caja con 10",
              "viaAdministracion": "ORAL"
            }
          }
        ]
      }
      ```
    - FAR-2, `GET /api/existencias?claveMedicamento=010.000.0104.00`, responde 200:
      ```json
      {
        "data": {
          "type": "existencia",
          "attributes": {
            "claveMedicamento": "010.000.0104.00",
            "disponible": true,
            "cantidadDisponible": 120
          }
        }
      }
      ```
    - Consulta Externa llama a FAR-2 una vez por cada medicamento encontrado, hasta 20 por
      búsqueda.

## ENV-005 · Recibir una receta

- **Módulo destino:** Farmacia
- **Contacto del otro equipo:**
- **Issue que la origina:** #20 (CU-17)
- **Tipo:** Endpoint de API externa
- **Qué necesitamos y para qué:** enviar a Farmacia cada receta emitida en la consulta para su
  dispensación. Su CDU-04 espera la receta "por evento"; proponemos una llamada HTTP porque la
  comunicación entre módulos es solo por API.
- **Contrato propuesto:**
  - `POST /api/externa/v1/recetas`
  - Request:
    ```json
    {
      "clave": "019b0a42-3c4d-7e5f-9061-7b8c9d0e1f2a",
      "folio": "CE-REC-2026-000123",
      "clavePaciente": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
      "fechaPrescripcion": "2026-12-10T17:30:00Z",
      "medico": { "nombre": "Ana López Ruiz", "cedulaProfesional": "12345678" },
      "partidas": [
        { "claveCuadroBasico": "010.000.5165.00", "dosis": "850 mg", "viaAdministracion": "ORAL", "frecuencia": "Cada 12 horas", "duracionDias": 30, "cantidad": 2 }
      ]
    }
    ```
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "receta",
        "attributes": {
          "folio": "CE-REC-2026-000123",
          "estado": "LISTA_PARA_RECOGER",
          "folioVale": null
        }
      }
    }
    ```
    `estado`: `LISTA_PARA_RECOGER` o `PARCIAL_CON_VALE`; en el segundo caso, `folioVale` trae el
    folio del vale.
  - Errores: 400 con el motivo si la receta se rechaza (folio duplicado, cédula inválida, dosis
    fuera de rango o clave inexistente).
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-10. Farmacia confirma la llamada HTTP y pide usar su
  endpoint oficial FAR-3 de la sección 11.9 del contrato de integración.
- **Contrato acordado:**
  - FAR-3: `POST /api/recetas`, con el token de servicio de Consulta Externa.
  - Request:
    ```json
    {
      "data": {
        "type": "receta",
        "attributes": {
          "moduloOrigen": "CE",
          "folioReferencia": "CE-REC-2026-000123",
          "pacienteUuid": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
          "medicoPersonalUuid": "b2c3d4e5-f6a7-4b8c-9d0e-1f2a3b4c5d6e",
          "cedulaMedico": "12345678",
          "tipoReceta": "ORDINARIA",
          "alergiasValidadasExpediente": true,
          "fechaEmision": "2026-12-10T17:30:00",
          "partidas": [
            { "claveMedicamento": "010.000.1042.00", "dosis": "850 mg", "viaAdministracion": "ORAL", "frecuenciaHoras": 12, "duracionDias": 30, "cantidadSolicitada": 2 }
          ]
        }
      }
    }
    ```
  - Respuesta 201 si es nueva, o 200 si llega de nuevo el mismo `folioReferencia`:
    ```json
    {
      "data": {
        "type": "receta",
        "attributes": {
          "folioReceta": "FAR-REC-261210-A1B2C3D4",
          "estado": "LISTA_PARA_RECOGER",
          "foliosVales": [],
          "observacionesClinicas": [],
          "motivoRechazo": null
        }
      }
    }
    ```
    `estado`: `LISTA_PARA_RECOGER` o `PARCIAL_CON_VALE`; en el segundo caso, `foliosVales` trae los
    folios de los vales (`FAR-VAL-...`).
  - Errores: 400 o 404 en `errors`, si los datos no son válidos o la clave no existe.
  - **Pendientes por resolver:**
    - Los médicos de Consulta Externa no tienen hoy un `medicoPersonalUuid`.
    - Ningún caso de uso de Consulta Externa valida alergias contra Expediente; falta acordar qué
      valor se manda en `alergiasValidadasExpediente`.
    - Mientras se resuelven, Consulta Externa manda la clave pública del médico en
      `medicoPersonalUuid` y `false` en `alergiasValidadasExpediente`.

## ENV-006 · Recibir una solicitud de estudio de imagen

- **Módulo destino:** Imagenología
- **Contacto del otro equipo:**
- **Issue que la origina:** #17 (CU-14)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** solicitar estudios complementarios para apoyar el diagnóstico.
- **Contrato propuesto:**
  - `POST /api/externa/v1/solicitudes-estudio`
  - Request:
    ```json
    {
      "clave": "019b0a43-4d5e-7f60-8172-8c9d0e1f2a3b",
      "clavePaciente": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
      "servicioOrigen": "CONSULTA_EXTERNA",
      "tipoEstudio": "RADIOGRAFIA",
      "regionAnatomica": "Tórax",
      "justificacionClinica": "Tos persistente de tres semanas",
      "prioridad": "ORDINARIA",
      "medico": { "nombre": "Ana López Ruiz", "cedulaProfesional": "12345678" },
      "fechaSolicitud": "2026-12-10T17:20:00Z"
    }
    ```
    - Valores de `tipoEstudio`: `RADIOGRAFIA`, `ULTRASONIDO`, `TOMOGRAFIA` o `RESONANCIA`.
    - Valores de `prioridad`: `ORDINARIA` o `PREFERENTE`.
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "solicitudEstudio",
        "attributes": {
          "folioSolicitud": "IMG-SOL-2026-000078",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T17:20:01Z"
        }
      }
    }
    ```
  - Errores: 400 si faltan datos o el tipo de estudio no existe.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** (2026-12-11) Imagenología implementó una API distinta a la
  propuesta. Consulta Externa la adopta tal cual como contrato acordado (PR #67), probada con el
  módulo real.
- **Contrato acordado:**
  - `POST api/solicitudes`, sin token, con
    `{ "data": { "type": "solicitudEstudio", "attributes": { "moduloOrigen": "CE", "claveOrigen",
    "folioReferencia", "pacienteUuid", "estudio", "prioridad", "medicoSolicitanteUuid",
    "indicaciones" } } }`. `claveOrigen` es la clave de la solicitud (evita duplicados) y también va
    como `folioReferencia`; `estudio` es `RADIOGRAFIA`, `ULTRASONIDO`, `TOMOGRAFIA` o `RESONANCIA`;
    la prioridad `ORDINARIA` va como `NORMAL` y la `PREFERENTE` como `URGENTE`; la región, la
    justificación, el nombre del médico y su cédula van en `indicaciones`.
  - Responde 201 con `folioSolicitud` (`IMG-2026-000001`), 200 con el mismo folio si ya tenía la
    clave, y 400 con `{ "error": "..." }`.

## ENV-007 · Consultar el estado y el resultado de un estudio

- **Módulo destino:** Imagenología
- **Contacto del otro equipo:**
- **Issue que la origina:** #18 (CU-15)
- **Tipo:** Endpoint de API externa
- **Qué necesitamos y para qué:** que el médico revise el resultado del estudio para evaluar la
  evolución y ajustar el tratamiento.
- **Contrato propuesto:**
  - `GET /api/externa/v1/solicitudes-estudio/{folioSolicitud}`
  - Respuesta 200:
    ```json
    {
      "data": {
        "type": "solicitudEstudio",
        "attributes": {
          "folioSolicitud": "IMG-SOL-2026-000078",
          "estado": "INTERPRETADA",
          "fechaProgramada": "2026-12-12T15:00:00Z",
          "fechaRealizacion": "2026-12-12T15:20:00Z",
          "informe": {
            "hallazgos": "Sin consolidaciones ni derrame pleural",
            "conclusion": "Radiografía de tórax normal",
            "radiologo": { "nombre": "Luis Herrera Soto", "cedulaProfesional": "87654321" },
            "fechaInterpretacion": "2026-12-12T18:00:00Z"
          }
        }
      }
    }
    ```
    - Valores de `estado`: `SOLICITADA`, `PROGRAMADA`, `REALIZADA`, `INTERPRETADA` o `CANCELADA`.
    - Mientras no esté interpretado, `informe` es `null`.
  - Errores: 404 si el folio no existe.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** (2026-12-11) Imagenología implementó la consulta con su propia
  forma. Consulta Externa la adopta tal cual como contrato acordado (PR #67), probada con el módulo
  real.
- **Contrato acordado:**
  - `GET api/solicitudes/{folio}`, sin token. Regresa `estado` (`SOLICITADA`, `RECHAZADA`,
    `PROGRAMADA`, `EN_SALA`, `REALIZADA`, `INFORMADA` o `CANCELADA`), `programacion.inicio`,
    `realizacion.realizadoEn` e `informe` con `texto`, `conclusion` y `fechaInforme`; no informa el
    nombre ni la cédula del radiólogo, así que Consulta Externa ya no los muestra. `INFORMADA` se
    muestra como interpretado.
  - 404 si no existe el folio.
  - **Prueba con el módulo real (2026-12-11):** un estudio pasó de `SOLICITADA` a `PROGRAMADA` y a
    `INFORMADA` con su informe.

## ENV-008 · Recibir una solicitud de cirugía

- **Módulo destino:** Quirófano
- **Contacto del otro equipo:**
- **Issue que la origina:** #21 (CU-18)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** referir a Quirófano a un paciente que requiere un procedimiento
  quirúrgico.
- **Contrato propuesto:**
  - `POST /api/externa/v1/solicitudes-cirugia`
  - Request:
    ```json
    {
      "clave": "019b0a44-5e6f-7071-8283-9d0e1f2a3b4c",
      "clavePaciente": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
      "servicioOrigen": "CONSULTA_EXTERNA",
      "motivo": "Colecistitis crónica litiásica, candidato a colecistectomía",
      "diagnostico": { "codigoCie10": "K80.1", "descripcion": "Cálculo de la vesícula biliar con colecistitis" },
      "prioridad": "PREFERENTE",
      "medico": { "nombre": "Ana López Ruiz", "cedulaProfesional": "12345678" },
      "fechaReferencia": "2026-12-10T17:40:00Z"
    }
    ```
  - Respuesta 201 (con el formato del ejemplo que compartió el equipo):
    ```json
    {
      "data": {
        "type": "solicitudCirugia",
        "attributes": {
          "folioSolicitud": "QX-SOL-2026-000045",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T17:40:00Z"
        }
      }
    }
    ```
  - Errores: 400 si faltan datos.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** Quirófano publicó el contrato como su REC-001: el cuerpo va en
  `data.attributes`, el procedimiento sale de su catálogo y la solicitud lleva el tipo de cirugía y
  la sangre que requiere. Mientras Seguridad Informática no publique la autenticación común, acepta
  de forma provisional el token HS256 de Consulta Externa (emisor `hospital-seguridad`, audiencia
  `hospital-api`, un solo `modulo` = `CE` y `rol` = `SERVICIO`), firmado con la llave común que cada
  equipo guarda en su `.env`. Nota de Quirófano: `pacienteUuid` es la clave del paciente en
  Expediente Clínico.
- **Contrato acordado:**
  - `GET /api/externa/v1/procedimientos`: el catálogo, para que el médico elija el procedimiento.
    ```json
    {
      "data": {
        "type": "procedimientos",
        "attributes": [
          { "claveProcedimiento": "PRC-001", "nombre": "Apendicectomía", "especialidad": "CIRUGIA_GENERAL", "duracionMinutos": 60 }
        ]
      }
    }
    ```
  - `POST /api/externa/v1/solicitudes-cirugia`:
    ```json
    {
      "data": {
        "type": "solicitudCirugia",
        "attributes": {
          "moduloOrigen": "CE",
          "folioReferencia": "CE-REF-2026-000045",
          "claveOrigen": "019b0a44-5e6f-7071-8283-9d0e1f2a3b4c",
          "pacienteUuid": "019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87",
          "medicoSolicitanteUuid": null,
          "claveProcedimiento": "PRC-002",
          "diagnostico": "Cálculo de la vesícula biliar con colecistitis",
          "cie10": "K80.1",
          "tipoCirugia": "ELECTIVA",
          "edadPaciente": null,
          "pacienteEmbarazada": null,
          "requiereSangre": true,
          "componenteSangre": "ERITROCITOS",
          "unidadesSangre": 2,
          "sangreEstabilizacion": []
        }
      }
    }
    ```
    - `claveOrigen` es la clave de la referencia: un reenvío responde 200 con el mismo folio.
    - `tipoCirugia`: `ELECTIVA`, `URGENTE` o `EMERGENCIA`. `componenteSangre`: `ERITROCITOS`,
      `PLASMA_FRESCO_CONGELADO`, `PLAQUETAS` o `CRIOPRECIPITADO`, con `unidadesSangre` de 1 a 20;
      ambos son obligatorios si `requiereSangre` es `true`.
    - Consulta Externa no tiene el `personalUuid` del médico, la edad ni el embarazo de la
      paciente: viajan como `null`, que el contrato admite.
  - Respuesta 201 (200 en un reenvío):
    ```json
    {
      "data": {
        "type": "solicitudCirugia",
        "attributes": {
          "folioSolicitud": "QX-SOL-2026-000001",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T09:00:02",
          "avisos": []
        }
      }
    }
    ```
  - Errores: 400 con `{ "errors": [ { "code", "title", "detail", "status" } ] }` (Consulta
    Externa muestra cada `detail`), 401 sin token válido, 403 si el token trae otro módulo.
  - Pendiente: `pacienteUuid` lleva la clave del paciente que Consulta Externa obtiene de Trabajo
    Social (ENV-001); debe ser la de Expediente Clínico (ENV-003) cuando ese módulo la comparta.

## ENV-009 · Recibir una solicitud de hospitalización

- **Módulo destino:** Piso Hospitalario
- **Contacto del otro equipo:**
- **Issue que la origina:** #21 (CU-18)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** referir a hospitalización a un paciente que requiere quedarse
  internado.
- **Contrato propuesto:**
  - `POST /api/externa/v1/solicitudes-hospitalizacion`
  - Request: el mismo cuerpo de ENV-008 (`clave`, `clavePaciente`, `servicioOrigen`, `motivo`,
    `diagnostico`, `prioridad`, `medico`, `fechaReferencia`).
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "solicitudHospitalizacion",
        "attributes": {
          "folioSolicitud": "PH-SOL-2026-000031",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T17:40:02Z"
        }
      }
    }
    ```
  - Errores: 400 si faltan datos.
- **Estado:** Borrador
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-11. Piso Hospitalario no implementó este endpoint. En su
  lugar ofrece PH-1, `POST api/reservas-cama`, para que Urgencias, Consulta Externa y Quirófano
  pidan una cama, con otro contrato: `moduloOrigen`, `claveOrigen`, `folioReferencia` (máximo 30
  caracteres), `pacienteUuid`, `servicio` (`HOSPITALIZACION`, `RECUPERACION_QUIRURGICA` o
  `TERAPIA_INTENSIVA`), `fechaIngresoEstimada`, `medicoSolicitanteUuid`, `diagnosticoIngreso`,
  `motivo` y `prioridad` (`NORMAL` o `URGENTE`). Exige el token de una cuenta de servicio.

  El equipo decidió el 2026-12-11 mantener el simulador de Piso Hospitalario y no integrar el
  módulo real, para no arriesgar las integraciones que ya funcionan. Por eso la petición sigue en
  Borrador, y el cliente y el simulador siguen el contrato propuesto.
- **Contrato acordado:**

## ENV-010 · Recibir la referencia de un paciente

- **Módulo destino:** Urgencias
- **Contacto del otro equipo:**
- **Issue que la origina:** #21 (CU-18)
- **Tipo:** Endpoint de API externa y cuenta de servicio para Consulta Externa
- **Qué necesitamos y para qué:** enviar a Urgencias a un paciente que durante la consulta
  presenta una condición que requiere atención inmediata.
- **Contrato propuesto:**
  - `POST /api/externa/v1/referencias`
  - Request: el mismo cuerpo de ENV-008 (`clave`, `clavePaciente`, `servicioOrigen`, `motivo`,
    `diagnostico`, `prioridad`, `medico`, `fechaReferencia`).
  - Respuesta 201:
    ```json
    {
      "data": {
        "type": "referencia",
        "attributes": {
          "folioSolicitud": "URG-REF-2026-000207",
          "estado": "SOLICITADA",
          "fechaSolicitud": "2026-12-10T17:40:02Z"
        }
      }
    }
    ```
  - Errores: 400 si faltan datos.
- **Estado:** Aceptada
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-10. Urgencias acepta recibir referencias (en su
  mensaje la nombra ENV-008) y propone los nombres del contrato de integración. Agrega un `GET`
  para consultar el estado. Al llegar, el paciente no queda ingresado: Recepción de Urgencias
  valida su derechohabiencia y lo registra. Usa el puerto 5111 y acepta el token de servicio de
  Consulta Externa (`modulo` `CE`, `rol` `SERVICIO`).
- **Contrato acordado:**
  - `POST http://localhost:5111/api/externa/v1/referencias`, con el token de servicio de Consulta
    Externa.
  - Request: `moduloOrigen` (`CE`), `folioReferencia` (folio de Consulta Externa), `pacienteUuid`,
    `motivo`, `diagnostico`, `prioridad` (`NORMAL` o `URGENTE`) y `personalUuid` del médico.
    Las fechas van en hora local, sin zona (por ejemplo, `2026-12-10T17:40:02`).
  - Respuesta 201 con `folioSolicitud` (`URG-REF-...`), `estado` y `fechaSolicitud`. Con el mismo
    `folioReferencia` responde 200 con el mismo folio.
  - `GET /api/externa/v1/referencias/{folioSolicitud}`: estado de la referencia (`SOLICITADA`,
    `RECIBIDA` o `RECHAZADA`). Ningún caso de uso de Consulta Externa lo necesita por ahora.
  - **Pendientes por resolver:**
    - Mandar a Urgencias el cuerpo completo de la petición.
    - ~~En su código, `diagnostico` es texto, mientras que nuestra propuesta lo manda como objeto
      con `codigoCie10` y `descripcion`.~~ Resuelto (2026-12-11): Urgencias lo recibe como objeto y
      Consulta Externa lo manda así, dentro de `data.attributes`.
    - ~~En su código, la respuesta sale sin `data`/`attributes` y con `fecha` en lugar de
      `fechaSolicitud`.~~ Resuelto (2026-12-11): Urgencias responde en `data.attributes` con
      `fechaSolicitud`, y Consulta Externa la lee como la de los demás destinos.
    - Los médicos de Consulta Externa no tienen hoy un `personalUuid`.
    - Mientras se resuelven, Consulta Externa manda la clave pública del médico en
      `personalUuid`, y `URGENTE` para lo urgente y `NORMAL` para lo ordinario y lo preferente.
  - **Prueba con el módulo real (2026-12-10):** con el stack de Urgencias en la misma máquina
    (`URGENCIAS_URL=http://host.docker.internal:5111/`) y la llave común en su `Jwt__SigningKey`,
    Urgencias recibió la referencia (201, folio `URG-REF-20261210-...`) y su
    `GET /api/externa/v1/referencias/{folio}` la muestra con el folio, el paciente, el diagnóstico y
    la prioridad que envió Consulta Externa. El 2026-12-11, con el cambio de Urgencias a
    `data.attributes` y el diagnóstico como objeto, la referencia volvió a responder 201
    (`URG-REF-20261211-...`) y su `GET` muestra el diagnóstico "código descripción".

## ENV-011 · Cuenta de servicio de Consulta Externa en Seguridad Informática

- **Módulo destino:** Seguridad Informática
- **Contacto del otro equipo:**
- **Issue que la origina:** #6 (CU-03); la usan también los casos de uso de ENV-002 a ENV-010
- **Tipo:** Cuenta de servicio
- **Qué necesitamos y para qué:** Trabajo Social valida los tokens que emite Seguridad
  Informática, y otros módulos podrían hacer lo mismo. Para llamar a sus API externas, la API de
  Consulta Externa necesita una cuenta de servicio en Seguridad y una forma de obtener su token
  sin que intervenga una persona.
- **Contrato propuesto:**
  - Una cuenta de servicio `consulta-externa`, con acceso a los módulos que consume Consulta
    Externa: Trabajo Social, Expediente Clínico, Farmacia, Imagenología, Quirófano, Piso
    Hospitalario y Urgencias.
  - Obtener el token con el endpoint que ya existe, `POST /api/auth/login`, con
    `{ "nombreUsuario", "password" }`, o con uno de credenciales de cliente si Seguridad lo
    prefiere para cuentas de servicio. Respuesta 200, como la de su login (Consulta Externa no usa
    `modulos`):
    ```json
    {
      "data": {
        "type": "token",
        "attributes": {
          "accessToken": "eyJhbGciOi...",
          "tokenType": "Bearer",
          "expiresIn": 3600,
          "modulos": []
        }
      }
    }
    ```
  - El token lleva el emisor `hospital-seguridad` y la audiencia `hospital-api`, que ya validan
    los demás módulos.
  - Errores: 401 si las credenciales no son válidas.
  - Mientras no exista la cuenta, Consulta Externa envía el token que se configure en
    `TRABAJO_SOCIAL_TOKEN`, o ninguno si está vacío.
- **Estado:** Rechazada
- **Fecha de envío:**
- **Respuesta del otro equipo:** 2026-12-10. Ya no se necesita. Según la sección 4 del contrato de
  integración, mientras Seguridad Informática no tenga su API, cada módulo genera su propio
  token de servicio con la llave común. Consulta Externa lo genera en cada llamada (issue #34), y
  `TRABAJO_SOCIAL_TOKEN` desaparece.
- **Contrato acordado:**
