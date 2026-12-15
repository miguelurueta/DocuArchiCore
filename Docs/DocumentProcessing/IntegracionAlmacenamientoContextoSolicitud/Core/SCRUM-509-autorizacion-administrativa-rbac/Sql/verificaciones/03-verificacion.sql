-- SOLO LECTURA: contraste desde una conexion independiente despues de COMMIT.
SELECT DATABASE() AS base_actual,VERSION() AS version_motor;
SELECT id_permiso,codigo,nombre,descripcion,modulo,activo,creado_en,creado_por,actualizado_en,actualizado_por FROM adm_permiso WHERE codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR') ORDER BY codigo;
SELECT codigo,COUNT(*) AS coincidencias FROM adm_permiso WHERE codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR') GROUP BY codigo HAVING COUNT(*)<>1;
SELECT p.codigo AS perfil,p.activo AS perfil_activo,pe.codigo AS permiso,pe.activo AS permiso_activo,pp.activo AS vinculo_activo,pp.asignado_en,pp.asignado_por FROM adm_perfil p JOIN adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE pe.codigo IN ('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR') ORDER BY p.codigo,pe.codigo;
SELECT codigo,nombre,descripcion,modulo,activo FROM adm_permiso WHERE codigo='ADM_OCR_ALMACENAMIENTO_CONSULTA';
-- Tres capacidades funcionales son independientes del permiso de visibilidad del menu.
