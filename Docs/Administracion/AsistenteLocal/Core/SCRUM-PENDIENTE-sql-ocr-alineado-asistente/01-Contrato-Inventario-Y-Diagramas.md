# Contrato, inventario y revisión del SQL manual OCR

## Alcance

Repositorio: DocuArchiCore. Fuentes documentadas: 00/02/03/04 de `Docs/Architecture/Administracion/Sql`, prueba `Tools/administracion-local/tests/sql-ocr-alineado.mjs`, entrada histórica `verificar-sql-menu.mjs`, manual RBAC y procedimiento SCRUM-453 actualizados. Contexto: SQL base 01 sin cambios, catálogo `administracion-ocr.json`, generador `PaquetesSql.ps1` y modelo `DesplieguesRbac.ps1`. Solo se leen; su comportamiento no se recertifica.

Excluidos: UI/asistente/generador sin cambios, backend/DTOs/C#, bases reales, APIs, login y rutas/pantallas React. Motivo: actualización de provisionamiento manual. Única pieza React ejecutada en QA: `buildMenuTree` existente, mediante transpilación local, para verificar forma/orden de árbol. No equivale a renderizar o autenticar la aplicación.

LEG-01..08 no aplica: no C# nuevo/modificado. ERR-01..08 no aplica: no API nueva ni cambio de contrato/errores HTTP. DOC-01..08 guía la revisión manual: alcance explícito, vistas requeridas, símbolos reales, inventario, casos y evidencia actual; no se declara certificación automatizada Roslyn DOC v1 para SQL/JS.

## Contrato SQL

| Archivo | Entradas declaradas | Resultado y restricciones |
|---|---|---|
| 00 prevalidación | `@menu_bd_esperada`: texto, marcador bloqueado; `@menu_id_operador_gestion`: entero positivo resuelto en destino | Abre transacción; establece `@menu_precondiciones_ok` 0/1 y `@menu_plan_validado` versión/base/operador o NULL. Cuatro tablas InnoDB necesarias, índices completos, autoincrementos, raíz y permiso/vínculo base, equivalencia completa de menús/permiso y vínculos compatibles. No crea registros. |
| 02 creación | Variables habilitadas por 00 en la misma conexión y versión | Cinco INSERT condicionales: permiso, contenedor, pantalla y dos vínculos. Sin IDs explícitos ni perfiles/usuarios/UPDATE de órdenes. Consume marca y termina ROLLBACK; COMMIT solo en copia revisada, repitiendo ambos pasos. |
| 04 verificación | Base seleccionada por el operador | Tres consultas de lectura: dos nodos, permiso y vínculos. No comprueba autenticación ni pantalla/API. |
| 03 asignación opcional | Base, operador, usuario, código de perfil elegido, motivo y dos opciones 0/1 | Exige perfil y dos permisos mínimos activos. Extras activos requieren confirmación. INSERT idempotente de relación y UPDATE únicamente si está revocada y se aprueba reactivar. Conserva datos de revocación y otras personas; ensayo ROLLBACK. No crea perfiles/permisos. |

Los parámetros son variables SQL de sesión, no DTOs ni datos enviados desde React. Los textos marcador/NULL impiden aplicar sin completar. La identidad de auditoría debe resolverse en cada destino: no se versiona el ID real de una persona. El cliente debe detenerse ante errores; un error intermedio no se interpreta como una instalación correcta y exige rollback. No ejecutar 00 dentro de otra transacción ni mantener cambios administrativos concurrentes. No existe locking/fingerprint completo en esta pareja estática; el asistente ofrece planes particulares del destino.

## Inventario incremental

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción/dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Script SQL nuevo | Docs/Architecture/Administracion/Sql/00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql | No aplica | SET @menu_precondiciones_ok, SET @menu_plan_validado | base:string, operador:int | Variables/SELECT diagnóstico | Valida solo dependencias OCR y equivalencia; catálogo, information_schema, cuatro tablas |
| DocuArchiCore | Script SQL modificado | Docs/Architecture/Administracion/Sql/02-admin-menu-procesamiento-documental-ocr.sql | No aplica | SET @menu_precondiciones_ok; cinco INSERT; ROLLBACK | Variables de 00 | Filas transaccionales temporales o confirmadas en copia | AUTO_INCREMENT y búsqueda por ValueNode/codigo; marca consumible |
| DocuArchiCore | Script SQL modificado | Docs/Architecture/Administracion/Sql/03-admin-menu-asignacion-usuario.sql | No aplica | SET @menu_codigo_perfil; SET @menu_confirmar_permisos_adicionales; SET @menu_asignacion_ok; INSERT/UPDATE | Variables documentadas arriba | SELECT/asignación condicionada | Perfil existente elegido y reactivación explícita; cinco tablas transaccionales |
| DocuArchiCore | Script SQL nuevo | Docs/Architecture/Administracion/Sql/04-admin-menu-procesamiento-documental-ocr-verificacion.sql | No aplica | Tres SELECT | Ninguno; base de conexión | Resultsets | Solo consulta datos OCR |
| DocuArchiCore | Función QA nueva | Tools/administracion-local/tests/sql-ocr-alineado.mjs | No aplica | docker | args:string[], input:string opcional | string o Error | CLI con timeout; imagen local y contenedor propio |
| DocuArchiCore | Función QA nueva | Misma ruta | No aplica | reset | opciones:{unsigned:boolean=false}={} | undefined | Provisiona fixture en DB efímera; variante unsigned adapta únicamente FK del fixture al tipo real de la PK |
| DocuArchiCore | Función QA nueva | Misma ruta | No aplica | profile | extra:boolean=false | undefined | Prepara exclusivamente perfil sintético QA para probar 03; no es un generador productivo |
| DocuArchiCore | Función QA nueva | Misma ruta | No aplica | test | name:string, run:function, options:objeto opcional | undefined | Reset/ejecución/aserciones por caso, reporte |
| DocuArchiCore | Función QA nueva | Misma ruta | No aplica | conflict | change:function | undefined | Exige diagnóstico BLOQUEADO y conservación de filas/estado |
| DocuArchiCore | Helpers QA nuevos | Misma ruta | No aplica | read, sql, query, count, prepared, committed, apply, state, menuState, assign, member | Según JS: nombre/texto/tabla:string; apply(pre:string=...,create:string=...,tail:string=''); assign(text:string=...) | string; count:number | Lecturas locales, SQL sintético y comparación de estados; sin credenciales de aplicación |
| DocuArchiCore | Entrada QA modificada | Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/verificar-sql-menu.mjs | No aplica | import dinámico | Ninguno | Promise de módulo | Mantiene comando previo y deriva a la prueba vigente, sin sobrescribir evidencia histórica |
| DocuArchiCore | Guías modificadas | Docs/Architecture/Administracion/Core y procedimiento SCRUM-453 | No aplica | Manual, README base, README procedimiento | No aplica | Markdown | Distinguen scripts estáticos, paquetes del asistente y perfil/asignación opcionales |

No hay métodos/clases/constructores C# nuevos. Las tablas son entidades persistentes existentes, no clases inventadas. El inventario QA agrupa helpers de prueba explícitamente; no declara cobertura semántica del resto del repositorio.

## Casos de uso y errores

| Caso | Actor/precondiciones | Principal y resultado | Alternativas/errores | Evidencia |
|---|---|---|---|---|
| UC-01 Crear navegación | DBA, raíz/permiso base y esquema compatible, responsable del destino | 00 correcto → 02 → ensayo o aplicación revisada; dos nodos, permiso y dos vínculos | Sin 00, parámetros, base/operador cambiados o marca consumida: no crea. Error SQL intermedio: cliente se detiene y revierte al cerrar conexión. | Pruebas de aislamiento, prevalidación, rollback/commit y error intermedio |
| UC-02 Conservar equivalentes | DBA, registros OCR preexistentes | Repetir pareja conserva IDs/auditoría, perfiles y órdenes ajenos | Nombre/icono/acceso/orden/permiso distintos, ruta ocupada, revocación o vínculos extra: BLOQUEADO sin sobrescribir | Pruebas de equivalencia y conflicto por campo |
| UC-03 Preparar perfil | Operador del asistente, decisión explícita | Catálogo OCR → crear/reutilizar → Incluir perfil → paquete revisado | No incluir perfil permite navegación sin perfil; perfil anterior no se borra | Contexto de asistente vigente; este ajuste no modifica ni recertifica su UI |
| UC-04 Asignar individuo | DBA, perfil elegido existente, persona/responsable destino y permisos mínimos activos | 03 revisado → ensayo/aplicación; conserva auditoría y otras relaciones | Perfil omitido/inactivo, mínimos revocados o extras sin confirmar: bloqueado; relación revocada permanece salvo opción explícita | Pruebas de asignación, extras, auditoría y reactivación |
| UC-05 Verificar resultado | DBA/QA, COMMIT previo | 04 consulta datos; función React arma tres niveles conservando orden anterior | SQL no demuestra login, menú HTTP real, ruta desplegada ni autorizaciones de APIs | Pruebas de catálogo/árbol; verificaciones runtime quedan separadas |

## Cuatro vistas requeridas

Se exigen estas cuatro vistas independientemente de diagramas anteriores: estructura de dependencias, secuencia de ejecución, integridad de datos y estados del ensayo. No se inventa un diagrama de clases porque no se añaden clases. code_* apunta a scripts/variables/tablas inventariadas; external_dba es actor autorizado externo; concept_* explica transacción/estado, no símbolos de código.

```mermaid
flowchart LR
  external_dba["DBA [external]"] --> code_pre["00 prevalidacion.sql [code]"]
  code_pre --> code_estado["@menu_plan_validado [code]"]
  code_estado --> code_crear["02 creacion.sql [code]"]
  code_crear --> code_verificar["04 verificacion.sql [code]"]
  external_dba --> code_asignar["03 asignacion-usuario.sql [code]"]
  concept_perfil["Perfil preparado explícitamente [concept]"] --> code_asignar
```

```mermaid
sequenceDiagram
  actor external_dba as DBA [external]
  participant code_pre as 00 prevalidacion.sql [code]
  participant code_crear as 02 creacion.sql [code]
  participant code_verificar as 04 verificacion.sql [code]
  external_dba->>code_pre: Base y responsable; ejecutar completo
  code_pre-->>external_dba: precondiciones_ok y transacción abierta
  alt Correcto
    external_dba->>code_crear: Ejecutar en misma conexión
    code_crear-->>external_dba: INSERT condicionales, consumir marca y ROLLBACK por defecto
    external_dba->>code_pre: Tras revisión: repetir completo
    external_dba->>code_crear: Copia revisada con COMMIT final
    external_dba->>code_verificar: Consultar desde otra conexión
  else Bloqueado o error
    external_dba->>code_pre: ROLLBACK; detenerse y revisar
  end
```

```mermaid
flowchart LR
  code_menu["ra_menu_principal [code]"] -->|IdPadre lógico| code_menu
  code_mp["adm_menu_permiso [code]"] --> code_menu
  code_mp --> code_permiso["adm_permiso [code]"]
  code_pp["adm_perfil_permiso [code]"] --> code_permiso
  code_pp --> code_perfil["adm_perfil [code]"]
  code_up["adm_usuario_perfil [code]"] --> code_perfil
  code_up --> code_persona["remit_dest_interno [code]"]
  code_menu --> concept_ocr["02: dos nodos, un permiso, dos vínculos [concept]"]
  code_up --> concept_opcional["03: asignación individual opcional [concept]"]
```

```mermaid
flowchart TD
  concept_inicio["Sin habilitación [concept]"] -->|00 correcto| concept_abierto["Transacción validada [concept]"]
  concept_abierto -->|02 ensayo| concept_revertido["Filas revertidas y marca consumida [concept]"]
  concept_revertido -->|Repetir 00 y copia 02 con COMMIT| concept_aplicado["Filas persistidas [concept]"]
  concept_abierto -->|Error y ROLLBACK| concept_revertido
  concept_inicio -->|02 aislado| concept_inicio
  concept_aplicado -->|04 consulta| concept_comprobado["Resultado SQL observado [concept]"]
```

Las flechas de integridad indican relaciones existentes; `IdPadre` es jerarquía lógica, no una FK declarada por este cambio. La auditoría usa responsables de `remit_dest_interno` mediante las columnas existentes; 02 no redefine claves ni tipos. No se representa autenticación/API como si se hubiera probado.

## Evidencia vigente y límites

El reporte `evidencias/verificacion-sql-menu.json` registra motor/imagen/casos/fuentes SHA256 y eliminación del contenedor. `evidencias/revision-local.json` contrasta documentos/enlaces/inventario y hashes actuales, con revisión manual ligada al sourceDigest. Se conservan reportes históricos sin reutilizar su PASS para fuentes nuevas.

Comandos: `node Tools/administracion-local/tests/sql-ocr-alineado.mjs`, `node --check` sobre la prueba y entrada histórica, `openspec.cmd validate admin-sql-ocr-alineado-asistente --strict`. Sin compilación API, escrituras en destinos reales, CI, publicación ni despliegue. El PASS funcional es de los casos declarados y no certifica seguridad runtime completa, MySQL 5.1 ejecutado o totalidad del DDL legacy.
