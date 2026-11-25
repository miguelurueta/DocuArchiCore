-- SCRUM-500. Base documental DA. Ejecutar SOLO este archivo primero.
-- Cierre TEMPORAL del expediente compartido 575 (XML: 700 documentos).
-- Estado 1 = disponible; estado 2 = cerrado, acreditado en el legado.
-- Documento CONTABIL/19263, radicado 2600496700167, inventario 26393.
-- Después: ejecutar E2E y comprobar 409 TIPDOC-UPD-EXPEDIENTE-UNAVAILABLE.
-- No activar firma antes de esa prueba. Restauración: archivo 10.
START TRANSACTION;
UPDATE expediente_archivo AS e
INNER JOIN registro_producion_documental AS i
  ON i.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE = e.ID_EXPEDIENTE
INNER JOIN Contabil AS d ON d.ID = i.ID_DOCUMENTO_DOCUARCHI_ALMACEN
SET e.ESTADO_EXPEDIENTE = 2
WHERE e.ID_EXPEDIENTE = 575 AND e.ESTADO_EXPEDIENTE = 1
  AND e.estado_expediente_electronico = 2
  AND i.ID_REGISTRO_PRODUCION_DOCUMENTAL = 26393
  AND LOWER(i.NOMBRE_GABINETE) = 'contabil'
  AND d.ID = 19263 AND d.ENLASE = '2600496700167'
  AND d.ID_INVENTARIO_DOCUMENTAL = 26393 AND d.ID_EXPEDIENTE = 575
  AND d.ID_TIPODOCUMENTO = 44 AND i.ID_TIPO_DOCUMENTO = 44
  AND d.ESTADO_FIRMA_DIGITAL = 0 AND i.ESTADO_FIRMA_DIGITAL = 0;
SELECT ROW_COUNT() AS filas_modificadas_esperadas_1;
COMMIT;
SELECT ID_EXPEDIENTE, ESTADO_EXPEDIENTE, estado_expediente_electronico
FROM expediente_archivo WHERE ID_EXPEDIENTE = 575;
