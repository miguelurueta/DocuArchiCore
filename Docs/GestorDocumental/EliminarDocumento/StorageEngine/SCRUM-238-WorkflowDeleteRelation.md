# SCRUM-238 - Correccion de relacion workflow en Delete StorageEngine

## Nota De Vigencia SCRUM-239

Este documento conserva la decision historica de SCRUM-238. La regla vigente
posterior a SCRUM-239 reclasifica `DELETE_WORKFLOW_BLOCKED` como
`NeverOverride`: `MASTER_ELIMINAR_REGISTRO` ya no permite eliminar desde un
modulo externo cuando existe relacion workflow funcional. La fuente actual de
decision de overrides es `SCRUM-215-DeleteOverridePolicy.md`.

## Objetivo

Corregir el bloqueo `DELETE_WORKFLOW_BLOCKED` para que no dependa de
`logdocuarchi.ID_TAREA_WF` como fuente funcional. `logdocuarchi` queda tratado
como pista historica para ubicar la tarea, no como evidencia suficiente para
bloquear.

## Fuente De Verdad

La relacion activa se valida en `dat_adic_tar{nombreRuta}`:

- `INICIO_TAREAS_WORKFLOW_ID_TAREA = idTareaWorkflow`
- `RADICADO`
- `ID_IMAGEN`
- `ID_GABINETE`

El flujo consulta dos perspectivas de `logdocuarchi`:

- Ultimo log general del documento: conserva contexto de propietario y ultima
  operacion.
- Ultimo log workflow relevante: mismo documento/gabinete, pero filtrado con
  `id_tran = idAlmacen`, `GABINETE = nombreGabinete`,
  `ID_TAREA_WF IS NOT NULL` e `ID_TAREA_WF > 0`, para que logs posteriores sin
  workflow no oculten la pista real ni se crucen gabinetes.

`nombreRuta` se resuelve desde `rutas_workflow.Nombre_Ruta` usando
`IdRutaWorkflow`; si no existe en el log workflow, se intenta resolver la ruta
desde `INICIO_TAREAS_WORKFLOW.ID_TAREA`.

No se escanean tablas `dat_adic_tar{nombreRuta}` por `ID_IMAGEN` cuando no
existe una pista workflow en `logdocuarchi`; si el almacenamiento desde workflow
no registro `ID_TAREA_WF`, eso se trata como defecto del flujo de
almacenamiento, no como responsabilidad del delete.

## Matriz De Decision

| Caso | Resultado |
| --- | --- |
| Sin `IdTareaWorkflow` historico relevante en `logdocuarchi` | Permite |
| Con `IdTareaWorkflow`, sin fila en `dat_adic_tar{nombreRuta}` | Permite |
| Fila workflow con `ID_IMAGEN` null/0 | Permite |
| Fila workflow con `ID_IMAGEN` distinto al documento eliminado, origen `WORKFLOW` | Permite |
| Fila workflow funcional, origen distinto a `WORKFLOW`, sin master gabinete | Bloquea `DELETE_WORKFLOW_BLOCKED` |
| Fila workflow funcional, origen distinto a `WORKFLOW`, con `MASTER_ELIMINAR_REGISTRO` | Historico SCRUM-238: permitia como override excepcional; vigente SCRUM-239: bloquea `DELETE_WORKFLOW_BLOCKED` |
| Documento principal workflow sin sustituto | Bloquea `DELETE_WORKFLOW_BLOCKED` |
| Documento principal con sustituto, origen distinto a `WORKFLOW` | Bloquea `DELETE_WORKFLOW_BLOCKED` |
| Documento principal con sustituto, origen `WORKFLOW` | Permite y agenda update transaccional |
| Identificador dinamico invalido | Bloquea `DELETE_RUNTIME_INVALID` |

## Regla Cross-Module SCRUM-238

Un documento con relacion funcional en `dat_adic_tar{nombreRuta}` pertenece al
estado de una tarea workflow. Por arquitectura, no debe eliminarse desde
`GD_PRODUCCION` ni `DA_CONSULTA_LIBRE`, porque esos modulos no ejecutan la
semantica de reemplazo de tarea ni conocen el impacto sobre `ID_IMAGEN`.

Decision implementada:

- `sourceModule=WORKFLOW`: continua flujo workflow normal.
- `sourceModule!=WORKFLOW` + relacion funcional workflow + sin
  `MASTER_ELIMINAR_REGISTRO`: bloquea `DELETE_WORKFLOW_BLOCKED`.
- `sourceModule!=WORKFLOW` + relacion funcional workflow + con
  `MASTER_ELIMINAR_REGISTRO`: historico SCRUM-238 permitia como override
  excepcional; vigente SCRUM-239 bloquea `DELETE_WORKFLOW_BLOCKED`.
- Documento principal sin sustituto mantiene bloqueo aun dentro de `WORKFLOW`.

## Actualizacion Transaccional

Cuando se elimina desde `WORKFLOW` un documento principal con sustituto valido,
el flujo agenda `WorkflowDeleteReplacementUpdate` en el snapshot. Durante
`StorageDeleteTransactionCoordinator.ExecuteAsync`, dentro de la misma
transaccion serializable del delete, se ejecuta:

- Tabla: `dat_adic_tar{nombreRuta}`
- Filtros: `INICIO_TAREAS_WORKFLOW_ID_TAREA` e `ID_IMAGEN` actual
- Update: `ID_IMAGEN = replacementDocumentId`

Si el update no afecta exactamente una fila, se hace rollback completo del
delete.

## Componentes Nuevos

- `WorkflowDeleteRelationState`
- `WorkflowDeleteReplacementUpdate`
- `IWorkflowDeleteRelationRepository` / `WorkflowDeleteRelationRepository`
- `IWorkflowDeleteRelationResolver` / `WorkflowDeleteRelationResolver`

## Seguridad

Los nombres dinamicos `nombreRuta` y `nombreGabinete` se validan con
`^[A-Za-z0-9_]+$`. El acceso a datos usa `DapperCrudEngine` y `QueryOptions`.

## Evidencia De Pruebas Tecnicas

Comandos ejecutados:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "DeleteWorkflowStateRuleTests|WorkflowDeleteRelationResolverTests|WorkflowDeleteRelationRepositoryTests|StorageDeleteTransactionCoordinatorTests|StorageDeleteRestrictionDataProviderPermissionTests" --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete" --no-restore
dotnet build MiApp.Models.csproj --no-restore
dotnet build MiApp.Repository.csproj --no-restore
dotnet build MiApp.Services.csproj --no-restore
dotnet build DocuArchi.Api.csproj --no-restore
```

Resultado:

- Tests enfocados: 34/34 pasaron.
- Tests Delete/StorageDelete: 107/107 pasaron.
- Builds impactados: correctos, 0 errores.

Advertencia conocida: `NU1900` al consultar vulnerabilidades en NuGet por
restriccion de red; no afecta compilacion ni pruebas.

## Evidencia QT/E2E

La evidencia se ejecuto con `Tools/e2e-agent` contra la API local
`https://localhost:7101`, usando `config.local.json` y los inputs persistidos en
`Tools/e2e-agent/reports`.

Casos cubiertos:

- Caso historico con `logdocuarchi.ID_TAREA_WF > 0` sin bloqueo funcional por
  relacion workflow activa: no debe producir `DELETE_WORKFLOW_BLOCKED` ni
  `DELETE_RULE_EXECUTION_FAILED`.
- Caso de bloqueo por otra regla posterior/prioritaria: debe responder con
  codigo tecnico especifico y HTTP de negocio, no con `500`.
- Caso equivalente a `idAlmacen=15638`, expediente `575`, cerrado/inactivo:
  cubierto previamente como evidencia de expediente cerrado para la matriz de
  restricciones de SCRUM-236/SCRUM-238.

### Intento 2026-06-01

Caso preparado:

- `idAlmacen`: `15357`
- `nombreGabinete`: `contabil`
- Input: `Tools/e2e-agent/reports/scrum-238-delete-15357-contabil.inputs.json`

Comando ejecutado:

```powershell
npm.cmd run flow:auto -- --target eliminar-documento --input-file reports\scrum-238-delete-15357-contabil.inputs.json --allow-mutations --allow-destructive
```

Resultado:

- Fallo antes de ejecutar el endpoint delete.
- Reporte: `Tools/e2e-agent/reports/api-e2e-auto-20260601T212923Z/api-e2e-auto-20260601T212923Z.summary.json`
- Causa: `Login failed with HTTP 0`.
- Verificacion adicional: `https://localhost:7101/swagger/v1/swagger.json`,
  `http://localhost:7101/swagger/v1/swagger.json` y login no respondieron:
  `No es posible conectar con el servidor remoto`.

Estado: E2E pendiente hasta levantar la API o corregir `baseUrl`.

### Intento 2026-06-01 Con API Levantada

Comando ejecutado:

```powershell
npm.cmd run flow:auto -- --target eliminar-documento --input-file reports\scrum-238-delete-15357-contabil.inputs.json --allow-mutations --allow-destructive
```

Resultado:

- Autenticacion: `passed`, HTTP `200`.
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/15357?nombreGabinete=contabil&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `500`.
- Clasificacion agente: `unexpected_500`.
- Duracion delete: `618 ms`.
- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260601T213131Z-eliminar-documento/api-e2e-auto-20260601T213131Z.summary.json`

Body observado con llamada tecnica Node/axios:

```json
{
  "success": false,
  "message": "Delete blocked: DELETE_RULE_EXECUTION_FAILED | requestId=4a5276f16ef540bfa66d929f7e522164 | Regla 'DELETE_NOT_FOUND' falló durante la evaluación",
  "meta": {
    "Status": "error",
    "RequestId": "4a5276f16ef540bfa66d929f7e522164"
  },
  "errors": [
    {
      "Type": "Exception",
      "Code": "DELETE_RULE_EXECUTION_FAILED",
      "Message": "Regla 'DELETE_NOT_FOUND' falló durante la evaluación",
      "Field": "delete"
    }
  ]
}
```

Conclusion:

- La prueba E2E basica no paso.
- La falla ocurre antes de evaluar la regla workflow corregida.
- La regla `DELETE_NOT_FOUND` falla al resolver el snapshot inicial.
- No se debe ejecutar concurrencia hasta corregir o diagnosticar ese `500`.

### Correccion aplicada 2026-06-01

Se ajusto `WorkflowDeleteRelationResolver` para convertir excepciones tecnicas
del repositorio de relacion workflow en estado controlado
`DELETE_RUNTIME_INVALID`, evitando que la regla inicial termine como
`DELETE_RULE_EXECUTION_FAILED`.

Prueba tecnica agregada:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "WorkflowDeleteRelationResolverTests|DeleteWorkflowStateRuleTests|StorageDeleteRestrictionDataProviderPermissionTests" --no-restore
```

Resultado:

- Tests focalizados: 27/27 pasaron.
- Build previo de `MiApp.Services`: correcto, 0 errores.

### Intento 2026-06-01 - Caso 16151 Contabil

Caso preparado:

- `idAlmacen`: `16151`
- `nombreGabinete`: `contabil`
- Input: `Tools/e2e-agent/reports/scrum-238-delete-16151-contabil.inputs.json`

Resultado:

- Autenticacion: `passed`, HTTP `200`.
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/16151?nombreGabinete=contabil&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `500`.
- Clasificacion agente: `unexpected_500`.
- Duracion delete: `381 ms`.
- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260601T213706Z-eliminar-documento/api-e2e-auto-20260601T213706Z.summary.json`

Body observado:

```json
{
  "success": false,
  "message": "Delete blocked: DELETE_RULE_EXECUTION_FAILED | requestId=ec41582d067044858b12bcf1df1a607b | Regla 'DELETE_NOT_FOUND' falló durante la evaluación",
  "meta": {
    "Status": "error",
    "RequestId": "ec41582d067044858b12bcf1df1a607b"
  },
  "errors": [
    {
      "Type": "Exception",
      "Code": "DELETE_RULE_EXECUTION_FAILED",
      "Message": "Regla 'DELETE_NOT_FOUND' falló durante la evaluación",
      "Field": "delete"
    }
  ]
}
```

Conclusion:

- Reproduce el mismo fallo que `15357-contabil`.
- El problema esta antes de la validacion workflow: snapshot inicial /
  `DeleteDocumentExistsRule`.

### Evidencia E2E 2026-06-01 - Caso 16151 Contabil Corregido

Comando ejecutado:

```powershell
npm.cmd run flow:auto -- --target eliminar-documento --input-file reports\scrum-238-delete-16151-contabil.inputs.json --allow-mutations --allow-destructive
```

Resultado:

- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260601T215324Z-eliminar-documento/api-e2e-auto-20260601T215324Z.summary.json`
- Autenticacion: `passed`, HTTP `200`.
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/16151?nombreGabinete=contabil&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `200`.
- Clasificacion agente: `passed`.
- Duracion delete: `508 ms`.
- Fallas: `0`.
- Warnings: `0`.

Conclusion:

- El caso ya no reproduce `DELETE_RULE_EXECUTION_FAILED`.
- La eliminacion paso por el contrato E2E del agente.

### Evidencia E2E 2026-06-01 - Caso 15357 Contabil Corregido

Comando ejecutado:

```powershell
npm.cmd run flow:auto -- --target eliminar-documento --input-file reports\scrum-238-delete-15357-contabil.inputs.json --allow-mutations --allow-destructive
```

Resultado:

- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260601T215340Z-eliminar-documento/api-e2e-auto-20260601T215340Z.summary.json`
- Autenticacion: `passed`, HTTP `200`.
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/15357?nombreGabinete=contabil&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `409`.
- Clasificacion agente: `business_or_validation`.
- Duracion delete: `283 ms`.
- Fallas: `0`.
- Warnings: `0`.

Validacion tecnica del body:

```json
{
  "status": 409,
  "message": "Delete blocked: DELETE_SIGNED_DOCUMENT_BLOCKED | requestId=b0a2db94bc2449668dc1f3a8272ea700 | Documento firmado electrónicamente. Eliminación bloqueada.",
  "errors": [
    {
      "Type": "Business",
      "Code": "DELETE_SIGNED_DOCUMENT_BLOCKED",
      "Message": "Documento firmado electrónicamente. Eliminación bloqueada.",
      "UserMessage": "Documento firmado electrónicamente. Eliminación bloqueada.",
      "Field": "idAlmacen"
    }
  ]
}
```

Conclusion:

- El caso ya no falla con `500`.
- El bloqueo actual es una restriccion de negocio explicita:
  `DELETE_SIGNED_DOCUMENT_BLOCKED`.
- No hay evidencia de falso bloqueo por workflow en este caso.

### Evidencia E2E 2026-06-01 - Caso 16152 Contabil

Caso preparado:

- `idAlmacen`: `16152`
- `nombreGabinete`: `contabil`
- Input: `Tools/e2e-agent/reports/scrum-238-delete-16152-contabil.inputs.json`
- Expectativa de negocio: debe bloquear porque es el unico documento principal
  del flujo workflow.

Comando ejecutado:

```powershell
npm.cmd run flow:auto -- --target eliminar-documento --input-file reports\scrum-238-delete-16152-contabil.inputs.json --allow-mutations --allow-destructive
```

Resultado observado antes de la correccion:

- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260601T215803Z-eliminar-documento/api-e2e-auto-20260601T215803Z.summary.json`
- Autenticacion: `passed`, HTTP `200`.
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/16152?nombreGabinete=contabil&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `200`.
- Clasificacion agente: `passed`.
- Duracion delete: `280 ms`.

Diagnostico:

- Resultado incorrecto para el caso funcional indicado.
- La implementacion dependia del ultimo `logdocuarchi` generico para iniciar la
  resolucion workflow.
- Si ese ultimo log no tenia tarea workflow, el resolver devolvia `NoTask()`,
  aunque pudiera existir un log anterior del mismo documento con
  `ID_TAREA_WF > 0`.

Correccion aplicada:

- `IStorageDeleteLookupRepository` agrega consulta especifica de ultimo log
  workflow relevante con `ID_TAREA_WF > 0`.
- `StorageDeleteRestrictionDataProvider` conserva el ultimo log general para
  propietario/ultima operacion y usa el log workflow filtrado para alimentar la
  regla workflow.
- `WorkflowDeleteRelationResolver` vuelve a consultar `dat_adic_tar{nombreRuta}`
  solo cuando recibe una pista `ID_TAREA_WF > 0`.
- Se elimina la alternativa de escanear rutas workflow por `ID_IMAGEN` para
  evitar latencia en tablas grandes.

Validacion tecnica:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "WorkflowDeleteRelationResolverTests|WorkflowDeleteRelationRepositoryTests|StorageDeleteLookupRepositoryWorkflowLogTests|StorageDeleteRestrictionDataProviderPermissionTests|DeleteWorkflowStateRuleTests" --no-restore
```

Resultado:

- Tests focalizados: 32/32 pasaron.
- E2E pendiente de repetir con `16152` restaurado o con otro ID equivalente,
  porque la prueba inicial permitio la eliminacion con el binario anterior.

### Evidencia E2E 2026-06-02 - Regla cross-module 16163 Contabil

Caso preparado:

- `idAlmacen`: `16163`
- `nombreGabinete`: `CONTABIL`
- Documento relacionado a tarea workflow `686`.

#### Intento desde modulo externo

Input:

- `sourceModule`: `GD_PRODUCCION`

Resultado:

- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260602T164916Z-eliminar-documento/api-e2e-auto-20260602T164916Z.summary.json`
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/16163?nombreGabinete=CONTABIL&sourceModule=GD_PRODUCCION`
- HTTP respuesta: `409`.
- Clasificacion agente: `business_or_validation`.
- Log de regla:
  `ruleCode=DELETE_WORKFLOW_BLOCKED`, `canDelete=False`, `errorCount=1`.

Conclusion:

- La relacion workflow funcional impide eliminar desde `GD_PRODUCCION`.
- El documento no se elimina ni se reemplaza desde modulo externo.

#### Intento desde WORKFLOW

Input:

- `sourceModule`: `WORKFLOW`

Resultado:

- Reporte:
  `Tools/e2e-agent/reports/api-e2e-auto-20260602T165150Z-eliminar-documento/api-e2e-auto-20260602T165150Z.summary.json`
- Endpoint ejecutado:
  `DELETE /api/gestor-documental/eliminar-documento/16163?nombreGabinete=CONTABIL&sourceModule=WORKFLOW`
- HTTP respuesta: `200`.
- Clasificacion agente: `passed`.
- Log de regla:
  `ruleCode=DELETE_WORKFLOW_BLOCKED`, `canDelete=True`, `errorCount=0`.
- Reemplazo workflow:
  `idAlmacen=16163`, `replacementId=16164`, `idTareaWorkflow=686`.

Conclusion:

- El mismo documento bloquea desde modulo externo y permite desde `WORKFLOW`.
- `WORKFLOW` conserva la semantica correcta: valida reglas, actualiza
  `dat_adic_tar{nombreRuta}.ID_IMAGEN` y luego elimina.
