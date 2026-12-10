-- Roles con los códigos del contrato de integración del hospital (claim "rol" del JWT común).
ALTER TABLE usuarios DROP CONSTRAINT usuarios_rol_check, ADD CONSTRAINT usuarios_rol_check
    CHECK (rol IN ('CE_RECEPCION', 'CE_MEDICO', 'CE_JEFE_SERVICIO', 'SERVICIO'));
