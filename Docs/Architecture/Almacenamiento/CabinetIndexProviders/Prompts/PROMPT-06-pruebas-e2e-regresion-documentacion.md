# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - Pruebas E2E, regresion y documentacion Cabinet Index Providers

# (ENTERPRISE FINAL - StorageEngine + Providers + No Regression)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET y QA tecnico, especialista en:

- pruebas E2E
- pruebas de regresion
- StorageEngine
- upload temporal
- gabinetes dinamicos
- providers extensibles
- integraciones
- observabilidad
- documentacion enterprise

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PRECONDICION OBLIGATORIA:

```text
Antes de ejecutar esta suite debe estar implementado y documentado:

Docs/Architecture/Almacenamiento/Tiket/PROMPT-26.md

La suite debe validar explicitamente:
- CabinetIndexSeed opcional.
- Backward compatibility del contrato actual.
- CabinetIndexProviderExecutionContext = CommonContext + SpecializedPayload.
- ProviderKey como hint, no seleccion directa.
- FieldOwnershipPolicy sin regla global de provider gana.
- StorageContext.EffectiveCamposIndexacion como source of truth.
```

La estructura Cabinet Index Providers ya fue implementada:

- contrato estable PROMPT-26
- contratos
- politicas
- providers iniciales
- integracion con orchestrator
- provider de integracion

Se requiere validar extremo a extremo y cerrar documentacion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear cobertura E2E, regresion y documentacion final para:

- provider por request
- provider por workflow
- provider por radicacion
- provider por integracion staging
- provider por API externa controlada
- errores de politica
- errores de descriptor
- request seed con `FieldOwnershipPolicy`
- conflictos criticos frontend vs provider
- no regresion del almacenamiento actual

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ESCENARIOS E2E OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### E2E-001 - RequestPayload provider

1. Upload temporal completo.
2. Almacenar con politica request provider.
3. Validar indices insertados.
4. Validar respuesta OK.

### E2E-002 - Workflow provider

1. Almacenar con contexto workflow.
2. Politica selecciona workflow provider.
3. Validar indices workflow.
4. Validar persistencia.

### E2E-003 - Radicacion provider

1. Almacenar documento asociado a radicacion.
2. Politica selecciona radicacion provider.
3. Validar indices de radicacion.

### E2E-004 - Integration provider staging

1. Insertar payload staging.
2. Almacenar con externalReference.
3. Validar indices desde staging.

### E2E-005 - Integration provider API externa fake

1. Configurar API fake.
2. Almacenar con politica externalApi.
3. Validar timeout/control de error o exito.

### E2E-006 - Provider no configurado

1. Almacenar sin politica.
2. Validar error controlado.
3. Validar que no abre transaccion.

### E2E-007 - Politica ambigua

1. Configurar dos politicas candidatas con misma prioridad.
2. Almacenar.
3. Validar error `AMBIGUOUS_INDEX_PROVIDER_POLICY`.

### E2E-008 - Descriptor invalido

1. Provider retorna campo invalido.
2. Validacion falla.
3. Validar que no se persiste gabinete.

### E2E-009 - Request seed + ownership policy

1. Enviar `Command.CamposIndexacion` y bloque `Trd` parcial desde frontend.
2. Configurar politica con provider workflow/radicacion/integracion.
3. Validar que el provider completa campos faltantes.
4. Validar que los campos `ProviderOwned` prevalecen sobre el frontend.
5. Validar que los campos `FrontendOwned` conservan el valor del frontend.
6. Validar que el resultado final queda en `EffectiveCamposIndexacion`.

### E2E-010 - Conflicto critico

1. Enviar `IdTipoDocumento` desde frontend.
2. Hacer que el provider resuelva un `IdTipoDocumento` distinto.
3. Configurar `criticalConflictPolicy = Fail`.
4. Validar error controlado y que no abre transaccion.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGRESION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar:

- Upload temporal no cambia.
- `CompleteAsync` conserva hash/tamano.
- Controller no cambia contrato.
- UseCase conserva `EnsureCompletedAsync`.
- TransactionCoordinator persiste solo indices resueltos.
- Falla de provider ocurre antes de transaccion.
- `IStorageGabineteMetadataProvider` sigue siendo la fuente de estructura del gabinete.
- `GabineteFieldMetadata` se reutiliza para validar campos.
- `EffectiveCamposIndexacion` sigue siendo el contrato efectivo consumido por StorageTransactionCoordinator.
- No se crean DTOs paralelos innecesarios a `CampoIndexacionDto`.
- El modo frontend/request actual sigue usando `Command.CamposIndexacion` y converge en `EffectiveCamposIndexacion`.
- El modo provider convierte `StorageCabinetIndexResolution.Fields` a `CampoIndexacionDto` y converge en `EffectiveCamposIndexacion`.
- `StorageDocumentMetadataAnalyzer` se ejecuta en ambos caminos despues de tener campos efectivos.
- No existe una ruta paralela de insercion para campos provenientes del provider.
- `RequestIndexSeed` no se persiste como fuente final cuando se ejecuta provider.
- El merge aplica `FieldOwnershipPolicy` antes de validar descriptor.
- Los conflictos criticos se comportan segun politica.

### E2E-Frontend-vs-Provider

Agregar escenarios comparativos:

1. Frontend/request actual:
   - enviar `Command.CamposIndexacion`
   - validar que se normaliza/respeta `EffectiveCamposIndexacion`
   - validar que pasa por `StorageDocumentMetadataAnalyzer`
   - validar que `StorageTransactionCoordinator` inserta campos dinamicos sin conocer la fuente

2. Provider:
   - ejecutar provider configurado
   - validar `StorageCabinetIndexResolution`
   - validar mapeo a `CampoIndexacionDto`
   - validar `EffectiveCamposIndexacion`
   - validar que pasa por `StorageDocumentMetadataAnalyzer`
   - validar que `StorageTransactionCoordinator` inserta campos dinamicos sin camino paralelo

3. Comparacion:
   - para el mismo gabinete y campos equivalentes, frontend y provider deben producir el mismo contrato efectivo final.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Validar logs/metricas:

- provider seleccionado
- duracion resolucion
- cantidad campos
- sourceModule
- gabinete
- errores de politica
- errores de descriptor

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actualizar:

- Requerimientos.
- Arquitectura.
- Casos de uso.
- Diagramas de secuencia.
- Diagramas de estado.
- Manual de configuracion de politicas.
- Manual de creacion de nuevos providers.
- Matriz de pruebas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ E2E cubre providers principales.
✔ E2E cubre errores de politica.
✔ E2E cubre descriptor invalido.
✔ Regresion storage pasa.
✔ No hay cambios en controller.
✔ Documentacion final completa.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar pruebas E2E, regresion y documentacion final para Cabinet Index Providers garantizando que la construccion de indices ocurre pre-transaccion, con un solo provider por operacion y sin regresiones del StorageEngine actual.
