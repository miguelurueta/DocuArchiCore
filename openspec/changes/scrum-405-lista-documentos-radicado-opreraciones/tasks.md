## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-405 y confirmar alcance. API operacional separada, regresión CONSULTA, frontend y E2E real.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones. Impacto final: Repository, Services, API y Core; DTOs/Models se reutilizan; React queda excluido por decisión del usuario.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica inicialmente: no se crea tabla ni modelo persistente.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo. Repository: resolución y autorización de recurso; Services: política/núcleo; API: frontera/DI; Core: pruebas/E2E/docs. React no se modifica.
- [x] 2.3 Confirmar rutas destino antes de crear archivos. Se usarán las rutas canónicas del módulo ListaDocumentosRadicados y la carpeta documental SCRUM-405.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end. API nueva y proceso end-to-end compatible.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/. Ruta confirmada: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-405/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica. No aplica: se reutiliza el contrato existente sin cambios.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: se reutilizan los modelos existentes sin cambios.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.
- [x] 4.7 Si crea o actualiza API, implementar manejo de errores con AppResponses<T>, Code, UserMessage, requestId, sanitizacion y sin ex.Message crudo hacia frontend.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: API nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Delimitar los repositorios, módulos y archivos finales que respaldan la operación y declarar explícitamente cualquier participante no verificable.
- [x] 5.6 Crear `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-405-lista-documentos-radicado-operacional/03-Flujo-Tecnico-Detallado.md` con el recorrido Cliente → Controller → Service → Repository → Respuesta mediante cajas, flechas y decisiones.
- [x] 5.7 Detallar dentro de cada bloque clases/interfaces y métodos exactos, parámetros y retornos tipados, validaciones, seguridad, reglas de negocio, filtros, resultados, bifurcaciones y errores HTTP implementados, incluyendo trazabilidad a las rutas de código.
- [x] 5.8 Reconciliar el esquema al finalizar código, DI y pruebas; eliminar símbolos provisionales y comprobar que no inventa comportamientos ni omite decisiones observables.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Si el cambio es grande o end to end, ejecutar primero el inventario local npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope <modulo-o-ticket> --format json y registrar en pruebas la decision/evidencia: runner vivo, escenario declarativo, flow generico, carga/concurrencia o justificacion de no aplica. El orquestador solo genera esta tarea; no ejecuta Node, login, API ni configuracion local.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json. Evidencia aprobada para `7867ffefcb45ddc324da02277af3343180a405b9`; SHAs satélite y riesgos residuales registrados.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Publicación ejecutada y PR coordinador actualizado: https://github.com/miguelurueta/DocuArchiCore/pull/609. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Entrega consolidada en la documentación técnica y `architecture-review.json`. <!-- opsxj:post-publish -->
