# Prompt 05 - Integracion OCR con Document Processing, E2E real y documentacion final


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

Actua como arquitecto senior de integracion backend y calidad enterprise. Debes conectar el servicio OCR interno con Document Processing, validar el flujo completo con E2E real y cerrar documentacion tecnica.

## CONTEXTO

Depende de los Prompts 01 a 04 y del documento superior:

- `Docs/Architecture/ServicioDocumentProcessing/README.md`

OCR no es API publica principal. Document Processing decide si invoca OCR.

Fuentes oficiales de Document Processing:

- `temporary-upload`
- `stored-document`
- `physical-path`

## OBJETIVO

Integrar OCR como procesador interno de Document Processing, soportando fuentes `temporary-upload`, `stored-document` y `physical-path`, con E2E real y documentacion final completa.

## RESTRICCIONES CRITICAS

- No crear endpoint publico OCR separado.
- No subir archivos por chunks desde OCR.
- No obligar a re-subir documentos ya almacenados.
- No invocar OCR para Office con texto valido.
- No ocultar fallos de OCR/PDF-A.
- No marcar E2E como exitoso sin validar tablas y artefactos reales.
- No usar permisos hardcodeados.

## ESTRUCTURA AFECTADA

- Document Processing API/servicio si ya existe.
- `IDocumentProcessingService`.
- Orquestador Document Processing.
- Servicio OCR interno.
- Repositorios `ra_docproc_*` y `ra_ocr_*`.
- Pruebas E2E existentes.

## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Consumidor comun:

- `IDocumentProcessingService`
- `DocumentProcessingOrchestrator`

Procesador OCR interno:

- `IOcrProcessingService`

Resolvers requeridos:

- Temporary upload resolver usando `IStorageUploadPathResolver`.
- Stored document resolver reutilizando servicios/repositorios existentes de almacenamiento documental.
- Physical path resolver solo interno/controlado.

## REPOSITORIOS

Repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

Docs:

- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\ServicioDocumentProcessing\README.md`
- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\SevicioOCR\README.md`

## FLUJO OFICIAL

1. Cliente o modulo interno crea solicitud Document Processing.
2. Document Processing resuelve fuente:
   - `temporary-upload`: valida completed y ownership.
   - `stored-document`: resuelve gabinete/idDocumento/alias.
   - `physical-path`: valida ruta interna segura.
3. Detecta extension/MIME/tamano.
4. Si PDF escaneado/corrupto o imagen, selecciona OCR.
5. Crea `ra_docproc_job`.
6. Crea `ra_ocr_job`.
7. Ejecuta OCR sincrono o asincrono segun perfil/tamano.
8. Registra artefactos `ra_ocr_artifact`.
9. Refleja artefactos comunes en `ra_docproc_artifact`.
10. Actualiza estado `ra_docproc_job`.
11. API/servicio devuelve estado y resultado normalizado.

## OBSERVABILIDAD OBLIGATORIA

Debe quedar trazabilidad cruzada:

- `ra_docproc_job.id`
- `ra_ocr_job.id`
- `operation_id`
- `stable_source_id`
- source type.
- processor type `OCR`.
- status comun y status OCR.
- error code comun y especializado.

Logs/eventos:

- `docproc_processor_selected`.
- `docproc_ocr_job_created`.
- `docproc_ocr_completed`.
- `docproc_ocr_failed`.
- `docproc_artifact_reflected`.

## PRUEBAS OBLIGATORIAS

- Unit tests de enrutamiento:
  - PDF/imagen -> OCR.
  - Office -> no OCR.
  - unsupported -> unsupported.
- Tests de fuente:
  - `temporary-upload` completed.
  - `stored-document` resuelto.
  - `physical-path` interno.
- Tests de reflejo de artefactos OCR en `ra_docproc_artifact`.
- Tests de permisos/ownership sin hardcodear permisos.
- Build completo.

## E2E

E2E real obligatorio:

1. `physical-path` con PDF o imagen real:
   - crea `ra_docproc_job`.
   - crea `ra_ocr_job`.
   - genera texto.
   - registra artefactos.

2. `stored-document` con documento real existente:
   - usar gabinete/idDocumento/alias valido del entorno.
   - no volver a subir archivo.
   - validar tablas `ra_docproc_*` y `ra_ocr_*`.

3. `temporary-upload`:
   - usar API chunk existente.
   - completar upload.
   - crear job Document Processing.
   - validar OCR y artefactos.

4. Caso negativo:
   - archivo no soportado o corrupto.
   - debe quedar `unsupported`, `failed` o `low_quality` con error code.

Cada E2E debe dejar evidencia SQL de:

- `ra_docproc_job`.
- `ra_ocr_job`.
- `ra_ocr_artifact`.
- `ra_docproc_artifact`.


## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/05-integracion-document-processing-e2e-documentacion/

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

- `Docs/Architecture/ServicioDocumentProcessing/README.md`
- `Docs/Architecture/SevicioOCR/README.md`

Documentar:

- Flujo final OCR desde Document Processing.
- Parametros de API.
- Consumo interno.
- Fuentes soportadas.
- Evidencia E2E.
- Tablas afectadas.
- Permisos reales requeridos.
- Errores operativos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar cualquier documento tecnico de Contexto Historico o DocumentExtraction que todavia indique que OCR se invoca directamente o que solo aplica a PDF.

## CRITERIOS DE ACEPTACION

- Document Processing invoca OCR internamente.
- `stored-document` esta soportado en alcance inicial.
- `temporary-upload` reutiliza chunk API existente.
- `physical-path` queda solo para consumo interno controlado.
- E2E real pasa y deja evidencia en tablas.
- Documentacion final esta actualizada.




