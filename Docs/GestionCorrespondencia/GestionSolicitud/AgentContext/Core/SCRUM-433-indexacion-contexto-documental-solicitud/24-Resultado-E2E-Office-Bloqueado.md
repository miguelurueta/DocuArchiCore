# Resultado real Office — preparación bloqueada

La prueba del documento8019/CORRESPO se ejecutó y **falló** antes de extraer texto. No se declara E2E Office aprobada ni se atribuye el resultado OCR anterior a este caso.

```powershell
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433 --office
```

Ejecución: `scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c`. Dos logins normales y siete intercambios HTTP. El POST de contexto autorizó el único documento del radicado1700456703153, ruta9/tarea505, modoWORKFLOW_INBOX, lector136. El frame nativo invocó IndexarContextoSolicitudAsync con JWT validado, aprobó estado pending e idempotencia y confirmó la demanda durable exacta. Después arrancó el host Office existente, con OCR deshabilitado y sin trabajos ajenos pendientes.

| Registro real | Salida observada |
|---|---|
| Contexto31 |partial, documents_found=1, pending=1, ready=0, revisión=1|
| Asociación54 → documento8019 |pending, source_version=null, extraction_ref=null, fragment_count=0|
| Backfill20 |paused, last_error_code=STORAGE_PROCESSING_PROFILE_INVALID, processed_count=0|
| Intenciones comunes del scope |0|
| Trabajos Office/OCR del scope |0/0|

Recorrido que falló:

```text
IndexarContextoSolicitudAsync
  -> contexto31 / asociación54 pending
  -> SolicitarPreparacionDocumentoAsync -> backfill20
  -> OfficeWorkerHostedService -> StorageProcessingBackfillService.RunPageAsync
  -> StorageProcessingBackfillPreparation.PrepareAsync
       extensión original = doc
       IOcrConfigurationRepository.GetActiveProfileAsync(..., doc, perfil de política)
       -> no hay perfil OCR compatible con .doc
  -> StorageProcessingPolicyResolver.Resolve(..., profile=null, engine=null)
       -> STORAGE_PROCESSING_PROFILE_INVALID
  -> RunPageAsync conserva causa controlada y pausa backfill20
  -> no admisión, dispatch ni trabajo Office; no extracción ni fragmentos
```

Causa confirmada por código y SQL: la preparación/política común valida OcrProfileConfig/OcrEngineConfig también para el documento Office. Los tres perfiles OCR activos solo cubren PDF/imágenes; el perfil Office legacy-office-conversion-default/engine3 sí admite DOC, pero no es consultado en esa validación inicial. La administración común también conserva su contrato de perfil OCR. No se añadieron perfiles OCR ficticios para DOC ni se omitió validación para forzar el resultado.

El runner ahora detecta la pausa/código terminal de preparación y conserva su salida; no espera diez minutos sin causa. Se comprobaron cuatro modos CLI sin conexiones/escrituras (509,433simple,433multipágina,433Office) y sintaxis JS. No cambió C# productivo en este incremento ni se reejecutó la regresión .NET; las249regresiones y E2E OCR anteriores conservan su snapshot.

El primer intento0f378740632346fd8a8c13169fa44621 falló en el guard antes de login/worker porque el fixture solo inventarió DIG*. El XML **ya existía**. Se incorporó FXL00008019.xml al inventario aprobado; no se creó ni modificó archivo. La segunda ejecución confirmó ambos hashes antes/después. La omisión inicial del preflight no se interpreta como defecto del original.

Limpieza aprobada: política propia restaurada a inherit, pausa=false, revisión3; host propio detenido; fingerprints de filas previas iguales; DOC y XML intactos; solo auditoría y filas derivadas de prueba retenidas. Sin DDL, cambios de permisos, asignaciones, fechas de negocio ni configuración de perfiles.

[Resultado y limpieza](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/resultado.json), [entrada del indexador](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/entrada-indexador-pending.json), [salidas HTTP](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/salidas-http.json), [backfill observado](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/preparacion-office-observada.json), [SQL independiente](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/verificacion-sql-fallo-office.json), [fuentes y hashes](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-b2a8d4e721eb4d08b0561e04139e1b6c/manifiesto-office-diagnostico.json).

La tarea9.8 sigue bloqueada: adaptar el contrato común de selección/validación/versionado de perfil para Office, manteniendo compatibilidad OCR, antes de reejecutar extracción→lector→índice→reutilización. Revisar preparación, política, despacho/recuperación y administración en conjunto; agregar un falso perfil OCR de DOC no resuelve el diseño. No se corrige Dapper ni se crea otra tabla o cola. La variante multiarchivo e invalidaciones de negocio conservan sus propios pendientes.
