# APIs de permisos por perfil — contexto y bootstrap

Estado: prompt y SQL preparados para revisión e implementación; APIs **sin implementar**. SCRUM pendiente. La entrega no ejecuta cambios en bases reales ni publica repositorios.

## Archivos

- [Prompt BE-04](PROMPT-BE-04-API-ASIGNAR-REVOCAR-PERMISOS-PERFIL.md): dos comandos HTTP, autorización viva, auditoría e idempotencia, pruebas y documentación.
- [SQL 01: bootstrap](Sql/01-bootstrap-permisos-gestion-rbac.sql): registra ADM_RBAC_ASIGNAR/REVOCAR y perfil ADMIN_SEGURIDAD_RBAC sobre tablas existentes. Asignación de primer operador desactivada por defecto; ensayo termina en ROLLBACK.
- [SQL 02: auditoría propuesta](Sql/02-auditoria-permisos-perfil.sql): tabla nueva necesaria para conservar revocaciones, motivos y replay sin falsear columnas de asignación. DDL separado, sin ejecución automática.

## Hallazgos del contexto existente

La revisión corresponde a archivos locales y sus hashes de evidencia, no a un inventario de una base de producción. Tabla/columnas se contrastaron con el [SQL base](../../Sql/01-admin-rbac-menu-base.sql) y el consumidor Repository RBAC.

| Tabla existente | Datos relevantes | Efecto de las APIs |
|---|---|---|
| adm_perfil | id_perfil unsigned AUTO_INCREMENT; codigo único; activo; auditoría creación/actualización | Lectura y validación del perfil destino; no crear/desactivar perfiles |
| adm_permiso | id_permiso unsigned AUTO_INCREMENT; codigo único; nombre, descripcion, modulo, activo; auditoría | Lectura de capacidad/permiso objetivo; no crear/desactivar permisos |
| adm_perfil_permiso | PK id_perfil/id_permiso; activo; asignado_en/por | Única relación de negocio que las APIs crean/reactivan o desactivan |
| adm_usuario_perfil | PK usuario/perfil; activo; asignado_en/por, revocado_en/por y motivo | Lectura de autoridad e impacto; no modificación desde estas APIs |
| remit_dest_interno | id_Remit_Dest_Int; identidad original de Gestión | Resolver operador autenticado; sin duplicar usuarios |
| adm_menu_permiso | Relación menú-permiso | Sin cambios; consume permisos efectivos de forma indirecta |
| ra_menu_principal | IdMenuPrincipal/IdPadre/ValueNode y opciones de navegación | Sin cambios; mostrar menú no concede la capacidad de administrar permisos |

Dos relaciones distintas: **permiso → perfil** corresponde a este prompt; **perfil → usuario** requiere otra API futura. El bootstrap puede vincular expresamente una persona para resolver la primera habilitación, pero no implementa esa segunda API.

Hallazgos que determinan el diseño:

1. AdministracionClaimsProvider emite perm para códigos ADM_ activos obtenidos del servidor. El SQL puede incorporar los códigos nuevos al modelo normalizado sin inventar un tipo de claim.
2. PermissionCatalogRegistry enumera GD/WF/WFD/RA; registrar SQL no crea las políticas nombradas de autorización. El prompt exige registrarlas explícitamente y probar su resolución.
3. CurrentUserService.HasPermission compara sin distinguir mayúsculas; RequireClaim estático y el proveedor de ADM tienen sus propias reglas. El contrato nuevo fija códigos canónicos y exige comprobar la cadena completa con token real.
4. El JWT ya emitido conserva claims hasta su renovación/expiración. Estas mutaciones sensibles requieren también autoridad viva, sin prometer invalidación automática para las demás APIs.
5. adm_perfil_permiso carece de revocado_por/en y motivo. logdocuarchi exige contexto documental (IdTran, gabinete y ruta), por lo que no se fuerza con datos ficticios. Se propone adm_rbac_evento de forma explícita y separada.
6. Las tablas adm_* no contienen empresa/tenant. Resolver alias no demuestra aislamiento entre organizaciones en una base compartida; el prompt limita operación a ámbito de DB validado.
7. DapperCrudEngine dispone de operaciones sobre conexión/transacción y variantes V2. El repositorio de lectura RBAC pierde detalle de causa al devolver SourceAvailable=false; no debe copiarse esa pérdida al nuevo flujo de escritura.

## Cómo usar el SQL de bootstrap

1. Revisar esquema real/aislamiento y permisos DBA. Abrir la base destino correcta y completar base esperada y operador Gestión existente en SQL/01. No se necesita usar números de otra instalación.
2. Dejar habilitar_primer_usuario=0 si solo se desean registrar capacidades y perfil. Con valor 1, proporcionar explícitamente el ID del primer administrador de ese destino y motivo. No se asigna el perfil ADMINISTRADOR general ni se añaden estos permisos a todos sus miembros.
3. Ejecutar el archivo completo como ensayo, con cliente que se detenga al primer error. Exigir precondiciones_ok=1 y revisar resultados; 0 significa rechazo aunque no exista excepción SQL. El ROLLBACK final revierte el ensayo.
4. Para persistir, preparar/revisar una copia con COMMIT final y repetir completa. No hacer COMMIT después del ensayo revertido. Mantener una ventana sin cambios administrativos concurrentes y verificar desde otra conexión.
5. Las relaciones existentes inactivas o definiciones incompatibles bloquean el bootstrap; no se reactivan silenciosamente. Repetir una instalación equivalente no cambia auditoría ni duplica relaciones.
6. SQL/02 es DDL adicional propuesto; requiere revisión/aplicación separada. La API no debe arrancar creando/reparando la tabla. Si ya existe, comparar esquema completo: IF NOT EXISTS no actualiza columnas.
7. Una vez implementada/desplegada la API y habilitado un operador, renovar login y comprobar claims y políticas reales. Hoy no existe un endpoint nuevo por haber escrito este SQL.

Reversión del bootstrap: conservar estado previo. Si se habilitó una persona nueva, revocar esa relación concreta con auditoría DBA antes de considerar desactivar el perfil/capacidad; revisar otros miembros y referencias. No borrar globalmente permisos ni la historia de eventos para «deshacer» una prueba. La revocación no borra los claims de JWT ya emitidos.

## Trazabilidad

Antecedentes: [guía base](../README.md), [BE-01](../PROMPT-BE-01-RBAC-PERSISTENCIA-ADMINISTRADOR.md), [BE-02](../PROMPT-BE-02-PERMISOS-CLAIMS-ADMINISTRADOR.md), [BE-03](../PROMPT-BE-03-MENU-DECLARATIVO-ADMINISTRADOR.md) y [manual operativo](../MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md). Esta carpeta conserva sus propios contratos/resultados; no cambia evidencia histórica.

ERR-01..08 y LEG-01..08 se transportan explícitamente a los repositorios ejecutores en el prompt. La revisión textual valida instrucciones, no APIs ejecutadas. Las pruebas del SQL, cuando consten en evidencias, corresponden únicamente a fixtures Docker y no certifican compatibilidad de todas las instalaciones ni del futuro backend.
