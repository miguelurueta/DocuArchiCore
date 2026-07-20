## Context

- Jira issue key: SCRUM-342
- Jira summary: PRUEBAS-E2E-VALIDACION-CAMPOS-RADICACION
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-342

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT-03-E2E-VALIDACION-DINAMICA-RADICACION Objetivo Ejecutar pruebas E2E reales para validar el flujo completo de validacion dinamica en radicacion: cargar plantilla
-> detectar campo origen con validacion
-> inactivar campos destino
-> seleccionar registro en autocomplete
-> llamar API de asignacion
-> aplicar valores destino
-> registrar radicacion con valores asignados Rol Esperado Actua como arquitecto QA/E2E del ecosistema DocuArchiCore, especialista en: Playwright o herramienta E2E existente del repo. Contratos API backend/frontend. Verificacion de UI dinamica Ant Design. Evidencia reproducible de pruebas reales. Diagnostico de fallas sin alterar codigo fuera del alcance. CONTEXTO Este prompt no implementa backend ni frontend. Su responsabilidad es validar end-to-end que la implementacion backend y el flujo React disponible cumplen el contrato definido para validacion dinamica de radicacion. El E2E debe tratar el backend como sistema bajo prueba y verificar que la API implementada respeta los requisitos enterprise del prompt backend: controller en ruta fisica canonica; [ApiController] ; [Authorize] ; AppResponses<T> ; controller sin SQL y sin acceso directo a repositories; delegacion a service/use case; Swagger/OpenAPI documentado; repositories con DapperCrudEngine ; consultas con QueryOptions ; SQL concatenado: prohibido; errores sanitizados con patron enterprise. Dependencias Depende de que exista backend implementado segun: PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md Ruta absoluta del prompt backend de referencia: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\Validacion\PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md Este prompt no depende del prompt frontend como documento ejecutable. El flujo frontend se valida contra el repo React y su implementacion disponible en: D:\imagenesda\GestorDocumental\DocuArchiCore.react\ No ejecutar este prompt si el backend no expone la API o si el frontend React no tiene disponible el flujo a probar. Alcance Validar: carga de plantilla de radicacion; metadata de validacion dinamica; campos destino disabled/readOnly; seleccion de destinatario con autocomplete restringido; llamada real a API de asignacion dinamica; aplicacion de valores destino; request final de registro incluye valores asignados; errores se muestran de forma controlada. Contrato Backend A Verificar Endpoint bajo prueba: POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos Ruta fisica canonica esperada del controller: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\PlantillaRadicacionController.cs Si se creo controller separado por justificacion tecnica, debe estar bajo: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\Radicacion\PlantillaRadicado\PlantillaValidacionController.cs Contrato obligatorio a validar en revision/E2E: controller usa [ApiController] ; controller usa [Authorize] ; respuesta usa AppResponses<AsignacionCamposValidacionDinamicaResponseDto> ; controller valida claim defaulalias ; controller no contiene SQL; controller no accede directo a repositories; controller delega a service/use case; Swagger/OpenAPI expone request, response y codigos HTTP; repositories usan DapperCrudEngine ; consultas usan QueryOptions ; SQL concatenado: prohibido. Contrato de respuesta esperado: {
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 12,
    "campoRadicacion": "Destinatario_Cor",
    "campos": [
      {
        "nombreCampo": "IDENTIFICACION_REMITENTE",
        "tipoCampo": "VARCHAR",
        "valor": "40445487",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  }
} Patron De Errores A Verificar La API critica debe exponer errores con el patron enterprise del proyecto: ErrorCatalog ; ErrorDescriptor ; ErrorResponseFactory ; sanitizacion de errores tecnicos; requestId en errores o metadata; UserMessage en errores o metadata; Code o errorCode en errores o metadata; metaStatus consistente con resultado. Validar que no se expongan: stack traces; SQL sensible; tokens; passwords; connection strings; contenido documental; datos personales completos en logs o errores. Observabilidad A Verificar El flujo debe permitir correlacionar evidencia con: requestId ; usuarioId si esta disponible; durationMs ; errorCode ; metaStatus ; fase o stage del flujo. La evidencia E2E debe capturar requestId cuando la API lo retorne en metadata o headers. Rutas A Revisar Rutas Canonicas Esperadas Este prompt no debe crear componentes productivos salvo scripts/documentacion E2E. Si durante la validacion se detecta brecha de implementacion, no corregirla dentro de este prompt; documentarla y devolverla al prompt correspondiente. Rutas canonicas por repo: DocuArchi.Api/Controllers/<Dominio>/<Componente>/<Nombre>Controller.cs
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
DocuArchiCore/tests/
Tools/e2e-agent/ Rutas fisicas canonicas del backend bajo prueba: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/ Ruta fisica canonica obligatoria del controller: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs Ruta fisica canonica alternativa solo con justificacion tecnica: DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaValidacionController.cs Contrato boundary obligatorio del controller: Controller sin SQL; no SQL en controller. Controller sin acceso directo a repositories; no acceso directo a repositories desde controller. Controller solo valida entrada/claims y debe delegar a service/use case. Controller debe retornar AppResponses<T> . Controller debe usar [ApiController] . Controller debe usar [Authorize] . Legacy viejo de referencia funcional: D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_script_actividades.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb Backend: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs Frontend: D:\imagenesda\GestorDocumental\DocuArchiCore.react Herramientas E2E candidatas: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent
D:\imagenesda\GestorDocumental\DocuArchiCore.react Antes de crear pruebas nuevas, buscar scripts existentes: rg -n "playwright|e2e|radicacion|Destinatario_Cor|PlantillaRadicado" D:\imagenesda\GestorDocumental\DocuArchiCore D:\imagenesda\GestorDocumental\DocuArchiCore.react -S Escenarios Minimos E2E-01 - Campos destino inactivos al montar plantilla Dado que la plantilla contiene un campo origen con validacion dinamica y campos destino configurados, cuando se carga el formulario de radicacion, entonces los campos destino aparecen disabled/readOnly antes de seleccionar destinatario. E2E-02 - Seleccion aplica valores destino Dado un destinatario valido disponible en autocomplete, cuando el usuario lo selecciona, entonces el frontend llama la API de asignacion dinamica y aplica los valores retornados en los campos destino. E2E-03 - Cambio de seleccion reemplaza valores destino Dado que ya hay un destinatario seleccionado, cuando el usuario selecciona otro destinatario, entonces los campos destino se reemplazan por los nuevos valores retornados. E2E-04 - Error controlado de asignacion Dado que la API de asignacion falla de forma controlada, cuando el usuario selecciona destinatario, entonces la seleccion se conserva y se muestra error funcional sin stack trace. E2E-05 - Registro envia valores asignados Dado que los campos destino fueron asignados por validacion, cuando se registra la radicacion, entonces el request final contiene los valores asignados a los nombres de campo correctos. Verificaciones API Probar directamente: POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos Validar: 200 OK con success = true ; data.campos contiene campos destino; cada campo destino tiene soloLectura = true ; no hay stack trace; idScript invalido retorna error funcional; falta claim retorna error controlado. PRUEBAS OBLIGATORIAS Antes de E2E, exigir evidencia de build segun impacto: dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore Exigir evidencia de pruebas unitarias/focales backend segun impacto: dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests --no-restore --filter "FullyQualifiedName~ValidacionDinamica|FullyQualifiedName~PlantillaValidacion" Si la ruta de tests difiere, documentar ruta real y comando exacto. Exigir pruebas E2E reales en: D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent Casos obligatorios: API directa exitosa. API directa con idScript invalido. API directa sin claim o token valido. Carga de plantilla con campos destino disabled/readOnly . Seleccion de destinatario aplica campos destino. Registro envia valores asignados. Error controlado no expone stack trace. Si no se puede ejecutar alguna prueba, documentar justificacion formal con comando intentado, bloqueo, evidencia y plan de desbloqueo. Documentacion Tecnica Ruta obligatoria de documentacion tecnica: Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/ Documentos obligatorios: Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/01-Resumen.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/02-Cambios-Tecnicos.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/03-Funciones.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/05-Contratos-Api.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/05-Pruebas.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/06-Documento-Tecnico-Frontend.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/Diagramas/01-Casos-De-Uso.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/Diagramas/02-Secuencia.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/Diagramas/03-Estados.md
Docs/Radicacion/Validacion/Core/E2E-Validacion-Dinamica-Radicacion/Diagramas/04-Clases.md Documentar funciones, parametros, retorno y errores para: endpoint de asignacion dinamica; hook frontend que llama la API, si existe; helper que aplica campos destino, si existe; script E2E creado o reutilizado; funciones de setup/autenticacion E2E. Verificaciones UI Usar selectores estables existentes o agregar data-ident si falta. Selectores candidatos: pl-radicacion-spe-Destinatario_Cor
pl-radicacion-spe-REMITENTE_COR Para campos destino dinamicos, preferir convencion: pl-radicacion-campo-{NombreCampo} No depender de texto visible para seleccionar elementos en E2E si existe data-ident . Datos De Prueba No hardcodear datos productivos. Usar entorno QA/local con: plantilla de radicacion con ra_script_actividades.Estado_Script = 1 ; relacion fuente/destino configurada; destinatario o registro de validacion existente; campo destino visible en formulario. Si no existen datos, documentar el bloqueo y proponer seed minimo. Evidencia Requerida El cierre debe incluir: comando exacto ejecutado; URL frontend utilizada; URL backend utilizada; usuario/rol usado sin exponer password; resultado de cada escenario; screenshots o trazas Playwright si falla; request/response sanitizado de la API de asignacion; commit o branch probado. Criterios De Aceptacion E2E-01 pasa. E2E-02 pasa. E2E-03 pasa o queda justificacion si el flujo de cambio no permite reemplazo. E2E-04 pasa con error sanitizado. E2E-05 pasa o queda bloqueado solo por ausencia de datos de prueba. La evidencia queda documentada en la documentacion tecnica del ticket. No Hacer No usar datos productivos sensibles. No registrar tokens ni passwords. No registrar connection strings. No registrar contenido documental. No registrar SQL sensible. No depender de sleeps arbitrarios si hay eventos o waits estables. No modificar codigo productivo solo para pasar E2E. No omitir evidencia de request/response sanitizado. RESTRICCIONES CRITICAS No ejecutar E2E contra datos productivos sensibles. No exponer tokens, passwords, connection strings, contenido documental ni SQL sensible. No modificar codigo backend o frontend para simular exito del E2E. No crear endpoints alternos para pruebas. No saltarse autenticacion/autorizacion del endpoint real. No omitir validacion de [ApiController] , [Authorize] y AppResponses<T> . No aceptar controller con SQL o acceso directo a repositories. No aceptar repository sin DapperCrudEngine y QueryOptions si hubo cambios backend. No aceptar SQL concatenado. No depender de texto visible si existe data-ident . No usar sleeps arbitrarios como mecanismo principal de espera. No omitir 05-Contratos-Api.md . No omitir 06-Documento-Tecnico-Frontend.md . No omitir diagramas requeridos. No cerrar E2E sin evidencia de request/response sanitizado. ENTREGABLE FINAL El cierre debe incluir: comandos exactos ejecutados; resultado de build; resultado de pruebas unitarias/focales backend segun impacto; resultado de E2E en Tools/e2e-agent ; URL backend usada; URL frontend usada; usuario/rol usado sin password; request/response sanitizado de la API; evidencia de requestId ; evidencia de campos destino inactivos; evidencia de valores destino aplicados; evidencia de request final de registro con valores asignados; documentacion tecnica creada; diagramas creados; bloqueos o riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-342-pruebas-e2e-validacion-campos-radicacion.

## PR Composition Strategy

Strategy: single_repo

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | DocuArchiCore | final_integration | E2E live + OpenSpec + docs-review | SCRUM-341 implementation available in backend satellite repos | openspec validate + build/tests/E2E evidence |
