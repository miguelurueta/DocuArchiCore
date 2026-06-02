# SCRUM-243 - Evidencia E2E

## EliminarDocumento - 16164 - alias produccion bloqueado por workflow

Fecha: 2026-06-02

Objetivo:

- Validar API `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` con alias legacy `sourceModule=GD_PRODUCCION`.
- Confirmar que la normalizacion de modulos no rompe la regla SCRUM-238: un documento relacionado a WORKFLOW no debe eliminarse desde otro modulo.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-delete-16164-produccion-alias.inputs.json`
- `idAlmacen`: `16164`
- `nombreGabinete`: `CONTABIL`
- `sourceModule`: `GD_PRODUCCION`

Dry-run:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T210707Z-eliminar-documento/api-e2e-auto-20260602T210707Z.summary.json`
- Resultado: `passed`
- Login: `200`
- Pasos planificados: `1`
- Pasos ejecutados: `0`
- Inputs faltantes: `0`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T210714Z-eliminar-documento/api-e2e-auto-20260602T210714Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T210714Z-eliminar-documento/api-e2e-auto-20260602T210714Z.report.html`
- Resultado agente: `passed`
- HTTP API: `409`
- Clasificacion agente: `business_or_validation`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/16164?nombreGabinete=CONTABIL&sourceModule=GD_PRODUCCION`

Respuesta tecnica capturada:

```json
{
  "success": false,
  "message": "Delete blocked: DELETE_WORKFLOW_BLOCKED | requestId=4c71b833104440bea9d4b3cf72647744 | Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW.",
  "data": null,
  "meta": {
    "Status": "business",
    "RequestId": "4c71b833104440bea9d4b3cf72647744"
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DELETE_WORKFLOW_BLOCKED",
      "Message": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW.",
      "UserMessage": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW.",
      "Field": "sourceModule"
    }
  ]
}
```

Conclusion:

- El endpoint acepta el alias legacy `GD_PRODUCCION`.
- La eliminacion no se ejecuta porque el documento esta relacionado a WORKFLOW.
- La regla de seguridad SCRUM-238 prevalece sobre la fuente recibida desde otro modulo.
- Este caso valida la compatibilidad de entrada y la seguridad de relacion workflow, pero no valida persistencia `logdocuarchi.MODULO_REGISTRO=PRODUCCION` porque la operacion fue bloqueada antes de eliminar.

## EliminarDocumento - 16164 - matriz de sourceModule

Fecha: 2026-06-02

Objetivo:

- Probar el mismo documento `16164` con modulos oficiales y aliases legacy.
- Confirmar jerarquia de reglas: relacion WORKFLOW bloquea eliminacion desde otros modulos; `RADICACION` no es valido para Delete; `WORKFLOW` exige regla propia de sustitucion.

Fixtures:

- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-produccion.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-docuarchi.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-radicacion.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-workflow.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-da-consulta-libre.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16164-wf-alias.inputs.json`

Reportes:

| sourceModule | Reporte | HTTP | Codigo | Resultado |
| --- | --- | ---: | --- | --- |
| `PRODUCCION` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211059Z-eliminar-documento/api-e2e-auto-20260602T211059Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Bloquea por relacion workflow desde otro modulo. |
| `DOCUARCHI` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211108Z-eliminar-documento/api-e2e-auto-20260602T211108Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Bloquea por relacion workflow desde otro modulo. |
| `RADICACION` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211115Z-eliminar-documento/api-e2e-auto-20260602T211115Z.summary.json` | 400 | `DELETE_RUNTIME_INVALID` | Rechazo controlado: no es sourceModule valido para Delete. |
| `WORKFLOW` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211124Z-eliminar-documento/api-e2e-auto-20260602T211124Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Bloquea dentro de WORKFLOW por documento principal sin sustituto. |
| `DA_CONSULTA_LIBRE` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211210Z-eliminar-documento/api-e2e-auto-20260602T211210Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Alias legacy conserva semantica de `DOCUARCHI` y bloquea por relacion workflow. |
| `WF` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T211300Z-eliminar-documento/api-e2e-auto-20260602T211300Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Alias legacy conserva semantica de `WORKFLOW`; bloquea por documento principal sin sustituto. |

Respuestas tecnicas consolidadas:

```json
[
  {
    "module": "PRODUCCION",
    "status": 409,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "field": "sourceModule",
    "message": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW."
  },
  {
    "module": "DOCUARCHI",
    "status": 409,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "field": "sourceModule",
    "message": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW."
  },
  {
    "module": "RADICACION",
    "status": 400,
    "code": "DELETE_RUNTIME_INVALID",
    "field": "sourceModule",
    "message": "SourceModule invalido"
  },
  {
    "module": "WORKFLOW",
    "status": 409,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "field": "idAlmacen",
    "message": "Documento principal workflow sin documento sustituto. Eliminacion bloqueada."
  }
]
```

Conclusion:

- `PRODUCCION` y `DOCUARCHI` no eliminan documentos relacionados a WORKFLOW.
- `DA_CONSULTA_LIBRE` sigue funcionando como alias legacy compatible de `DOCUARCHI`.
- `RADICACION` queda correctamente fuera de Delete.
- `WORKFLOW` llega a la regla propia del modulo y bloquea si falta documento sustituto.
- No hay evidencia de persistencia `logdocuarchi.MODULO_REGISTRO` en estas corridas porque ninguna ejecucion llego a eliminacion efectiva.

## AlmacenamientoDocumental - datos CONTABIL entregados por usuario

Fecha: 2026-06-02

Objetivo:

- Ejecutar E2E de `AlmacenamientoDocumental` con los datos de indexacion, inventario, TRD y expediente entregados por usuario.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-almacenamiento-contabil.inputs.json`
- Archivo: `Tools/e2e-agent/fixtures/files/small.pdf`
- Gabinete: `CONTABIL`
- Expediente: `575`
- TRD: area `49`, serie `5`, subserie `9`, tipo documental `43`
- Inventario radicado: `2600466700019`

Dry-run:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T211616Z-almacenamiento/api-e2e-auto-20260602T211616Z.summary.json`
- Resultado: `passed`
- Pasos planificados: `6`
- Auto mappings: `8`
- Inputs faltantes: `0`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T211624Z-almacenamiento/api-e2e-auto-20260602T211624Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T211624Z-almacenamiento/api-e2e-auto-20260602T211624Z.report.html`
- Resultado agente: `failed`
- Pasos ejecutados: `5`
- Upload temporal init: `200`
- Upload chunk: `200`
- Upload status: `200`
- Upload complete: `200`
- POST almacenamiento: `500`
- Id reservado antes del rollback: `16165`

Causa tecnica en log API:

```text
StorageTransactionCoordinator stage=transaction.expedienteUnidad
System.InvalidOperationException: Expediente cerrado o inactivo
ExpedienteLegacyRepository expediente legacy lock OK idExpediente=575 estado=0 estadoElectronico=2
```

Conclusion:

- Los datos fueron aceptados hasta completar el upload temporal.
- La transaccion documental se detuvo al actualizar unidad/expediente porque el expediente `575` esta cerrado o inactivo.
- La transaccion hizo rollback y compensacion; no queda evidencia valida de `logdocuarchi.MODULO_REGISTRO` porque el almacenamiento final no fue confirmado.
- Para validar almacenamiento exitoso se requiere un expediente activo/interno equivalente o habilitar temporalmente un caso semilla valido.

### Reintento exitoso

Fecha: 2026-06-02

Reporte:

- JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T212044Z-almacenamiento/api-e2e-auto-20260602T212044Z.summary.json`
- HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T212044Z-almacenamiento/api-e2e-auto-20260602T212044Z.report.html`

Resultado:

- Estado global agente: `needs_input`
- Motivo del estado global: cleanup temporal `DELETE` bloqueado por politica destructiva del agente.
- Fallas: `0`
- Warnings: `1`
- Upload temporal init: `200`
- Upload chunk: `200`
- Upload status: `200`
- Upload complete: `200`
- POST almacenamiento: `200`
- Id almacenado: `16166`
- Expediente: `575`
- Disco/carpeta: `7/97`

Log API:

```text
stage=transaction.commit idAlmacen=16166 idExpediente=575 disco=7 carpeta=97
stage=transaction.total durationMs=58 idAlmacen=16166
stage=physical.copyFile idAlmacen=16166
stage=physical.updateExpedienteXml idAlmacen=16166
stage=physical.total idAlmacen=16166
```

Conclusion del reintento:

- El almacenamiento documental con los datos entregados quedo exitoso.
- El warning del agente no invalida el almacenamiento; solo indica que no ejecuto cleanup temporal destructivo.
- Esta prueba no valida `MODULO_REGISTRO=WORKFLOW` porque el payload usado no incluyo seccion `Workflow`.

## AlmacenamientoDocumental WORKFLOW - tarea 686 ruta 9

Fecha: 2026-06-02

Objetivo:

- Ejecutar E2E de almacenamiento con seccion `Workflow`.
- Validar que el almacenamiento confirmado dispare registro en `logdocuarchi` con modulo oficial `WORKFLOW`.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-almacenamiento-contabil-workflow-686.inputs.json`
- `Workflow.IdTareaWorkflow`: `686`
- `Workflow.IdRutaWorkflow`: `9`
- Gabinete: `CONTABIL`
- Expediente: `575`

Dry-run:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T215638Z-almacenamiento/api-e2e-auto-20260602T215638Z.summary.json`
- Resultado: `passed`
- Pasos planificados: `6`
- Inputs faltantes: `0`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T215646Z-almacenamiento/api-e2e-auto-20260602T215646Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T215646Z-almacenamiento/api-e2e-auto-20260602T215646Z.report.html`
- Estado global agente: `needs_input`
- Motivo del estado global: cleanup temporal `DELETE` bloqueado por politica destructiva del agente.
- Fallas: `0`
- Warnings: `1`
- POST almacenamiento: `200`
- Id almacenado: `16167`

Evidencia log API:

```text
workflow log insertado idTran=16167 idTareaWorkflow=686 idRutaWorkflow=9 gabinete=CONTABIL
workflow log insertado requestId=scrum-243-almacenamiento-workflow-686-- idTareaWorkflow=686 idAlmacen=16167
stage=transaction.workflowLog durationMs=9 idAlmacen=16167 idExpediente=575 disco=7 carpeta=97
stage=transaction.commit idAlmacen=16167
```

Resultado esperado en `logdocuarchi`:

| Campo | Valor esperado |
| --- | --- |
| `id_tran` | `16167` |
| `GABINETE` | `CONTABIL` |
| `MODULO_REGISTRO` | `WORKFLOW` |
| `ID_TAREA_WF` | `686` |
| `ID_RUTA_WF` | `9` |

Conclusion:

- El almacenamiento workflow fue exitoso.
- El flujo si ejecuto insercion de log workflow.
- La evidencia de aplicacion confirma que el registro se envio a `logdocuarchi` con tarea `686` y ruta `9`.

## EliminarDocumento - 16167 - documento workflow desde otros modulos

Fecha: 2026-06-02

Objetivo:

- Validar que el documento workflow creado por almacenamiento (`idAlmacen=16167`) no pueda eliminarse desde modulos distintos a `WORKFLOW`.
- Validar que `RADICACION` siga siendo invalido como `sourceModule` de Delete.

Fixtures:

- `Tools/e2e-agent/fixtures/scrum-243-delete-16167-produccion.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16167-docuarchi.inputs.json`
- `Tools/e2e-agent/fixtures/scrum-243-delete-16167-radicacion.inputs.json`

Reportes:

| sourceModule | Reporte | HTTP | Codigo | Resultado |
| --- | --- | ---: | --- | --- |
| `PRODUCCION` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T215944Z-eliminar-documento/api-e2e-auto-20260602T215944Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Bloquea porque el documento pertenece a workflow. |
| `DOCUARCHI` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T215953Z-eliminar-documento/api-e2e-auto-20260602T215953Z.summary.json` | 409 | `DELETE_WORKFLOW_BLOCKED` | Bloquea porque el documento pertenece a workflow. |
| `RADICACION` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T220003Z-eliminar-documento/api-e2e-auto-20260602T220003Z.summary.json` | 400 | `DELETE_RUNTIME_INVALID` | Rechazo controlado: no es sourceModule valido para Delete. |

Respuesta tecnica consolidada:

```json
[
  {
    "module": "PRODUCCION",
    "status": 409,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "field": "sourceModule",
    "message": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW."
  },
  {
    "module": "DOCUARCHI",
    "status": 409,
    "code": "DELETE_WORKFLOW_BLOCKED",
    "field": "sourceModule",
    "message": "Documento relacionado a workflow debe eliminarse desde modulo WORKFLOW."
  },
  {
    "module": "RADICACION",
    "status": 400,
    "code": "DELETE_RUNTIME_INVALID",
    "field": "sourceModule",
    "message": "SourceModule invalido"
  }
]
```

Conclusion:

- La relacion workflow registrada por almacenamiento protege el documento contra eliminacion desde `PRODUCCION` y `DOCUARCHI`.
- `RADICACION` permanece fuera del contrato funcional de Delete.

## EliminarDocumento - 16166 - intento de eliminacion efectiva PRODUCCION

Fecha: 2026-06-02

Objetivo:

- Intentar una eliminacion real sobre el documento normal creado por E2E (`idAlmacen=16166`) para validar persistencia de `logdocuarchi.MODULO_REGISTRO=PRODUCCION` despues de Delete.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-delete-16166-produccion.inputs.json`
- `idAlmacen`: `16166`
- `nombreGabinete`: `CONTABIL`
- `sourceModule`: `PRODUCCION`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T221238Z-eliminar-documento/api-e2e-auto-20260602T221238Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T221238Z-eliminar-documento/api-e2e-auto-20260602T221238Z.report.html`
- Resultado agente: `passed`
- HTTP API: `409`
- Clasificacion agente: `business_or_validation`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/16166?nombreGabinete=CONTABIL&sourceModule=PRODUCCION`

Conclusion:

- La API recibio el valor oficial `PRODUCCION`, pero la regla de negocio bloqueo la eliminacion antes de la transaccion de borrado.
- No se genero evidencia de persistencia de `logdocuarchi.MODULO_REGISTRO` para Delete porque no hubo eliminacion efectiva.
- La tarea de validar auditoria persistida despues de Delete requiere un documento semilla eliminable: sin relacion workflow, sin expediente cerrado, sin inventario/radicado bloqueante, sin firma, sin compartido activo y con permisos/ownership validos.

## AlmacenamientoDocumental - intentos de semilla eliminable para auditoria Delete

Fecha: 2026-06-02

Objetivo:

- Crear un documento nuevo que no active restricciones de workflow, inventario ni expediente para luego ejecutar Delete y validar `logdocuarchi.MODULO_REGISTRO=PRODUCCION`.

Intentos:

| Fixture | Reporte | POST almacenamiento | Resultado |
| --- | --- | ---: | --- |
| `Tools/e2e-agent/fixtures/scrum-243-almacenamiento-contabil-delete-audit-seed.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T221643Z-almacenamiento/api-e2e-auto-20260602T221643Z.summary.json` | 400 | La API no acepto semilla minima sin TRD/inventario/expediente. |
| `Tools/e2e-agent/fixtures/scrum-243-almacenamiento-contabil-trd-delete-audit-seed.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260602T221715Z-almacenamiento/api-e2e-auto-20260602T221715Z.summary.json` | 400 | La API no acepto semilla con TRD sin inventario/expediente. |

Conclusion:

- La validacion E2E de persistencia de auditoria despues de Delete queda dependiente de una semilla de negocio eliminable.
- La cobertura unitaria/integracion ya valida que `IStorageDeleteWriteRepository` normaliza `MODULO_REGISTRO` a `PRODUCCION`, `DOCUARCHI` y `WORKFLOW`.
- E2E confirma compatibilidad de entrada y bloqueos, pero no una eliminacion efectiva por restricciones del dataset disponible.

## EliminarDocumento - 15991 - intento de eliminacion efectiva PRODUCCION

Fecha: 2026-06-02

Objetivo:

- Probar el documento `15991` entregado por usuario como candidato para cerrar la evidencia E2E de persistencia `logdocuarchi.MODULO_REGISTRO=PRODUCCION` despues de Delete.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-delete-15991-produccion.inputs.json`
- `idAlmacen`: `15991`
- `nombreGabinete`: `CONTABIL`
- `sourceModule`: `PRODUCCION`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T222254Z-eliminar-documento/api-e2e-auto-20260602T222254Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T222254Z-eliminar-documento/api-e2e-auto-20260602T222254Z.report.html`
- Resultado agente: `passed`
- HTTP API: `409`
- Clasificacion agente: `business_or_validation`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/15991?nombreGabinete=CONTABIL&sourceModule=PRODUCCION`

Respuesta tecnica capturada:

```json
{
  "success": false,
  "message": "Delete blocked: DELETE_RADICADO_INVENTORY_BLOCKED | requestId=072055a064d14fd59caa80111dd87c3f | Documento relacionado a inventario con radicado. Eliminación bloqueada.",
  "data": null,
  "meta": {
    "Status": "business",
    "RequestId": "072055a064d14fd59caa80111dd87c3f"
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DELETE_RADICADO_INVENTORY_BLOCKED",
      "Message": "Documento relacionado a inventario con radicado. Eliminación bloqueada.",
      "UserMessage": "Documento relacionado a inventario con radicado. Eliminación bloqueada.",
      "Field": "idAlmacen"
    }
  ]
}
```

Conclusion:

- `15991` no permite validar persistencia de auditoria de Delete porque la eliminacion se bloquea antes de la transaccion.
- El bloqueo corresponde a inventario/radicado, no a normalizacion de modulo.
- La tarea `10.6` sigue requiriendo un documento semilla eliminable o un usuario/contexto con override autorizado para `DELETE_RADICADO_INVENTORY_BLOCKED`.

## EliminarDocumento - 16168 - intento de eliminacion efectiva PRODUCCION

Fecha: 2026-06-02

Objetivo:

- Probar el documento `16168` entregado por usuario como candidato para cerrar la evidencia E2E de persistencia `logdocuarchi.MODULO_REGISTRO=PRODUCCION` despues de Delete.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-delete-16168-produccion.inputs.json`
- `idAlmacen`: `16168`
- `nombreGabinete`: `CONTABIL`
- `sourceModule`: `PRODUCCION`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T222955Z-eliminar-documento/api-e2e-auto-20260602T222955Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T222955Z-eliminar-documento/api-e2e-auto-20260602T222955Z.report.html`
- Resultado agente: `passed`
- HTTP API: `409`
- Clasificacion agente: `business_or_validation`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/16168?nombreGabinete=CONTABIL&sourceModule=PRODUCCION`

Respuesta tecnica capturada:

```json
{
  "success": false,
  "message": "Delete failed: DELETE_DB_INCONSISTENT_STATE | requestId=c2f2663ed7e3497687e227252aa7c105 | Los folios del expediente no pueden quedar negativos",
  "data": null,
  "meta": {
    "Status": "business",
    "RequestId": "c2f2663ed7e3497687e227252aa7c105"
  },
  "errors": [
    {
      "Type": "Business",
      "Code": "DELETE_DB_INCONSISTENT_STATE",
      "Message": "Los folios del expediente no pueden quedar negativos",
      "UserMessage": "Los folios del expediente no pueden quedar negativos",
      "Field": "delete"
    }
  ]
}
```

Conclusion:

- `16168` no permite validar persistencia de auditoria de Delete porque la eliminacion se bloquea por estado inconsistente de BD antes de confirmar la transaccion.
- El bloqueo no corresponde a normalizacion de modulo; `PRODUCCION` fue aceptado como sourceModule oficial.
- La tarea `10.6` sigue requiriendo un documento semilla eliminable que no dispare restricciones de integridad, inventario, workflow, firma, expediente ni estado inconsistente.

## EliminarDocumento - 16168 - correccion folios expediente y reintento PRODUCCION

Fecha: 2026-06-02

Objetivo:

- Corregir el caso detectado en `16168` para que, si `NUMERO_FOLIOS_CONTENIDOS` o `NUMERO_ELECTRONICO_CONTENIDO` del expediente quedarian negativos, el valor final se normalice a `0` en vez de bloquear la transaccion.

Cambio tecnico:

- Componente: `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Transaction/StorageDeleteTransactionCoordinator.cs`
- Comportamiento anterior: rollback con `DELETE_DB_INCONSISTENT_STATE` y mensaje `Los folios del expediente no pueden quedar negativos`.
- Comportamiento nuevo: registrar warning de auditoria tecnica y actualizar los contadores del expediente con `Math.Max(0, valorCalculado)`.
- Alcance conservado: `NUMERO_IMAGENES` y `NUMPAG_CARP` del disco siguen bloqueando si quedan negativos.

Prueba automatizada:

- Archivo: `tests/TramiteDiasVencimiento.Tests/StorageDeleteTransactionCoordinatorTests.cs`
- Caso: `ExecuteAsync_ShouldClampExpedienteFoliosToZero_WhenDeleteWouldMakeThemNegative`
- Validacion: documento de 5 paginas contra expediente con 2 folios contenidos y 1 folio electronico debe confirmar transaccion y actualizar ambos contadores a `0`.

Ejecucion de tests:

```text
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj -c Release --filter "StorageDeleteTransactionCoordinatorTests"

Correctas! - Con error: 0, Superado: 6, Omitido: 0, Total: 6
```

Reintento E2E:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T224218Z-eliminar-documento/api-e2e-auto-20260602T224218Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T224218Z-eliminar-documento/api-e2e-auto-20260602T224218Z.report.html`
- Resultado agente: `passed`
- HTTP API: `404`
- Codigo observado en log API: `DELETE_NOT_FOUND`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/16168?nombreGabinete=CONTABIL&sourceModule=PRODUCCION`

Conclusion:

- El reintento ya no permite validar el caso de folios porque `16168` no esta disponible en el gabinete al iniciar el pipeline.
- La correccion queda respaldada por test transaccional unitario; para cerrar `10.6` aun se requiere un nuevo documento semilla eliminable que llegue a commit y permita verificar `logdocuarchi.MODULO_REGISTRO=PRODUCCION`.

## EliminarDocumento - 16169 - eliminacion efectiva PRODUCCION

Fecha: 2026-06-02

Objetivo:

- Validar E2E de eliminacion efectiva con modulo oficial `PRODUCCION` despues de los ajustes de SCRUM-243.
- Confirmar que el flujo ya no bloquea cuando los folios del expediente calculados quedan negativos, sino que normaliza el contador a `0`.

Input:

- Fixture: `Tools/e2e-agent/fixtures/scrum-243-delete-16169-produccion.inputs.json`
- `idAlmacen`: `16169`
- `nombreGabinete`: `CONTABIL`
- `sourceModule`: `PRODUCCION`

Ejecucion real:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260602T225239Z-eliminar-documento/api-e2e-auto-20260602T225239Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260602T225239Z-eliminar-documento/api-e2e-auto-20260602T225239Z.report.html`
- Resultado agente: `passed`
- HTTP API: `200`
- Clasificacion agente: `passed`
- Ruta resuelta: `/api/gestor-documental/eliminar-documento/16169?nombreGabinete=CONTABIL&sourceModule=PRODUCCION`
- RequestId API: `c122ffedb77246a3b17e0a94228e7460`

Evidencia observada en log API:

```text
Delete restriction pipeline completed ... idAlmacen=16169 usuarioId=141 canDelete=True errorCount=0
Delete DB transaction committed ... idAlmacen=16169 gabinete=CONTABIL
Delete orchestrator DB phase end ... success=True code=DELETE_DB_OK
Delete orchestrator physical phase end ... success=True code=DELETE_PHYSICAL_OK
Delete completed ... idAlmacen=16169 usuarioId=141 code=DELETE_OK
```

Clamp de folios:

```text
Delete expediente folios clamped to zero ... idAlmacen=16169 idExpediente=439 paginasLiberadas=1 numeroFoliosContenidosActual=0 numeroElectronicoContenidoActual=1224 numeroFoliosContenidosCalculado=-1 foliosElectronicosCalculado=1223
```

Observacion tecnica:

- La fase fisica registro una compensacion `DEL-FS-XML-INDEX-RECONCILE` con `persisted=False` para `EXPEDIENTE:439`, pero el ejecutor fisico finalizo con `DELETE_PHYSICAL_OK`.
- Este caso confirma eliminacion efectiva con `sourceModule=PRODUCCION`; la verificacion directa de `logdocuarchi.MODULO_REGISTRO` queda sujeta a consulta DB posterior si se requiere evidencia de persistencia exacta.

Conclusion:

- `16169` fue eliminado correctamente por E2E.
- El flujo uso el modulo oficial `PRODUCCION`.
- El caso confirma que el ajuste de folios de expediente permite continuar la eliminacion normalizando a `0` cuando el calculo queda negativo.
