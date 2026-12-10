-- CU-19: cierre de la consulta. Una consulta cerrada tiene su plan de manejo, el folio del documento
-- que regresó Expediente Clínico y el momento del cierre en UTC; la fecha de seguimiento es opcional.
ALTER TABLE consultas
    ADD COLUMN plan_manejo       varchar(2000),
    ADD COLUMN fecha_seguimiento date,
    ADD COLUMN folio_expediente  varchar(30),
    ADD COLUMN cerrada_en        timestamptz,
    ADD CONSTRAINT consultas_cierre_check CHECK (
        (estado = 'Cerrada') = (plan_manejo IS NOT NULL AND folio_expediente IS NOT NULL AND cerrada_en IS NOT NULL));
