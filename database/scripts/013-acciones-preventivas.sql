-- CU-12: orientación, vacunación o detección hecha en una consulta. Una consulta admite varias;
-- el resultado solo lo lleva la detección.
CREATE TABLE acciones_preventivas (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave         uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id   bigint NOT NULL REFERENCES consultas (id),
    tipo          varchar(20) NOT NULL CHECK (tipo IN ('Orientacion', 'Vacunacion', 'Deteccion')),
    descripcion   varchar(500) NOT NULL,
    resultado     varchar(200),
    registrada_en timestamptz NOT NULL,
    CHECK ((tipo = 'Deteccion') = (resultado IS NOT NULL))
);

CREATE INDEX acciones_preventivas_consulta ON acciones_preventivas (consulta_id);
