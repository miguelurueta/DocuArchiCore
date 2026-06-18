## Context

- Jira issue key: SCRUM-285
- Jira summary: ACTUALIZACION-PAGINA-ANOTADA-ROTATE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-285

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

ROL ESPERADO: Actúa como arquitecto senior backend .NET y maintainer del flujo GestorDocumental en DocuArchiCore. CONTEXTO: Existe un bug en el reemplazo físico de páginas PDF anotadas. El frontend está enviando correctamente un PDF temporal anotado de una sola página al endpoint: POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas Controller: DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs Flujo relevante: ReemplazoPdfController.PostPaginasAnotadas IReemplazoPaginasPdfAnotadasService / ReemplazoPaginasPdfAnotadasService IPdfPageReplacementService / PdfPageReplacementService Tests existentes: DocuArchiCore/tests/TramiteDiasVencimiento.Tests/PdfPageReplacementServiceTests.cs OBJETIVO: Corregir la pérdida de orientación/metadata efectiva al reemplazar páginas anotadas de PDF, preservando la semántica visual de la página original. CASO OBSERVADO: Documento: CORRESPO:8871 Antes del reemplazo, el visor detecta: width: 612 height: 792 rotatedWidth: 792 rotatedHeight: 612 slotLooksRotated: true rotationRaw: 0 rotationSteps: 0 Interpretación: El PDF original tiene geometría interna portrait 612x792 , pero PDFium lo presenta visualmente como landscape 792x612 por metadata, cajas, matriz de contenido o rotación efectiva no evidente solo con GetRotation() . Después de guardar por API: Antes: rotatedWidth: 792 rotatedHeight: 612 slotLooksRotated: true Después: rotatedWidth: 612 rotatedHeight: 792 slotLooksRotated: false DIAGNOSTICO INICIAL: El bug probablemente está en: MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs Método: PdfPageReplacementService.CopyReplacementPageFittedToOriginalSize Código sospechoso: var originalPageSize = source.GetPage(pageNumber).GetPageSize();
var annotatedPage = annotated.GetPage(1);
var annotatedPageSize = annotatedPage.GetPageSize();
var form = annotatedPage.CopyAsFormXObject(output);
var outputPage = output.AddNewPage(new PdfPageSize(originalPageSize));
var canvas = new PdfCanvas(outputPage);

var scaleX = originalPageSize.GetWidth() / annotatedPageSize.GetWidth();
var scaleY = originalPageSize.GetHeight() / annotatedPageSize.GetHeight();

canvas.AddXObjectWithTransformationMatrix(
    form,
    scaleX,
    0,
    0,
    scaleY,
    originalPageSize.GetLeft(),
    originalPageSize.GetBottom());

Problema técnico:
El backend no está reemplazando preservando la página original. Está creando una página nueva limpia con AddNewPage(new
PdfPageSize(originalPageSize)) y pintando el PDF anotado como XObject.

Eso puede perder:

- /Rotate
- MediaBox
- CropBox
- TrimBox
- BleedBox
- ArtBox
- geometría efectiva
- metadata heredada de página
- orientación visual que PDFium estaba aplicando
- diferencias entre GetPageSize(), GetPageSizeWithRotation() y visualización real

PRINCIPIO ARQUITECTONICO:
No cambiar el contrato público del endpoint.
No cambiar upload frontend.
No asumir que el frontend está fallando.
No mover lógica PDF al controller.
Corregir el reemplazo físico para preservar la semántica visual de la página original.

ALCANCE OBLIGATORIO:

1. Revisar ReemplazoPdfController.PostPaginasAnotadas, pero mantenerlo como capa HTTP delgada.
2. Corregir principalmente PdfPageReplacementService.
3. Preservar metadata/cajas/rotación de la página original al crear la página reemplazada.
4. Adaptar el contenido del PDF temporal anotado dentro de la caja original sin destruir la orientación efectiva.
5. Agregar pruebas focales de PDF con rotación/cajas.
6. No romper tests existentes de reemplazo PDF.
7. No introducir dependencias externas.
8. Mantener iText como motor actual.
9. Mantener compatibilidad con PDFs protegidos por password.
10. Mantener soporte multi-página y reemplazo de varias páginas.
11. Documentar la decisión técnica.
12. Mantener compatibilidad con AppResponses<T> existente.
13. Mantener [ApiController], [Authorize] y ruta HTTP actual.

RUTAS RELEVANTES:

- DocuArchi.Api/Controllers/GestorDocumental/Documentos/ReemplazoPdfController.cs
- MiApp.Services/Service/GestorDocumental/Documentos/ReemplazoPdf/IReemplazoPaginasPdfAnotadasService.cs
- MiApp.Services/Service/GestorDocumental/Documentos/PdfTools/IPdfPageReplacementService.cs
- DocuArchiCore/tests/TramiteDiasVencimiento.Tests/PdfPageReplacementServiceTests.cs

RESTRICCIONES CRITICAS:

- No modificar frontend.
- No cambiar DTOs salvo que sea estrictamente necesario.
- No cambiar ruta HTTP.
- No cambiar shape de AppResponses.
- No cambiar lógica de upload temporal.
- No cambiar autenticación/autorización.
- No quitar [Authorize].
- No quitar [ApiController].
- No agregar SQL al controller.
- No acceder a repositories desde el controller.
- No mover lógica PDF al controller.
- No tocar auditoría salvo que sea necesario para documentar metadata preservada.
- No hacer refactor grande.
- No mover clases entre repos.
- No crear una implementación paralela de reemplazo PDF.
- No “normalizar” todas las páginas a portrait o landscape.
- No resolver con heurística simple width > height.
- No asumir que GetRotation() != 0 es el único caso problemático.
- No usar solo SetRotation(originalPage.GetRotation()) como solución completa sin pruebas.
- No introducir dependencias externas.
- No cambiar Swagger/OpenAPI salvo que se detecte documentación incorrecta del endpoint actual.

CONTRATO API EXISTENTE:
El endpoint debe conservar:

- Método: POST
- Ruta: /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas
- Controller: ReemplazoPdfController
- Atributos: [ApiController], [Authorize]
- Response wrapper: AppResponses<ReemplazarPaginasPdfAnotadasResponse?>
- Semántica actual de errores de validación y errores internos
- Flujo de upload temporal por chunks

No agregar endpoint nuevo.
No cambiar nombres de campos request/response.
No romper clientes existentes.

INVESTIGACION OBLIGATORIA:
Antes de modificar, inspeccionar en la página original:

- GetRotation()
- GetPageSize()
- GetPageSizeWithRotation()
- GetMediaBox()
- GetCropBox()
- TrimBox, si existe
- BleedBox, si existe
- ArtBox, si existe
- diccionario de página:
    - /Rotate
    - /MediaBox
    - /CropBox
    - recursos relevantes si aplican

También inspeccionar la página temporal anotada:

- GetRotation()
- GetPageSize()
- GetPageSizeWithRotation()
- GetMediaBox()
- GetCropBox()

DISEÑO ESPERADO:
Crear una estrategia de reemplazo que preserve el contenedor visual original.

La página de salida debe:

1. Usar MediaBox original.
2. Usar CropBox original si existe.
3. Preservar /Rotate original.
4. Preservar cajas adicionales si existen y aplican.
5. Conservar dimensiones visibles esperadas.
6. Dibujar el PDF anotado ajustándolo al área visual equivalente.
7. No alterar páginas no reemplazadas.

POSIBLE ENFOQUE TECNICO:
En CopyReplacementPageFittedToOriginalSize:

Capturar:

var originalPage = source.GetPage(pageNumber);
var originalMediaBox = originalPage.GetMediaBox();
var originalCropBox = originalPage.GetCropBox();
var originalRotation = originalPage.GetRotation();
var originalPageSize = originalPage.GetPageSize();
var originalPageSizeWithRotation = originalPage.GetPageSizeWithRotation();

Luego:

- Crear página destino con MediaBox original.
- Aplicar CropBox original si existe.
- Aplicar SetRotation(originalRotation).
- Preservar TrimBox, BleedBox, ArtBox si existen.
- Evaluar si el escalado debe hacerse contra originalPageSize o originalPageSizeWithRotation.
- Si la página original tiene orientación efectiva distinta de su MediaBox, ajustar la matriz de transformación para que el
  contenido anotado quede en la misma orientación visual.

- Validar con tests antes de aceptar la solución.

No implementar una solución ciega. Primero agregar o ajustar tests que fallen con el caso observado.

PRUEBAS OBLIGATORIAS:
Agregar o extender tests en:

DocuArchiCore/tests/TramiteDiasVencimiento.Tests/PdfPageReplacementServiceTests.cs

Casos mínimos:

1. Reemplazo conserva cantidad de páginas.
2. Reemplazo conserva páginas no modificadas.
3. Reemplazo conserva MediaBox de la página original.
4. Reemplazo conserva CropBox de la página original.
5. Reemplazo conserva GetRotation() de la página original.
6. Reemplazo conserva GetPageSizeWithRotation() de la página original.
7. Caso original portrait con rotación efectiva landscape:
    - original MediaBox: 612x792
    - visual esperado: 792x612
    - después del reemplazo debe seguir reportando visual efectivo 792x612 o equivalente según iText/PDFium.

8. Caso rotation = 90.
9. Caso rotation = 270.
10. Caso rotation = 0 pero con cajas/matriz que produzcan diferencia visual si es reproducible.
11. PDF temporal anotado sin metadata de rotación debe adaptarse al contenedor original.
12. PDF temporal anotado con metadata diferente no debe destruir la metadata original.
13. PDF protegido con password sigue funcionando.
14. Reemplazo múltiple de páginas con orientaciones distintas conserva cada orientación individual.

Si no es posible reproducir exactamente PDFium en tests unitarios:

- Validar con iText:
    - GetRotation()
    - GetMediaBox()
    - GetCropBox()
    - GetPageSize()
    - GetPageSizeWithRotation()

- Documentar la limitación.
- Agregar el test más cercano posible al caso observado.

DOCUMENTACION TECNICA OBLIGATORIA:
Primero buscar documentación existente relacionada con:

- reemplazo PDF
- páginas anotadas
- firma/anotaciones PDF
- GestorDocumental/Documentos

Comandos sugeridos:

rg "ReemplazoPdf|paginas-anotadas|páginas anotadas|PdfPageReplacement|reemplazo PDF|firma" Docs -g "*.md"

Si existe documentación vigente, actualizarla.
Si no existe documentación específica, crear:

Docs/GestorDocumental/Documentos/Core/SCRUM-XXX-preservar-rotacion-reemplazo-pdf/

Documentos mínimos:

- 01-Resumen.md
- 02-Cambios-Tecnicos.md
- 03-Funciones.md
- 04-Contratos.md
- 05-Pruebas.md
- 06-Observabilidad.md

Como el endpoint ya existe y no debe cambiar contrato, 04-Contratos.md debe documentar explícitamente:

- método HTTP
- ruta
- controller
- request actual
- response actual
- AppResponses<T>
- códigos HTTP actuales
- confirmación de que no se modifica el contrato público

Si el flujo se considera API/end-to-end por política documental, agregar también:

- 05-Contratos-Api.md
- 06-Documento-Tecnico-Frontend.md
- Diagramas/01-Casos-De-Uso.md
- Diagramas/02-Secuencia.md
- Diagramas/03-Estados.md
- Diagramas/04-Clases.md

Los documentos deben explicar:

- causa raíz
- diferencia entre tamaño interno y tamaño visual efectivo
- por qué el frontend no era el origen principal
- cómo backend preserva metadata de página
- funciones modificadas
- parámetros relevantes
- retornos
- errores/excepciones
- pruebas agregadas
- limitaciones PDFium/iText
- riesgos residuales

OBSERVABILIDAD:
Agregar logs debug/information focales, sin exponer rutas sensibles completas ni contenido documental:

- pageNumber
- original width/height
- original rotated width/height
- original rotation
- annotated width/height
- annotated rotation
- output width/height
- output rotated width/height

No registrar contenido del PDF.
No registrar paths completos si no son necesarios.

CRITERIO DE ACEPTACION TECNICO:
Para una página original con:

- GetPageSize() = 612x792
- visual efectivo esperado 792x612
- metadata/cajas/rotación que causan esa visualización

Después del reemplazo:

- la página reemplazada conserva la misma orientación visual efectiva;
- no cambia de landscape efectivo a portrait efectivo;
- no se pierde /Rotate;
- no se pierde MediaBox;
- no se pierde CropBox;
- el contenido anotado queda visible y ajustado;
- páginas no reemplazadas quedan intactas.

CRITERIO DE ACEPTACION FUNCIONAL:
El documento CORRESPO:8871, o un fixture equivalente, después de guardar por API debe volver a abrir en el visor con la
misma orientación visual que antes del reemplazo.

VALIDACIONES FINALES:
Ejecutar pruebas focales:

dotnet test DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter
PdfPageReplacementServiceTests

Si compila más amplio, ejecutar:

dotnet test DocuArchiCore/tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj

Si el flujo OPSXJ/OpenSpec lo exige, ejecutar también los comandos correspondientes de validación del change.

ENTREGABLE FINAL:
Reportar:

1. Archivos modificados.
2. Causa raíz confirmada.
3. Cambio aplicado en PdfPageReplacementService.
4. Cómo se preserva /Rotate, MediaBox, CropBox y geometría efectiva.
5. Tests agregados/modificados.
6. Documentación creada/actualizada.
7. Comandos ejecutados.
8. Limitaciones conocidas.
9. Riesgos residuales.
10. Confirmación explícita de que no se cambió el contrato del endpoint.
11. Confirmación explícita de que no se modificó el flujo de upload frontend.
12. Confirmación explícita de que el controller sigue delegando a service/use case y no contiene lógica PDF.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-285-actualizacion-pagina-anotada-rotate.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR https://github.com/miguelurueta/DocuArchiCore/pull/368

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Services | implementation | repo_build | none | PdfPageReplacementServiceTests passing |
| 2 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Services implementation | OpenSpec validate, architecture review, focused tests passing |

## Implementation Summary

- FIX backend sobre `PdfPageReplacementService`.
- No se crea Controller, DTO, Model ni Repository nuevo.
- No se cambia DI: el servicio ya estaba registrado como `IPdfPageReplacementService`.
- El constructor mantiene compatibilidad con tests mediante `ILogger<PdfPageReplacementService>?` opcional.
- Se preservan `/MediaBox`, `/CropBox`, `/TrimBox`, `/BleedBox`, `/ArtBox` y `/Rotate` desde la pagina original.
- Se agregan pruebas focales para rotacion `90`, rotacion `270`, `CropBox`, `MediaBox`, `GetPageSizeWithRotation()` y reemplazo multipagina con orientaciones distintas.
- Documentacion tecnica nueva: `Docs/GestorDocumental/Documentos/Core/SCRUM-285-preservar-rotacion-reemplazo-pdf/`.
- Documentacion vigente actualizada: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/`.
