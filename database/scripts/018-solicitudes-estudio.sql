-- CU-14: estudios de imagen solicitados en una consulta, con el folio que les dio Imagenología. Una
-- consulta puede tener varios. La API genera la clave antes del envío, porque viaja a Imagenología.
CREATE TABLE solicitudes_estudio (
    id                    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave                 uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id           bigint NOT NULL REFERENCES consultas (id),
    tipo_estudio          varchar(15) NOT NULL CHECK (tipo_estudio IN ('Radiografia', 'Ultrasonido', 'Tomografia', 'Resonancia')),
    region_anatomica      varchar(100) NOT NULL,
    justificacion_clinica varchar(500) NOT NULL,
    prioridad             varchar(15) NOT NULL CHECK (prioridad IN ('Ordinaria', 'Preferente')),
    folio_imagenologia    varchar(30) NOT NULL,
    solicitada_en         timestamptz NOT NULL
);

CREATE INDEX solicitudes_estudio_consulta ON solicitudes_estudio (consulta_id);
