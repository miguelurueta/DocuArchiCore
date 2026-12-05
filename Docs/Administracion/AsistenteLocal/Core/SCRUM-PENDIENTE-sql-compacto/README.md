# SQL autónomo compacto

Corrección D-17/RQ-49..51 y tareas19 del [cambio OpenSpec](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). SCRUM definitivo pendiente. Antecedente: [SQL autónomo D-16](../SCRUM-PENDIENTE-sql-autonomo/README.md). Sus pruebas y archivos se conservan por fecha/hash; no se reutilizan como aceptación de estas fuentes.

## Resultado y operación

Se conserva el procedimiento autónomo: cada SQL declara responsable/destinatario;00 diagnostica y cierra con ROLLBACK; cada02 valida en su propia transacción y termina en ROLLBACK o COMMIT;03 declara sus personas y consulta desde otra conexión. Se mantienen los seis archivos, fileId, manifiesto templateVersion4, integridad y autorización existentes. El formato se compacta dentro del mismo protocolo; regenerar paquetes anteriores después del reinicio, sin reescribir sus descargas.

| Ejemplo sintético de aplicación | Antes | Después | Reducción en bytes |
|---|---|---|---|
| OCR completo | 88.484 bytes /1.038 líneas | 34.753 bytes /245 líneas |60,7%|
| Plantilla sin perfil |57.813 bytes /688 líneas|22.826 bytes /169 líneas|60,5%|
| Asignar perfil |26.234 bytes /319 líneas|8.455 bytes /70 líneas|67,8%|
| Perfil vacío |17.084 bytes /213 líneas|5.945 bytes /57 líneas|65,2%|

Las cifras corresponden a los mismos fixtures antes/después, no a una copia alterada del paquete real del usuario. La [comparación](evidencias/comparacion-tamano.json) incluye40 salidas de10 modelos:00/02 reducen al menos50% en bytes y65% en líneas;03 permanece intacto. Se conserva la referencia anterior con sus hashes y el inventario posterior. El DML y el alcance no se reducen para conseguir esos porcentajes.

Ejecutar cada archivo elegido **completo**, configurando sus personas, con conexión dedicada sin transacciones pendientes y cliente que se detiene al primer error.00 es opcional, no habilita02. Ante error, detener y ejecutar ROLLBACK sin continuar hasta COMMIT. Cambiar responsable no autentica al usuario ni convierte al destinatario en responsable. Solo se permite destinatario en una asignación ya solicitada/autorizada de prueba. Si se editan personas al aplicar, usar esos valores en03; el verificador HTTP conserva los IDs originales y puede informar divergencia.

## Cómo se reduce sin perder comprobaciones

Cada condición genera **una sentencia** de acumulación de su código C0001… en lugar de tres SET, línea vacía y explicación repetida. Al final se calcula `precondiciones_ok` a partir de la lista de fallos; NULL en una condición se considera fallo. No se usa autorización de otra ejecución ni un IF con todas las condiciones. Los códigos siguen localizables en el SQL generado.

El esquema se comprueba mediante **un CASE por tabla**, sin repetir la consulta completa por columna. Para cada columna requerida se compara exactamente tipo, nulabilidad, longitud, charset y EXTRA. Se codifican los textos en HEX UTF-8/UTF-8mb4, la longitud en decimal y NULL con `~`; `:` separa componentes y no aparece dentro de las codificaciones. El texto vacío se representa como cadena vacía y se distingue de NULL. La comparación binaria no depende de collation. SUM cuenta las columnas coincidentes; falta o diferencia una columna requerida y no alcanza el total esperado. Columnas adicionales fuera del alcance aportan0 y no invalidan la comparación.

No son hashes ni agregaciones de cadenas: no hay MD5, SHA, GROUP_CONCAT, ajuste de group_concat_max_len o límite agregado que pueda truncar la comprobación. Los predicados de filas se distribuyen de tres en tres por línea; se conservan sus comparaciones, paréntesis, NULL y orden lógico.

Se conservan motores/índices, base/versión, filas relevantes, equivalencia/replay, cierre de relaciones y membresías, validación de personas, auditoría atómica e intención explícita de reactivación. La falta de una columna puede causar además un error SQL al evaluar una referencia posterior: el cliente debe detenerse y el rollback impide confirmar cambios. No se instala DDL, procedimiento o función en el destino ni se ejecutan escrituras desde HTTP.

## Alcance e inventario

Repo DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/src/PaquetesSql.ps1` y `src/AlcancePlanRbac.ps1`. Contexto: modelos PlanRbac/DesplieguesRbac/PerfilesRbac, consultas, transporte, informe e interfaces. Estos últimos conservan comportamiento funcional y contratos; sus textos de autonomía continúan vigentes. Se excluyen C#, API productiva, repos hermanos, CI y DML en bases reales porque no se modifican/ejecutan. Se comprueba solo SELECT del generador sobre el MySQL configurado.

DOC-01..08: contraste manual de PS/SQL, inventario, firmas, cuatro vistas/casos y evidencia actual; no certificación Roslyn ni fidelidad completa del producto. LEG-01..08 C# no aplica: no hay C# productivo nuevo/modificado. ERR-01..08 para nuevas APIs/manejo de errores no aplica: no cambian rutas, peticiones/respuestas, serialización, autorización ni errores HTTP; los bytes de SQL descargado cambian y mantienen sus hashes/estructura de paquete.

Rutas de la tabla relativas a `Tools/administracion-local/src/`. No hay clases/interfaces/constructores/DTOs/atributos C# afectados. Objeto sin tipo declarado significa objeto dinámico PowerShell.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva | AlcancePlanRbac.ps1 | No aplica | Convertir-MetadatosColumnaSqlRbac | Columna:objeto | string | Codifica cinco metadatos con NULL distinguible, sin hash; UTF8/BitConverter/Convert.InvariantCulture. |
| DocuArchiCore | Modificada | AlcancePlanRbac.ps1 | No aplica | Crear-CondicionesEsquemaAcotadoSqlRbac | Alcance:objeto; VersionServidor:string | string[] | CASE exacto por tabla y guardas de motor/índices; Convertir-MetadatosColumnaSqlRbac/Convertir-ValorSqlRbac. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-PredicadoFilaRbac | Campos:objeto; VersionServidor:string; Excluir:string[] | string | Mismas comparaciones agrupadas por tres; Convertir-ValorSqlRbac. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-ComprobacionesSqlRbac | Plan:objeto | Secuencia de string | Una acumulación por condición y resultado final; Crear-CondicionesSnapshotSql/Obtener-RegistrosSqlPlanRbac. |
| DocuArchiCore | Modificada | PaquetesSql.ps1 | No aplica | Crear-SqlOperacionRbac | Plan:objeto; Modo:string ensayo/aplicacion | string | Retira limpieza de variable intermedia ya inexistente; conserva configuración/validación/DML/transacción. |

## Casos

| Caso | Actor/precondiciones | Principal y resultado | Alternativas/errores |
|---|---|---|---|
| UC-COMP-01 Generar compacto | Operador; plan revisado y destino aprobado | Genera seis archivos autónomos con mismas personas/intención y consultas compactas | Exportación sigue revalidando; paquetes anteriores inmutables, regenerar. |
| UC-COMP-02 Revisar esquema | DBA; conexión dedicada y cliente con parada al error | Cada02 compara atributos exactos por tabla antes del DML | Diferencia de tipo/longitud/nullable/charset/EXTRA o columna ausente bloquea; error requiere ROLLBACK. |
| UC-COMP-03 Aplicar y repetir | DBA; esquema/filas/personas coincidentes | Ensayo revierte; aplicación guarda; replay preserva identidad/auditoría | Cambios relevantes, otros miembros/permisos o personas inválidas bloquean; no exclusividad frente a otros DBA. |
| UC-COMP-04 Medir y verificar | Revisor; mismos10 fixtures y referencia anterior |40 salidas comparadas con hashes;03 sin cambios y verificación posterior independiente | Medición no equivale a ejecución SQL; DML Docker5.7 y SELECT real5.1 tienen alcance separado. |

## Cuatro vistas

Funciones `[code]` son símbolos reales; archivos/codificaciones son conceptos explícitos. Operador/DBA/MySQL son externos al código del asistente. Vistas manuales, sin atribuir certificación Roslyn/Mermaid automática.

```mermaid
flowchart LR
  external_operador["Operador [external]"] --> code_operacion["Crear-SqlOperacionRbac(Plan, Modo) [code]"]
  code_operacion --> concept_archivo["02 autonomo compacto [concept]"]
  concept_archivo --> external_dba["DBA [external]"]
  external_dba --> external_mysql["MySQL [external]"]
```

```mermaid
flowchart LR
  code_comprobar["Crear-ComprobacionesSqlRbac(Plan) [code]"] --> code_snapshot["Crear-CondicionesSnapshotSql(Plan, Registros) [code]"]
  code_snapshot --> code_esquema["Crear-CondicionesEsquemaAcotadoSqlRbac(Alcance, VersionServidor) [code]"]
  code_esquema --> code_codificar["Convertir-MetadatosColumnaSqlRbac(Columna) [code]"]
  code_snapshot --> code_predicado["Crear-PredicadoFilaRbac(Campos, VersionServidor, Excluir) [code]"]
```

```mermaid
sequenceDiagram
  actor external_dba as DBA [external]
  participant concept_sql as 02 completo [concept]
  participant external_mysql as MySQL [external]
  external_dba->>concept_sql: Configurar personas y ejecutar
  concept_sql->>external_mysql: START TRANSACTION
  concept_sql->>external_mysql: CASE metadatos y guardas de estado/personas
  concept_sql->>external_mysql: Resultado y DML condicionado
  concept_sql->>external_mysql: ROLLBACK o COMMIT
```

```mermaid
flowchart LR
  concept_texto["Tipo/nullable/charset/extra [concept]"] --> concept_hex["Texto HEX, NULL ~, longitud decimal [concept]"]
  concept_hex --> code_codificar["Convertir-MetadatosColumnaSqlRbac(Columna) [code]"]
  code_codificar --> concept_case["CASE esperado por columna [concept]"]
  concept_case --> concept_suma["SUM coincidencias exactas por tabla [concept]"]
```

## Pruebas y límites

`tests/sql-compacto-aceptacion.mjs`: perfiles, personas, modos, autonomía, navegador y metadatos en dos bases Docker MySQL5.7 sintéticas; cuenta SELECT para el servidor y cliente DBA separado. Para variar EXTRA se usa una copia de tabla sin referencias externas; no se desmontan las FK del fixture original. Se prueban tipo/longitud, nullable, charset, EXTRA, ausencia/renombrado de columna, columna adicional y distinción NULL/vacío. La regresión de menús/alcance conserva conflictos de ancestros, rutas, membresías, permisos, personas e idempotencia.

`tests/medir-sql-compacto.ps1` ejecuta los generadores con los mismos10 modelos sintéticos y compara40 salidas con la referencia anterior. Es medición de generación, no ejecución SQL. `tests/compatibilidad-select-real.ps1` acredita únicamente lectura y SELECT de precondiciones correcto en **MySQL5.1.37-community**; no ejecuta archivos del paquete, DML ni su transacción. DML5.7 Docker no certifica DML5.1. Evidencia y hashes vigentes se conservan en esta carpeta, con revisión local propia; CI permanece sin cambios y no se certifica login/pantallas/autorización productiva.

Resultado ejecutado: **116 casos** (50 perfiles/personas/modos/autonomía/compactación,28 regresión general,9 menús autónomos,14 alcance y15 componentes), más medición de40 salidas, SDK y sintaxis. SELECT real correcto en5.1.37; DML exclusivamente en Docker5.7. Asistente reiniciado y sitio200 con proceso posterior a las fuentes corregidas. [Revisión local y hashes](evidencias/revision-local.json).
