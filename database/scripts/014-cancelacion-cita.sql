-- CU-06: motivo y momento (UTC) de la cancelación de una cita; nulos mientras no se cancele.
ALTER TABLE citas
    ADD COLUMN motivo_cancelacion varchar(200),
    ADD COLUMN cancelada_en timestamptz;
