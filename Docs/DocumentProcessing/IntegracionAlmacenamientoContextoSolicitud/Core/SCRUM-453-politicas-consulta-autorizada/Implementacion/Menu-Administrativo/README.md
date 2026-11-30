# Registro del menu y acceso individual

Preparacion SQL incremental de SCRUM-453, posterior a la maqueta. Amplia la base
administrativa de SCRUM-361/362/363; no crea un segundo menu. Los archivos se
entregan para revision y ejecucion manual del DBA. No se ejecutaron contra una
base de desarrollo o produccion ni se asigno acceso a un usuario real.

## Archivos y resultado

- [02: jerarquia y perfil de consulta del menu](../../../../../../Architecture/Administracion/Sql/02-admin-menu-procesamiento-documental-ocr.sql).
- [03: asignacion individual](../../../../../../Architecture/Administracion/Sql/03-admin-menu-asignacion-usuario.sql).
- [Base anterior, que no se reescribe](../../../../../../Architecture/Administracion/Sql/01-admin-rbac-menu-base.sql).
- [Guia administrativa](../../../../../../Architecture/Administracion/Core/README.md).
- [Implementacion previa de RBAC](../../../../../../Administracion/Seguridad/Core/SCRUM-361-rbac-administrador/01-Resumen.md).
- [Integracion previa del JWT](../../../../../../Administracion/Seguridad/Core/SCRUM-362-permisos-claim-base-administracion/01-Resumen.md).
- [QA previo y pendientes de aceptacion integral](../../../../../../Administracion/Seguridad/Core/SCRUM-364-rbac-administrador/05-Pruebas.md).

```text
Administrador                         ADM-PR-00 (existente)
|-- Procesamiento documental          ADM-PDOC-01 (nuevo, Orden 10)
|   `-- OCR de almacenamiento         ADM-PDOC-OCR-01 (nuevo, Orden 10)
|-- Contexto Historico                ADM-CTX-HIST-01 (existente, Orden 20)
`-- Terceros                          ADM-TER-01 (existente, Orden 30)
    `-- Indice de homonimia           ADM-TER-HOM-01 (existente)
```

Se conservan IDs y rutas previos. Solo se agregan dos nodos y se ajusta el orden
de los tres hijos conocidos de Administrador. Otros dominios existentes se
conservan; el dibujo representa estas opciones, no exige borrar otras.

El script 02 registra `ADM_OCR_ALMACENAMIENTO_CONSULTA` y lo asocia tanto al
contenedor de procesamiento como a su hoja OCR. Es un permiso nuevo de menu.
El perfil nuevo `ADMIN_MENU_CONSULTA` contiene exactamente:

| Permiso | Visibilidad prevista |
|---|---|
| ADM_MENU_VER | Administrador |
| ADM_CTX_HIST_CONSULTA | Contexto Historico |
| ADM_TERCEROS_HOMONIMIA_CONSULTA | Terceros e Indice de homonimia |
| ADM_OCR_ALMACENAMIENTO_CONSULTA | Procesamiento documental y OCR |

No se modifica `ADMINISTRADOR`, no se asignan usuarios en 02 y no se agregan
permisos CONFIG/OPERAR. El usuario conserva todos los permisos de sus perfiles
anteriores: asignar este perfil no convierte una cuenta con mayores privilegios
en una cuenta de solo lectura.

## Preparacion del ambiente y del usuario

1. Conectarse a la base correspondiente al `DefaultDbAlias` que resuelve el
   servidor para la sesion objetivo. No elegir una base por el nombre visible
   de la empresa ni enviar el alias desde React.
2. Verificar las siete tablas existentes, sus claves, tipos, charset e InnoDB
   frente al SQL base. El chequeo automatico de 02 confirma existencia/motor,
   nodos y asociaciones; no certifica todo el DDL de una base legacy.
3. Conservar una exportacion previa de los seis nodos si existen, sus
   asociaciones, el perfil `ADMIN_MENU_CONSULTA` si existe y cualquier
   asignacion del usuario a ese perfil. Incluir `Orden` previo de Historico y
   Terceros. Registrar ambiente, fecha, responsable y hash de ambos scripts.
4. Confirmar que 900004 y 900005 estan libres/reservados; cambiar los parametros
   si colisionan. No usar `MAX(id)+1`. Si el ValueNode ya existe se conserva su
   ID, aunque sea distinto de esos valores propuestos. Ejecutar sin cambios
   administrativos concurrentes.
5. Resolver localmente los IDs de usuario y operador con una consulta acotada:

```sql
SET @login_objetivo = 'REEMPLAZAR_LOGIN';
SELECT id_Remit_Dest_Int, Login_Usuario, Estado_Usuario
FROM remit_dest_interno
WHERE Login_Usuario = @login_objetivo;
```

Exigir una identidad inequívoca, habilitada para iniciar sesion segun las reglas
del ambiente. Repetir para el operador responsable. No consultar columnas de
claves ni copiar datos personales a evidencias versionadas. El ID requerido es
`remit_dest_interno.id_Remit_Dest_Int`; no es el ID de Workflow, Radicacion ni
DocuArchi documental.

## Aplicar y verificar

1. En **02**, completar `@menu_bd_esperada` y `@menu_id_operador_gestion`.
   Ejecutar el archivo completo primero como ensayo: su `ROLLBACK` final
   revierte los cambios. Debe devolver `precondiciones_ok = 1`, seis nodos,
   dos asociaciones OCR y cuatro permisos en el perfil nuevo.
2. Si el ensayo no tiene errores, cambiar solamente el `ROLLBACK` final por
   `COMMIT` en la copia que ejecuta el DBA y ejecutar de nuevo. Verificar las
   consultas finales despues del commit desde otra conexion.
3. En **03**, completar `@menu_bd_esperada`, `@menu_id_usuario_gestion`,
   `@menu_id_operador_gestion` y un motivo trazable al cambio. Ensayar con
   `ROLLBACK`; exigir `asignacion_ok = 1` y una relacion con `activo = 1`.
4. Si es correcto, aplicar 03 con `COMMIT` y verificar desde otra conexion.
   Si la relacion estaba revocada, no se reactiva por defecto: revisar su
   historia y establecer `@menu_reactivar_asignacion = 1` solo tras autorizar
   esa reactivacion. El registro anterior debe quedar en la evidencia DBA;
   la PK actual admite una sola relacion por usuario/perfil y no es un
   historial completo de todos sus ciclos.
5. **Cerrar sesion e iniciar sesion de nuevo en Gestor Documental**. Cambiar
   SQL no modifica un JWT ya emitido. Comprobar solo la presencia de los cuatro
   permisos esperados sin registrar ni compartir el token completo.
6. Recargar la pagina para descartar el menu en cache de React Query
   (`dashboard-menu`, staleTime de cinco minutos). Inspeccionar la respuesta
   de `POST /api/Menu/inicioMenu`: debe contener los seis nodos con sus padres.
   El Sidebar los dibuja recursivamente y ordena cada nivel por `Orden`.

Ejecutar en una sola conexion por archivo y configurar el cliente SQL para
detenerse al primer error. Ante cualquier error, ejecutar `ROLLBACK`; no
continuar hasta un `COMMIT`. No usar un cliente con opcion de continuar ante
errores. Si `precondiciones_ok = 0`, 02 omite todas sus escrituras: no interpretar
los SELECT de registros anteriores como una instalacion exitosa. En 03,
`asignacion_ok = 1` con una relacion revocada sigue sin conceder acceso mientras
el operador no apruebe reactivarla; revisar tambien `activo` y el SELECT final.

## Limites encontrados al contrastar codigo

| Componente inspeccionado | Comportamiento vigente e implicacion |
|---|---|
| MenuL.InicioMenuPrincipal | Gestor Documental consulta sin filtro de tipo; Workflow consulta WF y Contenedor DA. Los nodos ADM no llegan al filtro RBAC en estos dos ultimos contextos. Este SQL no cambia esa restriccion. |
| MenuR.SolicitaEstructuraMenuPrincipal | Lee ra_menu_principal, filtra TipoModulo cuando se informa y ordena por padre/orden. No forzar nuevos nodos como WF/DA: deben seguir siendo ADM para conservar el tratamiento administrativo. |
| MenuL.ApplyDeclarativeMenuPermissionsAsync | Requisitos OR por nodo; conserva ancestros de hijos visibles. Tener ADM_MENU_VER no concede permisos de hojas. Un contenedor con permiso propio puede permanecer sin hijos; no atribuir al codigo una poda incondicional de todos los contenedores vacios. |
| RbacPermissionRepository | Exige asignacion, perfil, relacion perfil-permiso y permiso activos; usa DefaultAlias. Una asociacion de menu adicional introduce OR, no AND. |
| InicioModuloGestorL y AdministracionClaimsProvider | El login resuelve ADM_* desde usuario de gestion y alias del servidor; el cambio se refleja en un JWT nuevo. |
| React buildMenuTree y Sidebar | Soportan varios niveles, orden e iconos genericos. No requieren un if especial para OCR. |
| React routes.tsx | No contiene todavia las rutas de Administrador. El SQL puede hacer visible el item, pero no instala sus pantallas. Completar FE-01 antes de presentar enlaces como funcionales. |
| StorageProcessingAdministrationService y StorageProcessingBackfillService | Las APIs administrativas storage siguen comprobando gd.manager.configuracion, no ADM_OCR_ALMACENAMIENTO_CONSULTA. El nuevo claim no concede esas APIs ni demuestra acceso de solo lectura. |

Ruta OCR reservada en este incremento:
`/dashboard/administrador/procesamiento-documental/ocr-almacenamiento`.
Coincidir exactamente al implementar FE-01 y el modulo. Se conservan las rutas
de Historico y Homonimia del SQL base. No apuntar el menu productivo al HTML de
la maqueta ni modificar el contrato de `/api/Menu/inicioMenu`.

La consulta documental texto/search mantiene sus permisos de gabinete/documento.
Antes de integrar las acciones reales debe resolverse el contrato administrativo
de permisos del backend. No agregar `gd.manager.configuracion` a este perfil
para simular una separacion de consulta/operacion que la API aun no implementa.

## Diagnostico cuando no aparece

| Resultado | Revision |
|---|---|
| No hay cuatro permisos en SQL | Revisar asignacion, perfil, relaciones y permisos activos en la misma base del alias. |
| SQL correcto pero JWT no tiene ADM_* | Nuevo login Gestor Documental; revisar identidad de gestion y disponibilidad de la fuente RBAC. No editar claims en localStorage. |
| JWT correcto pero API no devuelve nodos | Revisar tipo de sesion, base/alias, VisibleNode y asociaciones activas; esquema incompatible falla cerrado. |
| API devuelve nodos pero Sidebar no cambia | Recarga completa, cache dashboard-menu, padres/IDs/Orden y build desplegado. |
| Menu visible pero pagina no abre | FE-01 y rutas/pantallas administrativas pendientes; SQL no resuelve el routing. |
| Pantalla abre pero storage responde 403 | El permiso administrativo actual de storage es independiente del nuevo permiso de menu. |

## Reversion y evidencia

Un ensayo se revierte con ROLLBACK. Tras un commit, restaurar exactamente el
orden anterior desde la exportacion. Si los nodos OCR se crearon por este
cambio y se retira la opcion, deshabilitarlos con VisibleNode=0; no borrar
registros historicos. Si ya existian, restaurar su estado previo.

Para retirar una concesion creada por 03, desactivar exclusivamente esa relacion
usuario/perfil y registrar `revocado_en`, `revocado_por` y motivo con IDs del
ambiente. Una relacion que ya existia no debe revocarse como efecto lateral del
rollback de este cambio. Nunca desactivar globalmente el perfil/permiso para
revertir el acceso de una sola persona. Nuevo login para verificar la revocacion;
el JWT anterior no cambia por este SQL.

Conservar scripts ejecutados/hash, ambiente, responsable, resultados, snapshots
previos y reversion prevista sin tokens ni datos personales. La verificacion
aislada esta en [verificar-sql-menu.mjs](verificar-sql-menu.mjs) y su reporte en
`Evidencias/verificacion-sql-menu.json`. Los ensayos sinteticos no certifican el
DDL, datos ni despliegue real de otro ambiente, ni son E2E de login/API/React.

Esta entrega prepara SQL y procedimiento; no modifica metodos C#, contratos
HTTP ni manejo de errores API. La revision documental se limita a estos archivos
y las fuentes de contexto registradas en el reporte; no reutiliza PASS previos
de SCRUM-453 para certificar este incremento ni agrega trabajo a CI.
