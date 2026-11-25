-- SCRUM-500: habilitación explícita para la prueba REAL-RA-01 solicitada por el usuario.
-- EJECUCIÓN MANUAL por el usuario en la base documental real acordada.
-- Compatible con MySQL 5.1. No agrega columnas, documentos, inventarios ni reglas.
-- Solo concede UTIL_RA_UPDATE_TIPOLOGIA al radicador 27; el login debe reemitir el JWT después.
-- Hay dos perfiles existentes para ese radicador: se actualizan ambos para conservar
-- la lectura First() existente. No se modifica ningún otro permiso ni la duplicidad.
-- La capacidad pertenece al radicador 27, relacionado actualmente con Gestión 32 y 141.

START TRANSACTION;

SELECT Usuario_Radicador_id_usuario, UTIL_RA_UPDATE_TIPOLOGIA
FROM perfilar_usuario_radicador
WHERE Usuario_Radicador_id_usuario = 27
FOR UPDATE;

SET @scrum500_relacion = (
    SELECT COUNT(*) FROM remit_dest_interno
    WHERE Id_Remit_Dest_Int = 141 AND Relacion_Id_Usuario_Radicacion = 27
);
SET @scrum500_documento = (
    SELECT COUNT(*) FROM Contabil
    WHERE ID = 16281 AND ENLASE = '2600496700166' AND ID_INVENTARIO_DOCUMENTAL = 23411
);
SET @scrum500_inventario = (
    SELECT COUNT(*) FROM registro_producion_documental
    WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL = 23411
      AND ID_DOCUMENTO_DOCUARCHI_ALMACEN = 16281 AND LOWER(NOMBRE_GABINETE) = 'contabil'
);
SET @scrum500_perfiles = (
    SELECT COUNT(*) FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario = 27
);
SET @scrum500_flags_validos = (
    SELECT COUNT(*) FROM perfilar_usuario_radicador
    WHERE Usuario_Radicador_id_usuario = 27 AND UTIL_RA_UPDATE_TIPOLOGIA IN (0, 1)
);

UPDATE perfilar_usuario_radicador
SET UTIL_RA_UPDATE_TIPOLOGIA = 1
WHERE Usuario_Radicador_id_usuario = 27 AND UTIL_RA_UPDATE_TIPOLOGIA = 0
  AND @scrum500_relacion = 1 AND @scrum500_documento = 1 AND @scrum500_inventario = 1
  AND @scrum500_perfiles = 2 AND @scrum500_flags_validos = 2;

SELECT ROW_COUNT() AS perfiles_actualizados,
       (@scrum500_relacion = 1 AND @scrum500_documento = 1 AND @scrum500_inventario = 1
        AND @scrum500_perfiles = 2 AND @scrum500_flags_validos = 2) AS precondiciones_coinciden;

SELECT Usuario_Radicador_id_usuario, UTIL_RA_UPDATE_TIPOLOGIA
FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario = 27;

COMMIT;

-- Resultado requerido: precondiciones_coinciden=1 y los dos flags en 1.
-- Si las precondiciones no coinciden, no se actualiza ningún permiso y se debe revisar el caso.
-- Este script NO cambia Certificacion Bancaria por Factura. Ese cambio se realizará
-- únicamente con el PATCH real supervisado y su comprobación HTTP/SQL posterior.
