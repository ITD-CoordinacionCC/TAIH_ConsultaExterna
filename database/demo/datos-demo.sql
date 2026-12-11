-- Datos de demostración para probar la interfaz en desarrollo. Solo se cargan con DATOS_DEMO=true,
-- al crear la base con el volumen vacío (database/inicializar.sh); nunca en la base de pruebas.
-- Las fechas son relativas al día en que se crea la base, en el reloj local del hospital.
--
-- - Cada médico de USUARIOS_INICIALES tiene hoy y mañana un horario de 08:00 a 20:00 con espacios
--   de 30 minutos, en su propio consultorio (el primer médico en el Consultorio 1, y así).
-- - El paciente vigente del simulador de Trabajo Social tiene citas con el primer médico: hoy a las
--   08:00 en espera (para iniciar consulta), hoy a las 12:00 agendada (para registrar su llegada) y
--   mañana a las 09:00 agendada (para reprogramarla o cancelarla).
\set zona 'America/Monterrey'
\set paciente '019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87'
\set nombre_paciente 'Juan Pérez García'

BEGIN;

CREATE TEMP TABLE demo_hoy ON COMMIT DROP AS
SELECT (now() AT TIME ZONE :'zona')::date AS hoy;

INSERT INTO horarios_atencion (medico_id, consultorio_id, fecha, hora_inicio, hora_fin, duracion_minutos)
SELECT m.id, c.id, d.hoy + dia, time '08:00', time '20:00', 30
FROM (SELECT id, row_number() OVER (ORDER BY id) AS orden FROM medicos) m
JOIN (SELECT id, row_number() OVER (ORDER BY id) AS orden FROM consultorios) c ON c.orden = m.orden
CROSS JOIN demo_hoy d
CROSS JOIN generate_series(0, 1) AS dia;

INSERT INTO espacios (horario_id, hora_inicio, hora_fin)
SELECT h.id,
       h.hora_inicio + make_interval(mins => h.duracion_minutos * k),
       h.hora_inicio + make_interval(mins => h.duracion_minutos * (k + 1))
FROM horarios_atencion h
CROSS JOIN LATERAL generate_series(
    0, (extract(epoch FROM h.hora_fin - h.hora_inicio) / 60 / h.duracion_minutos)::int - 1) AS k;

INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en)
SELECT e.id, :'paciente'::uuid, :'nombre_paciente', v.motivo, v.estado, now() - interval '1 day',
       CASE WHEN v.llego THEN now() - interval '5 minutes' END
FROM (VALUES
        (0, time '08:00', 'Dolor abdominal de tres días', 'EnEspera', true),
        (0, time '12:00', 'Control de presión arterial', 'Agendada', false),
        (1, time '09:00', 'Revisión de estudios de laboratorio', 'Agendada', false)
     ) AS v (dia, hora, motivo, estado, llego)
JOIN horarios_atencion h ON h.medico_id = (SELECT min(id) FROM medicos)
                         AND h.fecha = (SELECT hoy FROM demo_hoy) + v.dia
JOIN espacios e ON e.horario_id = h.id AND e.hora_inicio = v.hora;

UPDATE espacios SET ocupado = true WHERE id IN (SELECT espacio_id FROM citas);

COMMIT;
