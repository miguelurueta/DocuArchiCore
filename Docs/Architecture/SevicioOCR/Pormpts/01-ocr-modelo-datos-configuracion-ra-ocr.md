# Prompt 01 - Modelo de datos y configuracion OCR ra_ocr_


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

Actua como arquitecto senior .NET/MySQL especializado en procesamiento documental, migraciones controladas, trazabilidad operativa y configuracion auditable de motores OCR. Debes implementar solo la base de datos, repositorios y resolucion de configuracion OCR. No implementes procesamiento OCR en este prompt.

## CONTEXTO

La arquitectura aprobada esta documentada en:

- `Docs/Architecture/ServicioDocumentProcessing/README.md`
- `Docs/Architecture/SevicioOCR/README.md`
- `Docs/Architecture/ServicioOfficeExtraction/README.md`

OCR es un servicio interno seleccionado por Document Processing. La API publica y el consumo funcional entran por Document Processing, no por OCR directamente.

El servicio OCR debe tener configuracion propia con prefijo `ra_ocr_`. Las configuraciones actuales existen en `RespuestaHistoricalOcrOptions` y `appsettings`, pero deben migrarse a un modelo auditable con fallback seguro.

## OBJETIVO

Implementar el modelo inicial `ra_ocr_` para motores, perfiles, jobs y artefactos OCR, dejando lista la capa de persistencia y resolucion de configuracion para los siguientes prompts.

## RESTRICCIONES CRITICAS

- No crear API publica OCR.
- No modificar el flujo Office.
- No mover configuraciones Office a `ra_ocr_`.
- No romper la configuracion actual por `appsettings`; debe quedar fallback.
- No guardar rutas de binarios en base de datos como unica fuente obligatoria. Si se permite DB, debe existir fallback `appsettings/env`.
- No ejecutar OCR real en este prompt.
- No usar rutas hardcodeadas salvo valores de seed documentados.
- No eliminar ni revertir cambios existentes no relacionados.

## ESTRUCTURA AFECTADA

Revisar y respetar patrones existentes en:

- `DocuArchi.Api/Infrastructure/DependencyInjection/`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Ocr/`
- `MiApp.Models/Models/GestionCorrespondencia/AgentContext/ContextoHistorico/`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/`
- ubicacion existente de scripts SQL/migraciones del repo.

## MODELOS Y DTOS ESPERADOS

Este prompt debe acotar explicitamente modelos de persistencia, modelos internos y DTOs. No debe crear DTOs de ejecucion OCR real; esos pertenecen a prompts posteriores.

### Modelos de persistencia esperados

Ruta sugerida, ajustable al patron real del repo:

`MiApp.Models/Models/.../DocumentProcessing/Ocr/`

Modelos minimos:

- `OcrEngineConfig`
- `OcrProfileConfig`
- `OcrJob`
- `OcrArtifact`

#### `OcrEngineConfig`

Representa `ra_ocr_engine_config`.

Campos esperados:

- `long Id`
- `string EngineKey`
- `string Provider`
- `string DisplayName`
- `string Languages`
- `int TimeoutSeconds`
- `int MaxParallelJobs`
- `string? ExecutableConfigJson`
- `bool IsActive`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: definir motores OCR disponibles, por ejemplo `ocrmypdf-local`, `tesseract-local` o proveedor externo futuro.

#### `OcrProfileConfig`

Representa `ra_ocr_profile_config`.

Campos esperados:

- `long Id`
- `string ProfileKey`
- `long EngineConfigId`
- `string SourceKind`
- `string FileExtensions`
- `bool ForceOcr`
- `bool RedoOcr`
- `bool SkipText`
- `bool Deskew`
- `int OptimizeLevel`
- `int MinTextLength`
- `decimal MinMeanConfidence`
- `ulong? MaxFileBytes`
- `int? MaxPages`
- `string OutputPdfMode`
- `string? PdfaVersion`
- `bool ValidatePdfa`
- `string PdfaFailureAction`
- `string? RetryPolicyJson`
- `bool IsActive`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: definir perfiles OCR por tipo de fuente, extension, calidad minima, limites y politica PDF/PDF-A.

#### `OcrJob`

Representa `ra_ocr_job`.

Campos esperados:

- `long Id`
- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `long? ProfileConfigId`
- `string Provider`
- `string Status`
- `decimal? MeanConfidence`
- `int? TextLength`
- `int? PageCount`
- `int AttemptCount`
- `string? ErrorCode`
- `string? ErrorMessage`
- `string? SelectedConfigJson`
- `DateTime? StartedAt`
- `DateTime? FinishedAt`
- `DateTime CreatedAt`
- `DateTime? UpdatedAt`

Responsabilidad: registrar preparacion o ejecucion OCR. En este prompt puede crearse/prepararse sin ejecutar motor OCR.

#### `OcrArtifact`

Representa `ra_ocr_artifact`.

Campos esperados:

- `long Id`
- `long OcrJobId`
- `string ArtifactType`
- `string ArtifactPath`
- `string? ArtifactHash`
- `ulong? SizeBytes`
- `string? MimeType`
- `string RetentionPolicy`
- `DateTime CreatedAt`

Responsabilidad: dejar lista la trazabilidad de artefactos OCR para prompts posteriores. Este prompt no debe generar artefactos reales.

### Modelos internos esperados

Ruta sugerida:

`MiApp.Services/Service/.../DocumentProcessing/Ocr/Configuration/`

Modelos internos minimos:

- `OcrEffectiveConfiguration`
- `OcrConfigurationSnapshot`

#### `OcrEffectiveConfiguration`

Configuracion efectiva devuelta por `IOcrConfigurationResolver`.

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `string SourceKind`
- `string Languages`
- `int TimeoutSeconds`
- `int MaxParallelJobs`
- `bool ForceOcr`
- `bool RedoOcr`
- `bool SkipText`
- `bool Deskew`
- `int OptimizeLevel`
- `int MinTextLength`
- `decimal MinMeanConfidence`
- `ulong? MaxFileBytes`
- `int? MaxPages`
- `string OutputPdfMode`
- `string? PdfaVersion`
- `bool ValidatePdfa`
- `string PdfaFailureAction`
- `string? TesseractExecutablePath`
- `string? OcrMyPdfExecutablePath`
- `string? GhostscriptExecutablePath`
- `bool UsedFallback`
- `string? FallbackReason`

Responsabilidad: representar la configuracion ya resuelta desde DB o fallback `RespuestaHistoricalOcrOptions`.

#### `OcrConfigurationSnapshot`

Modelo serializable para `ra_ocr_job.selected_config_json`.

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `long? EngineConfigId`
- `long? ProfileConfigId`
- `string SourceKind`
- `string FileExtensions`
- `string Languages`
- `int TimeoutSeconds`
- `int MaxParallelJobs`
- `bool ForceOcr`
- `bool RedoOcr`
- `bool SkipText`
- `bool Deskew`
- `int OptimizeLevel`
- `int MinTextLength`
- `decimal MinMeanConfidence`
- `ulong? MaxFileBytes`
- `int? MaxPages`
- `string OutputPdfMode`
- `string? PdfaVersion`
- `bool ValidatePdfa`
- `string PdfaFailureAction`
- `bool UsedFallback`
- `string? FallbackReason`
- `DateTime ResolvedAt`

Responsabilidad: auditoria de la configuracion exacta que se uso para crear/preparar el job OCR.

### DTOs internos esperados

Crear DTOs solo si el repo separa contratos internos en `MiApp.DTOs`. Si el patron local prefiere modelos internos de servicios, documentar la decision y no duplicar tipos.

Ruta sugerida cuando aplique:

`MiApp.DTOs/DTOs/.../DocumentProcessing/Ocr/`

DTOs minimos:

- `ResolveOcrConfigurationRequestDto`
- `ResolveOcrConfigurationResponseDto`
- `CreateOcrJobRequestDto`
- `CreateOcrJobResponseDto`
- `OcrConfigurationSnapshotDto`

#### `ResolveOcrConfigurationRequestDto`

Campos esperados:

- `string OperationId`
- `string StableSourceId`
- `string FileExtension`
- `string SourceKind`
- `string? RequestedProfileKey`
- `ulong? FileSizeBytes`
- `int? PageCount`
- `Dictionary<string, string>? Metadata`

#### `ResolveOcrConfigurationResponseDto`

Campos esperados:

- `bool Success`
- `string Provider`
- `string ProfileKey`
- `long? EngineConfigId`
- `long? ProfileConfigId`
- `OcrConfigurationSnapshotDto Snapshot`
- `bool UsedFallback`
- `string? FallbackReason`
- `string? ErrorCode`
- `string? UserMessage`

#### `CreateOcrJobRequestDto`

Campos esperados:

- `string OperationId`
- `string StableSourceId`
- `string InputFilePath`
- `string? InputFileHash`
- `ulong? InputFileSizeBytes`
- `string FileExtension`
- `string SourceKind`
- `string? RequestedProfileKey`
- `Dictionary<string, string>? Metadata`

#### `CreateOcrJobResponseDto`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `string Status`
- `string Provider`
- `string ProfileKey`
- `bool UsedFallback`
- `string? ErrorCode`
- `string? UserMessage`

#### `OcrConfigurationSnapshotDto`

Campos esperados:

- `string Provider`
- `string ProfileKey`
- `string SourceKind`
- `string Languages`
- `int TimeoutSeconds`
- `bool ForceOcr`
- `bool RedoOcr`
- `bool SkipText`
- `bool Deskew`
- `int OptimizeLevel`
- `int MinTextLength`
- `decimal MinMeanConfidence`
- `string OutputPdfMode`
- `string? PdfaVersion`
- `bool ValidatePdfa`
- `string PdfaFailureAction`
- `bool UsedFallback`
- `DateTime ResolvedAt`

### Tipos que NO deben crearse en este prompt

No crear todavia:

- `OcrProcessingRequestDto`
- `OcrProcessingResultDto`
- `OcrTextExtractionResultDto`
- `OcrPageResultDto`
- `OcrArtifactResultDto`
- DTOs de OCR real, fragmentos, paginas, texto extraido o PDF/A generado.

Esos pertenecen a prompts posteriores porque implican ejecucion OCR, artefactos reales o fragmentacion.
## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Crear componentes equivalentes, ajustando nombres al patron real del repo:

- `MiApp.Models/.../DocumentProcessing/Ocr/`
- `MiApp.Repository/.../DocumentProcessing/Ocr/`
- `MiApp.Services/.../DocumentProcessing/Ocr/Configuration/`

Interfaces esperadas:

- `IOcrConfigurationRepository`
- `IOcrConfigurationResolver`
- `IOcrJobRepository`
- `IOcrArtifactRepository`

## REPOSITORIOS

Trabajar en el repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

La documentacion de arquitectura vive en:

- `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\SevicioOCR\README.md`

## FLUJO OFICIAL

1. Document Processing resuelve la fuente y la ruta fisica segura.
2. Document Processing selecciona OCR cuando aplique.
3. OCR debe resolver configuracion con `IOcrConfigurationResolver`.
4. El resolver busca perfil activo en `ra_ocr_profile_config`.
5. Si no hay perfil DB valido, usa fallback de `RespuestaHistoricalOcrOptions`.
6. El resolver devuelve snapshot de configuracion para auditoria.
7. Los siguientes prompts usaran ese snapshot para ejecutar OCR.

## MODELO SQL MINIMO

Implementar DDL compatible con MySQL para:

- `ra_ocr_engine_config`
- `ra_ocr_profile_config`
- `ra_ocr_job`
- `ra_ocr_artifact`

Debe incluir indices para:

- `engine_key`
- `profile_key`
- `operation_id`
- `stable_source_id`
- `status`
- `created_at`
- relacion job-artifact

Debe incluir columnas para PDF/A en perfil:

- `output_pdf_mode`
- `pdfa_version`
- `validate_pdfa`
- `pdfa_failure_action`

Debe incluir `selected_config_json` en `ra_ocr_job`.

## OBSERVABILIDAD OBLIGATORIA

- Loggear resolucion de perfil OCR con `operationId`, `stableSourceId`, `profileKey`, `provider`.
- Registrar evento o log cuando se use fallback de `appsettings`.
- Persistir snapshot de configuracion seleccionada en JSON cuando se cree un job OCR.

## PRUEBAS OBLIGATORIAS

- Unit tests del resolver:
  - usa perfil DB activo.
  - usa fallback cuando no hay perfil DB.
  - rechaza perfil inactivo.
  - conserva configuracion PDF/A en snapshot.
- Tests de repositorio o integracion DB si el repo ya tiene patron para MySQL/test containers/local DB.
- Build completo de la solucion afectada.

## E2E

No ejecutar OCR real en este prompt. El E2E de este prompt debe limitarse a validar que una solicitud de configuracion genera o resuelve perfil y snapshot sin ejecutar motor OCR.


## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/01-modelo-datos-configuracion-ra-ocr/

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

La implementacion no puede marcarse como terminada si no actualiza documentacion tecnica verificable. La documentacion debe quedar sincronizada con el codigo real y con el SQL aplicado.

Actualizar obligatoriamente:

- `Docs/Architecture/SevicioOCR/README.md`

Crear o actualizar, segun convencion existente del repo, un documento tecnico del cambio OCR de datos/configuracion. Si existe carpeta tecnica del SCRUM o del modulo, usarla; si no existe, documentar en la ruta de arquitectura anterior y dejar referencia cruzada.

La documentacion debe incluir como minimo estas secciones:

1. **Resumen del cambio**
   - Que problema resuelve.
   - Que queda dentro del alcance.
   - Que queda fuera del alcance.

2. **Arquitectura afectada**
   - Relacion con `ServicioDocumentProcessing`.
   - Por que OCR queda como servicio interno.
   - Limite entre `ra_docproc_*` y `ra_ocr_*`.
   - Limite entre OCR y Office Extraction.

3. **DDL aplicado**
   - Ruta exacta del script SQL creado o modificado.
   - DDL final de `ra_ocr_engine_config`.
   - DDL final de `ra_ocr_profile_config`.
   - DDL final de `ra_ocr_job`.
   - DDL final de `ra_ocr_artifact`.
   - Indices, llaves y restricciones.
   - Script de rollback si el repo maneja rollback.

4. **Tablas afectadas**
   - Tabla.
   - Proposito.
   - Columnas clave.
   - Indices clave.
   - Relaciones.
   - Ejemplo de consulta operativa.

5. **Configuracion y fallback**
   - Que valores vienen de `ra_ocr_*`.
   - Que valores permanecen en `appsettings/env`.
   - Como se resuelven paths de binarios.
   - Como se comporta el sistema si no hay perfil activo en DB.
   - Como se audita `selected_config_json`.

6. **Perfiles seed**
   - `profile_key`.
   - provider.
   - extensiones.
   - politica PDF/PDF-A.
   - limites.
   - estado activo/inactivo.

7. **Servicios y clases nuevas**
   - Interface.
   - Implementacion.
   - Responsabilidad.
   - Ruta fisica del archivo.
   - Dependencias registradas en DI.

8. **Flujo tecnico**
   - Paso a paso desde Document Processing hasta resolucion de configuracion OCR.
   - Como se crea el job OCR.
   - Como se persiste snapshot.

9. **Observabilidad**
   - Logs nuevos.
   - Campos obligatorios de log.
   - Eventos o estados persistidos.
   - Consultas SQL para diagnostico.

10. **Pruebas ejecutadas**
    - Comandos exactos.
    - Resultado.
    - Cobertura: resolver DB, fallback, perfil inactivo, PDF/A snapshot.
    - Limitaciones o pruebas no ejecutadas con justificacion.

11. **Riesgos y rollback**
    - Riesgos de migracion.
    - Riesgos de configuracion.
    - Como volver a fallback `appsettings`.
    - Como desactivar perfiles DB.

12. **Compatibilidad**
    - Impacto sobre OCR actual.
    - Impacto sobre Contexto Historico.
    - Impacto sobre Document Processing.
    - Confirmacion de que Office no se modifica.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Toda clase publica nueva debe tener nombre claro y responsabilidad evidente. Agregar comentarios solo donde expliquen decisiones no obvias, especialmente fallback, snapshot auditable y seguridad de paths.

Ademas, se debe actualizar cualquier documento tecnico existente que quede inconsistente con el cambio. En particular, corregir documentos que indiquen:

- OCR configurado solo desde `appsettings`.
- OCR acoplado directamente a Contexto Historico.
- Ausencia de trazabilidad `ra_ocr_*`.
- Ausencia de snapshot de configuracion.
- Falta de fallback documentado.

El agente debe reportar explicitamente en su cierre:

- Archivos de documentacion actualizados.
- Secciones agregadas.
- Ruta del SQL.
- Comandos de prueba ejecutados.
- Evidencia de validacion documental.

## CRITERIOS DE ACEPTACION

- Existen scripts SQL/versionados para `ra_ocr_*`.
- Existen modelos/repositorios/resolver OCR.
- El resolver no depende de Contexto Historico.
- El build pasa.
- Las pruebas pasan.
- La documentacion queda actualizada.





