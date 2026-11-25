-- SCRUM-500. Ejecutar en la base que contiene las tipologias y lista de chequeo.
-- Solo lectura: estructura, referencias de subserie y reglas repetidas por ID publico.

SHOW CREATE TABLE ra_dig_tipos_docum_lista_chequeo;
SHOW CREATE TABLE tipo_doc_series;

-- Comprueba si las dos referencias de tipologia difieren en reglas con subserie.
SELECT COUNT(*) AS reglas_con_subserie,
       COUNT(CASE WHEN COALESCE(tipo_doc_series_Id_Tipo_Doc_Series, 0)
                    <> COALESCE(tipos_doc_subseries_Id_Tipos_Doc_SubSerie, 0)
                  THEN 1 END) AS reglas_con_referencias_distintas
FROM ra_dig_tipos_docum_lista_chequeo
WHERE subseries_documentales_Id_SubSeries > 0;

-- Sin filas: no se detectan reglas multiples para el mismo tramite/direccion/ID.
-- No agrupar por descripcion: dos tipologias con igual nombre e IDs distintos son validas.
SELECT 'ENTRANTE' AS direccion, tipo_doc_entrante_id_Tipo_Doc_Entrante AS id_tramite,
       tipo_doc_series_Id_Tipo_Doc_Series AS id_tipologia_publica, COUNT(*) AS reglas
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante > 0
GROUP BY tipo_doc_entrante_id_Tipo_Doc_Entrante, tipo_doc_series_Id_Tipo_Doc_Series
HAVING COUNT(*) > 1
UNION ALL
SELECT 'SALIENTE', tipo_doc_saliente_id_Tip_Doc_Saliente,
       tipo_doc_series_Id_Tipo_Doc_Series, COUNT(*)
FROM ra_dig_tipos_docum_lista_chequeo
WHERE tipo_doc_saliente_id_Tip_Doc_Saliente > 0
GROUP BY tipo_doc_saliente_id_Tip_Doc_Saliente, tipo_doc_series_Id_Tipo_Doc_Series
HAVING COUNT(*) > 1;
