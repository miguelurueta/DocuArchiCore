## 1. Planificación y alcance

- [x] 1.1 [S] Confirmar el alcance Jira, repositorios ejecutores y rutas canónicas. Área/archivos: `openspec/changes/scrum-411-api-editor-recupera-imagen`, código Editor y Docs existentes. Origen: D-01 a D-12, RQ-01 a RQ-12. Verificación: diseño identifica Repository, Services, API y Core; DTOs/Models quedan sin cambio justificado.
- [x] 1.2 [S] Regenerar el contexto multirrepositorio y revisar reglas backend/arquitectónicas. Área/archivos: `openspec/context/multi-repo-context.md`, `Docs/OpenSpec_Contexto_Operativo.md`. Origen: D-10, D-11, RQ-10, RQ-12. Verificación: generador termina con exit code 0 y referencias constan en propuesta/diseño.
- [x] 1.3 [M] Refinar propuesta, diseño y especificación con decisiones D-XX y requisitos RQ-XX testeables. Área/archivos: `proposal.md`, `design.md`, `specs/jira-scrum-411/spec.md`. Origen: D-01 a D-12, RQ-01 a RQ-12. Verificación: `openspec validate scrum-411-api-editor-recupera-imagen --strict`.
- [x] 1.4 [M] Convertir el plan genérico en tareas atómicas trazables. Área/archivos: `tasks.md`. Origen: D-01 a D-12, RQ-01 a RQ-12. Verificación: cada tarea pendiente declara complejidad, área, origen y una verificación primaria.

## 2. Repository y Services

- [x] 2.1 [M] Implementar la consulta focal de imagen activa con proyección, alias y detección de duplicados. Área/archivos: `MiApp.Repository/Repositorio/GestorDocumental/Editor/SolicitaEditorImageContentRepository.cs`. Origen: D-04, D-05, RQ-03, RQ-04, RQ-09. Verificación: pruebas repository distinguen cero, una, dos filas y fallo del engine.
- [x] 2.2 [M] Implementar el resultado tipado y reglas de normalización, storage, bytes, MIME y tamaño real. Área/archivos: `MiApp.Services/Service/GestorDocumental/Editor/ServiceSolicitaEditorImageContent.cs`. Origen: D-02, D-03, D-05, RQ-02, RQ-04, RQ-05, RQ-07. Verificación: pruebas unitarias cubren todos los estados y cancelación.
- [x] 2.3 [M] Implementar catálogo, descriptores, factory y sanitización de errores. Área/archivos: `MiApp.Services/Service/GestorDocumental/Editor/EditorImageContentErrors.cs`. Origen: D-07, RQ-07, RQ-08. Verificación: pruebas confirman códigos únicos, status/meta/requestId y eliminación de datos sensibles.
- [x] 2.4 [S] Agregar observabilidad sanitizada del caso de uso sin bytes ni identificadores sensibles completos. Área/archivos: service/controller de ImageContent. Origen: D-09, RQ-08. Verificación: pruebas o inspección focal confirman campos permitidos y ausencia de payload/alias/token.

## 3. API y composición

- [x] 3.1 [M] Implementar el controller autenticado y el mapeo de estados a errores HTTP seguros. Área/archivos: `DocuArchi.Api/Controllers/GestorDocumental/Editor/SolicitaEditorImageContentController.cs`. Origen: D-01, D-07, D-08, RQ-01, RQ-02, RQ-03, RQ-07, RQ-08. Verificación: pruebas de controller cubren 400/404/409/500 y atributos/ruta.
- [x] 3.2 [M] Implementar respuesta binaria, headers seguros, ETag y `304` posterior a autorización. Área/archivos: `SolicitaEditorImageContentController.cs`. Origen: D-06, RQ-01, RQ-05, RQ-06. Verificación: pruebas afirman bytes/MIME/longitud/headers y ausencia de cuerpo en 304.
- [x] 3.3 [S] Registrar repository y service exactamente una vez en DI modular. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/GestorDocumentalServiceCollectionExtensions.cs`. Origen: D-10, RQ-10. Verificación: prueba DI resuelve controller/dependencias y `Program.cs` no recibe registros nuevos.
- [x] 3.4 [S] Documentar el endpoint binario y sus respuestas en Swagger/OpenAPI sin cambiar configuración global. Área/archivos: atributos/XML del controller y filtros existentes si son necesarios. Origen: D-01, D-06, RQ-01, RQ-06, RQ-08. Verificación: prueba/reflexión de contrato confirma ruta, verbo, autorización y tipos de respuesta.

## 4. Pruebas automatizadas y regresión

- [x] 4.1 [M] Crear pruebas unitarias del service para UID, alias, PNG/JPEG/WebP, image/jpg, ausencia, storage, bytes, MIME, tamaño, infraestructura y cancelación. Área/archivos: `tests/TramiteDiasVencimiento.Tests/EditorImageContentServiceTests.cs`. Origen: D-05, D-11, RQ-02 a RQ-07. Verificación: filtro `FullyQualifiedName~EditorImageContentServiceTests` pasa.
- [x] 4.2 [M] Crear pruebas del repository para QueryOptions, proyección, aislamiento, DeletedAt, duplicidad y fallo de BD. Área/archivos: `tests/TramiteDiasVencimiento.Tests/EditorImageContentRepositoryTests.cs`. Origen: D-04, D-11, RQ-03, RQ-04, RQ-09. Verificación: filtro `FullyQualifiedName~EditorImageContentRepositoryTests` pasa.
- [x] 4.3 [M] Crear pruebas de controller/contrato para 401, claim, estados, binario, MIME, headers, ETag y 304. Área/archivos: `tests/TramiteDiasVencimiento.Tests/EditorImageContentControllerTests.cs`. Origen: D-01, D-06, D-11, RQ-01, RQ-03, RQ-06, RQ-07. Verificación: filtro `FullyQualifiedName~EditorImageContentControllerTests` pasa.
- [x] 4.4 [S] Crear pruebas de catálogo, factory y sanitización. Área/archivos: `tests/TramiteDiasVencimiento.Tests/EditorImageContentErrorTests.cs`. Origen: D-07, D-11, RQ-08. Verificación: filtro `FullyQualifiedName~EditorImageContentErrorTests` pasa.
- [x] 4.5 [S] Crear pruebas de DI y regresión sobre upload/full-save/resolve sin bytes ni cambio de PublicUrl. Área/archivos: `tests/TramiteDiasVencimiento.Tests/EditorImageContentCompositionTests.cs` y pruebas Editor existentes. Origen: D-03, D-10, D-11, RQ-10, RQ-11. Verificación: filtro combinado EditorImageContent/GuardaEditorImage/FullSaveEditorDocument/ResolveEditorDocument pasa.

## 5. Documentación

- [x] 5.1 [S] Corregir la guía de upload para usar GET autenticado + Blob/ObjectURL revocable. Área/archivos: `Docs/GestorDocumental/Editor/SCRUM-141-Integracion-Frontend.md`. Origen: D-12, RQ-11, RQ-12. Verificación: no queda la recomendación `publicUrl ?? imageUid`.
- [x] 5.2 [M] Documentar resumen, cambios técnicos, funciones, contrato API, pruebas, frontend y seguridad/riesgo residual. Área/archivos: `Docs/GestorDocumental/Editor/ImageContent/Core/SCRUM-411-lectura-contenido-imagen-editor/*.md`. Origen: D-08, D-09, D-12, RQ-01 a RQ-12. Verificación: revisión docs encuentra todos los documentos requeridos, comandos y estados HTTP.
- [x] 5.3 [M] Crear diagramas Mermaid de casos de uso, secuencia, estados y clases. Área/archivos: `Docs/GestorDocumental/Editor/ImageContent/Core/SCRUM-411-lectura-contenido-imagen-editor/Diagramas/*.md`. Origen: D-12, RQ-12. Verificación: `opsxj:docs-review` no reporta error de sintaxis/estructura para SCRUM-411.

## 6. Validación y publicación

- [x] 6.1 [S] Ejecutar inventario E2E y registrar escenario viable o impedimento concreto. Área/archivos: `Tools/e2e-agent`, documento de pruebas SCRUM-411. Origen: D-11, RQ-12. Verificación: comando `e2e:inventory` y decisión quedan registrados con exit code.
- [x] 6.2 [M] Ejecutar build y pruebas focales con conteo de resultados. Área/archivos: `DocuArchiCore.sln`, test project. Origen: D-11, RQ-12. Verificación: build y filtro Editor indicado por Jira terminan sin fallos nuevos.
- [x] 6.3 [M] Ejecutar la suite completa y distinguir cualquier fallo preexistente. Área/archivos: `tests/TramiteDiasVencimiento.Tests`. Origen: D-11, RQ-12. Verificación: comando completo y conteos quedan en `05-Pruebas.md`.
- [x] 6.4 [S] Validar OpenSpec, prompt review y whitespace. Área/archivos: cambio OpenSpec y todos los diffs. Origen: D-11, RQ-12. Verificación: `openspec validate --strict`, `opsxj:prompt-review` y `git diff --check` pasan.
- [x] 6.5 [M] Ejecutar revisión arquitectónica y registrar evidencia ligada al HEAD. Área/archivos: `architecture-review.json`. Origen: D-01 a D-12, RQ-01 a RQ-12. Verificación: revisión vigente sin hallazgos bloqueantes.
- [ ] 6.6 [L] Publicar PRs satélite en orden y completar reconstrucción final. Área/archivos: repos Repository, Services, API y Core. Origen: PR Composition Strategy, RQ-12. Verificación: `opsxj:orchestrate:publish` y `full_reconstruct` reportan éxito o un bloqueo externo explícito. <!-- opsxj:post-publish -->
- [ ] 6.7 [S] Entregar resultado, archivos, decisiones, contrato, seguridad, comandos, pruebas, documentación y riesgos reales. Área/archivos: evidencia final SCRUM-411. Origen: D-01 a D-12, RQ-01 a RQ-12. Verificación: no se presenta trabajo pendiente como completado. <!-- opsxj:post-publish -->
