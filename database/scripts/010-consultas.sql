-- CU-09: consulta que el médico abre al atender una cita en espera, con la valoración inicial y los
-- signos vitales en las unidades de ENV-003. Una cita tiene a lo más una consulta.
CREATE TABLE consultas (
    id                          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave                       uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    cita_id                     bigint NOT NULL UNIQUE REFERENCES citas (id),
    tipo                        varchar(20) NOT NULL CHECK (tipo IN ('PrimeraVez', 'Subsecuente')),
    motivo_consulta             varchar(500) NOT NULL,
    padecimiento_actual         varchar(2000) NOT NULL,
    tension_arterial_sistolica  smallint NOT NULL,
    tension_arterial_diastolica smallint NOT NULL,
    frecuencia_cardiaca         smallint NOT NULL,
    frecuencia_respiratoria     smallint NOT NULL,
    temperatura                 numeric(3, 1) NOT NULL,
    saturacion_oxigeno          smallint NOT NULL,
    peso_kg                     numeric(5, 2) NOT NULL,
    talla_cm                    smallint NOT NULL,
    exploracion_fisica          varchar(2000) NOT NULL,
    estado                      varchar(20) NOT NULL CHECK (estado IN ('Abierta', 'Cerrada')),
    inicio_en                   timestamptz NOT NULL
);
