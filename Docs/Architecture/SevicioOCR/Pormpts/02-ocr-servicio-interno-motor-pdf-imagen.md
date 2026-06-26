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


## ORGANIZACION DE CARPETAS Y DEUDA TECNICA DE RAIZ

El repo tiene rutas existentes donde quedaron archivos grandes en la raiz del modulo junto a subcarpetas especializadas. Ejemplo real:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/`

En esa ruta existen archivos raiz y subcarpetas:

- `IRespuestaHistoricalDocumentExtractionAdminService.cs`
- `IRespuestaHistoricalDocumentExtractionService.cs`
- `Ocr/`
- `Office/`

Regla obligatoria para esta implementacion:

- No crear nuevos servicios, DTOs, helpers, repositories ni clases de soporte sueltos en la raiz de un directorio que ya tiene subcarpetas especializadas.
- Crear una carpeta especializada por responsabilidad tecnica.
- Usar `Core/` solo si el modulo ya tiene esa convencion o si se crea una capa comun claramente justificada.
- Para OCR, nuevos componentes deben vivir bajo subcarpetas como `Ocr/Configuration/`, `Ocr/Processing/`, `Ocr/Artifacts/`, `Ocr/Workers/`, `Ocr/Reports/` o equivalente.
- Para Office, nuevos componentes deben vivir bajo subcarpetas como `Office/Configuration/`, `Office/Extraction/`, `Office/Conversion/`, `Office/Artifacts/`, `Office/Workers/`, `Office/Reports/` o equivalente.
- Si se modifica un archivo existente en raiz, debe ser por compatibilidad o fachada; no agregar ahi nuevas responsabilidades extensas.
- Si se detecta deuda tecnica en raiz, documentarla como deuda existente y no ampliarla.

Regla equivalente para documentacion:

- No dejar archivos tecnicos sueltos en la raiz del directorio de documentacion.
- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio, por ejemplo `Docs/Architecture/ServicioOfficeExtraction/README.md`, solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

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

Crear o mover componentes a una ruta interna reusable, siguiendo convenciones del repo:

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

-  1-Resumen.md
-  2-Cambios-Tecnicos.md
-  3-Funciones.md
-  4-Contratos.md
-  5-Pruebas.md
-  6-Observabilidad.md
-  2-Modelo-De-Requerimientos.md
-  5-Contratos-Api.md
-  6-Documento-Tecnico-Frontend.md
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




