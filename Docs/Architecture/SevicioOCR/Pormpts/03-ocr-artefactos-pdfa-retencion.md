# Prompt 03 - Artefactos OCR, PDF/A y politica de retencion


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
- No reorganizar archivos raiz de `DocumentExtraction/`.
- No tocar Office ni rutas `Office/`.
- No implementar conversion Office a PDF/PDF-A.
- No crear API publica ni endpoints de descarga directa por ruta fisica.
- No modificar el worker asincrono OCR; eso pertenece al prompt de worker/reportes.
- No implementar motor OCR base; eso pertenece al prompt 02.
- No modificar el modelo base `ra_ocr_*`; eso pertenece al prompt 01 salvo ajuste estrictamente necesario y documentado.
- No migrar consumidores funcionales de Contexto Historico; eso pertenece a los prompts de integracion Contexto Historico.

Ubicacion permitida para codigo nuevo de este prompt:

- Subcarpetas OCR especializadas existentes o equivalentes, por ejemplo `Ocr/Artifacts/`, `Ocr/Delivery/`, `Ocr/Pdfa/`, `Ocr/Retention/`.
- Si existe ruta reusable `DocumentProcessing/Ocr/`, usar subcarpetas equivalentes: `DocumentProcessing/Ocr/Artifacts/`, `DocumentProcessing/Ocr/Delivery/`, `DocumentProcessing/Ocr/Pdfa/`, `DocumentProcessing/Ocr/Retention/`.

Si se modifica un archivo existente en raiz, debe ser solo por compatibilidad minima, fachada o wiring necesario para artefactos OCR. No agregar ahi nuevas responsabilidades extensas.

Regla equivalente para documentacion:

- Cada prompt debe crear su propia carpeta tecnica.
- Dentro de esa carpeta, usar subcarpetas especializadas cuando aplique: `Sql/`, `Diagramas/`, `Evidencias/`, `Contratos/`, `Pruebas/`.
- La documentacion raiz del servicio, por ejemplo `Docs/Architecture/SevicioOCR/README.md`, solo debe actuar como indice/arquitectura viva, no como contenedor unico de evidencia del prompt.

## ROL ESPERADO

Actua como arquitecto senior de gestion documental y preservacion digital. Debes implementar la gestion de artefactos OCR, salida PDF/PDF-A configurable y politicas de retencion sin mezclar responsabilidades con Document Processing ni Office Extraction.

## CONTEXTO

Depende de los Prompts 01 y 02. Ya debe existir servicio interno OCR y persistencia `ra_ocr_*`.

La arquitectura define entregas OCR:

- `ocr_pdf`
- `pdfa_pdf`
- `plain_text`
- `quality_report`
- `artifact_manifest`
- opcional `normalized_image`
- opcional `pdfa_validation_report`

## OBJETIVO

Implementar gestion de artefactos OCR y PDF/A por perfil, registrando todo en `ra_ocr_artifact` y reflejando metadatos necesarios para que Document Processing pueda exponerlos en `ra_docproc_artifact`.

## RESTRICCIONES CRITICAS

- No exponer rutas fisicas directamente al cliente.
- No borrar logs de fallos.
- No generar PDF/A siempre; debe ser por perfil.
- No fallar todo el job si el perfil permite entregar PDF normal con alerta ante fallo PDF/A.
- No mezclar conversion Office a PDF/A en este servicio.
- No guardar artefactos sin hash cuando sea posible calcularlo.

## ESTRUCTURA AFECTADA

- Servicio OCR interno.
- Repositorios `ra_ocr_artifact`.
- Configuracion/perfiles `ra_ocr_profile_config`.
- Documentacion `Docs/Architecture/SevicioOCR/README.md`.

## MODELOS Y DTOS ESPERADOS

Este prompt debe acotar los tipos usados para artefactos, PDF/A, delivery y retencion. No debe crear DTOs de API publica ni DTOs generales de Document Processing.

### Modelos internos esperados

Ruta sugerida, ajustable al patron real del repo:

`MiApp.Services/Service/.../DocumentProcessing/Ocr/Artifacts/`

Tipos minimos:

- `OcrArtifactDescriptor`
- `OcrArtifactStoreRequest`
- `OcrArtifactStoreResult`
- `OcrPdfDeliveryPolicyRequest`
- `OcrPdfDeliveryPolicyResult`
- `OcrPdfaValidationRequest`
- `OcrPdfaValidationResult`
- `OcrRetentionDecision`
- `OcrArtifactManifest`

#### `OcrArtifactDescriptor`

Responsabilidad: describir un artefacto OCR registrado sin exponerlo como ruta publica.

Campos esperados:

- `long? ArtifactId`
- `long OcrJobId`
- `string ArtifactType`
- `string InternalPath`
- `string? ArtifactHash`
- `long? SizeBytes`
- `string? MimeType`
- `string RetentionPolicy`
- `bool IsPubliclyAddressable`
- `DateTime CreatedAt`

Regla: `InternalPath` no debe devolverse a clientes externos. Document Processing debe reflejarlo mediante descriptor seguro o endpoint autorizado.

#### `OcrArtifactStoreRequest`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `string ArtifactType`
- `string SourceFilePath`
- `string RetentionPolicy`
- `string? MimeType`
- `Dictionary<string, string>? Metadata`

#### `OcrArtifactStoreResult`

Campos esperados:

- `bool Success`
- `OcrArtifactDescriptor? Artifact`
- `string? ErrorCode`
- `string? ErrorMessage`

#### `OcrPdfDeliveryPolicyRequest`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `string OutputPdfMode`
- `string? PdfaVersion`
- `bool ValidatePdfa`
- `string PdfaFailureAction`
- `string? OcrPdfPath`
- `string? PlainTextPath`
- `string? QualityReportPath`

#### `OcrPdfDeliveryPolicyResult`

Campos esperados:

- `string Status`
- `bool PdfaRequested`
- `bool PdfaReady`
- `bool HasAlert`
- `string? AlertCode`
- `string? ErrorCode`
- `IReadOnlyList<OcrArtifactDescriptor> Artifacts`

#### `OcrPdfaValidationResult`

Campos esperados:

- `bool IsValid`
- `string? PdfaVersion`
- `string? ValidationTool`
- `string? ReportPath`
- `string? ErrorCode`
- `string? ErrorMessage`

#### `OcrRetentionDecision`

Campos esperados:

- `string RetentionPolicy`
- `bool KeepOcrPdf`
- `bool KeepPdfaPdf`
- `bool KeepPlainText`
- `bool KeepQualityReport`
- `bool KeepStdoutLog`
- `bool KeepStderrLog`
- `bool KeepTemporaryFiles`
- `string? Reason`

#### `OcrArtifactManifest`

Campos esperados:

- `long OcrJobId`
- `string OperationId`
- `string StableSourceId`
- `IReadOnlyList<OcrArtifactDescriptor> Artifacts`
- `DateTime GeneratedAt`

### Tipos de artefacto permitidos

Usar valores controlados, documentados y probados:

- `ocr_pdf`
- `pdfa_pdf`
- `plain_text`
- `quality_report`
- `artifact_manifest`
- `stdout_log`
- `stderr_log`
- `normalized_image`
- `pdfa_validation_report`

### Tipos que NO deben crearse en este prompt

No crear todavia:

- DTOs de API publica de descarga.
- DTOs generales `DocumentProcessingArtifactDto` salvo que ya existan y solo se haga mapping minimo.
- DTOs de Office.
- DTOs de fragmentacion o indexacion Contexto Historico.
- DTOs de worker asincrono o cola.
## RUTA ESPERADA DE LOS NUEVOS SERVICIOS

Componentes sugeridos:

- `IOcrArtifactStore`
- `IOcrPdfDeliveryPolicy`
- `IOcrPdfaValidator`
- `IOcrRetentionPolicyResolver`

## REPOSITORIOS

Repo principal:

- `D:\imagenesda\GestorDocumental\DocuArchiCore`

## FLUJO OFICIAL

1. OCR genera texto y/o PDF OCR.
2. Delivery policy lee perfil:
   - `output_pdf_mode=pdf`.
   - `output_pdf_mode=pdfa`.
   - `pdfa_version`.
   - `validate_pdfa`.
   - `pdfa_failure_action`.
3. Si PDF/A esta habilitado, OCRmyPDF debe generar salida segun version configurada.
4. Si validacion PDF/A falla:
   - `fail_job`: job falla.
   - `deliver_pdf_with_alert`: job queda listo con alerta `pdfa_validation_failed`.
   - `keep_text_only`: conserva texto y reporte, sin PDF/A listo.
5. Registrar artefactos en `ra_ocr_artifact`.
6. Devolver descriptor para Document Processing.

## OBSERVABILIDAD OBLIGATORIA

Registrar:

- artifact type.
- artifact path interno.
- hash.
- size.
- retention policy.
- PDF/A version solicitada.
- resultado validacion PDF/A.
- error code si falla generacion/validacion.

Eventos/logs obligatorios:

- `ocr_artifact_created`
- `ocr_pdfa_requested`
- `ocr_pdfa_ready`
- `ocr_pdfa_validation_failed`
- `ocr_artifact_retention_applied`

## PRUEBAS OBLIGATORIAS

- Unit tests de politica PDF/A:
  - PDF normal.
  - PDF/A requerido.
  - fallo PDF/A con `fail_job`.
  - fallo PDF/A con `deliver_pdf_with_alert`.
  - fallo PDF/A con `keep_text_only`.
- Tests de registro de artefactos.
- Tests de retencion: exito minimo, fallo diagnostico, auditoria completa.

## E2E

E2E real con OCRmyPDF:

- Procesar PDF y generar `ocr_pdf`.
- Procesar PDF y generar `pdfa_pdf` si el entorno tiene soporte.
- Validar que `ra_ocr_artifact` contiene artefactos esperados.
- Validar que logs de fallo se conservan.

Si el entorno no soporta validacion PDF/A completa, el E2E debe dejar evidencia y marcar la validacion como no ejecutada, no simular exito.


## CARPETA DE DOCUMENTACION TECNICA OBLIGATORIA

Este prompt debe crear y mantener su propia carpeta de documentacion tecnica. La implementacion no puede cerrarse si esta carpeta no existe y no contiene evidencia coherente con el codigo ejecutado.

Ruta obligatoria enterprise esperada por el validador:

Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/03-artefactos-pdfa-retencion/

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

- Tipos de artefactos.
- Politicas de retencion.
- Configuracion PDF/A.
- Acciones ante fallo PDF/A.
- Ubicacion segura de artefactos.

## ACTUALIZAR DOCUMENTACION TECNICA EXISTENTE POR CODIGO DOCUMENTADO

Actualizar cualquier documento que indique que el OCR solo entrega texto. Debe quedar claro que OCR puede entregar texto, PDF OCR, PDF/A, reportes y manifiesto.

## CRITERIOS DE ACEPTACION

- Artefactos se registran en `ra_ocr_artifact`.
- PDF/A es configurable por perfil.
- Retencion funciona por politica.
- No se exponen rutas fisicas al cliente.
- Tests y E2E pasan.




