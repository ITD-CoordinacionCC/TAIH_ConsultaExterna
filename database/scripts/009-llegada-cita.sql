-- CU-07: hora en que el paciente llegó a su cita, en UTC; nula mientras no llegue.
ALTER TABLE citas ADD COLUMN llegada_en timestamptz;
