-- Estados del ciclo de una cita (docs/casos-de-uso.md, sección 4): Agendada → EnEspera → EnConsulta
-- → Atendida, o Agendada → Cancelada. El CU-05 solo reprograma citas Agendada.
ALTER TABLE citas
    DROP CONSTRAINT citas_estado_check,
    ADD CONSTRAINT citas_estado_check
        CHECK (estado IN ('Agendada', 'EnEspera', 'EnConsulta', 'Atendida', 'Cancelada'));
