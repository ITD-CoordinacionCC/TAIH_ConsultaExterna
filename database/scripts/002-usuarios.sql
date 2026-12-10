-- Usuarios del módulo (Recepción, Médico, Jefe de servicio) y cuentas de servicio de otros módulos.
CREATE TABLE usuarios (
    id              bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave           uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    nombre_usuario  varchar(50) NOT NULL UNIQUE,
    contrasena_hash varchar(60) NOT NULL,
    nombre          varchar(150) NOT NULL,
    rol             varchar(20) NOT NULL
        CHECK (rol IN ('Recepcion', 'Medico', 'JefeServicio', 'ServicioExterno'))
);
