-- CU-17: receta de una consulta, con el folio y el estado que le dio Farmacia. Una consulta tiene a
-- lo más una receta, y su folio deriva del de la nota (CE-REC-2026-000001).
CREATE TABLE recetas (
    id             bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave          uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id    bigint NOT NULL UNIQUE REFERENCES consultas (id),
    folio          varchar(30) NOT NULL UNIQUE,
    folio_farmacia varchar(30) NOT NULL,
    estado         varchar(20) NOT NULL CHECK (estado IN ('ListaParaRecoger', 'ParcialConVale')),
    emitida_en     timestamptz NOT NULL
);

-- De una a cinco partidas por receta; la API revisa cuántas llegan.
CREATE TABLE partidas_receta (
    id                 bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave              uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    receta_id          bigint NOT NULL REFERENCES recetas (id),
    clave_medicamento  varchar(20) NOT NULL,
    dosis              varchar(50) NOT NULL,
    via_administracion varchar(15) NOT NULL CHECK (via_administracion IN (
        'Oral', 'Sublingual', 'Intravenosa', 'Intramuscular', 'Subcutanea', 'Topica',
        'Inhalada', 'Oftalmica', 'Otica', 'Nasal', 'Rectal', 'Vaginal')),
    frecuencia_horas   smallint NOT NULL CHECK (frecuencia_horas BETWEEN 1 AND 24),
    duracion_dias      smallint NOT NULL CHECK (duracion_dias BETWEEN 1 AND 365),
    cantidad           smallint NOT NULL CHECK (cantidad BETWEEN 1 AND 99)
);

CREATE INDEX partidas_receta_receta ON partidas_receta (receta_id);
