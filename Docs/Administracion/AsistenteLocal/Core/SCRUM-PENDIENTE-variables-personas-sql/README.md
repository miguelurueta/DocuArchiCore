# Personas configurables en las salidas SQL

Extensión del asistente existente, limitada al generador SQL. D-15, RQ-43..45 y tareas17 del [cambio OpenSpec](../../../../../openspec/changes/asistente-local-administracion-html-powershell/tasks.md). Antecedentes: [modos ensayo/aplicación](../SCRUM-PENDIENTE-sql-ensayo-aplicacion/README.md), [perfiles independientes](../SCRUM-PENDIENTE-perfiles-independientes/README.md) y [selector de perfiles](../SCRUM-PENDIENTE-selector-perfil-existente/README.md). SCRUM definitivo pendiente; evidencia separada de los antecedentes.

## Uso para el DBA

Generar un paquete nuevo. En `00-prevalidacion.sql`, editar únicamente el bloque de configuración antes de ejecutar el archivo completo:

```sql
SET @responsable_id := 141;
SET @usuario_destinatario_id := NULL;
```

Responsable identifica al autor de los nuevos registros de auditoría. No es el usuario al que se conceden permisos. Destinatario permanece NULL si el plan solo crea menús/perfiles o gestiona permisos de un perfil. Cuando el plan ya solicita una asignación de prueba autorizada, se genera su ID inicial y puede cambiarse por otro usuario activo compatible del mismo destino. La variable no habilita asignaciones que no estén previstas en el plan ni cambia el perfil seleccionado.

1. Adaptar los IDs al destino en el bloque SET de00. Los valores iniciales provienen del formulario existente.
2. Ejecutar00 completo en una conexión DBA dedicada. Exigir `precondiciones_ok=1`; si devuelve0 o falla, detenerse y ejecutar ROLLBACK.
3. En esa misma conexión ejecutar una alternativa: `02-ensayo.sql` revierte; `02-aplicacion.sql` guarda mediante COMMIT. El cliente debe detenerse al primer error; ante un error ejecutar ROLLBACK y no continuar hasta COMMIT.
4. Después de un ensayo, repetir00 completo antes de aplicar. No cambiar variables entre00 y02: el sello de personas impediría el DML.
5. Ejecutar `03-verificacion.sql` con las mismas variables. En una conexión nueva copiar **solo las dos declaraciones SET de configuración** de00 con los valores usados; no ejecutar00 solo para verificar, porque abre otra transacción.

Ejemplo sin asignación: responsable141 y destinatarioNULL crean menú/permiso y sus relaciones; no insertan `adm_usuario_perfil`. Ejemplo con asignación de prueba ya solicitada: responsable141 y destinatario250 registran141 en `asignado_por` y250 en `id_Remit_Dest_Int`.

Se siguen entregando seis archivos con los mismos nombres, fileId y templateVersion3. Los paquetes ya descargados son inmutables: volver a generarlos con el asistente actualizado. La huella del manifiesto describe los bytes originales; una copia editada de00 naturalmente tiene otra huella.

**Límite de verificación:** el botón/verificador HTTP sigue comparando los IDs del plan original. Si se cambiaron personas en SQL puede indicar divergencia;03 es la consulta coherente con esos valores editados. Ningún resultado acredita login, pantalla React o autorización productiva de APIs. `huella_solicitud` del evento conserva la solicitud original; `id_actor` registra al responsable aplicado, no se recalcula como una huella de ejecución SQL.

## Alcance y escritura

Repo DocuArchiCore. Fuentes documentadas: `Tools/administracion-local/src/PaquetesSql.ps1` y únicamente `Crear-CondicionesRelacionesSqlRbac` en `AlcancePlanRbac.ps1`. Contexto: modelo previo en PlanRbac, PerfilesRbac, DesplieguesRbac, PlantillasRbac y ConsultasRbac. Se excluyen UI, transporte HTTP, APIs productivas, C#, CI y otros repositorios porque no cambian en este incremento. ERR-01..08 y LEG-01..08 no aplican a nuevas implementaciones de API/C# aquí: no hay ninguna. Los dictámenes previos se preservan como históricos.

| Tabla | Nuevas escrituras con responsable | Destinatario |
|---|---|---|
| adm_permiso, adm_perfil, adm_menu_permiso | creado_por en insertar | No aplica |
| adm_perfil_permiso | asignado_por en insertar/reactivar | No aplica; se relaciona el perfil con un permiso |
| adm_usuario_perfil | asignado_por en insertar/reactivar | id_Remit_Dest_Int solo en asignación ya solicitada |
| adm_rbac_evento | id_actor | No aplica |
| ra_menu_principal | No tiene columna de auditoría de persona | No aplica; sus IDs continúan AUTO_INCREMENT |
| remit_dest_interno | Solo lectura para comprobar usuario activo | Solo lectura |

Se conserva el orden previo: permiso/perfil → menús padres antes de hijos → menú-permiso → perfil-permiso → evento → asignación de usuario → ordenación. Cada paso aparece solo si lo pide el plan. No se crea ninguna tabla. Conservar o revocar no renueva asignado_en/asignado_por históricos; no se sustituyen números globalmente. Referencias por códigos estables, cierre de relaciones/membresías, esquema, servidor, base, snapshot y auditoría/replay se mantienen. Un destinatario con una relación incompatible se bloquea; no se convierte implícitamente una inserción en reactivación.

## Inventario de funciones afectadas

Las rutas de esta tabla son relativas a `Tools/administracion-local/src/`. No hay clases/interfaces, constructores, DTOs, atributos ni propiedades C# nuevas. Tipos no declarados en PowerShell se indican como objeto dinámico; retornos son descriptivos. Revisión manual, sin atribuir certificación Roslyn.

| Repo | Tipo/ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno | Descripción y dependencias |
|---|---|---|---|---|---|---|
| DocuArchiCore | Nueva / PaquetesSql.ps1 | No aplica | Obtener-RegistrosSqlPlanRbac | Plan:objeto dinámico | Secuencia de registros | Copia claves/campos, proyecta personas tipadas y preserva existing; Obtener-RegistrosPlan |
| DocuArchiCore | Modificada / PaquetesSql.ps1 | No aplica | Convertir-ValorSqlRbac | Valor:objeto dinámico, VersionServidor:string | string SQL | Lista cerrada de dos variables; referencias/codificación anteriores |
| DocuArchiCore | Modificada / PaquetesSql.ps1 | No aplica | Crear-CondicionesSnapshotSql | Plan:objeto dinámico, Registros:object[] | Secuencia de string | Filas de personas se validan por variable; cambia solo clave del destinatario solicitado en estado previo; conserva cierre y replay |
| DocuArchiCore | Modificada / PaquetesSql.ps1 | No aplica | Crear-SqlPrevalidacionRbac | Plan:objeto dinámico | string SQL | Configuración, positivos enteros unsigned, existencia activa, destinatario NULL si no aplica y sellos |
| DocuArchiCore | Modificada / PaquetesSql.ps1 | No aplica | Crear-SqlOperacionRbac | Plan:objeto dinámico, Modo:string (ensayo/aplicacion) | string SQL | Mismo DML para ambos modos; exige plan/sellos, limpia sellos y termina según modo |
| DocuArchiCore | Modificada / PaquetesSql.ps1 | No aplica | Crear-SqlVerificacionRbac | Plan:objeto dinámico | string SQL | Expone configuración/auditorías; filtra destinatario variable sin ampliar consulta si NULL |
| DocuArchiCore | Modificada / AlcancePlanRbac.ps1 | No aplica | Crear-CondicionesRelacionesSqlRbac | Plan:objeto dinámico, Alcance:objeto dinámico, Registros:object[] | Secuencia de string | Adición de destinatario variable al cierre de miembros; miembros históricos literales |

Crear-SqlEnsayoRbac(Plan) y Crear-SqlAplicacionRbac(Plan), wrappers existentes sin cambios, llaman Crear-SqlOperacionRbac. Obtener-RegistrosPlan(Plan), Resolver-ValorRegistroActual(Valor,Snapshot) y Comparar-PlanAplicadoRbac(Estado,Sesion,Solicitud) conservan el modelo/verificación original. No hay sustitución de IDs en JSON ni en peticiones.

## Casos de uso y alternativas

| Caso | Actor y precondiciones | Flujo y resultado | Alternativas/errores |
|---|---|---|---|
| UC-VAR-01 Responsable del destino | DBA, paquete nuevo, usuario activo | Edita SET00; valida;02 escribe auditorías con el responsable configurado | Nulo/no entero/fuera de rango/inexistente/inactivo bloquea todo DML |
| UC-VAR-02 Destinatario de prueba | DBA, asignación ya prevista y destino de prueba autorizado | Cambia destinatario antes de00; se asigna solo ese usuario al perfil previsto | NULL/inactivo/incompatible o destinatario en plan sin asignación bloquea; no modifica histórico ajeno |
| UC-VAR-03 Ensayar/aplicar/repetir | DBA,00 válido y misma conexión | Ensayo ROLLBACK; repetir00 y aplicación COMMIT; replay equivalente no duplica evento | Cambiar personas después de00 u otro actor ante evento existente bloquea; error DML exige aborto del cliente |
| UC-VAR-04 Verificar | DBA, valores usados disponibles |03 muestra configuración y auditoría real; consulta solo destinatario solicitado | En otra conexión copiar dos SET; sin variables no ampliar destinatarios; HTTP sigue ligado al plan inicial |

## Cuatro vistas del incremento

Diagramas manuales con símbolos reales `[code]`, actores fuera del código `[external]` y estados/archivos como conceptos `[concept]`. No hay clases C# que representar; la vista estructural usa funciones PowerShell. No se declaran validados automáticamente por Roslyn/Mermaid.

```mermaid
flowchart LR
  code_raw["Obtener-RegistrosPlan(Plan) [code]"] --> code_sql["Obtener-RegistrosSqlPlanRbac(Plan) [code]"]
  code_sql --> code_pre["Crear-SqlPrevalidacionRbac(Plan) [code]"]
  code_sql --> code_op["Crear-SqlOperacionRbac(Plan, Modo) [code]"]
  code_op --> code_val["Convertir-ValorSqlRbac(Valor, VersionServidor) [code]"]
```

```mermaid
flowchart LR
  code_usuario["remit_dest_interno [code]"] --> code_evento["adm_rbac_evento.id_actor [code]"]
  code_usuario --> code_asignacion["adm_usuario_perfil.id_Remit_Dest_Int [code]"]
  code_perfil["adm_perfil [code]"] --> code_asignacion
  code_perfil --> code_par["adm_perfil_permiso [code]"]
  code_permiso["adm_permiso [code]"] --> code_par
  code_permiso --> code_menu["adm_menu_permiso [code]"]
  code_nodo["ra_menu_principal [code]"] --> code_menu
```

```mermaid
sequenceDiagram
  actor external_dba as DBA [external]
  participant concept_00 as 00-prevalidacion.sql [concept]
  participant concept_02 as 02 SQL elegido [concept]
  participant external_mysql as MySQL del destino [external]
  external_dba->>concept_00: Configurar responsable/destinatario
  concept_00->>external_mysql: Validar estado/personas y sellar valores
  external_dba->>concept_02: Ejecutar en la misma conexion
  concept_02->>external_mysql: Comparar sello y aplicar DML guardado
  concept_02->>external_mysql: ROLLBACK o COMMIT
```

```mermaid
flowchart LR
  external_operador["Operador en navegador [external]"] --> code_exportar["Exportar-PaqueteRbac(Estado, Sesion, Solicitud) [code]"]
  code_exportar --> concept_paquete["Seis archivos SQL/HTML/JSON [concept]"]
  concept_paquete --> external_dba["Cliente DBA, misma conexion para 00 y02 [external]"]
  external_dba --> external_destino["Base del destino [external]"]
  external_dba --> code_ver["Crear-SqlVerificacionRbac(Plan): salida03 [code]"]
```

## Verificación local

`node Tools/administracion-local/tests/sql-variables-aceptacion.mjs`: 25 casos (14 de regresión de perfiles y11 de variables), dos bases sintéticas Docker MySQL5.7, cuenta SELECT separada de DBA, HTTP local y navegador. Comprueba responsable distinto, validación/rango/sellos, ensayo/aplicación, eventos/replay, histórico, menús portables, destinatario cambiado/reactivación/conservación y verificación SQL/HTTP original. No se toca la base real del usuario ni se ejecuta CI. La compatibilidad específica con MySQL5.1 no queda certificada por ejecutar5.7.

Regresión adicional: `tests/aceptacion.mjs` (menús/OCR/asignaciones), `tests/perfiles-componentes.ps1`, `tests/sql-modos-componentes.ps1` y sintaxis PowerShell. Resultados, comandos y hashes actuales en [revisión local](evidencias/revision-local.json). DOC-01..08 contrastado manualmente para este alcance PS/SQL; el validador Roslyn de C# no aplica y no se declara PASS documental automatizado ni fidelidad total del producto. Evidencia anterior conserva su fecha/hash, sin reutilizarla como aceptación actual.
