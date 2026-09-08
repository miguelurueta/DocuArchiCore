# Prompt 02 - Servicio interno OCR para PDF e imagenes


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

Para OCR interno, reemplazar `<Dominio>/<Componente>` por la ruta real acordada del modulo `DocumentProcessing/Ocr` o por la ruta existente equivalente del repo. Si una ruta canonica no existe, crearla siguiendo el patron del repo y documentar la decision.

### Controller/API si aplica

Si el prompt crea o modifica API/controller, debe exigir obligatoriamente:

- Ruta fisica canonica en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- `[ApiController]`.
- `[Authorize]`.
- Respuestas `AppResponses<T>`.
- Swagger/OpenAPI documentando request, response success/error, codigos HTTP y OperationFilter si hay archivos.
- Controller sin SQL.`r`n- No acceso directo a repositories desde controller.`r`n- Delegar a service/use case.
- Controller sin acceso directo a repositories.
- Controller delegando a service/use case.
- Patron de errores con `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion.
- Errores/metadata con `requestId`, `usuarioId`, `errorCode`, `metaStatus`, `Code` y `UserMessage`.

Si este prompt no crea API publica, debe documentar explicitamente `No aplica API publica` y explicar que el consumo entra por `IDocumentProcessingService` o por la API Document Processing definida en `Docs/Architecture/ServicioDocumentProcessing/README.md`.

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

01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Contratos.md
05-Pruebas.md
06-Observabilidad.md
02-Modelo-De-Requerimientos.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md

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


## LIMITE DE ALCANCE SOBRE ESTRUCTURA EXISTENTE

Este prompt no corrige deuda tecnica estructural del modulo `DocumentExtraction` y no debe convertirse en un refactor de carpetas.

Reglas obligatorias de alcance:

- No mover servicios existentes como objetivo principal.
- No reorganizar archivos raiz de `DocumentExtraction/` como parte de este prompt.
- No tocar Office ni rutas `Office/` salvo para confirmar que OCR no procesa Office.
- No crear una capa `Core/` nueva para resolver deuda transversal.
- No corregir deuda tecnica de raiz; si se detecta, documentarla como riesgo o pendiente para otro prompt.
- No ampliar el alcance a migrar consumidores funcionales de Contexto Historico hacia Document Processing; eso pertenece a los prompts de integracion Contexto Historico.

Ubicacion permitida para codigo nuevo de este prompt:

- Subcarpetas OCR existentes o equivalentes, por ejemplo `DocumentExtraction/Ocr/Processing/`, `DocumentExtraction/Ocr/Engines/`, `DocumentExtraction/Ocr/Quality/`, `DocumentExtraction/Ocr/Artifacts/`.
- Si el repo ya tiene una ruta reusable `DocumentProcessing/Ocr/`, puede usarse solo para componentes nuevos del motor OCR, no para mover codigo existente sin necesidad.

Si se modifica un archivo existente en raiz, debe ser solo por compatibilidad minima, fachada o wiring necesario para exponer `IOcrProcessingService`. No agregar ahi nuevas responsabilidades extensas.

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio, por ejemplo `Docs/Architecture/SevicioOCR/README.md`, solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

## ROL ESPERADO

Actua como ingeniero senior .NET especializado en procesamiento OCR local de alto volumen. Debes integrar el motor OCR existente con el nuevo modelo `ra_ocr_`, manteniendo el servicio como componente interno seleccionado por Document Processing.

## CONTEXTO

Depende del Prompt 01. Deben existir `ra_ocr_*`, repositorios y `IOcrConfigurationResolver`.

El repo ya tiene componentes OCR en:

- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`

Hay soporte actual para:

- Tesseract local.
- OCRmyPDF local.
- OCR PDF con `force-ocr`, `redo-ocr`, `skip-text`, `deskew`.
- Evaluacion de calidad textual.

## REUTILIZACION OBLIGATORIA DE COMPONENTES EXISTENTES

Este prompt no debe implementar OCR desde cero. Debe reutilizar y envolver los componentes OCR existentes del repo, dejando una fachada reusable para Document Processing.

Ruta existente a revisar primero:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`

Componentes existentes que deben reutilizarse cuando esten disponibles:

- `RespuestaHistoricalOcrOptions`
  - Usar como fallback de configuracion desde `appsettings/env`.
  - No reemplazarla abruptamente por DB.
  - Mapear sus valores hacia el snapshot efectivo de ejecucion cuando no exista perfil activo en `ra_ocr_*`.

- `TesseractRespuestaHistoricalOcrEngine`
  - Reutilizar como motor base para OCR local.
  - No crear otro wrapper de Tesseract/OCRmyPDF si este componente ya cubre la ejecucion necesaria.
  - Adaptarlo detras de `IOcrEngine` o `IOcrProcessingService` si hace falta, manteniendo compatibilidad.

- `RespuestaHistoricalOcrQualityEvaluator`
  - Reutilizar para decidir `ready`, `low_quality` o `pending_ocr` segun texto, confianza y caracteres corruptos.
  - No duplicar reglas de calidad textual en otra clase salvo que sea un adapter del evaluador existente.

Configuraciones existentes que deben preservarse como fallback:

- `Enabled`
- `Provider`
- `TesseractExecutablePath`
- `OcrMyPdfExecutablePath`
- `GhostscriptExecutablePath`
- `Languages`
- `TimeoutSeconds`
- `OcrMyPdfJobs`
- `OcrMyPdfOptimize`
- `OcrMyPdfDeskew`
- `OcrMyPdfForceOcr`
- `OcrMyPdfRedoOcr`
- `OcrMyPdfSkipText`
- `MinMeanConfidence`
- `MinTextLength`
- `ArtifactsRootPath`
- `KeepArtifactsOnSuccess`
- `KeepArtifactsOnFailure`

Componentes del Prompt 01 que debe reutilizar si ya existen:

- `IOcrConfigurationResolver`
- `IOcrConfigurationRepository`
- `IOcrJobRepository`
- `IOcrArtifactRepository`
- tablas `ra_ocr_engine_config`, `ra_ocr_profile_config`, `ra_ocr_job`, `ra_ocr_artifact`

Regla de composicion esperada:

```text
Document Processing
  -> IOcrProcessingService
     -> IOcrConfigurationResolver
        -> ra_ocr_* o fallback RespuestaHistoricalOcrOptions
     -> TesseractRespuestaHistoricalOcrEngine / motor existente
     -> RespuestaHistoricalOcrQualityEvaluator
     -> ra_ocr_job
```

Prohibiciones explicitas:

- No crear un segundo motor Tesseract si `TesseractRespuestaHistoricalOcrEngine` es suficiente.
- No duplicar evaluacion de calidad si `RespuestaHistoricalOcrQualityEvaluator` cubre el caso.
- No eliminar `RespuestaHistoricalOcrOptions` en este prompt.
- No cambiar la semantica de las opciones existentes sin documentar compatibilidad.
- No mover componentes existentes por deuda tecnica estructural.
- No acoplar el nuevo `IOcrProcessingService` a Contexto Historico; debe recibir metadata generica de Document Processing.

Si algun componente existente no sirve para el nuevo contrato, el agente debe justificarlo tecnicamente, documentar el gap y crear solo el adapter minimo necesario.
## OBJETIVO

Implementar o adaptar `IOcrProcessingService` como servicio interno reusable que reciba ruta fisica segura y metadata normalizada desde Document Processing, procese PDF/imagenes y persista `ra_ocr_job` con resultado tecnico.

## RESTRICCIONES CRITICAS

- No crear endpoint publico OCR.
- No recibir chunks ni archivos binarios directamente.
- No resolver `temporary-upload` ni `stored-document`; eso pertenece a Document Processing.
- No procesar Office como OCR.
- No indexar fragmentos corruptos.
- No marcar `ready` si el texto no cumple calidad minima.
- No apagar OCR si el perfil lo requiere.
- No hardcodear permisos ni perfiles.

## ESTRUCTURA AFECTADA

Revisar y adaptar:

- `.../DocumentExtraction/Ocr/RespuestaHistoricalOcrOptions.cs`
- `.../DocumentExtraction/Ocr/TesseractRespuestaHistoricalOcrEngine.cs`
- `.../DocumentExtraction/Ocr/RespuestaHistoricalOcrQualityEvaluator.cs`
- servicios actuales de extraccion documental que invocan OCR.

Crear componentes nuevos bajo la ruta OCR especializada existente o una subcarpeta interna reusable, siguiendo convenciones del repo. No mover componentes existentes salvo que sea estrictamente necesario y este justificado como compatibilidad minima:

- `MiApp.Services/Service/.../DocumentProcessing/Ocr/`

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Interfaces sugeridas:

- `IOcrProcessingService`
- `IOcrEngine`
- `IOcrTextQualityEvaluator`
- `IOcrArtifactWriter`

DTOs sugeridos:

- `OcrProcessingRequest`
- `OcrProcessingResult`
- `OcrQualityResult`
- `OcrArtifactDescriptor`

## REPOSITORIOS

Repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

## FLUJO OFICIAL

1. Document Processing entrega ruta fisica segura y metadata.
2. `IOcrProcessingService` crea `ra_ocr_job` en `processing` o actualiza job creado.
3. Resuelve perfil con `IOcrConfigurationResolver`.
4. Determina estrategia por extension:
   - `.pdf`: OCRmyPDF/Tesseract segun perfil.
   - `.jpg`, `.jpeg`, `.png`, `.tif`, `.tiff`, `.bmp`: Tesseract imagen.
5. Extrae texto y calidad.
6. Si texto es valido, retorna `ready`.
7. Si texto es corrupto o insuficiente, retorna `low_quality` o `pending_ocr` segun caso.
8. Si extension no aplica, retorna `unsupported`.
9. Persiste estado final en `ra_ocr_job`.

## OBSERVABILIDAD OBLIGATORIA

Logs estructurados con:

- `operationId`
- `stableSourceId`
- `ocrJobId`
- `provider`
- `profileKey`
- `fileExtension`
- `durationMs`
- `status`
- `errorCode`

Persistir en `ra_ocr_job`:

- status.
- intentos.
- error code/message.
- mean confidence.
- text length.
- page count si aplica.
- selected config snapshot.

## PRUEBAS OBLIGATORIAS

- Unit tests de seleccion de motor por extension.
- Unit tests de calidad textual:
  - texto valido.
  - texto corrupto.
  - texto insuficiente.
  - imagen/PDF sin texto.
- Tests de persistencia de estado `ready`, `failed`, `low_quality`, `unsupported`.
- Build completo.

## E2E

E2E real obligatorio con archivos locales controlados:

- PDF con texto valido o escaneado.
- Imagen `.png` o `.jpg` con texto.
- Caso de extension no soportada.

El E2E debe validar:

- Se crea `ra_ocr_job`.
- El estado final es correcto.
- Hay texto cuando corresponde.
- No se crean fragmentos corruptos.


## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/02-servicio-interno-motor-pdf-imagen/

Para esta implementacion OCR, si el SCRUM real ya define dominio/componente, reemplazar placeholders por la ruta real del SCRUM. Si no existe ruta SCRUM aun, crear la carpeta bajo el arbol tecnico real acordado y dejar referencia cruzada en:

Docs/Architecture/SevicioOCR/README.md

Archivos minimos obligatorios dentro de la carpeta propia del prompt:

- 1-Resumen.md
- 2-Cambios-Tecnicos.md
- 3-Funciones.md
- 4-Contratos.md
- 5-Pruebas.md
- 6-Observabilidad.md
- 2-Modelo-De-Requerimientos.md
- 5-Contratos-Api.md
- 6-Documento-Tecnico-Frontend.md
- Diagramas/01-Casos-De-Uso.md
- Diagramas/02-Secuencia.md
- Diagramas/03-Estados.md
- Diagramas/04-Clases.md

Los diagramas deben usar Mermaid cuando aplique. Si algun archivo no aplica por ser servicio interno sin UI o sin API publica directa, el archivo igualmente debe existir y explicar explicitamente No aplica, con justificacion tecnica.

La documentacion debe incluir funciones, parametros, retorno y errores para cada clase/interface publica creada o modificada.

Si este prompt actualiza codigo existente, debe ubicar documentacion existente, actualizarla y solicitar ruta al usuario si no se encuentra.

## DOCUMENTACION TECNICA OBLIGATORIA DEL CAMBIO

Actualizar:

- `Docs/Architecture/SevicioOCR/README.md`

Documentar:

- Interfaces implementadas.
- Motores soportados.
- Estados y errores reales.
- Como Document Processing debe invocar el servicio interno.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar cualquier documento tecnico de Contexto Historico que todavia describa OCR como acoplado al flujo anterior.

## CRITERIOS DE ACEPTACION

- OCR procesa PDF e imagen desde ruta segura.
- Usa configuracion `ra_ocr_` con fallback.
- Persiste `ra_ocr_job`.
- No expone API publica OCR.
- Tests y E2E pasan.




