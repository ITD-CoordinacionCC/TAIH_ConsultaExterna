-- Datos de demostración para probar la interfaz en desarrollo. Solo se cargan con DATOS_DEMO=true,
-- al crear la base con el volumen vacío (database/inicializar.sh); nunca en la base de pruebas.
-- Las fechas son relativas al día en que se crea la base, en el reloj local del hospital.
--
-- - Cada médico de USUARIOS_INICIALES tiene horario de 08:00 a 20:00 con espacios de 30 minutos,
--   en su propio consultorio (el primer médico en el Consultorio 1, y así), desde hace 7 días hasta
--   dentro de 7.
-- - Los pacientes son los vigentes del simulador de Trabajo Social: Juan Pérez García y los cinco
--   de simuladores/trabajo-social/mappings/paciente-demo-*.json. Sus citas son con el primer médico:
--   - Días pasados: consultas cerradas con diagnósticos, nota de evolución, acciones preventivas,
--     receta, estudios y referencias (historial, hoja de indicaciones y resultado de estudios), una
--     cita cancelada y una a la que el paciente no llegó (indicadores de oportunidad).
--   - Hoy: Juan a las 08:00 en espera (para iniciar consulta) y a las 12:00 agendada (para registrar
--     su llegada); María Fernanda a las 08:30 en consulta (abierta, con diagnóstico, para seguirla y
--     cerrarla); Roberto Carlos a las 09:30 atendido; Lucía a las 10:00 en espera; José Luis a las
--     11:00 agendado y Sofía a las 13:00 cancelada.
--   - Mañana y después: Juan a las 09:00 mañana (para reprogramarla o cancelarla) y otras citas
--     agendadas.
-- - Los folios siguen el formato de la API y de los simuladores, y toman sus números de las mismas
--   secuencias, así que la API sigue la numeración después de ellos.
\set zona 'America/Monterrey'

BEGIN;

CREATE TEMP TABLE demo_hoy ON COMMIT DROP AS
SELECT (now() AT TIME ZONE :'zona')::date AS hoy;

-- Pacientes vigentes del simulador de Trabajo Social.
CREATE TEMP TABLE demo_pacientes (codigo text PRIMARY KEY, clave uuid NOT NULL, nombre text NOT NULL) ON COMMIT DROP;
INSERT INTO demo_pacientes VALUES
    ('juan',    '019b0a3c-5d2e-7f10-8a4b-3c2d1e0f9a87', 'Juan Pérez García'),
    ('maria',   '019b0a3c-6a10-7b21-8c32-4d5e6f708192', 'María Fernanda Soto Ramírez'),
    ('roberto', '019b0a3c-6a11-7b22-8c33-4d5e6f708193', 'Roberto Carlos Hernández Luna'),
    ('lucia',   '019b0a3c-6a12-7b23-8c34-4d5e6f708194', 'Lucía Martínez Díaz'),
    ('jose',    '019b0a3c-6a13-7b24-8c35-4d5e6f708195', 'José Luis Castañeda Ortiz'),
    ('sofia',   '019b0a3c-6a14-7b25-8c36-4d5e6f708196', 'Sofía Reyes Méndez');

INSERT INTO horarios_atencion (medico_id, consultorio_id, fecha, hora_inicio, hora_fin, duracion_minutos)
SELECT m.id, c.id, d.hoy + dia, time '08:00', time '20:00', 30
FROM (SELECT id, row_number() OVER (ORDER BY id) AS orden FROM medicos) m
JOIN (SELECT id, row_number() OVER (ORDER BY id) AS orden FROM consultorios) c ON c.orden = m.orden
CROSS JOIN demo_hoy d
CROSS JOIN generate_series(-7, 7) AS dia;

INSERT INTO espacios (horario_id, hora_inicio, hora_fin)
SELECT h.id,
       h.hora_inicio + make_interval(mins => h.duracion_minutos * k),
       h.hora_inicio + make_interval(mins => h.duracion_minutos * (k + 1))
FROM horarios_atencion h
CROSS JOIN LATERAL generate_series(
    0, (extract(epoch FROM h.hora_fin - h.hora_inicio) / 60 / h.duracion_minutos)::int - 1) AS k;

-- Citas con el primer médico. "antes" son los días entre que se agendó y la fecha de la cita;
-- "llegada" los minutos antes de su hora en que llegó el paciente (nulo si no llegó).
CREATE TEMP TABLE demo_citas (
    n         int PRIMARY KEY,
    dia       int NOT NULL,
    hora      time NOT NULL,
    paciente  text NOT NULL REFERENCES demo_pacientes (codigo),
    motivo    text NOT NULL,
    estado    text NOT NULL,
    antes     int NOT NULL,
    llegada   int,
    cancelada text
) ON COMMIT DROP;
INSERT INTO demo_citas VALUES
    ( 1, -7, '09:00', 'juan',    'Sed excesiva y orina frecuente',             'Atendida',   10, 15, NULL),
    ( 2, -6, '11:00', 'maria',   'Dolor de garganta y fiebre',                 'Atendida',    1, 10, NULL),
    ( 3, -5, '09:30', 'roberto', 'Dolor de cabeza y presión alta',             'Atendida',    6, 20, NULL),
    ( 4, -4, '12:00', 'lucia',   'Revisión general',                           'Cancelada',   5, NULL, 'Se cambió de ciudad por trabajo'),
    ( 5, -3, '10:00', 'juan',    'Control de glucosa',                         'Atendida',    4, 5,  NULL),
    ( 6, -2, '08:30', 'jose',    'Dolor de rodilla al caminar',                'Atendida',    8, 25, NULL),
    ( 7, -1, '13:00', 'sofia',   'Ansiedad y problemas para dormir',           'Agendada',    3, NULL, NULL),
    ( 8,  0, '08:00', 'juan',    'Dolor abdominal de tres días',               'EnEspera',    1, 5,  NULL),
    ( 9,  0, '08:30', 'maria',   'Tos y congestión nasal',                     'EnConsulta',  2, 10, NULL),
    (10,  0, '09:30', 'roberto', 'Control de presión arterial',                'Atendida',    5, 15, NULL),
    (11,  0, '10:00', 'lucia',   'Dolor de cabeza intenso',                    'EnEspera',    1, 10, NULL),
    (12,  0, '11:00', 'jose',    'Revisión de radiografía de rodilla',         'Agendada',    2, NULL, NULL),
    (13,  0, '12:00', 'juan',    'Control de presión arterial',                'Agendada',    1, NULL, NULL),
    (14,  0, '13:00', 'sofia',   'Seguimiento de ansiedad',                    'Cancelada',   1, NULL, 'Tiene un compromiso familiar'),
    (15,  1, '09:00', 'juan',    'Revisión de estudios de laboratorio',        'Agendada',    1, NULL, NULL),
    (16,  1, '10:00', 'maria',   'Revisión de su infección respiratoria',      'Agendada',    1, NULL, NULL),
    (17,  1, '11:30', 'roberto', 'Resultado de radiografía de tórax',          'Agendada',    6, NULL, NULL),
    (18,  3, '09:00', 'lucia',   'Revisión general',                           'Agendada',    7, NULL, NULL),
    (19,  5, '16:00', 'sofia',   'Seguimiento de ansiedad',                    'Agendada',    6, NULL, NULL);

INSERT INTO citas (espacio_id, clave_paciente, nombre_paciente, motivo, estado, agendada_en, llegada_en,
                   motivo_cancelacion, cancelada_en)
SELECT e.id, p.clave, p.nombre, v.motivo, v.estado,
       ((h.fecha - v.antes) + time '10:00') AT TIME ZONE :'zona',
       CASE
           WHEN v.estado = 'EnEspera' AND v.dia = 0 THEN now() - make_interval(mins => v.llegada)
           WHEN v.llegada IS NOT NULL THEN (h.fecha + v.hora - make_interval(mins => v.llegada)) AT TIME ZONE :'zona'
       END,
       v.cancelada,
       CASE WHEN v.cancelada IS NOT NULL THEN ((h.fecha - 1) + time '18:00') AT TIME ZONE :'zona' END
FROM demo_citas v
JOIN demo_pacientes p ON p.codigo = v.paciente
JOIN horarios_atencion h ON h.medico_id = (SELECT min(id) FROM medicos)
                         AND h.fecha = (SELECT hoy FROM demo_hoy) + v.dia
JOIN espacios e ON e.horario_id = h.id AND e.hora_inicio = v.hora
ORDER BY v.n;

-- Una cita cancelada libera su espacio (CU-06).
UPDATE espacios SET ocupado = true WHERE id IN (SELECT espacio_id FROM citas WHERE estado <> 'Cancelada');

-- Relación entre el número de la demostración y la cita guardada.
CREATE TEMP TABLE demo_cita_id ON COMMIT DROP AS
SELECT v.n, ci.id AS cita_id, ci.llegada_en, h.fecha
FROM demo_citas v
JOIN demo_pacientes p ON p.codigo = v.paciente
JOIN citas ci ON ci.clave_paciente = p.clave AND ci.motivo = v.motivo
JOIN espacios e ON e.id = ci.espacio_id AND e.hora_inicio = v.hora
JOIN horarios_atencion h ON h.id = e.horario_id AND h.fecha = (SELECT hoy FROM demo_hoy) + v.dia;

-- Consultas de las citas atendidas (cerradas) y en consulta (abierta). "espera" son los minutos
-- entre la llegada y el inicio; sin plan de manejo, la consulta sigue abierta.
CREATE TEMP TABLE demo_consultas (
    n           int PRIMARY KEY REFERENCES demo_citas (n),
    tipo        text NOT NULL,
    motivo      text NOT NULL,
    padecimiento text NOT NULL,
    ta          smallint[] NOT NULL,
    fc          smallint NOT NULL,
    temperatura numeric(3, 1) NOT NULL,
    peso        numeric(5, 2) NOT NULL,
    talla       smallint NOT NULL,
    exploracion text NOT NULL,
    espera      int NOT NULL,
    plan        text,
    seguimiento int
) ON COMMIT DROP;
INSERT INTO demo_consultas VALUES
    ( 1, 'PrimeraVez',  'Polidipsia y poliuria', 'Sed excesiva y orina frecuente desde hace dos meses, con pérdida de peso.',
         '{130,85}', 78, 36.6, 92.40, 172, 'Mucosas secas, sin otros hallazgos.', 10,
         'Metformina, dieta baja en azúcares y caminata diaria de 30 minutos.', 4),
    ( 2, 'PrimeraVez',  'Odinofagia y fiebre', 'Dolor de garganta de tres días con fiebre de 38.5 °C.',
         '{110,70}', 92, 38.4, 61.00, 160, 'Faringe hiperémica con exudado, adenopatías cervicales.', 18,
         'Paracetamol, líquidos abundantes y reposo.', NULL),
    ( 3, 'PrimeraVez',  'Cefalea y presión alta', 'Cefalea occipital de una semana; en farmacia le midieron 160/100.',
         '{158,98}', 84, 36.7, 88.50, 170, 'Ruidos cardiacos rítmicos, sin edema.', 25,
         'Dieta baja en sal, radiografía de tórax y valoración en hospitalización.', 6),
    ( 5, 'Subsecuente', 'Control de glucosa', 'Refiere menos sed; sigue la dieta y camina cuatro días por semana.',
         '{126,82}', 74, 36.5, 90.80, 172, 'Sin hallazgos.', 12,
         'Continuar metformina y agregar ultrasonido de abdomen.', 30),
    ( 6, 'PrimeraVez',  'Gonalgia', 'Dolor en rodilla derecha al caminar y subir escaleras desde hace seis meses.',
         '{124,80}', 76, 36.4, 84.00, 168, 'Crepitación en rodilla derecha, sin derrame.', 9,
         'Paracetamol, radiografía de rodilla y bajar de peso.', NULL),
    ( 9, 'PrimeraVez',  'Tos y rinorrea', 'Tos seca y congestión nasal de cuatro días, sin fiebre.',
         '{112,72}', 80, 36.9, 60.50, 160, 'Rinorrea hialina, faringe normal, campos pulmonares limpios.', 8,
         NULL, NULL),
    (10, 'Subsecuente', 'Control de presión arterial', 'Sigue la dieta baja en sal; ya no tiene dolor de cabeza.',
         '{138,88}', 78, 36.6, 87.20, 170, 'Sin edema; ruidos cardiacos normales.', 11,
         'Continuar dieta baja en sal y revisar la radiografía de tórax.', 30);

INSERT INTO consultas (cita_id, tipo, motivo_consulta, padecimiento_actual, tension_arterial_sistolica,
                       tension_arterial_diastolica, frecuencia_cardiaca, frecuencia_respiratoria, temperatura,
                       saturacion_oxigeno, peso_kg, talla_cm, exploracion_fisica, estado, inicio_en, folio_nota,
                       plan_manejo, fecha_seguimiento, folio_expediente, cerrada_en)
SELECT f.cita_id, v.tipo, v.motivo, v.padecimiento, v.ta[1], v.ta[2], v.fc, 16, v.temperatura, 97, v.peso, v.talla,
       v.exploracion,
       CASE WHEN v.plan IS NULL THEN 'Abierta' ELSE 'Cerrada' END,
       f.llegada_en + make_interval(mins => v.espera),
       f.folio,
       v.plan,
       f.fecha + v.seguimiento,
       CASE WHEN v.plan IS NOT NULL THEN 'EXP-' || f.folio END,
       CASE WHEN v.plan IS NOT NULL THEN f.llegada_en + make_interval(mins => v.espera + 30) END
FROM demo_consultas v
JOIN (SELECT x.n, x.cita_id, x.llegada_en, x.fecha,
             'CE-NOTA-' || extract(year FROM x.fecha) || '-' || lpad(nextval('consultas_folio_nota')::text, 6, '0') AS folio
      FROM demo_cita_id x
      WHERE x.n IN (SELECT n FROM demo_consultas)
      ORDER BY x.n) f ON f.n = v.n
ORDER BY v.n;

CREATE TEMP TABLE demo_consulta_id ON COMMIT DROP AS
SELECT x.n, co.id AS consulta_id, co.inicio_en, co.folio_nota
FROM demo_cita_id x
JOIN consultas co ON co.cita_id = x.cita_id;

INSERT INTO diagnosticos (consulta_id, cie10_id, tipo, certeza, observaciones, registrado_en)
SELECT c.consulta_id, cie.id, v.tipo, v.certeza, v.observaciones, c.inicio_en + interval '10 minutes'
FROM (VALUES
        ( 1, 'E11.9', 'Principal',  'Presuntivo', 'Pendiente confirmar con glucosa en ayuno.'),
        ( 1, 'E66.9', 'Secundario', 'Definitivo', 'IMC de 31.'),
        ( 2, 'J02.9', 'Principal',  'Definitivo', NULL),
        ( 3, 'I10',   'Principal',  'Definitivo', 'Cifras altas en dos tomas.'),
        ( 3, 'R51',   'Secundario', 'Definitivo', NULL),
        ( 5, 'E11.9', 'Principal',  'Definitivo', 'Glucosa en ayuno de 142 mg/dL.'),
        ( 6, 'M17.9', 'Principal',  'Presuntivo', 'Confirmar con radiografía.'),
        ( 9, 'J06.9', 'Principal',  'Presuntivo', NULL),
        (10, 'I10',   'Principal',  'Definitivo', 'Cifras en mejoría.')
     ) AS v (n, codigo, tipo, certeza, observaciones)
JOIN demo_consulta_id c ON c.n = v.n
JOIN cie10 cie ON cie.codigo = v.codigo;

-- CU-11: solo las consultas subsecuentes llevan nota de evolución.
INSERT INTO notas_evolucion (consulta_id, evolucion, respuesta_tratamiento, ajuste_tratamiento, registrada_en)
SELECT c.consulta_id, v.evolucion, v.respuesta, v.ajuste, c.inicio_en + interval '12 minutes'
FROM (VALUES
        ( 5, 'Menos sed y orina con menor frecuencia; bajó 1.6 kg.', 'Mejoria', 'Sin cambios en la metformina.'),
        (10, 'Ya no tiene cefalea; la presión bajó de 158/98 a 138/88.', 'Mejoria', 'Mantener la dieta; sin medicamento por ahora.')
     ) AS v (n, evolucion, respuesta, ajuste)
JOIN demo_consulta_id c ON c.n = v.n;

INSERT INTO acciones_preventivas (consulta_id, tipo, descripcion, resultado, registrada_en)
SELECT c.consulta_id, v.tipo, v.descripcion, v.resultado, c.inicio_en + interval '14 minutes'
FROM (VALUES
        ( 1, 'Deteccion',   'Glucosa capilar', '186 mg/dL'),
        ( 1, 'Orientacion', 'Alimentación saludable y actividad física', NULL),
        ( 2, 'Vacunacion',  'Vacuna contra la influenza estacional', NULL),
        ( 3, 'Deteccion',   'Colesterol total', '232 mg/dL'),
        ( 6, 'Orientacion', 'Control de peso y ejercicio de bajo impacto', NULL),
        (10, 'Orientacion', 'Dieta baja en sal', NULL)
     ) AS v (n, tipo, descripcion, resultado)
JOIN demo_consulta_id c ON c.n = v.n;

-- CU-17: el folio de la receta deriva del de la nota, y el de Farmacia es "FAR-" con el de la receta.
INSERT INTO recetas (consulta_id, folio, folio_farmacia, estado, emitida_en)
SELECT c.consulta_id, replace(c.folio_nota, 'CE-NOTA-', 'CE-REC-'), 'FAR-' || replace(c.folio_nota, 'CE-NOTA-', 'CE-REC-'),
       v.estado, c.inicio_en + interval '16 minutes'
FROM (VALUES (1, 'ListaParaRecoger'), (2, 'ListaParaRecoger'), (5, 'ParcialConVale'), (6, 'ListaParaRecoger'))
     AS v (n, estado)
JOIN demo_consulta_id c ON c.n = v.n;

INSERT INTO partidas_receta (receta_id, clave_medicamento, dosis, via_administracion, frecuencia_horas, duracion_dias, cantidad)
SELECT r.id, v.clave, v.dosis, 'Oral', v.frecuencia, v.duracion, v.cantidad
FROM (VALUES
        (1, '010.000.1042.00', '850 mg', 12, 30, 2),
        (2, '010.000.0104.00', '500 mg', 8, 5, 1),
        (5, '010.000.1042.00', '850 mg', 12, 30, 2),
        (5, '010.000.0104.00', '500 mg', 8, 3, 1),
        (6, '010.000.0104.00', '500 mg', 8, 10, 2)
     ) AS v (n, clave, dosis, frecuencia, duracion, cantidad)
JOIN demo_consulta_id c ON c.n = v.n
JOIN recetas r ON r.consulta_id = c.consulta_id;

-- CU-14: el simulador de Imagenología responde cualquier folio como estudio interpretado (CU-15).
INSERT INTO solicitudes_estudio (consulta_id, tipo_estudio, region_anatomica, justificacion_clinica, prioridad,
                                 folio_imagenologia, solicitada_en)
SELECT c.consulta_id, v.tipo, v.region, v.justificacion, v.prioridad, 'IMG-SOL-' || lpad((480000 + v.n)::text, 6, '0'),
       c.inicio_en + interval '18 minutes'
FROM (VALUES
        ( 3, 'Radiografia', 'Tórax',    'Descartar cardiomegalia por hipertensión.', 'Preferente'),
        ( 5, 'Ultrasonido', 'Abdomen',  'Valorar hígado graso en paciente diabético.', 'Ordinaria'),
        ( 6, 'Radiografia', 'Rodilla derecha', 'Gonalgia crónica; descartar artrosis.', 'Ordinaria')
     ) AS v (n, tipo, region, justificacion, prioridad)
JOIN demo_consulta_id c ON c.n = v.n;

-- CU-18: los folios de Consulta Externa salen de la misma secuencia que usa la API.
INSERT INTO referencias (consulta_id, diagnostico_id, servicio_destino, motivo, prioridad, folio, folio_destino, referida_en)
SELECT c.consulta_id, d.id, v.destino, v.motivo, v.prioridad,
       'CE-REF-' || extract(year FROM c.inicio_en AT TIME ZONE :'zona') || '-' || lpad(nextval('referencias_folio')::text, 6, '0'),
       v.prefijo || lpad((370000 + v.n)::text, 6, '0'), c.inicio_en + interval '20 minutes'
FROM (VALUES
        (3, 'I10',   'PisoHospitalario', 'Hipertensión descontrolada; vigilar cifras 24 horas.', 'Preferente', 'PH-SOL-'),
        (5, 'E11.9', 'TrabajoSocial',    'Requiere apoyo para conseguir glucómetro.',            'Ordinaria',  'TS-CAN-')
     ) AS v (n, codigo, destino, motivo, prioridad, prefijo)
JOIN demo_consulta_id c ON c.n = v.n
JOIN cie10 cie ON cie.codigo = v.codigo
JOIN diagnosticos d ON d.consulta_id = c.consulta_id AND d.cie10_id = cie.id
ORDER BY v.n;

COMMIT;
