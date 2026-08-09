## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-367 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados: cambio de tooling en DocuArchiCore; no crea Controllers/DTOs/Models/funciones.
- [x] 1.3 No aplica: no se requiere modelo ni estructura de tabla.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer la guia de revision arquitectonica aplicable.
- [x] 2.2 Confirmar responsabilidad exclusiva de `Tools/jira-open/opsxj.ps1` y artefactos OpenSpec.
- [x] 2.3 Confirmar rutas destino antes de modificar archivos.
- [x] 2.4 Clasificar como FIX de proceso end to end del archivado OPSXJ.
- [x] 2.5 Documentacion de arquitectura del orquestador; no aplica una ruta de API.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-367/spec.md con requisitos finales.
- [x] 3.2 Mantener referencia a openspec/context/OPSXJ_BACKEND_RULES.md como baseline de gobierno.
- [x] 3.3 Incluir escenarios de checkout, base remota, PR/Jira y status remoto.

## 4. Implementacion Por Repo

- [x] 4.1-4.7 No aplican: no hay cambio de backend/API; se implementa en `Tools/jira-open/opsxj.ps1`.

## 5. Documentacion Tecnica

- [x] 5.1 Actualizar proposal/design/spec/tasks del cambio y la estrategia de composicion.
- [x] 5.2 Revisar la documentacion existente del orquestador antes de crear nuevos documentos.
- [x] 5.3 No aplica documentacion de API/frontend.
- [x] 5.4 Documentar contrato operativo, estados remotos, gates, rollback y riesgos en design/spec.

## 6. Pruebas

- [x] 6.1 Ejecutar validacion de sintaxis y suite OPSXJ.
- [x] 6.2 Ejecutar prueba focal de archivado remoto y preservacion del checkout (`opsxj:test-orchestrate-archive`).
- [x] 6.3 No aplica: no toca API/DTO/JSON.
- [x] 6.4 No aplica: no toca DI.
- [x] 6.5 No aplica E2E de producto; el flujo se valida con fixtures Git/PR.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit de implementacion en architecture-review.json.
- [x] 7.3 No quedaron hallazgos bloqueantes antes de publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
