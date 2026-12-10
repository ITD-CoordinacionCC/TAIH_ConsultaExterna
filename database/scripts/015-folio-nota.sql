-- Folio de la nota de cada consulta en Expediente Clínico (folioReferencia de ENV-003), como
-- CE-NOTA-2026-000001. Se asigna al iniciar la consulta (CU-09) y nunca cambia, para que Expediente
-- no duplique la nota si su envío se reintenta (CU-19). La secuencia da el número.
CREATE SEQUENCE consultas_folio_nota;

ALTER TABLE consultas ADD COLUMN folio_nota varchar(30) NOT NULL UNIQUE;
