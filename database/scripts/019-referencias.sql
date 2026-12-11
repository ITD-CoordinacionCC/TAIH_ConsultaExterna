-- CU-18: referencias de un paciente a otro servicio (Quirófano, Piso Hospitalario, Urgencias o
-- Trabajo Social), con el diagnóstico de la consulta que la justifica y el folio que les dio el
-- destino. Una consulta puede tener varias. La API genera la clave y el folio antes del envío, porque
-- viajan al destino; la secuencia da el número del folio, como CE-REF-2026-000001.
CREATE SEQUENCE referencias_folio;

CREATE TABLE referencias (
    id               bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave            uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id      bigint NOT NULL REFERENCES consultas (id),
    diagnostico_id   bigint NOT NULL REFERENCES diagnosticos (id),
    servicio_destino varchar(20) NOT NULL CHECK (servicio_destino IN ('Quirofano', 'PisoHospitalario', 'Urgencias', 'TrabajoSocial')),
    motivo           varchar(500) NOT NULL,
    prioridad        varchar(15) NOT NULL CHECK (prioridad IN ('Ordinaria', 'Preferente', 'Urgente')),
    folio            varchar(30) NOT NULL UNIQUE,
    folio_destino    varchar(30) NOT NULL,
    referida_en      timestamptz NOT NULL
);

CREATE INDEX referencias_consulta ON referencias (consulta_id);
