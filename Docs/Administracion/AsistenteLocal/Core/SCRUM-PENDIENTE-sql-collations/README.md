# Collations y cierre seguro de validaciones SQL

D-18/RQ-52..54 y tareas20 del [cambio OpenSpec](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). SCRUM pendiente de asignación. Antecedentes: [SQL compacto D-17](../SCRUM-PENDIENTE-sql-compacto/README.md) y [autonomía D-16](../SCRUM-PENDIENTE-sql-autonomo/README.md). Se conservan sus artefactos y evidencias por fecha/hash; no se reutilizan como aceptación de las fuentes actuales.

## Incidente observado

El log aportado `temp.txt` registra cinco errores1270 de CONCAT_WS, continuación de ejecución y seis inserciones de una fila. Una lectura posterior desde una conexión nueva observa dos menús OCR, un permiso, dos relaciones menú–permiso y una relación activa al perfil ADMINISTRADOR. Son seis registros persistidos; la herramienta de diagnóstico no los modifica, elimina ni revierte. No se interpreta un ROLLBACK en otra conexión como reversión de cambios ya guardados.

Se reproduce con el cliente **mysql5.1** instalado y el generador anterior: latin1 termina sin errores; utf8 produce1270 y, si el cliente continúa, devuelve incorrectamente `precondiciones_ok=1`. El origen combina operandos utf8/latin1 antes de convertir el resultado en binario. Una comprobación fallida con error deja el acumulador anterior sin cambio, de modo que comprobar únicamente una lista vacía de fallos era insuficiente.

La evidencia D-17 de compatibilidad real ejecutaba un SELECT global de condiciones, no las sentencias SET generadas de acumulación: no acredita esa frontera. La nueva evidencia ejecuta las sentencias de sesión reales por stdin del cliente, con su charset, y compara versiones antes/después. La diferencia de alcance queda explícita; no se reescribe el PASS histórico para aparentar que probó estos SET.

## Corrección y operación

- Se vuelven binarios los operandos **antes** de CONCAT_WS, NULLIF e IFNULL: separadores, marcadores y valores intermedios. No se cambian collations de tablas, base ni configuración global.
- Cada condición incrementa `@asistente_comprobadas` solo al terminar su evaluación; cuando es falsa registra su código binario. Un error no completa el incremento. La aplicabilidad empieza en0 y exige el número esperado de comprobaciones y ausencia de fallos.
- Una sentencia omitida, un error ignorado o un contador NULL dejan `precondiciones_ok=0`. El diagnóstico de fallo muestra códigos, comprobaciones realizadas y esperadas. Se mantiene una sentencia por condición, sin reinstalar el bloque extenso por columna.

Los cuatro SQL siguen autónomos, con sus propias personas; cada02 inicia y termina su transacción. Se conservan seis archivos, fileId, templateVersion4 y comprobaciones de integridad. Los paquetes previos son inmutables: generar uno nuevo después de reiniciar el asistente. Antes de repetir una operación fallida consultar el estado actual; este incidente ya dejó registros guardados y no autoriza deshacerlos automáticamente.

Se sigue exigiendo conexión dedicada, archivo completo y cliente que se detiene al primer error. Ante error, detenerse y ejecutar ROLLBACK en esa conexión. La protección nueva bloquea **errores/omisiones de validación** aunque el cliente continúe; no promete atomicidad si ignora errores posteriores durante DML, ni excluye cambios concurrentes de otros DBA. Personas, auditoría, equivalencia/replay, cierre de relaciones e intención explícita de reactivar se conservan.

## Alcance e inventario

Repo DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/src/PaquetesSql.ps1`, `src/AlcancePlanRbac.ps1` y el diagnóstico QA `tests/diagnostico-collations-real.ps1`. Contexto: modelos, consultas, transporte, informe e interfaz existentes. Se excluyen C#, APIs productivas, repos hermanos, CI y escrituras en la base real: no se modifican ni ejecutan. El diagnóstico real permite únicamente SET de sesión y SELECT generados, en conexión dedicada, con contraseña en el entorno del proceso hijo y nunca en argumentos, SQL de evidencia o logs.

DOC-01..08: revisión manual de PS/SQL, fuentes/contexto/exclusiones, firmas/inventario, cuatro vistas/casos y evidencia actual. No certificación Roslyn ni fidelidad completa de comportamiento. LEG-01..08 C# no aplica, sin C# productivo afectado. ERR-01..08 de APIs no aplica: cambia diagnóstico **SQL descargado**, no rutas, peticiones/respuestas HTTP, serialización, autorización ni manejo de errores del servidor HTTP.

Rutas relativas a `Tools/administracion-local/`. Objetos sin tipo declarado son dinámicos PowerShell. No hay clase/interfaz, constructor, DTO o atributo C# afectado.

| Repo | Tipo | Ruta relativa | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|---|
| DocuArchiCore | Modificada | src/AlcancePlanRbac.ps1 | No aplica | Crear-CondicionesEsquemaAcotadoSqlRbac | Alcance:objeto; VersionServidor:string | string[] | Convierte operandos a binario antes de concatenar metadatos; Convertir-MetadatosColumnaSqlRbac/Convertir-ValorSqlRbac. |
| DocuArchiCore | Modificada | src/PaquetesSql.ps1 | No aplica | Crear-ComprobacionesSqlRbac | Plan:objeto | Secuencia de string | Cuenta evaluaciones terminadas, acumula códigos binarios y exige completitud; Crear-CondicionesSnapshotSql/Obtener-RegistrosSqlPlanRbac. |
| DocuArchiCore | Modificada | src/PaquetesSql.ps1 | No aplica | Crear-SqlOperacionRbac | Plan:objeto; Modo:string ensayo/aplicacion | string | Conserva guardas/DML y limpia también el contador al terminar; generadores existentes. |
| DocuArchiCore | Nueva QA | tests/diagnostico-collations-real.ps1 | No aplica | Probar-ValidacionesClienteMysql | Charset:string | objeto | Ejecuta exclusivamente SET/SELECT de sesión por stdin del cliente mysql5.1, procesa códigos/resultados y oculta credenciales; configuración/plan validados y ProcessStartInfo. |

## Casos de uso

| Caso | Actor y precondiciones | Principal y resultado | Alternativas/errores |
|---|---|---|---|
| UC-COLL-01 Diagnosticar incidente | Revisor; log y conexión aprobada | Cuenta errores/inserciones del log y lee relaciones desde otra conexión | No infiere rollback de otra sesión, no elimina datos ni aplica paquetes. |
| UC-COLL-02 Validar collations | DBA/QA; cliente latin1 o utf8 y base latin1 | Ejecuta validaciones con operandos binarios, sin1270 | La reproducción anterior acredita el defecto; no se usa como aceptación actual. |
| UC-COLL-03 Bloquear validación incompleta | DBA/QA; sentencia omitida o error y continuación | Contador menor al esperado o NULL impide DML y muestra estado0 | Fallo lógico termina el conteo pero acumula código e igualmente bloquea; no promete revertir DML ignorado. |
| UC-COLL-04 Aplicar y verificar | DBA; plan actual, todas las validaciones correctas | Ensayo revierte, aplicación confirma, replay preserva auditoría | Regenerar paquetes antiguos; verificar estado tras incidente; personas editadas requieren valores coherentes en03. |

## Cuatro vistas

Símbolos `[code]` corresponden a funciones reales. Contadores/archivos/estados son conceptos; DBA/cliente/MySQL son externos. Revisión manual, sin atribuir validación Roslyn/Mermaid automática.

```mermaid
flowchart LR
  external_dba["DBA [external]"] --> concept_archivo["02 autonomo [concept]"]
  code_operacion["Crear-SqlOperacionRbac(Plan, Modo) [code]"] --> concept_archivo
  concept_archivo --> external_cliente["Cliente SQL [external]"]
  external_cliente --> external_mysql["MySQL [external]"]
```

```mermaid
flowchart LR
  code_comprobar["Crear-ComprobacionesSqlRbac(Plan) [code]"] --> code_snapshot["Crear-CondicionesSnapshotSql(Plan, Registros) [code]"]
  code_snapshot --> code_esquema["Crear-CondicionesEsquemaAcotadoSqlRbac(Alcance, VersionServidor) [code]"]
  code_esquema --> concept_binario["Operandos binarios antes de CONCAT_WS [concept]"]
  code_comprobar --> concept_contador["Conteo y fallos propios de la ejecucion [concept]"]
```

```mermaid
sequenceDiagram
  actor external_dba as DBA/QA [external]
  participant external_mysql as MySQL [external]
  participant concept_control as Estado de validacion [concept]
  external_dba->>external_mysql: Ejecutar comprobaciones
  external_mysql->>concept_control: Incrementar solo al terminar evaluacion
  external_dba->>external_mysql: Continuar tras error u omision (prueba)
  external_mysql->>concept_control: Numero realizado menor al esperado
  concept_control-->>external_mysql: precondiciones_ok=0, DML condicionado deshabilitado
```

```mermaid
flowchart LR
  code_qa["Probar-ValidacionesClienteMysql(Charset) [code]"] --> external_cliente["mysql5.1 por stdin [external]"]
  external_cliente --> concept_matriz["latin1/utf8 y error/omision [concept]"]
  concept_matriz --> concept_evidencia["Codigos/resultados sin SQL o credenciales [concept]"]
  external_mysql["Estado real solo SELECT [external]"] --> concept_evidencia
```

## Verificación y límites

`tests/sql-collations-aceptacion.mjs` ejecuta SQL/HTTP/navegador sobre bases Docker MySQL5.7 sintéticas, incluyendo cliente `--force` solo en el fixture para inyectar error1193, omisión y contador NULL; no deben escribirse filas. Se prueban charset latin1/utf8, texto con acentos, fallo lógico, aplicación y replay. Se conserva regresión de perfiles/personas/menús/OCR/alcance/auditoría.

`tests/diagnostico-collations-real.ps1` reproduce antes/después con **cliente y servidor MySQL5.1.37-community**, solo SET/SELECT. El modo continuar se utiliza para demostrar el bloqueo sin ejecutar DML real. La matriz normal corregida termina sin errores y devuelve1; omisión y error1193 devuelven0,24 comprobaciones realizadas frente a25 esperadas en el plan de diagnóstico observado. Esos conteos pertenecen a ese plan, no un contrato global de25 condiciones.

La [medición](evidencias/comparacion-tamano.json) verifica40 salidas de10 fixtures y conservación de autonomía;03 no cambia. Resultados/comandos/hashes actuales en la revisión local. No se certifica DML5.1, login, pantalla o APIs productivas; el DML se ejecuta solo en Docker. CI permanece sin cambios y la correspondencia documental manual no demuestra fidelidad total del producto.

Resultado ejecutado: **122 casos** (56 perfiles/personas/modos/autonomía/compactación/collations,28 regresión general,9 menús,14 alcance y15 componentes),40 salidas medidas y SDK/sintaxis correctos. Cliente y servidor5.1 reproducen el defecto anterior y verifican el arreglo con latin1/utf8; también se prueba ADMINISTRADOR, con43/44 comprobaciones y resultado0 al omitir/fallar una validación. En la base real solo SET/SELECT, sin aplicar o deshacer datos. Asistente reiniciado y sitio200. [Revisión local y hashes](evidencias/revision-local.json).
