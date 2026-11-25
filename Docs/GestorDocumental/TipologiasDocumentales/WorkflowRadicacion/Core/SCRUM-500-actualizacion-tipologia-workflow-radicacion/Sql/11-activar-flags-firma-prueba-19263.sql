-- SCRUM-500. Base DA. Ejecutar SOLO tras restaurar/verificar expediente abierto.
-- Simula el estado firmado con flags; NO crea una firma criptográfica/certificado.
-- Después: E2E debe devolver 409 TIPDOC-UPD-DOCUMENT-SIGNED.
-- Restauración: archivo 12. No modifica versiones, certificados ni XML.
START TRANSACTION;
UPDATE Contabil AS d
INNER JOIN registro_producion_documental AS i
  ON i.ID_REGISTRO_PRODUCION_DOCUMENTAL = d.ID_INVENTARIO_DOCUMENTAL
  AND i.ID_DOCUMENTO_DOCUARCHI_ALMACEN = d.ID
  AND LOWER(i.NOMBRE_GABINETE) = 'contabil'
INNER JOIN expediente_archivo AS e ON e.ID_EXPEDIENTE = i.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE
SET d.ESTADO_FIRMA_DIGITAL = 1, i.ESTADO_FIRMA_DIGITAL = 1
WHERE d.ID = 19263 AND d.ENLASE = '2600496700167'
  AND i.ID_REGISTRO_PRODUCION_DOCUMENTAL = 26393
  AND d.ID_EXPEDIENTE = 575 AND e.ID_EXPEDIENTE = 575 AND e.ESTADO_EXPEDIENTE = 1
  AND d.ID_TIPODOCUMENTO = 44 AND i.ID_TIPO_DOCUMENTO = 44
  AND d.ESTADO_FIRMA_DIGITAL = 0 AND i.ESTADO_FIRMA_DIGITAL = 0
  AND NOT EXISTS (SELECT 1 FROM ra_cert_registro_certificado_archivo
    WHERE registro_producion_documental_ID_REGISTRO = 26393
       OR (id_archivo = 19263 AND LOWER(nombre_gabinete) = 'contabil'))
  AND NOT EXISTS (SELECT 1 FROM ra_ver_version_documento
    WHERE ID = 19263 AND LOWER(nombre_gabinete) = 'contabil');
SELECT ROW_COUNT() AS filas_modificadas_esperadas_2;
COMMIT;
SELECT d.ID, d.ESTADO_FIRMA_DIGITAL AS FIRMA_GABINETE, i.ESTADO_FIRMA_DIGITAL AS FIRMA_INVENTARIO
FROM Contabil AS d INNER JOIN registro_producion_documental AS i
  ON i.ID_REGISTRO_PRODUCION_DOCUMENTAL = d.ID_INVENTARIO_DOCUMENTAL
WHERE d.ID = 19263 AND i.ID_REGISTRO_PRODUCION_DOCUMENTAL = 26393;
