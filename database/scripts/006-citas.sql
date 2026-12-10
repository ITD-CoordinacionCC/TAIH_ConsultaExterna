-- Citas: reserva de un espacio para un paciente. El paciente vive en Trabajo Social; aquí se guarda
-- su clave pública y su nombre, para mostrar la agenda sin consultarlo por cada cita.
CREATE TABLE citas (
    id              bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave           uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    espacio_id      bigint NOT NULL REFERENCES espacios (id),
    clave_paciente  uuid NOT NULL,
    nombre_paciente varchar(150) NOT NULL,
    motivo          varchar(200) NOT NULL,
    estado          varchar(20) NOT NULL CHECK (estado IN ('Agendada')),
    agendada_en     timestamptz NOT NULL
);

CREATE INDEX citas_espacio ON citas (espacio_id);
CREATE INDEX citas_paciente ON citas (clave_paciente);
