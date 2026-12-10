-- Catálogos propios del módulo: especialidades, consultorios y médicos.
CREATE TABLE especialidades (
    id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave  uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    nombre varchar(100) NOT NULL UNIQUE
);

INSERT INTO especialidades (nombre) VALUES
    ('Medicina General'),
    ('Pediatría'),
    ('Ginecología y Obstetricia'),
    ('Medicina Interna'),
    ('Cardiología'),
    ('Traumatología y Ortopedia');

CREATE TABLE consultorios (
    id     bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave  uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    nombre varchar(50) NOT NULL UNIQUE
);

INSERT INTO consultorios (nombre)
SELECT 'Consultorio ' || numero FROM generate_series(1, 10) AS numero;

-- Un médico es un usuario con rol Medico; se registra junto con él al inicializar la base.
CREATE TABLE medicos (
    id                 bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave              uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    usuario_id         bigint NOT NULL UNIQUE REFERENCES usuarios (id),
    cedula_profesional varchar(20) NOT NULL UNIQUE,
    especialidad_id    bigint NOT NULL REFERENCES especialidades (id)
);
