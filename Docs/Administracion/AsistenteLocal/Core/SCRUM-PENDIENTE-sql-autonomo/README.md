# Archivos SQL autónomos del asistente local

Corrección D-16/RQ-46..48 y tareas18 del [cambio OpenSpec](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). Identificador SCRUM pendiente de asignación; no se inventa un ticket ni se modifica Jira.

Antecedentes preservados: [implementación original](../SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md), [separación de prevalidación](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md), [ensayo/aplicación](../SCRUM-PENDIENTE-sql-ensayo-aplicacion/README.md) y [variables de personas](../SCRUM-PENDIENTE-variables-personas-sql/README.md). Sus resultados son históricos para sus fuentes; no acreditan esta modificación. Este incremento sustituye su protocolo de conexión compartida únicamente para paquetes nuevos.

## Operación

Los seis archivos conservan sus nombres y fileId. El manifiesto de los paquetes nuevos identifica `templateVersion: 4`. Los archivos descargados anteriormente permanecen inmutables: generar un paquete nuevo después de reiniciar el asistente actualizado. No mezclar archivos o fragmentos de paquetes diferentes.

| Archivo | Configuración y ejecución |
|---|---|
| 00-prevalidacion.sql | Diagnóstico opcional: declara personas, inicia su transacción, comprueba el destino y termina en ROLLBACK. No deja una autorización para otros archivos. |
| 01-resumen.html | Informe offline con alcance, impacto e instrucciones actuales. No ejecuta SQL. |
| 02-ensayo.sql | Autónomo: declara personas, inicia transacción, revalida esquema/estado/personas, ejecuta el DML solicitado si corresponde y termina en ROLLBACK. |
| 02-aplicacion.sql | Autónomo: la misma validación y DML que el ensayo; termina en COMMIT. Puede ejecutarse sin00 y después de un ensayo en una conexión distinta. |
| 03-verificacion.sql | Declara sus personas y consulta los registros; puede ejecutarse desde una conexión nueva. No aplica cambios. |
| manifiesto.json | Descriptores, tamaños y hashes de cinco contenidos. No se incluye a sí mismo. |

Al principio de **cada archivo SQL** aparece el bloque editable:

```sql
-- Ejemplo ficticio: usar un ID activo del destino.
SET @responsable_id := 141;
SET @usuario_destinatario_id := NULL;
```

Responsable es el autor de las nuevas auditorías, no el usuario de conexión MySQL. Destinatario solo puede configurarse cuando el plan incluye una asignación individual autorizada de prueba; en los demás planes debe permanecer NULL. Cambiar el destinatario no habilita una asignación ausente del plan. Los valores predeterminados de cada archivo proceden del plan, no de variables dejadas por otro archivo: si se editan al aplicar, configurar esos mismos valores en03 para verificar.

Ejecutar **el archivo completo** elegido en una conexión dedicada sin transacciones pendientes y con un cliente que se detiene al primer error. Cada02 inicia su transacción: no intercalar COMMIT, ROLLBACK u otras operaciones antes de su final. Ante un error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT. `precondiciones_ok=0` impide el DML y devuelve los códigos de comprobaciones fallidas. Un resultado1 no elimina la obligación de detenerse ante errores posteriores. No se promete atomicidad si el cliente ignora errores.

No hace falta ejecutar00 antes de02, conservar la conexión de00, repetir00 tras el ensayo ni editar terminadores. La longitud total del archivo puede aumentar porque cada02 contiene sus propias guardas: las consultas se separan para poder revisarlas y localizar fallos, sin quitar controles para reducir bytes.

## Validaciones y límites

`Crear-ComprobacionesSqlRbac` inicializa el control de ejecución y emite una sentencia por comprobación; cada bloque tiene código C0001, C0002… identificable dentro de ese paquete. Acumula los códigos fallidos y muestra el resultado global. Ya no existe un IF que agrupe todas las condiciones ni un UNION ALL con todas las columnas. `Crear-CondicionesEsquemaAcotadoSqlRbac` compara columnas individualmente; `Crear-PredicadoFilaRbac` distribuye predicados en líneas.

Se conservan base/versión, motores, columnas/tipos/nullabilidad/longitudes/charset, índices necesarios, filas relevantes, equivalencia, cierre de relaciones y miembros, personas activas, expectativas del destinatario y controles de auditoría/idempotencia. Los cambios de perfil y sus eventos siguen en la misma transacción del02. Los INSERT conservan su orden: permisos/perfiles, menús padres antes de hijos, relaciones, eventos, asignación y ordenación explícita. No se promete independencia de cada INSERT respecto de sus referencias.

La validación se repite **dentro de cada02**, para detectar cambios posteriores al diagnóstico. No bloquea toda actividad concurrente de otros DBA: continúa siendo necesaria una ventana operativa controlada. No se añade DDL, ejecución SQL por HTTP, autenticación de producto ni cambios a JWT. El verificador HTTP conserva los IDs del plan original y puede indicar divergencia si el DBA editó personas;03 usa los valores configurados en su propio bloque.

## Alcance e inventario

Repo DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/src/PaquetesSql.ps1`, `src/AlcancePlanRbac.ps1`, `src/InformesHtml.ps1`, `asistente.html`, `plantillas.js`, `perfiles.js`, `ayuda-campos.js`, `ayuda-perfiles.html` y README de operación. Contexto: modelos PlanRbac/DesplieguesRbac/PerfilesRbac y transporte ServidorLocal/ConsultasRbac. Se excluyen APIs productivas, fuentes C#, repos hermanos, CI y bases reales porque no se modifican ni se ejecutan. Los SQL estáticos históricos de `Docs/Architecture/Administracion/Sql` no son salidas de este generador y conservan su propio procedimiento.

Las rutas de la tabla son relativas a `Tools/administracion-local/src/`. Clase/interfaz: **No aplica** en todos los casos. No hay DTO, constructor, propiedad ni atributo C# nuevo. Tipos PowerShell sin declaración son objetos dinámicos. DOC-01..08 se contrastan manualmente para PS/JS/SQL; no se atribuye certificación Roslyn. LEG-01..08 C# y ERR-01..08 de nuevas APIs no aplican: no cambia código C#, rutas, peticiones/respuestas HTTP, autorización, serialización ni manejo de errores. Cambian bytes de los archivos descargados, versión del contenido SQL y textos de operación; se conservan controles y contratos HTTP existentes.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-PredicadoFilaRbac | Campos:objeto; VersionServidor:string; Excluir:string[] | string | Compara fila exacta/null y separa AND por líneas; Convertir-ValorSqlRbac. |
| DocuArchiCore | Nueva | PaquetesSql.ps1 | No aplica | Crear-ConfiguracionPersonasSqlRbac | Plan:objeto | Secuencia de string | Declara responsable/destinatario locales al archivo; Convertir-ValorSqlRbac. |
| DocuArchiCore | Nueva | PaquetesSql.ps1 | No aplica | Crear-ComprobacionesSqlRbac | Plan:objeto | Secuencia de string | Inicializa y revalida; códigos de fallo por condición; Obtener-RegistrosSqlPlanRbac/Crear-CondicionesSnapshotSql. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-SqlPrevalidacionRbac | Plan:objeto | string | Configura, diagnostica y cierra transacción con ROLLBACK. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-SqlOperacionRbac | Plan:objeto; Modo:string ensayo/aplicacion | string | Configura/revalida/aplica dentro de transacción propia; generadores de configuración/comprobaciones y registros. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-SqlVerificacionRbac | Plan:objeto | string | Configuración propia y consultas por personas/códigos/eventos del plan. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Exportar-PaqueteRbac | Estado:objeto; Sesion:objeto; Solicitud:objeto | objeto | Publicación atómica de seis archivos con hashes; manifiesto versión4, validación/exportación existente. |
| DocuArchiCore | Modificada | AlcancePlanRbac.ps1 | No aplica | Crear-CondicionesEsquemaAcotadoSqlRbac | Alcance:objeto; VersionServidor:string | string[] | Compara metadatos por columna sin UNION masivo; Crear-PredicadoFilaRbac/Convertir-ValorSqlRbac. |
| DocuArchiCore | Modificada | InformesHtml.ps1 | No aplica | Crear-InformeHtmlRbac | Plan:objeto | string | Instrucciones de archivos autónomos; Obtener-PlanPublico y codificación HTML existentes. |

Los wrappers `Crear-SqlEnsayoRbac(Plan)` y `Crear-SqlAplicacionRbac(Plan)` conservan su firma y llaman `Crear-SqlOperacionRbac(Plan, Modo)`. Se elimina `Obtener-IdentidadEjecucionSqlRbac(Plan)`, función interna sin consumidores restantes, porque ya no se transporta autorización entre archivos. Las tres áreas UI mantienen sus funciones/entradas: solo cambian textos de operación.

## Casos de uso

| Caso | Actor y precondiciones | Principal y resultado | Alternativas y errores |
|---|---|---|---|
| UC-AUTO-01 Diagnosticar | DBA; plan exportado; conexión dedicada | Configura00, lo ejecuta y obtiene resultado; cierra con ROLLBACK | Fallo identifica códigos; no escribe ni habilita02; error SQL exige ROLLBACK. |
| UC-AUTO-02 Ensayar y aplicar | DBA; paquete nuevo; cliente con parada al error | Configura02-ensayo y ejecuta; revierte. En otra conexión configura02-aplicacion, revalida y confirma | Puede omitir ensayo/00; conflicto, persona o esquema inválidos bloquean DML; error DML revierte al abortar cliente. |
| UC-AUTO-03 Verificar personas | DBA; aplicación revisada y valores conocidos | Configura03 con valores aplicados; consulta desde conexión nueva | HTTP conserva plan original; editar personas puede producir divergencia HTTP, no se inventa sincronización. |
| UC-AUTO-04 Repetir y detectar conflicto | DBA; mismo paquete o destino cambiado | Repetición equivalente preserva IDs/auditoría; condiciones se calculan otra vez | Evento/relación incompatible o modificación después de00 bloquea; revisar/regenerar plan. |

## Cuatro vistas requeridas

Funciones `[code]` son símbolos reales; tablas `[code]` son objetos SQL del modelo. DBA/base MySQL son externos al código local. Archivos y estado transaccional son conceptos explícitos; no sustituyen símbolos. Diagramas manuales, sin atribuir validación Roslyn/Mermaid automática.

```mermaid
flowchart LR
  external_operador["Operador [external]"] --> code_exportar["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_exportar --> concept_archivos["Seis archivos version4 [concept]"]
  concept_archivos --> external_dba["DBA [external]"]
  external_dba --> external_mysql["MySQL del destino [external]"]
```

```mermaid
flowchart LR
  code_operacion["Crear-SqlOperacionRbac(Plan, Modo) [code]"] --> code_config["Crear-ConfiguracionPersonasSqlRbac(Plan) [code]"]
  code_operacion --> code_comprobar["Crear-ComprobacionesSqlRbac(Plan) [code]"]
  code_comprobar --> code_snapshot["Crear-CondicionesSnapshotSql(Plan, Registros) [code]"]
  code_snapshot --> code_esquema["Crear-CondicionesEsquemaAcotadoSqlRbac(Alcance, VersionServidor) [code]"]
```

```mermaid
sequenceDiagram
  actor external_dba as DBA [external]
  participant concept_00 as 00 autonomo [concept]
  participant concept_02 as 02 elegido autonomo [concept]
  participant external_mysql as MySQL [external]
  external_dba->>concept_00: Configurar y diagnosticar (opcional)
  concept_00->>external_mysql: START; comprobar; ROLLBACK
  external_dba->>concept_02: Configurar y ejecutar en conexion dedicada nueva
  concept_02->>external_mysql: START; revalidar; DML condicionado
  concept_02->>external_mysql: ROLLBACK ensayo o COMMIT aplicacion
```

```mermaid
flowchart LR
  code_personas["remit_dest_interno [code]"] --> code_perfil["adm_perfil.creado_por [code]"]
  code_personas --> code_evento["adm_rbac_evento.id_actor [code]"]
  code_personas --> code_asignacion["adm_usuario_perfil.id_Remit_Dest_Int [code]"]
  code_verificar["Crear-SqlVerificacionRbac(Plan) [code]"] --> concept_config["SET propios de03 [concept]"]
  concept_config --> external_mysql["Lecturas en conexion nueva [external]"]
```

## Pruebas y revisión

`node Tools/administracion-local/tests/sql-autonomo-aceptacion.mjs` ejecuta la regresión de perfiles y casos de autonomía sobre dos bases sintéticas Docker MySQL5.7, cuenta SELECT para el servidor y cliente DBA separado. Incluye navegador, auditoría atómica ante fallo real, personas inválidas, conflictos, replay, configuración local a cada archivo y verificación desde otra conexión. `tests/aceptacion.mjs` usa directamente el ensayo autónomo para la regresión de menús/OCR/asignaciones. Los resultados efectivos, comandos, fuentes y hashes vigentes se registran en [evidencias](evidencias/) y su revisión local.

No se aplica SQL a bases reales, no se certifica DML en MySQL5.1 por ensayar5.7 y no se valida login, pantalla React o autorización de las APIs productivas. Ningún PASS histórico se reutiliza para estas fuentes. No se añade trabajo a CI. La correspondencia documental y revisión manual no certifican fidelidad completa del producto.

Resultado ejecutado: **107 casos** (41 perfiles/personas/modos/autonomía,28 regresión general,9 menús autónomos,14 alcance y15 componentes). También pasan sintaxis PowerShell, JavaScript, exclusión SDK/build/publish y OpenSpec estricto. Reinicio controlado del asistente local y GET de interfaz/plantillas correctos, sin guardar el secreto de inicio en la evidencia. Comandos, fuentes, contexto, documentos y SHA256 vigentes: [revisión local](evidencias/revision-local.json).
