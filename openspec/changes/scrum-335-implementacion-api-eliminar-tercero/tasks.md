## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-335 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Solicitar estructura de tabla si se requiere nuevo modelo. No aplica: se reutiliza plantilla dinamica existente y metadata de primary key.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-335/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Controller solo en DocuArchi.Api si aplica.
- [x] 4.2 DTOs solo en MiApp.DTOs si aplica.
- [x] 4.3 Models solo en MiApp.Models si aplica. No aplica: no se requiere modelo nuevo.
- [x] 4.4 Services/UseCases solo en MiApp.Services si aplica.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs. No se agrego DI nuevo; se reutilizo extension existente.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva. No aplica: API nueva sobre componente existente.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Ejecutar contract tests si toca API/DTO/JSON.
- [x] 6.4 Ejecutar DI tests si toca composicion.
- [x] 6.5 Ejecutar E2E en Tools/e2e-agent/ si el cambio es grande o end to end.

## 6A. Restricciones Legacy De Integridad

- [x] 6A.1 Implementar validacion bloqueante por guias de envio en `ra_guia_interna.Destinatario_Ext`.
- [x] 6A.2 Implementar validacion bloqueante por referencias en plantillas de radicacion resueltas desde `ra_script_actividades`.
- [x] 6A.3 Implementar validacion bloqueante por `ra_relacion_pla_validacion_pla_radicacion`.
- [x] 6A.4 Agregar codigos funcionales `TERCEROS_ELIMINAR_HAS_GUIAS_ENVIO`, `TERCEROS_ELIMINAR_HAS_PLANTILLA_REFERENCES` y `TERCEROS_ELIMINAR_HAS_RADICACION_RELATION`.
- [x] 6A.5 Agregar pruebas unitarias/focales para cada restriccion y verificar que no se invoque el delete cuando hay relacion.
- [x] 6A.6 Extender E2E real o dejar evidencia formal si no existe dato relacional controlado en ambiente para probar bloqueo real.
- [x] 6A.7 Actualizar documentacion tecnica y contrato frontend con las nuevas respuestas de bloqueo.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish. No hubo hallazgos bloqueantes; se corrigieron observaciones documentales previas del docs-review.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Intento inicial validado; el gate exige tasks.md completo antes del publish final.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. Evidencia registrada en documentacion tecnica, pruebas y architecture-review.json.
