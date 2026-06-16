## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-280 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere estructura de tabla ni modelo persistente nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar que el cambio es implementacion backend interna, no API nueva ni proceso end-to-end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/`.

## 3. Especificacion

- [x] 3.1 Completar `specs/jira-scrum-280/spec.md` con requisitos finales.
- [x] 3.2 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 3.3 Verificar escenarios testables por requisito.
- [x] 3.4 Completar PR Composition Strategy multi-repo compatible.

## 4. Implementacion Por Repo

- [x] 4.1 Confirmar que no aplica Controller nuevo en `DocuArchi.Api`.
- [x] 4.2 Confirmar que no aplica DTO publico nuevo en `MiApp.DTOs`.
- [x] 4.3 Confirmar que no aplica Model nuevo en `MiApp.Models` salvo hallazgo de contrato interno faltante.
- [x] 4.4 Crear `RadicacionCabinetIndexProvider` en `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [x] 4.5 Consumir `IRadicacionCabinetIndexSourceService` sin SQL ni repositories directos.
- [x] 4.6 Implementar prioridad expediente -> documento origen -> seed fallback.
- [x] 4.7 Preservar `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` desde frontend.
- [x] 4.8 Implementar runtime validation y warnings no bloqueantes.
- [x] 4.9 Confirmar que no se crean repositories ni SQL en `MiApp.Repository`.
- [x] 4.10 Registrar provider en `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [x] 4.11 Confirmar que no se agregan registros directos en `Program.cs`.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/`.
- [x] 5.2 Crear `01-Resumen.md`.
- [x] 5.3 Crear `02-Cambios-Tecnicos.md`.
- [x] 5.4 Crear `03-Funciones.md`.
- [x] 5.5 Crear `04-Contratos.md`.
- [x] 5.6 Crear `05-Runtime-Validation.md`.
- [x] 5.7 Crear `06-Pruebas.md`.
- [x] 5.8 Crear `07-Observabilidad.md`.
- [x] 5.9 Crear `08-Changelog.md`.
- [x] 5.10 Documentar que no se ejecuta E2E si no se toca API ni flujo end-to-end.

## 6. Pruebas

- [x] 6.1 Ejecutar `openspec.cmd validate scrum-280-trd-provider-radicacion --strict`.
- [x] 6.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 6.3 Ejecutar tests unitarios/focales de `RadicacionCabinetIndexProvider`.
- [x] 6.4 Ejecutar tests de document type frontend-owned.
- [x] 6.5 Ejecutar tests de runtime validation.
- [x] 6.6 Ejecutar tests DI si se registra provider.
- [x] 6.7 Confirmar que no aplican contract/controller tests porque no cambia API/DTO/JSON.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en `architecture-review.json`.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.

## 8. Publicacion

- [ ] 8.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
