-- CU-11: nota de evolución de una consulta subsecuente, con la respuesta al tratamiento en los
-- valores de ENV-003. Una consulta tiene a lo más una nota (consulta_id único).
CREATE TABLE notas_evolucion (
    id                    bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave                 uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id           bigint NOT NULL UNIQUE REFERENCES consultas (id),
    evolucion             varchar(2000) NOT NULL,
    respuesta_tratamiento varchar(20) NOT NULL CHECK (respuesta_tratamiento IN ('Mejoria', 'SinCambios', 'Empeoramiento')),
    ajuste_tratamiento    varchar(2000) NOT NULL,
    registrada_en         timestamptz NOT NULL
);
