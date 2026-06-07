# SCRUM-239 - Implementacion DeleteOverridePolicy StorageEngine

## Identificacion

| Campo | Valor |
|---|---|
| Jira | `SCRUM-239` |
| Nombre funcional | Implementacion politicas de eliminacion |
| Documento fuente | `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/TIKET/SCRUM-215-Prompt-Implementacion-DeleteOverridePolicy.md` |
| OpenSpec | `openspec/changes/scrum-239-implementacion-politicas-de-eliminacion` |
| Area funcional | Gestor documental / Eliminar documento / StorageEngine |
| Repos impactados con codigo | `MiApp.Services`, `DocuArchi.Api` |
| Repo coordinador | `DocuArchiCore` |
| Estado codigo core | Mergeado en repos satelite y coordinador |
| Estado documentacion | Sincronizada contra fuente SCRUM-215 |
| Estado E2E real | Completo para matriz critica de `DeleteOverridePolicy`: deny/never-override/base errors y allow reales de las tres restricciones anulables ejecutados |

## Resumen ejecutivo

SCRUM-239 implementa una frontera explicita para decidir overrides reales durante la eliminacion documental. Antes del cambio, algunas reglas conocian directamente permisos maestros; eso hacia dificil auditar que restricciones eran realmente anulables y aumentaba el riesgo de que `MASTER_ELIMINAR_REGISTRO` se comportara como un bypass global.

La solucion crea `IDeleteOverridePolicy` y `DeleteOverridePolicy` como autoridad unica para tres restricciones anulables:

- `DELETE_RADICADO_INVENTORY_BLOCKED`
- `DELETE_SIGNED_DOCUMENT_BLOCKED`
- `DELETE_SIGNED_VERSIONS_BLOCKED`

El cambio conserva intactos:

- endpoint HTTP;
- shape `AppResponses`;
- codigos funcionales existentes;
- mensajes visibles;
- DTOs publicos;
- reglas de workflow;
- persistencia;
- `DocuArchiCore.Web`.

## Decision tecnica principal

La politica no reemplaza autorizacion base. Solo responde una pregunta concreta:

```text
Esta restriccion bloqueante especifica puede ser anulada por un permiso especial en este contexto?
```

Por esa razon quedan fuera de `IDeleteOverridePolicy`:

| Componente | Decision | Motivo |
|---|---|---|
| `DeleteOwnershipRule` | No se adopta | Es autorizacion base por modulo/owner. |
| `DeleteDocuarchiGabinetePermissionRule` | No se adopta | Es permiso base de gabinete DocuArchi. |
| `DeleteWorkflowStateRule` | No se adopta | Workflow protege integridad transaccional. |

`DELETE_WORKFLOW_BLOCKED` queda clasificado como `NeverOverride`: ningun permiso maestro lo anula desde SCRUM-239.

## Matriz de comportamiento final

| Restriccion | Regla dueña | Override | Permiso requerido | Modulo valido | Resultado esperado |
|---|---|---|---|---|---|
| `DELETE_RADICADO_INVENTORY_BLOCKED` | `DeleteRadicadoInventarioRule` | Si | `MASTER_ELIMINAR_REGISTRO` por gabinete | `PRODUCCION` | Allow si no existen reglas previas. |
| `DELETE_SIGNED_DOCUMENT_BLOCKED` | `DeleteSignedDocumentRule` | Si | `gd.firma.master.elimina.documento` | Cualquier modulo ya autorizado | Allow si no existen reglas previas. |
| `DELETE_SIGNED_VERSIONS_BLOCKED` | `DeleteSignedVersionsRule` | Si | `gd.firma.master.elimina.documento` | Cualquier modulo ya autorizado | Allow si no existen reglas previas. |
| `DELETE_WORKFLOW_BLOCKED` | `DeleteWorkflowStateRule` | No | Ninguno | Ninguno | Deny siempre. |
| `DELETE_EXPEDIENTE_BLOCKED` | `DeleteExpedienteStateRule` | No | Ninguno | Ninguno | Deny siempre. |
| `DELETE_SNAPSHOT_INCONSISTENT` | Snapshot/rules pipeline | No | Ninguno | Ninguno | Deny siempre. |
| `DELETE_NOT_FOUND` | Exists rule | No | Ninguno | Ninguno | Deny siempre. |
| `DELETE_ALREADY_REMOVED` | Already removed rule | No | Ninguno | Ninguno | Deny siempre. |

## Correccion post-E2E: `IdUsuarioDa` para `MASTER_ELIMINAR_REGISTRO`

Durante la validacion real de `DELETE_RADICADO_INVENTORY_BLOCKED` con override permitido se detecto una incompatibilidad entre el modelo de permisos y la implementacion inicial:

| Campo | Valor |
|---|---|
| Usuario autenticado E2E | `usuarioid=141` |
| Usuario DocuArchi asociado | `IdUsuarioDa=4` |
| Relacion fuente | `remit_dest_interno.RELACION_DA` y claim `IdUsuarioDa` |
| Tabla de permiso master | `permisos_usuarios_gabinetes` |
| Campo de permiso | `MASTER_ELIMINAR_REGISTRO` |
| Llave correcta | `USUARIOS_DA_Clave_Usuario = IdUsuarioDa` |

La implementacion inicial de `DeleteOverridePolicy` consultaba `MASTER_ELIMINAR_REGISTRO` con `context.UsuarioId`. Eso hacia que el override buscara `USUARIOS_DA_Clave_Usuario=141`, cuando el permiso real de gabinete vive sobre `USUARIOS_DA_Clave_Usuario=4`.

Correccion aplicada:

```text
DeleteOverridePolicy
  -> TryGetIdUsuarioDa(out idUsuarioDa)
  -> HasMasterDeleteByGabineteAsync(idUsuarioDa, nombreGabinete, defaultDbAlias)
```

Si el claim `IdUsuarioDa` no esta disponible, la policy niega de forma controlada con:

```text
decisionReason = id_usuario_da_required
```

Este ajuste conserva el contrato HTTP y alinea `MASTER_ELIMINAR_REGISTRO` con la misma fuente usada por `DeleteDocuarchiGabinetePermissionRule`.

## Artefactos implementados

| Repo | Artefacto | Tipo | Cambio | Mejora | Riesgo mitigado |
|---|---|---|---|---|---|
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/IDeleteOverridePolicy.cs` | Creado | Contrato asincrono para evaluar override. | Frontera unica para decisiones anulables. | Evita permisos dispersos en reglas. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteOverridePolicy.cs` | Creado/modificado | Implementa default deny, `NeverOverride`, permisos, aliases, logging y consulta `MASTER_ELIMINAR_REGISTRO` usando `IdUsuarioDa`. | Centraliza matriz de override y respeta el modelo real de permisos DA. | Evita bypass global y evita falsos deny por consultar con `usuarioid` en lugar de `IdUsuarioDa`. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteOverrideDecision.cs` | Creado | Resultado explicito de allow/deny con razon. | Hace auditable la decision. | Evita booleanos anonimos. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeleteRestrictionCode.cs` | Creado | Constantes de codigos de restriccion. | Reduce drift de strings. | Evita errores por literals duplicados. |
| `MiApp.Services` | `Service/GestorDocumental/EliminarDocumento/Restriction/Policy/DeletePermissionCode.cs` | Creado | Constantes de permisos usados por overrides. | Centraliza nombres de permisos. | Evita inconsistencias de permisos. |
| `MiApp.Services` | `DeleteRadicadoInventarioRule.cs` | Modificado | Delegacion a `IDeleteOverridePolicy`. | Regla queda enfocada en detectar causal. | Evita que la regla decida permisos directamente. |
| `MiApp.Services` | `DeleteSignedDocumentRule.cs` | Modificado | Delegacion a `IDeleteOverridePolicy`. | Firma usa la misma frontera de decision. | Reduce duplicacion de logica de permisos. |
| `MiApp.Services` | `DeleteSignedVersionsRule.cs` | Modificado | Delegacion a `IDeleteOverridePolicy`. | Versiones firmadas usan la misma politica. | Reduce divergencia entre firma y versiones. |
| `DocuArchi.Api` | `Program.cs` | Modificado | Registro DI `IDeleteOverridePolicy -> DeleteOverridePolicy`. | Activa la policy en runtime. | Evita fallos de resolucion de dependencias. |
| `DocuArchiCore` | Tests de override/rules/delete | Creados/modificados | Cobertura allow/deny, aliases, `NeverOverride`, runtime validation. | Bloquea regresiones. | Detecta reintroduccion de bypass. |
| `DocuArchiCore` | `Tools/e2e-agent/fixtures/scrum-215-delete-*.inputs.json` | Creados | Matriz E2E completa del documento fuente. | Prepara validacion reproducible. | Evita cierre sin escenarios documentados. |
| `DocuArchiCore` | `Docs/GestorDocumental/EliminarDocumento/StorageEngine/*` | Modificados | Documentacion tecnica, pruebas, E2E y arquitectura final. | Deja trazabilidad auditable. | Corrige contradicciones historicas de workflow override. |

## Artefactos de documentacion relacionados

| Documento | Proposito |
|---|---|
| `SCRUM-215-DeleteOverridePolicy.md` | Documento tecnico profundo de la policy, trazabilidad contra el TIKET fuente, rutas y validaciones. |
| `SCRUM-215-Matriz-Overrides-Delete.md` | Matriz resumida de restricciones anulables y no anulables. |
| `SCRUM-215-Pruebas-OverridePolicy-Delete.md` | Pruebas unitarias, agente E2E y pendientes de E2E real. |
| `SCRUM-215-E2E-Agent-DeleteOverridePolicy.md` | Matriz completa de fixtures, comandos y clasificacion de riesgo. |
| `SCRUM-215-Observabilidad-OverridePolicy-Delete.md` | Logging, campos auditables y razones de decision. |
| `SCRUM-215-Compatibilidad-Frontend-DeleteOverridePolicy.md` | Confirmacion de que no cambia contrato frontend. |
| `SCRUM-215-ADR-DeleteOverridePolicy.md` | Decision arquitectonica y alternativas rechazadas. |
| `Arquitectura-Final/01-Arquitectura-Final-Delete-StorageEngine.md` | Actualizacion de jerarquia workflow vigente. |
| `Arquitectura-Final/08-Pruebas-Criterios-Cierre-Delete.md` | Evidencia y criterio de cierre SCRUM-239. |
| `Arquitectura-Final/10-ADR-Delete-StorageEngine.md` | ADR final actualizado con overrides centralizados. |
| `SCRUM-238-WorkflowDeleteRelation.md` | Nota de vigencia: decision historica supersedida por SCRUM-239 para workflow override. |

## Flujo runtime actualizado

```text
Delete rule detecta causal bloqueante
        |
        v
Si la causal es candidata a override
        |
        v
IDeleteOverridePolicy.CanOverrideAsync(ruleCode, context)
        |
        +--> Deny: regla retorna el mismo bloqueo funcional existente
        |
        +--> Allow: regla permite continuar el pipeline
```

Reglas que consultan la policy:

```text
DeleteRadicadoInventarioRule
DeleteSignedDocumentRule
DeleteSignedVersionsRule
```

Reglas que no consultan la policy:

```text
DeleteOwnershipRule
DeleteDocuarchiGabinetePermissionRule
DeleteWorkflowStateRule
DeleteExpedienteStateRule
DeleteDocumentExistsRule
DeleteAlreadyRemovedRule
DeleteSharedDocumentRule
DeleteProductionRadicadoRule
```

## Runtime validation

`DeleteOverridePolicy` debe negar por defecto cuando el contexto es incompleto o invalido.

Validaciones obligatorias:

| Campo | Regla |
|---|---|
| `ruleCode` | Requerido y reconocido. |
| `context` | No nulo. |
| `sourceModule` | Requerido y normalizable. |
| `requestId` | Requerido para trazabilidad. |
| `idAlmacen` | Requerido para auditoria funcional. |
| `nombreGabinete` | Requerido para permisos por gabinete. |
| `usuarioId` | Requerido cuando la decision depende de permisos. |

Ante falla de validacion, la policy retorna Deny y registra la razon.

## Observabilidad

La decision de override debe ser trazable con:

| Campo | Uso |
|---|---|
| `requestId` | Correlacion con respuesta y logs. |
| `idAlmacen` | Documento evaluado. |
| `nombreGabinete` | Gabinete de permisos. |
| `sourceModule` | Modulo normalizado. |
| `ruleCode` | Restriccion evaluada. |
| `permissionCode` | Permiso requerido si aplica. |
| `overrideRequested` | Indica evaluacion de override. |
| `overrideGranted` | Indica allow. |
| `overrideDenied` | Indica deny. |
| `decisionReason` | Motivo tecnico seguro. |

No se deben registrar tokens, connection strings, passwords ni informacion sensible.

## E2E Agent

Se versionaron 31 fixtures `scrum-215-delete*.inputs.json` en:

```text
Tools/e2e-agent/fixtures
```

Cada fixture documenta:

- `idAlmacen`;
- `nombreGabinete`;
- `sourceModule`;
- `expectedResponse.httpStatus`;
- `expectedResponse.code`;
- `expectedResponse.override`;
- permisos requeridos o ausentes;
- precondiciones de datos;
- si es destructivo;
- si requiere semilla descartable.

Comando de prueba interna del agente:

```powershell
npm.cmd --prefix Tools\e2e-agent test
```

Comando dry-run por fixture:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:dry -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json
```

Comando E2E real solo con semilla descartable:

```powershell
npm.cmd --prefix Tools\e2e-agent run flow:auto -- --config config.local.json --target eliminar-documento --input-file Tools/e2e-agent/fixtures/<fixture>.inputs.json --allow-mutations --allow-destructive
```

## Validaciones ejecutadas

| Validacion | Resultado |
|---|---|
| `dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore` | Passed, 157 warnings historicos, 0 errores. |
| `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore` | Passed, 172 warnings historicos, 0 errores. |
| `dotnet build DocuArchiCore.sln --no-restore` | Passed, 8 warnings historicos, 0 errores. |
| Tests focalizados override/rules/delete | Passed, 38/38. |
| Tests focalizados `DeleteOverridePolicyTests` post-fix `IdUsuarioDa` | Passed, 9/9. |
| `npm.cmd --prefix Tools\e2e-agent test` | Passed, 79/79. |
| `openspec.cmd validate scrum-239-implementacion-politicas-de-eliminacion --strict` | Passed. PostHog fallo por red restringida, no por OpenSpec. |
| Parse JSON fixtures `scrum-215-delete*.inputs.json` | Passed, 31 archivos validos. |
| Dry-run matriz completa `scrum-215-delete*.inputs.json` | Passed, 31/31 fixtures con API local `https://localhost:7101`, login OK, Swagger OK, 1 endpoint planificado, 0 inputs faltantes. |
| E2E real seguro `DELETE_NOT_FOUND` | Passed, `DELETE /api/gestor-documental/eliminar-documento/16132555?nombreGabinete=Contabil&sourceModule=PRODUCCION`, HTTP `404`, code `DELETE_NOT_FOUND`, `meta.Status=not_found`. |
| E2E real concurrente `DELETE_ALREADY_REMOVED` | Passed, 5 DELETE concurrentes sobre `idAlmacen=16138`, gabinete `CONTABIL`, `sourceModule=WORKFLOW`; resultado HTTP `200` x1, `409` x1, `404` x3; log API confirma `code=DELETE_ALREADY_REMOVED` en la fase DB. |
| E2E real concurrente multi-id `DELETE_OK` | Passed, 8 DELETE concurrentes sobre `idAlmacen=16130..16137`, gabinete `CONTABIL`, `sourceModule=WORKFLOW`; resultado HTTP `200` x8, `0` fallos, `0` timeouts, `0` 500. |
| E2E real `DELETE_RADICADO_INVENTORY_BLOCKED` allow | Passed, `idAlmacen=14831`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, permiso temporal `MASTER_ELIMINAR_REGISTRO=1` para `IdUsuarioDa=4`; HTTP `200`, `DELETE_OK`; log confirma `overrideGranted=True`, `permissionCode=MASTER_ELIMINAR_REGISTRO`, `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`. |
| E2E real `DELETE_SIGNED_DOCUMENT_BLOCKED` allow | Passed, `idAlmacen=15303`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, permiso temporal `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141`; HTTP `200`, `DELETE_OK`; log confirma `overrideGranted=True`, `permissionCode=gd.firma.master.elimina.documento`. |
| E2E real `DELETE_SIGNED_VERSIONS_BLOCKED` allow | Passed, `idAlmacen=15353`, gabinete `CONTABIL`, `sourceModule=PRODUCCION`, permiso temporal `UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para usuario `141`; HTTP `200`, `DELETE_OK`; log confirma `overrideGranted=True` para `DELETE_SIGNED_VERSIONS_BLOCKED`. |

## Evidencia E2E local SCRUM-239

Ambiente:

| Campo | Valor |
|---|---|
| API | `DocuArchi.Api` local |
| URL | `https://localhost:7101` |
| Feature flag | `FeatureFlags__DELETE_STORAGE_ENGINE_V2=true` |
| Agente | `Tools/e2e-agent` |
| Config | `Tools/e2e-agent/config.local.json` |

Dry-run completo:

| Resultado | Evidencia |
|---|---|
| `31/31` fixtures passed | Reportes `Tools/e2e-agent/reports/api-e2e-auto-20260606T205049Z-eliminar-documento` a `api-e2e-auto-20260606T205114Z-eliminar-documento` |
| Login | Passed |
| Swagger discovery | Passed |
| Endpoint planificado | `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}` |
| Missing inputs | `0` |
| Mutaciones | Ninguna, modo `flow:dry` |

E2E real seguro ejecutado:

| Campo | Valor |
|---|---|
| Fixture temporal | `Tools/e2e-agent/.tmp/scrum-239-delete-not-found-real.inputs.json` |
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-auto-20260606T205418Z-eliminar-documento/api-e2e-auto-20260606T205418Z.summary.json` |
| Reporte HTML | `Tools/e2e-agent/reports/api-e2e-auto-20260606T205418Z-eliminar-documento/api-e2e-auto-20260606T205418Z.report.html` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/16132555?nombreGabinete=Contabil&sourceModule=PRODUCCION` |
| HTTP | `404` |
| Codigo | `DELETE_NOT_FOUND` |
| `meta.Status` | `not_found` |
| `errors[0].Message` | `No existe documento para el idAlmacen indicado` |
| `errors[0].UserMessage` | `No se encontro el documento solicitado` |
| Mutacion esperada | Ninguna, documento inexistente |

E2E real concurrente ejecutado:

| Campo | Valor |
|---|---|
| Fixture temporal | `Tools/e2e-agent/.tmp/scrum-239-delete-concurrency-already-removed.inputs.json` |
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-load-20260606T211630Z-eliminar-documento/api-e2e-load-20260606T211630Z.summary.json` |
| Reporte HTML | `Tools/e2e-agent/reports/api-e2e-load-20260606T211630Z-eliminar-documento/api-e2e-load-20260606T211630Z.report.html` |
| Request base | `DELETE /api/gestor-documental/eliminar-documento/16138?nombreGabinete=CONTABIL&sourceModule=WORKFLOW` |
| Usuarios / iteraciones | `5` usuarios, `1` iteracion por usuario |
| Total requests | `5` |
| HTTP observado | `200` x1, `409` x1, `404` x3 |
| Codigo objetivo | `DELETE_ALREADY_REMOVED` |
| Evidencia API | `.tmp_api_scrum239_out.log`: `Delete orchestrator DB phase end requestId=fe372d963d954b52a13ce4f2c6befd35 idAlmacen=16138 success=False code=DELETE_ALREADY_REMOVED` |
| Interpretacion | Dos requests pasaron restricciones iniciales; uno elimino y otro fallo al lock/fase DB con `DELETE_ALREADY_REMOVED`. Los tres restantes llegaron despues de la eliminacion y respondieron `DELETE_NOT_FOUND`. |

E2E real concurrente multi-id ejecutado:

| Campo | Valor |
|---|---|
| Fixture temporal | `Tools/e2e-agent/.tmp/scrum-239-delete-multi-id-concurrency.inputs.json` |
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-load-20260606T212747Z-eliminar-documento/api-e2e-load-20260606T212747Z.summary.json` |
| Reporte HTML | `Tools/e2e-agent/reports/api-e2e-load-20260606T212747Z-eliminar-documento/api-e2e-load-20260606T212747Z.report.html` |
| Request base | `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}?nombreGabinete=CONTABIL&sourceModule=WORKFLOW` |
| Rango | `idAlmacen=16130..16137` |
| Usuarios / iteraciones | `8` usuarios, `1` iteracion por usuario |
| Total requests | `8` |
| HTTP observado | `200` x8 |
| Unexpected 500 | `0` |
| Timeouts/network errors | `0` |
| Duracion | `322 ms` |
| Latencia | min `228 ms`, max `319 ms`, avg `285.875 ms` |
| Throughput | `24.8447 req/s` |
| Evidencia API | Log API confirma requests recibidos, `DELETE_DB_OK`, `DELETE_PHYSICAL_OK` y `DELETE_OK` para `16130`, `16131`, `16132`, `16133`, `16134`, `16135`, `16136`, `16137`. |
| Observacion tecnica | En algunas eliminaciones se registro compensacion `DEL-FS-XML-INDEX-RECONCILE` con `persisted=False` para marca de reconciliacion XML de expediente; no bloqueo la eliminacion, no genero HTTP 500 y la auditoria fisica final quedo `DELETE_PHYSICAL_OK`. |

E2E real allow `DELETE_RADICADO_INVENTORY_BLOCKED` ejecutado:

| Campo | Valor |
|---|---|
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-auto-20260607T114056Z-eliminar-documento/api-e2e-auto-20260607T114056Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/14831?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `permisos_usuarios_gabinetes.MASTER_ELIMINAR_REGISTRO=1` para `USUARIOS_DA_Clave_Usuario=4`, luego restaurado a `0`. |
| Evidencia API | `DELETE_RADICADO_INVENTORY_BLOCKED` evaluo `canDelete=True`; `Delete override decision` con `overrideGranted=True`, `permissionCode=MASTER_ELIMINAR_REGISTRO`, `decisionReason=permission_granted`; fases `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |
| Observacion tecnica | Primero se probo `16173`, pero quedo bloqueado por `DELETE_WORKFLOW_BLOCKED`; se descarto como semilla para el allow final porque una regla anterior bloqueaba el pipeline. |

E2E real allow `DELETE_SIGNED_DOCUMENT_BLOCKED` ejecutado:

| Campo | Valor |
|---|---|
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-auto-20260607T115645Z-eliminar-documento/api-e2e-auto-20260607T115645Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/15303?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `remit_dest_interno_perfil_produccion.UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para `remit_dest_interno_idremit_dest_interno=141`, luego restaurado a `0`. |
| Evidencia API | `DELETE_SIGNED_DOCUMENT_BLOCKED` con `overrideGranted=True`, `permissionCode=gd.firma.master.elimina.documento`, `decisionReason=permission_granted`; fases `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |

E2E real allow `DELETE_SIGNED_VERSIONS_BLOCKED` ejecutado:

| Campo | Valor |
|---|---|
| Reporte JSON | `Tools/e2e-agent/reports/api-e2e-auto-20260607T120522Z-eliminar-documento/api-e2e-auto-20260607T120522Z.summary.json` |
| Request | `DELETE /api/gestor-documental/eliminar-documento/15353?nombreGabinete=CONTABIL&sourceModule=PRODUCCION` |
| HTTP | `200` |
| Resultado | `DELETE_OK` |
| Permiso temporal | `remit_dest_interno_perfil_produccion.UTIL_FIR_MASTER_ELIMINA_DOCUMENTO=1` para `remit_dest_interno_idremit_dest_interno=141`, luego restaurado a `0`. |
| Dato temporal | `registro_producion_documental.RADICADO_DOCUMENTO` del inventario `20836` se neutralizo para aislar la regla de versiones firmadas. Al finalizar, la restauracion devolvio `0` filas porque la eliminacion correcta retiro la fila de produccion asociada. |
| Evidencia API | `DELETE_SIGNED_VERSIONS_BLOCKED` con `overrideGranted=True`, `permissionCode=gd.firma.master.elimina.documento`, `decisionReason=permission_granted`; fases `DELETE_DB_OK`, `DELETE_PHYSICAL_OK`, `DELETE_OK`. |

## Pendientes conocidos

| Pendiente | Motivo | Cierre esperado |
|---|---|---|
| Dry-run por matriz completa | Cerrado. | Ejecutado 31/31 con API local y login OK. |
| E2E real de casos Deny | Cerrado para matriz critica validada en sesion. | Ejecutados not found, already removed/concurrencia, workflow, expediente, compartido, produccion/radicado, firmado, versiones firmadas, snapshot inconsistente, forbidden owner/gabinete, feature disabled y runtime invalid. |
| E2E real de casos Allow | Cerrado para restricciones anulables. | Ejecutados allow reales de `DELETE_RADICADO_INVENTORY_BLOCKED`, `DELETE_SIGNED_DOCUMENT_BLOCKED` y `DELETE_SIGNED_VERSIONS_BLOCKED` con permisos temporales restaurados. |
| Validacion automatica de `expectedResponse` | El agente conserva metadata pero aun no afirma todos los campos semanticos. | Ampliar `contractValidator`, `businessRules` y `reporter`, o aceptar revision manual documentada. |
| Archive OpenSpec | No debe ejecutarse hasta cerrar o aceptar formalmente las brechas E2E. | `opsxj:orchestrate:archive` despues de aprobacion. |

## Criterios de aceptacion funcional

| Criterio | Estado |
|---|---|
| `IDeleteOverridePolicy` existe | Cumplido |
| `DeleteOverridePolicy` existe | Cumplido |
| Las reglas anulables delegan a policy | Cumplido |
| Workflow no se convierte en override | Cumplido |
| Ownership no se convierte en override | Cumplido |
| Gabinete DocuArchi no se convierte en override | Cumplido |
| Contrato HTTP no cambia | Cumplido |
| `AppResponses` no cambia | Cumplido |
| OpenSpec validado | Cumplido |
| Matriz de fixtures E2E creada | Cumplido |
| E2E real ejecutado | Cumplido para matriz critica: deny/never-override/base errors y allow de las tres restricciones anulables ejecutados con API local y semillas controladas. |

## Conclusion

SCRUM-239 queda implementado como cambio de arquitectura de backend para centralizar overrides reales sin romper Clean Architecture ni el contrato vigente del endpoint. La deuda critica corregida es la dispersion de permisos maestros dentro de reglas individuales.

El cierre tecnico de codigo, documentacion, dry-run y E2E real de la matriz critica esta completo. El cierre operativo final depende de validar y mergear la correccion `IdUsuarioDa` de `DeleteOverridePolicy`, y luego ejecutar archive OpenSpec si se aprueba el cierre.
