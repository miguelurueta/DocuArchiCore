# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Pruebas E2E y regresion PDF/A metadata

# (ENTERPRISE FINAL - Upload temporal + StorageEngine + Worker + Retry)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET y QA tecnico, especialista en:

- pruebas E2E
- pruebas de regresion
- StorageEngine
- upload temporal por chunks
- procesamiento asincrono
- PDF/A
- metadata embebida
- observabilidad
- datos semilla controlados

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

El flujo completo incluye:

```text
upload-temporal/init
upload chunks
upload-temporal/complete
POST almacenamiento
creacion jobs
worker procesa
consulta estado
retry en falla
```

Se requiere validar que el nuevo procesamiento no rompe el almacenamiento actual.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear pruebas E2E y regresion para validar:

- almacenamiento sin politica
- almacenamiento con PDF/A async
- almacenamiento con metadata async
- falla PDF/A
- retry
- seguridad API administrativa
- no perdida del documento original

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESCENARIOS E2E OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### E2E-001 - Flujo actual sin procesamiento

1. Upload temporal init.
2. Upload chunk(s).
3. Complete.
4. Almacenar.
5. Validar que no hay jobs.
6. Validar respuesta actual.

### E2E-002 - PDF/A async exitoso

1. Politica habilita PDF/A.
2. Almacenar documento.
3. Validar job `PDF_A_CONVERSION`.
4. Ejecutar worker.
5. Validar job `COMPLETED`.
6. Validar estado documento.

### E2E-003 - Metadata embebida exitosa

1. Politica habilita metadata embebida.
2. Almacenar documento.
3. Validar job `EMBED_METADATA`.
4. Ejecutar worker.
5. Validar metadata en resultado.

### E2E-004 - Falla PDF/A

1. Usar PDF corrupto o adaptador fake que falla.
2. Ejecutar worker.
3. Validar `RETRY_PENDING` o `FAILED`.
4. Validar `last_error_code`.
5. Validar documento original existente.

### E2E-005 - Retry manual

1. Crear job fallido.
2. Ejecutar endpoint retry.
3. Validar status `PENDING`.
4. Ejecutar worker.
5. Validar resultado final.

### E2E-006 - Seguridad

1. Usuario sin claim administrativo consulta jobs.
2. Validar rechazo.
3. Usuario autorizado consulta jobs.
4. Validar OK.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGRESION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- `AlmacenamientoDocumentalController` no cambia contrato principal.
- `StorageLargeUploadService.CompleteAsync` conserva validacion hash/tamano.
- `AlmacenarDocumentoUseCase` conserva `EnsureCompletedAsync`.
- `DocumentStorageOrchestrator` crea jobs solo post fase fisica exitosa.
- Fallo de job no revierte documento almacenado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DATOS SEMILLA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Preparar:

- PDF valido pequeno.
- PDF valido para conversion.
- PDF corrupto.
- Metadata valida.
- Metadata invalida.
- Politica sin procesamiento.
- Politica PDF/A.
- Politica metadata.
- Politica PDF/A + metadata.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ E2E cubre upload completo.
✔ E2E cubre almacenamiento.
✔ E2E cubre job y worker.
✔ E2E cubre falla y retry.
✔ Regresion actual pasa.
✔ Evidencia documentada.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar cobertura E2E y regresion completa para el modelo de procesamiento documental PDF/A/metadata, validando el flujo real desde upload temporal hasta worker y retry administrativo.

