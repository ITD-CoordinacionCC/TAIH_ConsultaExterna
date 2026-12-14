-- REC-003: solicitudes de cita que mandan otros módulos (Piso Hospitalario pide la cita de
-- seguimiento después del alta). Recepción agenda cada una con el CU-04 y la solicitud queda ligada a
-- su cita. El estado no se guarda: sin cita, o si su cita se canceló, está SOLICITADA; si no,
-- PROGRAMADA. La secuencia da el número del folio, como CE-SC-2026-000001. Un módulo no puede mandar
-- dos solicitudes con el mismo folio de referencia.
CREATE SEQUENCE solicitudes_cita_folio;

CREATE TABLE solicitudes_cita (
    id               bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave            uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    folio            varchar(30) NOT NULL UNIQUE,
    modulo_origen    varchar(10) NOT NULL,
    folio_referencia varchar(30) NOT NULL,
    clave_paciente   uuid NOT NULL,
    especialidad_id  bigint NOT NULL REFERENCES especialidades (id),
    fecha_sugerida   date NOT NULL,
    motivo           varchar(200) NOT NULL,
    cita_id          bigint REFERENCES citas (id),
    recibida_en      timestamptz NOT NULL,
    UNIQUE (modulo_origen, folio_referencia)
);

CREATE INDEX solicitudes_cita_cita ON solicitudes_cita (cita_id);
