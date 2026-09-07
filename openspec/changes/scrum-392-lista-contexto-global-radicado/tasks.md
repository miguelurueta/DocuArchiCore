## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-392 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requieren tablas nuevas; se usarán estructuras existentes y prechecks del SQL aprobado.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar el cambio como API nueva y proceso end-to-end multi-repositorio.
- [x] 2.5 Confirmar ruta `Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-392-lista-contexto-global-radicado/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-392/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller autenticado implementado en DocuArchi.Api con ruta canónica, claims confiables y contrato Swagger. Evidencia: PR #209.
- [x] 4.2 DTOs implementados exclusivamente en `MiApp.DTOs/DTOs/GestorDocumental/ContextoDocumental/` con contrato JSON explícito.
- [x] 4.3 Models y catálogos implementados exclusivamente en `MiApp.Models/Models/GestorDocumental/ContextoDocumental/`; CONSULTA se reconoce para auditoría y permanece excluido de eliminación.
- [x] 4.4 Services/UseCases implementados en MiApp.Services mediante orquestador y resolvers explícitos, política CONSULTA y observabilidad sanitizada. Evidencia: PR #270; build sin errores.
- [x] 4.5 Repository implementado exclusivamente en `MiApp.Repository` usando `IDapperCrudEngine + QueryOptions` para Radicación, Workflow, gabinete y campo documental.
- [x] 4.6 DI registrado dentro de `AddGestorDocumental`; `Program.cs` conserva únicamente la llamada modular existente.
- [x] 4.7 Manejo de errores implementado con catálogo, descriptor, factory, `AppResponses<T>`, Code, UserMessage, requestId y respuesta pública sanitizada.

## 5. Documentacion Tecnica

- [x] 5.1 Documentación creada en `Docs/ListaDocumentosRadicado/ContextoDocumental/Core/SCRUM-392-lista-contexto-global-radicado/`.
- [x] 5.2 Se revisó y enlazó la documentación existente del listado de documentos; el ajuste actual queda documentado en su componente de contexto.
- [x] 5.3 Modelo de requerimientos, contratos API, documento frontend y cuatro diagramas Mermaid creados.
- [x] 5.4 Funciones, parámetros, retornos, rutas, errores, pruebas, observabilidad y riesgos documentados. Evidencia: `docs-review` aprobado.

## 6. Pruebas

- [x] 6.1 Ejecutar build. Evidencia: API #209, workflow multi-repo `34143980268`, build y tests remotos aprobados; builds locales de Services/API sin errores.
- [x] 6.2 Ejecutar tests unitarios/focales. Evidencia: filtro `ContextoDocumentalRadicado`, 8/8 pruebas superadas.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON. Evidencia: camelCase explícito y envelope canónico verificados en el set focal.
- [x] 6.4 Ejecutar DI tests si toca composicion. Evidencia: registros del servicio, ambos resolvers y repository verificados en el set focal.
- [x] 6.5 Inventario E2E ejecutado para `SCRUM-392 contexto documental radicado workflow permisos visor lista documentos`: 0 coberturas específicas. Se creó y ejecutó un runner live especializado reutilizando autenticación, `appsettings` y utilidades MySQL existentes. Aprobación funcional real: el contexto de Radicación alimentó `ListaDocumentosRadicados/query`, que retornó HTTP 200, `success=true`, `rows=3` y `total=3`; además se verificaron Workflow 200, tipo no coincidente 404, mismatch 409, fuente inválida 400 y sin token 401. La prueba falla si la colección o el total son cero. Los radicados se persisten únicamente como hashes. Carga/concurrencia no aplica al endpoint GET inicial.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Revisión ejecutada contra `backend-architecture-review-skill-draft.md`.
- [x] 7.2 Evidencia preparada para registrarse en `architecture-review.json` mediante commit exclusivo ligado al HEAD revisado.
- [x] 7.3 Sin hallazgos bloqueantes; documentación corregida hasta obtener `PASS docs-review`.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Evidencia: OpenSpec validado y rama publicada; PR API duplicados #210/#211 cerrados por residuo CI fuera de alcance. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia consolidada en paquete técnico y PR coordinador. <!-- opsxj:post-publish -->
