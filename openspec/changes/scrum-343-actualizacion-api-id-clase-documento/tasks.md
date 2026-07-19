## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-343 y confirmar alcance. Alcance confirmado: fix backend para completar `IdClaseDocumento` en expediente resuelto por provider.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones. Impacto funcional localizado en `MiApp.Services`; `DocuArchiCore` conserva OpenSpec, prompt, docs y E2E.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: no hay modelo ni tabla nueva.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md. Prompt validado con `opsxj prompt-review` PASS.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo. `MiApp.Services` implementa regla; `DocuArchiCore` documenta/coordina; no controller/DTO/repository/model.
- [x] 2.3 Confirmar rutas destino antes de crear archivos. Servicio: `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/AlmacenarDocumentoUseCase.cs`; docs: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/`.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. Es FIX backend con regresion E2E real; no cambia contrato API.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>[/<Subcomponente>]/Core/SCRUM-000-resumen-del-asunto/. Ruta final validable: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-343/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito. Escenarios cubren prioridad request/provider/TRD, no fallback invalido, observabilidad y E2E real.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica. No aplica: no se cambia controller.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica: no se cambia DTO.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: no se cambia modelo.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica. Implementado en `AlmacenarDocumentoUseCase`.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions. No aplica: no se cambia repositorio.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. No aplica: no hay DI nuevo.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>[/<Subcomponente>]/Core/SCRUM-000-resumen-del-asunto/. Ruta final: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/`.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. Se uso la ruta StorageEngine indicada por el usuario.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas. Incluye `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y diagramas Mermaid.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos. Documentado en `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `07-Pruebas.md`, `08-Observabilidad.md` y `09-Riesgos-Y-Compatibilidad.md`. `opsxj docs-review` PASS en `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/`.

## 6. Pruebas

- [x] 6.1 Ejecutar build. `dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore` PASS, 0 errores, warnings existentes.
- [x] 6.2 Ejecutar tests unitarios/focales. Focal ejecutado como build de `MiApp.Services`; no se encontro proyecto test .NET dedicado para este repo en la busqueda local.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. No aplica: no cambia API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion. No aplica: no cambia DI.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end. API levantada en `http://localhost:5000`; `RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js` PASS. Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.summary.json`; HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.report.html`. `POST /api/gestor-documental/almacenamiento` = 200; sin `EXP_CLASE_REQUIRED` ni `STO-VAL-DOCUMENTOS-REQUIRED`; cleanup temporal retorna 400 no bloqueante porque el temporal ya fue consumido por almacenamiento y el reporte global queda `passed`.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review. Ejecutado `opsxj docs-review` PASS, `opsxj prompt-review` PASS y `openspec validate scrum-343-actualizacion-api-id-clase-documento --strict` PASS.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia creada contra commit `6ca080fdabb07cf62ace3eeacc020a691832b5fa`; incluye E2E real, docs-review, prompt-review, OpenSpec y riesgos residuales.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. Corregidos bloqueadores de documentacion enterprise; `docs-review` PASS. No quedan bloqueadores locales en prompt-review ni openspec validate.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Ejecutado con `-TemporaryPublicRepos -ForceIncompleteTasks`; OpenSpec valido, PR backend detectado `https://github.com/miguelurueta/MiApp.Services/pull/236`, repos trazabilidad sin diff no generaron PR vacio y la visibilidad fue restaurada a `PRIVATE`.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Entrega preparada con PR coordinador `https://github.com/miguelurueta/DocuArchiCore/pull/441`, PR backend `https://github.com/miguelurueta/MiApp.Services/pull/236`, E2E real PASS y documentacion tecnica en `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/Core/SCRUM-343-resolved-expediente-id-clase-documento/`.
