# Exploracion tecnica: PDF/A, metadatos y pipeline configurable de almacenamiento documental

Fecha: 2026-06-09

Estado: Exploracion arquitectonica

Alcance: `DocuArchi.Api.Controllers.GestorDocumental.AlmacenamientoDocumental`

## 1. Contexto

El controlador de almacenamiento documental recibe documentos que se almacenan en gabinetes. En el modelo actual, los gabinetes representan tablas dinamicas con indices dinamicos, por lo que el almacenamiento no puede tratarse como una insercion fija contra una tabla unica.

Los documentos pueden llegar desde varios escenarios:

- API directa.
- Procesos internos.
- Workflow.
- Integraciones externas.
- Cargas masivas.
- Flujos con preindexacion o metadata parcial.

Ademas del almacenamiento base, aparecen dos nuevas necesidades:

- Convertir documentos PDF a formato PDF/A.
- Escribir metadatos sobre los documentos almacenados.

Ambas capacidades deben ser opcionales y configurables. No todos los gabinetes, integraciones, tipos documentales o procesos requieren PDF/A ni metadata embebida.

## 2. Observacion sobre el controlador actual

La responsabilidad del controlador debe mantenerse limitada a:

- Recibir la peticion HTTP.
- Validar autenticacion/autorizacion basica.
- Resolver claims requeridos.
- Validar feature flags.
- Invocar el caso de uso de almacenamiento.
- Traducir errores de aplicacion a respuestas HTTP.

No se recomienda agregar conversion PDF/A, escritura de metadata, resolucion de gabinete dinamico ni reglas por integracion directamente dentro del controller.

Motivo:

- El controller perderia responsabilidad unica.
- Se mezclaria infraestructura HTTP con procesamiento documental.
- Aumentaria el riesgo de regresiones.
- Seria dificil probar por escenario.
- Cada nueva integracion obligaria a modificar el endpoint.

Decision recomendada:

```text
Controller delgado
  -> UseCase
  -> Orquestador de almacenamiento
  -> Pipeline configurable de procesamiento documental
```

## 3. Problemas tecnicos a resolver

| Problema | Descripcion | Riesgo principal |
| --- | --- | --- |
| Gabinetes dinamicos | Tablas y campos variables segun gabinete | SQL dinamico inseguro, validaciones incompletas |
| Indices dinamicos | Campos indexables varian por gabinete/proceso | Inconsistencia en busqueda y persistencia |
| Multiples origenes | Workflow, API, integraciones, procesos internos | Reglas duplicadas o condicionales dispersos |
| PDF/A opcional | Conversion costosa y dependiente de politica | Timeouts, alto consumo CPU/RAM |
| Metadata opcional | Puede escribirse en BD, PDF o ambos | Inconsistencia entre archivo y base de datos |
| Archivos grandes | Carga temporal/chunks y almacenamiento final | Memoria alta si se procesa en memoria |
| Consistencia archivo/BD | Archivo y registro deben quedar sincronizados | Documentos huerfanos o registros sin archivo |
| Fallas parciales | Puede fallar PDF/A o metadata despues de almacenar | Estados ambiguos sin trazabilidad |

## 4. Alternativas evaluadas

### Alternativa 1: agregar la logica directamente al flujo actual sin pipeline

Descripcion:

El caso de uso actual recibe el documento, resuelve gabinete, convierte PDF/A si aplica, escribe metadata y finalmente almacena.

Ventajas:

- Implementacion inicial mas simple.
- Menor numero de componentes nuevos.
- Respuesta inmediata si todo se ejecuta sincronamente.

Desventajas:

- Alto acoplamiento.
- Dificil extender por integracion o gabinete.
- Riesgo de condicionales acumulados.
- PDF/A puede bloquear la peticion HTTP.
- Dificil separar fallas de almacenamiento, conversion y metadata.

Evaluacion:

No recomendada como estrategia final. Solo seria aceptable para un prototipo controlado o una prueba tecnica muy acotada.

### Alternativa 2: pipeline sincronica configurable

Descripcion:

Se crea una pipeline de pasos de procesamiento. Cada paso decide si aplica segun politica de almacenamiento.

Ejemplo:

```text
ResolvePolicyStep
ValidateCabinetStep
NormalizeMetadataStep
PdfAConversionStep
MetadataEmbeddingStep
StorageWriteStep
DatabaseCommitStep
AuditStep
```

Ventajas:

- Cumple mejor SOLID.
- Permite agregar pasos sin modificar controller.
- Centraliza reglas de ejecucion.
- Facilita pruebas unitarias por step.
- Mejora trazabilidad.

Desventajas:

- Si PDF/A se ejecuta en linea, puede seguir generando timeouts.
- Requiere definir bien el orden de ejecucion.
- Requiere contrato claro de contexto y resultados.

Evaluacion:

Recomendada para metadata y validaciones. Para PDF/A debe combinarse con ejecucion asincrona cuando el archivo sea grande o el volumen sea alto.

### Alternativa 3: procesamiento asincrono posterior al almacenamiento

Descripcion:

El documento se recibe y se registra con estado inicial. Luego un worker procesa PDF/A y metadata en segundo plano.

Flujo:

```text
Documento recibido
  -> Validacion minima
  -> Guardar original
  -> Registrar estado Processing
  -> Encolar trabajo
  -> Worker convierte PDF/A
  -> Worker escribe metadata
  -> Actualizar estado Ready o Failed
```

Ventajas:

- Mejor rendimiento para el endpoint.
- Evita timeouts HTTP.
- Permite retry.
- Permite controlar concurrencia.
- Escala mejor para integraciones masivas.

Desventajas:

- El documento puede quedar temporalmente no finalizado.
- Requiere estados de procesamiento.
- Requiere cola, worker, auditoria y reintentos.
- La respuesta inicial no garantiza PDF/A inmediato.

Evaluacion:

Muy recomendada para PDF/A, cargas masivas y archivos grandes.

### Alternativa 4: modelo hibrido por politica

Descripcion:

El sistema decide por configuracion que se ejecuta sincronamente y que se ejecuta asincronamente.

Ejemplo:

| Escenario | Metadata BD | Metadata PDF | PDF/A |
| --- | --- | --- | --- |
| API simple | Sync | Disabled | Disabled |
| Workflow CONTABIL | Sync | Async | Async |
| Integracion legal | Sync | Sync | Sync obligatorio |
| Carga masiva | Sync | Async | Async |

Ventajas:

- Mayor flexibilidad.
- Buen equilibrio entre cumplimiento y rendimiento.
- Evita imponer PDF/A a todos los flujos.
- Permite evolucionar sin romper integraciones actuales.

Desventajas:

- Requiere resolver politicas correctamente.
- Requiere documentar muy bien cada modo.
- Requiere pruebas por combinacion de politica.

Evaluacion:

Recomendada como estrategia principal.

### Alternativa 5: servicio externo de procesamiento documental

Descripcion:

PDF/A y metadata se delegan a un servicio separado especializado en procesamiento documental.

Ventajas:

- Aisla carga pesada.
- Escala de forma independiente.
- Permite usar librerias nativas o contenedores especializados.
- Reduce consumo de recursos en la API.

Desventajas:

- Mas infraestructura.
- Mas monitoreo.
- Contratos remotos.
- Manejo de errores distribuido.

Evaluacion:

Recomendada como evolucion futura si el volumen de conversiones PDF/A crece o si se requieren multiples transformaciones documentales.

## 5. Recomendacion arquitectonica

Implementar una arquitectura hibrida basada en politicas:

```text
AlmacenamientoDocumentalController
  -> IAlmacenarDocumentoUseCase
  -> IDocumentStorageOrchestrator
  -> IStorageProcessingPolicyResolver
  -> IStorageProcessingPipeline
  -> IStorageProcessingStep[]
  -> IStorageTransactionCoordinator
```

Principios:

- El controller no conoce PDF/A.
- El controller no conoce metadata.
- El controller no conoce reglas por gabinete.
- El orquestador no depende de una libreria PDF concreta.
- Las reglas de ejecucion se resuelven por politica.
- Los pasos se agregan por DI.
- La conversion PDF/A debe poder ejecutarse sync o async.
- La metadata debe poder escribirse en BD, PDF o ambos.

## 5.1. Decision aprobada para primera implementacion

Decision aprobada:

```text
El almacenamiento documental conserva el flujo actual.
Despues de almacenar correctamente el documento, se registran procesos documentales pendientes.
Los procesos pesados, como PDF/A y metadata embebida, se ejecutan por worker.
Si fallan, queda registro auditable y posibilidad de reintento.
```

Esta decision prioriza estabilidad operacional. El flujo existente de upload temporal, validacion, transaccion documental y fase fisica no debe romperse para introducir PDF/A o metadata embebida.

Secuencia aprobada:

```text
1. El cliente inicia upload temporal.
2. El cliente sube chunks.
3. El cliente completa upload temporal.
4. La API valida tamano/hash y marca el upload temporal como Completed.
5. El cliente invoca POST almacenamiento.
6. El almacenamiento ejecuta el flujo actual:
   - EnsureCompletedAsync.
   - StorageValidationPipeline.
   - StorageDocumentMetadataAnalyzer.
   - StorageIdentityReservationCoordinator.
   - StorageTransactionCoordinator.
   - StoragePhysicalPhaseExecutor.
7. Si el almacenamiento termina correctamente, se crean jobs de procesamiento documental.
8. La API responde con documento almacenado y procesos pendientes o encolados.
9. Un worker toma los jobs pendientes.
10. El worker convierte PDF/A, escribe metadata embebida y valida resultado.
11. El worker actualiza estado final.
12. Si falla, registra error tecnico y permite reintento.
```

Regla base:

```text
El documento original almacenado no se pierde por una falla de PDF/A o metadata embebida.
```

Por defecto:

| Capacidad | Modo recomendado inicial | Motivo |
| --- | --- | --- |
| Almacenamiento actual | Sincronico | Ya existe y conserva contrato operativo |
| Metadata de gabinete/BD | Sincronico | Hace parte del registro documental actual |
| PDF/A | Asincronico | Proceso pesado y reintentable |
| Metadata embebida en PDF | Asincronico | Puede requerir reescritura del archivo |
| Validacion PDF/A final | Asincronico | Depende del resultado de conversion |

Excepcion:

Solo se debe permitir PDF/A sincronico cuando una politica explicita indique que el documento no puede aceptarse si no queda convertido inmediatamente. Esa excepcion debe implementarse despues de estabilizar el modo asincronico y con pruebas de rendimiento.

## 6. Componentes propuestos

### 6.1. `IStorageProcessingPolicyResolver`

Responsabilidad:

Resolver que capacidades aplican para una operacion de almacenamiento.

Entradas posibles:

- Gabinete.
- SourceModule.
- Tipo documental.
- Integracion.
- Usuario.
- Tamano del archivo.
- Extension.
- Tipo de almacenamiento.
- Feature flags.

Salida:

```text
StorageProcessingPolicy
```

Ejemplo conceptual:

```json
{
  "policyName": "workflow-contabil",
  "pdfA": {
    "enabled": true,
    "mode": "async",
    "profile": "PDF/A-2B",
    "failPolicy": "storeOriginalAndMarkPending"
  },
  "metadata": {
    "enabled": true,
    "writeToDatabase": true,
    "writeToPdf": true,
    "mode": "async"
  }
}
```

### 6.2. `IStorageProcessingPipeline`

Responsabilidad:

Ejecutar pasos de procesamiento en orden controlado.

Contrato sugerido:

```csharp
public interface IStorageProcessingPipeline
{
    Task<StorageProcessingPipelineResult> ExecuteAsync(
        StorageProcessingContext context,
        CancellationToken cancellationToken);
}
```

### 6.3. `IStorageProcessingStep`

Responsabilidad:

Representar una unidad de procesamiento opcional.

Contrato sugerido:

```csharp
public interface IStorageProcessingStep
{
    string Name { get; }

    Task<bool> CanExecuteAsync(
        StorageProcessingContext context,
        CancellationToken cancellationToken);

    Task<StorageProcessingStepResult> ExecuteAsync(
        StorageProcessingContext context,
        CancellationToken cancellationToken);
}
```

Pasos candidatos:

- `ResolveStoragePolicyStep`
- `CabinetDescriptorValidationStep`
- `DynamicIndexMappingStep`
- `PdfAConversionStep`
- `PdfAValidationStep`
- `DocumentMetadataNormalizationStep`
- `DocumentMetadataPersistenceStep`
- `DocumentMetadataEmbeddingStep`
- `DocumentHashStep`
- `DocumentAuditStep`
- `StorageOutboxStep`

### 6.4. `IPdfAConverter`

Responsabilidad:

Convertir PDF a PDF/A sin acoplar la aplicacion a una libreria concreta.

Contrato sugerido:

```csharp
public interface IPdfAConverter
{
    Task<PdfAConversionResult> ConvertAsync(
        PdfAConversionRequest request,
        CancellationToken cancellationToken);
}
```

Notas tecnicas:

- Evaluar licencia de la libreria elegida.
- Validar fidelidad visual.
- Validar compatibilidad con metadata XMP.
- Evitar cargar archivos grandes completamente en memoria.
- Preferir procesamiento por archivo temporal/stream.

### 6.5. `IDocumentMetadataWriter`

Responsabilidad:

Escribir metadata en una ubicacion especifica.

Implementaciones posibles:

- `DatabaseDocumentMetadataWriter`
- `PdfXmpMetadataWriter`
- `CompositeDocumentMetadataWriter`

Contrato sugerido:

```csharp
public interface IDocumentMetadataWriter
{
    Task<DocumentMetadataWriteResult> WriteAsync(
        DocumentMetadataWriteRequest request,
        CancellationToken cancellationToken);
}
```

### 6.6. `IStorageBackgroundProcessor`

Responsabilidad:

Procesar operaciones pesadas fuera del request HTTP.

Casos:

- PDF/A asincrono.
- Metadata embebida asincrona.
- Reintentos.
- Reconciliacion de documentos en estado intermedio.

### 6.7. `IStorageProcessingJobEnqueuer`

Responsabilidad:

Crear registros de procesamiento documental despues de que el almacenamiento finaliza correctamente.

Ubicacion recomendada de invocacion:

```text
DocumentStorageOrchestrator
  -> despues de StoragePhysicalPhaseExecutor.ExecuteAsync
  -> antes de retornar AlmacenarDocumentoResult
```

El orchestrator no debe convertir PDF/A ni escribir metadata embebida directamente. Solo debe decidir, segun politica, si corresponde crear jobs pendientes.

Contrato sugerido:

```csharp
public interface IStorageProcessingJobEnqueuer
{
    Task<IReadOnlyList<StorageProcessingJobResult>> EnqueueAsync(
        StorageProcessingJobRequest request,
        CancellationToken cancellationToken);
}
```

### 6.8. `IStorageProcessingJobRepository`

Responsabilidad:

Persistir y consultar trabajos de procesamiento documental.

Operaciones minimas:

```text
CreatePendingAsync
TryAcquireNextAsync
MarkRunningAsync
MarkCompletedAsync
MarkRetryPendingAsync
MarkFailedAsync
FindByIdAlmacenAsync
```

Debe soportar concurrencia segura para evitar que dos workers procesen el mismo job.

### 6.9. `StorageDocumentProcessingWorker`

Responsabilidad:

Ejecutar en segundo plano los jobs documentales pendientes.

El worker debe:

- Tomar jobs en estado `PENDING` o `RETRY_PENDING`.
- Marcar el job como `RUNNING`.
- Ejecutar PDF/A, metadata embebida o validacion segun `process_type`.
- Registrar duracion, resultado y errores.
- Marcar `COMPLETED` si finaliza correctamente.
- Marcar `RETRY_PENDING` si falla y quedan intentos.
- Marcar `FAILED` si agota intentos.

El worker no debe ejecutarse dentro de la transaccion principal de almacenamiento.

## 7. Politicas de ejecucion recomendadas

### 7.1. PDF/A

| Politica | Comportamiento | Uso recomendado |
| --- | --- | --- |
| Disabled | No convierte | Gabinetes sin exigencia documental |
| SyncRequired | Convierte antes de confirmar | Casos legales donde no se acepta original |
| AsyncRequired | Acepta y procesa luego; estado no final hasta convertir | Archivos grandes con cumplimiento obligatorio |
| AsyncBestEffort | Procesa luego; si falla conserva original y alerta | Integraciones de bajo riesgo |

### 7.2. Metadata

| Politica | Comportamiento | Uso recomendado |
| --- | --- | --- |
| DbOnly | Escribe metadata solo en BD/gabinete | Busqueda y reglas internas |
| PdfOnly | Escribe metadata solo en el archivo | Portabilidad documental |
| Both | Escribe en BD y PDF | Trazabilidad completa |
| Disabled | No escribe metadata adicional | Flujos simples |

### 7.3. Manejo de errores

| Error | Accion recomendada |
| --- | --- |
| Falla validacion gabinete | Rechazar request |
| Falla metadata BD obligatoria | Rechazar o compensar almacenamiento |
| Falla metadata PDF asincrona | Marcar `MetadataFailed` y permitir retry |
| Falla PDF/A sync obligatorio | Rechazar almacenamiento |
| Falla PDF/A async | Marcar `PdfAConversionFailed` y conservar original segun politica |

## 8. Estados documentales recomendados

Estados sugeridos para soportar procesamiento asincrono:

```text
Received
Validated
StoredOriginal
Processing
ProcessingPdfA
PdfAConverted
WritingMetadata
MetadataWritten
Ready
Failed
PdfAConversionFailed
MetadataWriteFailed
CompensationRequired
```

Estos estados permiten responder de forma clara:

- Documento recibido pero no finalizado.
- Documento listo para consulta.
- Documento almacenado con pendiente de conversion.
- Documento fallido y disponible para reintento.

## 8.1. Registro auditable de procesos documentales

Para soportar fallas, auditoria y reintentos, se recomienda crear una tabla de jobs documentales.

Nombre conceptual:

```text
storage_document_processing_job
```

Campos minimos:

| Campo | Descripcion |
| --- | --- |
| `id` | Identificador unico del job |
| `id_almacen` | Documento almacenado asociado |
| `request_id` | Request original de almacenamiento |
| `process_type` | `PDF_A_CONVERSION`, `EMBED_METADATA`, `VALIDATE_PDFA` |
| `status` | `PENDING`, `RUNNING`, `COMPLETED`, `FAILED`, `RETRY_PENDING` |
| `attempt_count` | Numero de intentos ejecutados |
| `max_attempts` | Numero maximo de intentos permitidos |
| `next_retry_at` | Fecha/hora del proximo reintento |
| `last_error_code` | Codigo tecnico del ultimo error |
| `last_error_message` | Mensaje tecnico resumido |
| `payload_json` | Politica, rutas, metadata y parametros necesarios |
| `created_at` | Fecha de creacion |
| `started_at` | Fecha de inicio del intento actual |
| `completed_at` | Fecha de finalizacion exitosa |
| `updated_at` | Ultima actualizacion |

Flujo de falla:

```text
Worker toma job
  -> marca RUNNING
  -> ejecuta proceso documental
  -> falla conversion o metadata
  -> incrementa attempt_count
  -> guarda last_error_code y last_error_message
  -> si attempt_count < max_attempts:
       status = RETRY_PENDING
       next_retry_at = fecha futura
     si no:
       status = FAILED
```

Regla de soporte:

```text
Todo fallo de PDF/A o metadata embebida debe quedar persistido.
Ninguna falla debe perderse solo en logs.
```

API administrativa futura para reintento:

```text
POST /api/document-processing/jobs/{jobId}/retry
POST /api/gestor-documental/almacenamiento/{idAlmacen}/processing/retry
```

La primera permite reintentar un job especifico. La segunda permite reintentar todos los procesos fallidos asociados al documento.

## 9. Gabinetes dinamicos e indices dinamicos

El almacenamiento en gabinetes dinamicos debe estar gobernado por descriptores.

No se recomienda que el request defina libremente:

- Nombre de tabla.
- Nombre de columna.
- Tipo de dato.
- SQL.
- Expresiones de indice.

Debe existir una resolucion controlada:

```text
Request
  -> Gabinete solicitado
  -> Descriptor de gabinete
  -> Campos permitidos
  -> Tipos y longitudes
  -> Reglas de obligatoriedad
  -> Mapeo a columnas reales
  -> Persistencia segura
```

Reglas minimas:

- Toda tabla dinamica debe estar declarada en catalogo/metadata.
- Todo campo recibido debe existir en el descriptor.
- Todo tipo debe validarse antes de persistir.
- Las columnas deben resolverse desde metadata confiable, no desde el payload.
- Las consultas dinamicas deben usar parametros.
- Los nombres de tabla/columna deben salir de allowlists internas.

## 10. Consistencia entre archivo y base de datos

No se recomienda abrir una transaccion de base de datos y mantenerla activa mientras se ejecuta PDF/A.

Razon:

- PDF/A puede tardar varios segundos o minutos.
- Puede consumir CPU/RAM.
- Puede fallar por estructura interna del PDF.
- Mantener locks de BD durante conversion degrada concurrencia.

Modelo sincronico recomendado:

```text
Guardar temporal
  -> Convertir PDF/A si es obligatorio sync
  -> Escribir metadata si es obligatorio sync
  -> Iniciar transaccion BD
  -> Persistir gabinete/indices
  -> Mover archivo a ubicacion final
  -> Commit
```

Modelo asincrono recomendado:

```text
Guardar original/final inicial
  -> Persistir registro con estado Processing
  -> Commit
  -> Encolar procesamiento
  -> Worker convierte/escribe metadata
  -> Actualizar estado final
```

## 11. Rendimiento y escalabilidad

Recomendaciones:

- Evitar convertir PDF/A dentro del request para archivos grandes.
- Evitar base64 para documentos grandes cuando ya existe carga temporal/chunks.
- Usar streams o archivos temporales.
- Limitar concurrencia de conversion PDF/A.
- Medir duracion por step.
- Agregar timeouts por step.
- Agregar retry solo para operaciones idempotentes.
- Calcular hash del archivo para trazabilidad e idempotencia.
- Registrar tamano, paginas, formato, conversion profile y resultado.
- Separar almacenamiento fisico, metadata y conversion en componentes independientes.

Campos de observabilidad sugeridos:

```text
operationId
documentId
gabinete
sourceModule
policyName
stepName
durationMs
fileSizeBytes
pdfAEnabled
pdfAMode
metadataMode
status
errorCode
retryCount
```

## 12. Aplicacion de principios SOLID

| Principio | Aplicacion recomendada |
| --- | --- |
| SRP | Controller HTTP; UseCase coordina; cada step hace una sola cosa |
| OCP | Nuevas capacidades se agregan como steps sin modificar controller |
| LSP | Cada step puede reemplazarse si cumple el contrato |
| ISP | Interfaces pequenas para conversion, metadata, politica y auditoria |
| DIP | Orquestador depende de abstracciones, no de librerias PDF concretas |

## 13. Seguridad

Riesgos:

- SQL dinamico contra tablas de gabinete.
- Escritura de metadata con datos no confiables.
- PDFs maliciosos.
- Archivos con extension falsa.
- Desbordamiento de memoria por archivos grandes.
- Exposicion de rutas fisicas.

Controles recomendados:

- Validar extension y contenido.
- Validar tamano maximo.
- Usar catalogo de gabinetes y campos permitidos.
- Usar parametros SQL.
- No imprimir rutas fisicas completas al usuario final.
- Registrar errores tecnicos internamente.
- Sanitizar metadata embebida.
- Considerar antivirus/sandbox si llegan documentos externos.

## 14. Pruebas recomendadas

### Unitarias

- Resolver politica por gabinete.
- Resolver politica por sourceModule.
- Validar campos dinamicos.
- Mapear metadata logica a columnas reales.
- Activar/desactivar PDF/A por configuracion.
- Activar/desactivar metadata por configuracion.

### Integracion

- Insertar en gabinete dinamico con descriptor valido.
- Rechazar campo no declarado.
- Rechazar tipo incompatible.
- Guardar metadata DB.
- Ejecutar pipeline sin PDF/A.
- Ejecutar pipeline con PDF/A sync.
- Encolar PDF/A async.

### E2E

- API almacena documento sin PDF/A.
- API almacena documento con metadata DB.
- API almacena documento con metadata PDF.
- API almacena documento con PDF/A async.
- Worker convierte y actualiza estado.
- Falla PDF/A y deja estado tecnico consultable.
- Carga masiva con multiples documentos.

## 15. Hoja de ruta sugerida

### Ticket 1: politica configurable de procesamiento documental

Objetivo:

Crear modelo de configuracion para habilitar/deshabilitar PDF/A y metadata por gabinete, sourceModule, tipo documental o integracion.

Entregables:

- `StorageProcessingPolicy`
- `IStorageProcessingPolicyResolver`
- Tests por politica.
- Documentacion de configuracion.

### Ticket 2: pipeline de procesamiento documental

Objetivo:

Crear pipeline extensible de steps.

Entregables:

- `IStorageProcessingPipeline`
- `IStorageProcessingStep`
- `StorageProcessingContext`
- `StorageProcessingPipelineResult`
- Registro DI.
- Tests de orden y activacion condicional.

### Ticket 3: metadata documental opcional

Objetivo:

Implementar escritura de metadata en BD y preparar abstraccion para metadata embebida.

Entregables:

- `IDocumentMetadataWriter`
- `DatabaseDocumentMetadataWriter`
- `CompositeDocumentMetadataWriter`
- Tests de metadata obligatoria/opcional.

### Ticket 4: conversion PDF/A desacoplada

Objetivo:

Implementar adaptador de conversion PDF/A detras de `IPdfAConverter`.

Entregables:

- `IPdfAConverter`
- `PdfAConversionStep`
- `PdfAValidationStep`
- Manejo de fallas.
- Tests con PDFs de muestra.

### Ticket 5: procesamiento asincrono

Objetivo:

Agregar worker para conversion PDF/A y metadata pesada.

Entregables:

- Cola/outbox.
- Worker.
- Estados documentales.
- Retry.
- Auditoria.
- Reconciliacion.

### Ticket 6: hardening y pruebas E2E

Objetivo:

Validar escenarios reales por gabinete, sourceModule e integracion.

Entregables:

- Pruebas E2E.
- Casos con documentos grandes.
- Casos de falla PDF/A.
- Casos de metadata parcial.
- Documentacion operativa.

## 16. Decision recomendada

Adoptar una arquitectura hibrida:

```text
Almacenamiento actual -> se conserva sincronico como funciona hoy
Metadata DB critica -> sincronica dentro del flujo documental actual
Metadata PDF embebida -> asincronica por defecto
PDF/A -> asincronica por defecto
Validacion PDF/A final -> asincronica
Gabinetes dinamicos -> siempre gobernados por descriptor/catalogo
```

Esta estrategia permite:

- Mantener el controller limpio.
- Reducir regresiones.
- Soportar multiples integraciones.
- Escalar conversion PDF/A.
- Controlar fallas parciales.
- Registrar fallas y reintentos de procesos documentales.
- Mantener trazabilidad tecnica.
- Cumplir SOLID.
- Evitar deuda tecnica temprana.

## 17. Criterios de aceptacion futuros

Una implementacion basada en esta exploracion deberia cumplir:

- El controller no contiene logica PDF/A.
- El controller no contiene logica de metadata.
- PDF/A se activa por configuracion.
- Metadata se activa por configuracion.
- Las reglas pueden variar por gabinete/sourceModule.
- Los gabinetes dinamicos se validan contra descriptor.
- No hay SQL dinamico alimentado directamente desde el request.
- El sistema soporta procesamiento asincrono.
- Existen estados claros para procesamiento pendiente/fallido/listo.
- Existen pruebas unitarias, integracion y E2E.
- Existe observabilidad por step.
- Existe documentacion operativa para soporte.
