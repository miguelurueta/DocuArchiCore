# Prompt 06 - Migracion de componentes OCR reutilizables a Document Processing

## ESTANDAR ENTERPRISE OPSXJ OBLIGATORIO

Este prompt debe cumplir el estandar enterprise validado por `opsxj prompt-review`.

### Rutas canonicas esperadas

Cuando cree o modifique componentes, debe usar rutas canonicas del repo y no rutas improvisadas:

- `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- `MiApp.DTOs/DTOs/<Dominio>/<Componente>/`
- `MiApp.Models/Models/<Dominio>/<Componente>/`
- `MiApp.Services/Service/<Dominio>/<Componente>/`
- `MiApp.Repository/Repositorio/<Dominio>/<Componente>/`
- `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`

Para OCR interno reusable, reemplazar `<Dominio>/<Componente>` por la ruta real acordada del modulo `DocumentProcessing/Ocr` o por la ruta equivalente existente del repo. Si una ruta canonica no existe, crearla siguiendo el patron del repo y documentar la decision.

### Controller/API si aplica

Este prompt no debe crear API publica OCR. Si por integracion se modifica API/controller existente, debe exigir obligatoriamente:

- Ruta fisica canonica en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- `[ApiController]`.
- `[Authorize]`.
- Respuestas `AppResponses<T>`.
- Swagger/OpenAPI documentando request, response success/error y codigos HTTP.
- Controller sin SQL.
- No acceso directo a repositories desde controller.
- Delegar a service/use case.
- Patron de errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion.
- Errores/metadata con `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.

Si no modifica API publica, debe documentar explicitamente `No aplica API publica` y explicar que el consumo entra por `IDocumentProcessingService` o por servicios internos.

### Repository y datos

Todo repository nuevo o modificado debe:

- Usar `DapperCrudEngine`.
- Usar `QueryOptions`.
- Prohibir Entity Framework.
- Prohibir SQL concatenado.
- No ser invocado directamente desde controller.
- Tener pruebas focales de repository cuando aplique.

### DI

La inyeccion de dependencias debe:

- Usar extension method modular en `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
- Limitar `Program.cs` a una llamada de alto nivel, por ejemplo `builder.Services.Add<Modulo>(builder.Configuration)`.
- Prohibir multiples `AddScoped` directos en `Program.cs`.

### Documentacion tecnica obligatoria exacta

Crear carpeta tecnica propia del prompt en:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/`

Dentro de esa carpeta, este prompt debe crear o actualizar como minimo:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `03-Funciones.md`
- `04-Contratos.md`
- `05-Pruebas.md`
- `06-Observabilidad.md`
- `02-Modelo-De-Requerimientos.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por tratarse de servicio interno sin UI o sin API publica directa, el archivo debe existir y explicar `No aplica` con justificacion tecnica.

Documentar funciones, parametros, retorno y errores.

Si es FIX, actualizacion, refactor o deuda tecnica, debe ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.

### Pruebas obligatorias enterprise

Ejecutar y reportar comandos exactos de:

- build.
- unit tests.
- pruebas focales segun impacto.
- contract tests si hay API/DTO.
- DI tests si hay registros nuevos.
- repository tests si hay repositorios.
- E2E real en `Tools/e2e-agent/` cuando el flujo sea end-to-end o toque procesamiento documental.

### Observabilidad y sanitizacion

Toda observabilidad nueva debe incluir cuando aplique:

- `requestId`.
- `usuarioId`.
- `operationId`.
- `stableSourceId`.
- `durationMs`.
- `errorCode`.
- `metaStatus`.
- `Code`.
- `UserMessage`.

No registrar en logs:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.

## ENTREGABLE FINAL

El cierre del agente debe reportar:

- Archivos de codigo modificados.
- Archivos SQL/migraciones creados.
- Carpeta tecnica creada para este prompt.
- Archivos de documentacion actualizados.
- Pruebas ejecutadas con comandos exactos y resultado.
- E2E ejecutado o razon tecnica si no aplica.
- Riesgos residuales.
- Evidencia de que `opsxj prompt-review` del prompt no tiene blockers.

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en modularizacion incremental, compatibilidad binaria/funcional y migracion controlada de componentes reutilizables. Debes centralizar componentes OCR que hoy estan acoplados a Contexto Historico, sin romper el flujo existente ni mezclar esta migracion con implementacion de motor OCR, jobs, worker o E2E funcional.

## CONTEXTO

La arquitectura aprobada define OCR como servicio interno reusable seleccionado por Document Processing.

Actualmente hay componentes OCR reutilizables ubicados bajo el arbol funcional de Contexto Historico:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`

Componentes relevantes detectados o esperados:

- `RespuestaHistoricalOcrOptions`
- `TesseractRespuestaHistoricalOcrEngine`
- `RespuestaHistoricalOcrQualityEvaluator`
- componentes auxiliares de ejecucion OCR, artefactos, opciones o calidad que esten en la misma ruta.

Prompts previos relacionados:

- Prompt 01: modelo `ra_ocr_*` y resolucion de configuracion.
- Prompt 02: servicio interno OCR PDF/imagenes reutilizando componentes existentes.
- Prompt 03: artefactos OCR, PDF/A y retencion.
- Prompt 04: worker asincrono y reportes.
- Prompt 05: integracion OCR con Document Processing.

Este prompt no reemplaza esos prompts. Solo centraliza ubicacion y abstracciones de componentes OCR reutilizables cuando ya existe una base funcional.

## OBJETIVO

Migrar o adaptar de forma controlada los componentes OCR reutilizables desde la ubicacion acoplada a Contexto Historico hacia una ubicacion central del componente OCR/Document Processing.

Estado objetivo recomendado:

```text
MiApp.Services/Service/<Dominio>/<Componente>/DocumentProcessing/Ocr/
  Configuration/
  Engines/
  Quality/
  Processing/
  Artifacts/
  Compatibility/
```

El resultado debe permitir que:

- Document Processing use los componentes OCR centrales.
- Contexto Historico no se rompa durante la transicion.
- Los nombres nuevos no queden acoplados a `RespuestaHistorical` salvo wrappers de compatibilidad.
- El codigo viejo quede como fachada temporal o se actualice con compatibilidad demostrada.

## RESTRICCIONES CRITICAS

- No reimplementar OCR desde cero.
- No cambiar comportamiento funcional del motor OCR.
- No cambiar semantica de calidad textual.
- No eliminar componentes antiguos sin wrappers/fachadas y pruebas de compatibilidad.
- No mezclar esta migracion con procesamiento PDF/A, worker asincrono, API publica ni integracion funcional de Contexto Historico.
- No tocar Office.
- No migrar consumidores funcionales de Contexto Historico en este prompt; eso pertenece a `ServicioDocumentProcessing/IntegracionContextoHistorico`.
- No crear deuda nueva dejando clases reutilizables bajo rutas funcionales de Contexto Historico.
- No registrar contenido documental en logs.
- No usar permisos hardcodeados.

## COMPONENTES A MIGRAR O ADAPTAR

### Opciones OCR

Origen posible:

- `RespuestaHistoricalOcrOptions`

Destino conceptual:

- `OcrProcessingOptions`
- `DocumentProcessing/Ocr/Configuration/`

Reglas:

- Mantener `RespuestaHistoricalOcrOptions` como compatibilidad temporal si hay consumidores existentes.
- Crear mapping explicito de `RespuestaHistoricalOcrOptions` hacia `OcrProcessingOptions` si aplica.
- No eliminar fallback `appsettings/env`.
- Documentar equivalencia campo a campo.

### Motor OCR

Origen posible:

- `TesseractRespuestaHistoricalOcrEngine`

Destino conceptual:

- `TesseractOcrEngine`
- `DocumentProcessing/Ocr/Engines/`

Reglas:

- Mantener comportamiento actual.
- Si se renombra, dejar wrapper compatible con el nombre anterior o actualizar DI y consumidores con pruebas.
- No crear un segundo motor Tesseract paralelo.
- Extraer solo dependencias genericas, no dependencias funcionales de Contexto Historico.

### Evaluador de calidad

Origen posible:

- `RespuestaHistoricalOcrQualityEvaluator`

Destino conceptual:

- `OcrTextQualityEvaluator`
- `DocumentProcessing/Ocr/Quality/`

Reglas:

- Mantener reglas actuales de texto valido, texto corrupto, longitud minima y confianza minima.
- Si se ajusta una regla, debe documentarse como cambio funcional y tener prueba especifica.
- No duplicar evaluadores.

### Servicio de procesamiento

Destino conceptual:

- `IOcrProcessingService`
- `OcrProcessingService`
- `DocumentProcessing/Ocr/Processing/`

Reglas:

- Debe usar motor, opciones/configuracion y evaluador centralizados.
- Debe aceptar metadata generica de Document Processing: `operationId`, `stableSourceId`, `filePath`, `fileExtension`, `profileKey`.
- No debe depender de `idRespuestaRadicado` ni de modelos funcionales de Contexto Historico.

### Compatibilidad temporal

Destino conceptual:

- `DocumentProcessing/Ocr/Compatibility/`

Reglas:

- Wrappers/fachadas antiguas solo deben delegar a componentes centrales.
- Cada wrapper debe tener comentario minimo explicando que existe por compatibilidad temporal.
- La documentacion debe indicar plan de retiro o condicion para retirar wrappers.

## ESTRUCTURA AFECTADA

Revisar y adaptar segun patrones reales del repo:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`
- ruta central nueva o existente `MiApp.Services/Service/.../DocumentProcessing/Ocr/`
- DI modular en `DocuArchi.Api/Infrastructure/DependencyInjection/`
- tests focales de servicios OCR y Contexto Historico.

Si se requieren DTOs/modelos internos, usar rutas canonicas:

- `MiApp.DTOs/DTOs/.../DocumentProcessing/Ocr/`
- `MiApp.Models/Models/.../DocumentProcessing/Ocr/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Componentes esperados, ajustables al patron real del repo:

- `DocumentProcessing/Ocr/Configuration/OcrProcessingOptions.cs`
- `DocumentProcessing/Ocr/Configuration/OcrOptionsMapper.cs`
- `DocumentProcessing/Ocr/Engines/IOcrEngine.cs`
- `DocumentProcessing/Ocr/Engines/TesseractOcrEngine.cs`
- `DocumentProcessing/Ocr/Quality/IOcrTextQualityEvaluator.cs`
- `DocumentProcessing/Ocr/Quality/OcrTextQualityEvaluator.cs`
- `DocumentProcessing/Ocr/Processing/IOcrProcessingService.cs`
- `DocumentProcessing/Ocr/Processing/OcrProcessingService.cs`
- `DocumentProcessing/Ocr/Compatibility/*` si se requieren wrappers.

## REPOSITORIOS

Repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

Repos que pueden verse afectados segun ubicacion real:

- `MiApp.Services`
- `MiApp.DTOs` si hay contratos compartidos.
- `MiApp.Models` si hay modelos internos compartidos.
- `DocuArchi.Api` si hay DI.
- `DocuArchiCore` para documentacion y OpenSpec.

## FLUJO OFICIAL

1. Inventariar componentes OCR actuales bajo `ContextoHistorico/DocumentExtraction/Ocr/`.
2. Clasificar cada componente:
   - reusable generico.
   - acoplado a Contexto Historico.
   - wrapper/fachada de compatibilidad.
   - no migrable en este prompt.
3. Crear estructura central `DocumentProcessing/Ocr/` si no existe.
4. Migrar/adaptar componentes genericos a la estructura central.
5. Renombrar abstracciones acopladas a `RespuestaHistorical` solo cuando sea seguro.
6. Dejar wrappers o adapters para consumidores existentes.
7. Actualizar DI para que nuevos consumidores resuelvan componentes centrales.
8. Ejecutar pruebas de compatibilidad de OCR y Contexto Historico.
9. Documentar mapa origen -> destino y plan de retiro de wrappers.

## OBSERVABILIDAD OBLIGATORIA

Esta migracion no debe aumentar logs funcionales innecesarios. Si se agregan logs de wiring o compatibilidad, deben incluir:

- `operationId` si existe.
- `stableSourceId` si existe.
- componente origen.
- componente central destino.
- `durationMs` cuando aplique.
- `errorCode` en fallos.

No registrar:

- tokens.
- passwords.
- connection strings.
- contenido documental.
- SQL sensible.

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar comandos exactos:

- Build completo del API o solucion afectada.
- Tests unitarios del motor OCR central.
- Tests unitarios del evaluador de calidad central.
- Tests del mapper de opciones si aplica.
- Tests DI para confirmar resolucion de componentes centrales y wrappers.
- Tests de compatibilidad para consumidores existentes que antes usaban componentes `RespuestaHistorical*`.
- Tests focales que confirmen que no se duplicaron motores Tesseract ni evaluadores de calidad.

Casos minimos:

- `RespuestaHistoricalOcrOptions` se mapea a `OcrProcessingOptions` sin perder campos.
- `TesseractRespuestaHistoricalOcrEngine` o wrapper equivalente delega al motor central.
- `RespuestaHistoricalOcrQualityEvaluator` o wrapper equivalente conserva resultado de calidad.
- `IOcrProcessingService` usa componentes centrales.
- Contexto Historico compila y sus tests existentes pasan.

## E2E

E2E recomendado, no sustituto de pruebas focales:

- Ejecutar una prueba OCR con archivo local controlado usando la ruta central.
- Ejecutar una prueba de compatibilidad desde el flujo antiguo si todavia existe wrapper.
- Confirmar que ambos caminos producen estados equivalentes para el mismo archivo.

Si el ambiente no tiene OCRmyPDF/Tesseract instalado, documentar bloqueo tecnico y ejecutar prueba de DI/adapter con motor fake controlado, sin marcar OCR real como exitoso.

## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

`Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/06-migracion-componentes-ocr-reutilizables-document-processing/`

Para esta implementacion OCR, si el SCRUM real ya define dominio/componente, reemplazar placeholders por la ruta real del SCRUM. Si no existe ruta SCRUM aun, crear la carpeta bajo el arbol tecnico real acordado y dejar referencia cruzada en:

`Docs/Architecture/SevicioOCR/README.md`

Archivos minimos obligatorios dentro de la carpeta propia del prompt:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `03-Funciones.md`
- `04-Contratos.md`
- `05-Pruebas.md`
- `06-Observabilidad.md`
- `02-Modelo-De-Requerimientos.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por ser servicio interno sin UI o sin API publica directa, el archivo igualmente debe existir y explicar explicitamente `No aplica`, con justificacion tecnica.

La documentacion debe incluir funciones, parametros, retorno y errores para cada clase/interface publica creada o modificada.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar:

- `Docs/Architecture/SevicioOCR/README.md`
- `Docs/Architecture/ServicioDocumentProcessing/README.md` si cambia el contrato interno de consumo OCR.
- Documentacion tecnica de Contexto Historico si aun menciona que los componentes OCR reutilizables viven exclusivamente bajo su arbol funcional.

Documentar obligatoriamente:

1. Mapa origen -> destino de cada clase migrada o adaptada.
2. Componentes que quedan como wrappers de compatibilidad.
3. Componentes no migrados y razon tecnica.
4. Cambios de namespace.
5. Cambios de DI.
6. Pruebas de compatibilidad.
7. Riesgos residuales.
8. Plan de retiro de wrappers.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar cualquier documento que quede inconsistente con la nueva ubicacion central OCR. En particular, corregir documentos que indiquen:

- OCR reusable vive exclusivamente en `ContextoHistorico/DocumentExtraction/Ocr`.
- Document Processing debe llamar componentes `RespuestaHistorical*` directamente.
- No existe capa central `DocumentProcessing/Ocr`.
- Los wrappers de compatibilidad son implementacion final y no temporal.

## CRITERIOS DE ACEPTACION

- Componentes OCR reutilizables estan centralizados o adaptados detras de ruta `DocumentProcessing/Ocr` o equivalente.
- No hay un segundo motor Tesseract paralelo.
- No hay un segundo evaluador de calidad paralelo.
- Wrappers de compatibilidad existen si consumidores antiguos aun los requieren.
- Contexto Historico compila y mantiene compatibilidad.
- Document Processing puede consumir la ubicacion central.
- DI resuelve componentes centrales.
- Tests y build pasan.
- Documentacion queda actualizada y lista para Jira.