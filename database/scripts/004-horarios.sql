-- Horarios de atención (fecha y horas en el reloj local del hospital) y sus espacios.
CREATE TABLE horarios_atencion (
    id               bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave            uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    medico_id        bigint NOT NULL REFERENCES medicos (id),
    consultorio_id   bigint NOT NULL REFERENCES consultorios (id),
    fecha            date NOT NULL,
    hora_inicio      time NOT NULL,
    hora_fin         time NOT NULL,
    duracion_minutos integer NOT NULL CHECK (duracion_minutos > 0),
    CHECK (hora_fin > hora_inicio)
);

CREATE INDEX horarios_atencion_medico_fecha ON horarios_atencion (medico_id, fecha);
CREATE INDEX horarios_atencion_consultorio_fecha ON horarios_atencion (consultorio_id, fecha);

CREATE TABLE espacios (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave       uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    horario_id  bigint NOT NULL REFERENCES horarios_atencion (id),
    hora_inicio time NOT NULL,
    hora_fin    time NOT NULL,
    UNIQUE (horario_id, hora_inicio),
    CHECK (hora_fin > hora_inicio)
);
