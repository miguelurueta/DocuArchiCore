-- CONSULTA: despues de COMMIT y preferentemente desde otra conexion al destino confirmado.
-- Tambien puede ejecutarse entre los INSERT y el ROLLBACK del ensayo para revisar cambios temporales.
-- No acredita login, pantalla React ni autorizacion de APIs OCR.
SELECT IdMenuPrincipal,NombreModulo,ValueNode,IdPadre,Orden,VisibleNode,UrlNode
FROM ra_menu_principal WHERE BINARY ValueNode IN (BINARY 'ADM-PDOC-01',BINARY 'ADM-PDOC-OCR-01')
ORDER BY IdPadre,Orden;

SELECT codigo,nombre,descripcion,modulo,activo FROM adm_permiso
WHERE BINARY codigo=BINARY 'ADM_OCR_ALMACENAMIENTO_CONSULTA';

SELECT m.ValueNode,p.codigo,mp.activo FROM adm_menu_permiso mp
JOIN ra_menu_principal m ON m.IdMenuPrincipal=mp.id_menu_principal
JOIN adm_permiso p ON p.id_permiso=mp.id_permiso
WHERE BINARY m.ValueNode IN (BINARY 'ADM-PDOC-01',BINARY 'ADM-PDOC-OCR-01')
ORDER BY m.ValueNode,p.codigo;
-- Esperado: dos nodos, un permiso activo y dos vinculos activos a ese permiso.
