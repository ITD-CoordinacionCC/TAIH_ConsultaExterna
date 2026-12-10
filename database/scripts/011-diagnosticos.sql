-- CU-10: catálogo CIE-10 reducido, con los códigos más frecuentes del primer nivel de atención. Se
-- carga en orden de código, que es el orden en que la API lo lista.
CREATE TABLE cie10 (
    id          bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave       uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    codigo      varchar(10) NOT NULL UNIQUE,
    descripcion varchar(200) NOT NULL
);

INSERT INTO cie10 (codigo, descripcion) VALUES
    ('A09', 'Diarrea y gastroenteritis de presunto origen infeccioso'),
    ('B82.9', 'Parasitosis intestinal, sin otra especificación'),
    ('D50.9', 'Anemia por deficiencia de hierro, sin otra especificación'),
    ('E03.9', 'Hipotiroidismo, no especificado'),
    ('E11.9', 'Diabetes mellitus tipo 2 sin complicaciones'),
    ('E66.9', 'Obesidad, no especificada'),
    ('E78.5', 'Hiperlipidemia, no especificada'),
    ('F32.9', 'Episodio depresivo, no especificado'),
    ('F41.1', 'Trastorno de ansiedad generalizada'),
    ('G43.9', 'Migraña, no especificada'),
    ('G47.0', 'Insomnio'),
    ('H10.9', 'Conjuntivitis, no especificada'),
    ('H66.9', 'Otitis media, no especificada'),
    ('I10', 'Hipertensión esencial (primaria)'),
    ('I25.9', 'Enfermedad isquémica crónica del corazón, no especificada'),
    ('J00', 'Rinofaringitis aguda (resfriado común)'),
    ('J02.9', 'Faringitis aguda, no especificada'),
    ('J03.9', 'Amigdalitis aguda, no especificada'),
    ('J06.9', 'Infección aguda de las vías respiratorias superiores, no especificada'),
    ('J18.9', 'Neumonía, no especificada'),
    ('J20.9', 'Bronquitis aguda, no especificada'),
    ('J30.4', 'Rinitis alérgica, no especificada'),
    ('J45.9', 'Asma, no especificada'),
    ('K21.9', 'Enfermedad del reflujo gastroesofágico sin esofagitis'),
    ('K29.7', 'Gastritis, no especificada'),
    ('K30', 'Dispepsia'),
    ('K59.0', 'Estreñimiento'),
    ('L20.9', 'Dermatitis atópica, no especificada'),
    ('L70.0', 'Acné vulgar'),
    ('M17.9', 'Gonartrosis, no especificada'),
    ('M25.5', 'Dolor en articulación'),
    ('M54.5', 'Lumbago no especificado'),
    ('M79.1', 'Mialgia'),
    ('N39.0', 'Infección de vías urinarias, sitio no especificado'),
    ('N76.0', 'Vaginitis aguda'),
    ('R10.4', 'Otros dolores abdominales y los no especificados'),
    ('R50.9', 'Fiebre, no especificada'),
    ('R51', 'Cefalea'),
    ('S93.4', 'Esguince y torcedura del tobillo'),
    ('T14.9', 'Traumatismo, no especificado'),
    ('Z00.0', 'Examen médico general'),
    ('Z30.0', 'Consejo y asesoramiento general sobre la anticoncepción'),
    ('Z34.9', 'Supervisión de embarazo normal, no especificado');

-- Diagnósticos de una consulta. Un código va una sola vez por consulta y hay a lo más un principal;
-- el handler lo revisa antes de guardar y los índices lo garantizan.
CREATE TABLE diagnosticos (
    id            bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    clave         uuid NOT NULL UNIQUE DEFAULT uuidv7(),
    consulta_id   bigint NOT NULL REFERENCES consultas (id),
    cie10_id      bigint NOT NULL REFERENCES cie10 (id),
    tipo          varchar(20) NOT NULL CHECK (tipo IN ('Principal', 'Secundario')),
    certeza       varchar(20) NOT NULL CHECK (certeza IN ('Presuntivo', 'Definitivo')),
    observaciones varchar(500),
    registrado_en timestamptz NOT NULL,
    UNIQUE (consulta_id, cie10_id)
);

CREATE UNIQUE INDEX diagnosticos_un_principal ON diagnosticos (consulta_id) WHERE tipo = 'Principal';
