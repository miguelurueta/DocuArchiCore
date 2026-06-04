# Pruebas y Criterios de Cierre Delete

## Casos funcionales obligatorios
1. Shared activo bloquea con `DEL-BIZ-SHARED-ACTIVE`.
2. Producción+radicado activo bloquea con `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`.
3. Sin ambigüedad de causal/código por regla dueña.
4. Compensación persistida retorna `DEL-FS-COMPENSATION-PERSISTED`.
5. Falla de persistencia retorna `DEL-FS-COMPENSATION-FAILED`.
6. Relacion workflow funcional desde `GD_PRODUCCION` bloquea con `DELETE_WORKFLOW_BLOCKED`.
7. Relacion workflow funcional desde `DA_CONSULTA_LIBRE` bloquea con `DELETE_WORKFLOW_BLOCKED`.
8. Relacion workflow funcional desde modulo externo con `MASTER_ELIMINAR_REGISTRO` permite continuar.
9. Documento principal workflow con sustituto desde `WORKFLOW` actualiza `dat_adic_tar{nombreRuta}.ID_IMAGEN`.
10. Documento principal workflow sin sustituto bloquea con `DELETE_WORKFLOW_BLOCKED`.

## Casos de contrato
1. Mantiene `success/message/data/meta/errors`.
2. `errors[].code` es opcional y presente en bloqueos.
3. `meta.requestId` presente en errores y éxito.
4. `meta.status` conserva semántica y mapeo HTTP.

## Casos de seguridad
1. Mensaje técnico redacta paths absolutos.
2. No se exponen stacktraces en respuesta pública.

## Estado ejecución local
1. Cambios de pruebas implementados.
2. Pruebas focales SCRUM-238 ejecutadas: `15/15` OK para workflow rule/resolver/preservacion.
3. Pruebas amplias delete ejecutadas: `42/42` OK para reglas, transaccion y auditoria.
4. E2E `16163` desde `GD_PRODUCCION`: HTTP `409`, `DELETE_WORKFLOW_BLOCKED`.
5. E2E `16163` desde `WORKFLOW`: HTTP `200`, reemplazo `16163 -> 16164`.

## SCRUM-251 - Evidencia de pruebas

### Unitarias focales

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "StorageDeleteWriteRepositoryTests|StorageDeleteTransactionCoordinatorTests"
```

Resultado: 25/25.

Cobertura agregada:

1. `ResolveAnexosRespuestaByDocumentoAsync` usa `ra_anexos_respuesta`, `id_imagen_gabinete`, `nombre_gabinete` y `ForUpdate`.
2. `DeleteAnexosRespuestaByDocumentoAsync` elimina por la llave source-of-truth.
3. Coordinador reporta `0/0` cuando no hay anexos.
4. Coordinador elimina una relacion y reporta `RowsAffected["delete_response_attachments"] = 1`.
5. Mismatch de filas dispara `DELETE_RESPONSE_ATTACHMENT_CLEANUP_FAILED` y rollback.

### Regresion amplia

```bash
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~Delete|FullyQualifiedName~StorageDelete"
```

Resultado: 145/145.

### SCRUM-251 E2E local

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target eliminar-documento --input-file Tools/e2e-agent/fixtures/scrum-251-delete-anexo-respuesta-workflow-9931.inputs.json --allow-mutations --allow-destructive
```

Resultado: passed.

Evidencia:
- Reporte: `Tools/e2e-agent/reports/api-e2e-auto-20260604T124810Z-eliminar-documento/api-e2e-auto-20260604T124810Z.summary.json`.
- Endpoint: `DELETE /api/gestor-documental/eliminar-documento/9931?nombreGabinete=Correspo&sourceModule=WORKFLOW`.
- Cleanup `ra_anexos_respuesta`: `idRespuestaRadicado=640`, `attachmentRowsFound=1`, `attachmentRowsDeleted=1`, `attachmentCleanupExecuted=True`, `attachmentCleanupFailed=False`.
- Transaccion DB: commit exitoso antes de fase fisica.
- Fase fisica: `DELETE_PHYSICAL_OK`.

Pendiente para cierre total: evidencia integration/E2E con MySQL/Testcontainers o skip explicito por disponibilidad de Docker.
