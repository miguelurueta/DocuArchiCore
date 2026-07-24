## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-349 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere estructura de tabla ni modelo nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar que el cambio es FIX de validacion.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada.

## 3. Especificacion

- [x] 3.1 Completar `specs/jira-scrum-349/spec.md` con requisitos finales.
- [x] 3.2 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Confirmar que no aplica cambio de controller en `DocuArchi.Api`.
- [x] 4.2 Confirmar que no aplica cambio de DTOs en `MiApp.DTOs`.
- [x] 4.3 Confirmar que no aplica cambio de models en `MiApp.Models`.
- [x] 4.4 Ajustar `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`.
- [x] 4.5 Confirmar repository sin cambio y con `Visible_Campo`/`Obligatorio_Campo` disponibles.
- [x] 4.6 Confirmar que no aplica cambio de DI.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-349-validacion-obligatorios-visibles-tercero/`.
- [x] 5.2 Documentar evidencia legacy y no migracion de deuda tecnica.
- [x] 5.3 Documentar contratos API sin cambios y acople frontend.
- [x] 5.4 Documentar funciones, parametros, retornos, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Ejecutar tests unitarios/focales.
- [x] 6.3 Confirmar que no aplica contract test nuevo porque no cambia API/DTO/JSON.
- [x] 6.4 Confirmar que no aplica DI test nuevo porque no cambia composicion.
- [x] 6.5 Crear E2E real para validar campo obligatorio oculto en crear y actualizar.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en `architecture-review.json`.
- [x] 7.3 Corregir hallazgos bloqueantes antes de `orchestrate:publish`.

## 8. Publicacion

- [ ] 8.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [ ] 8.2 Mergear PRs en secuencia y archivar SCRUM-349.
