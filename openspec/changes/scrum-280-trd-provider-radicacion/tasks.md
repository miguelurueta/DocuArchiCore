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

- [ ] 4.1 Confirmar que no aplica Controller nuevo en `DocuArchi.Api`.
- [ ] 4.2 Confirmar que no aplica DTO publico nuevo en `MiApp.DTOs`.
- [ ] 4.3 Confirmar que no aplica Model nuevo en `MiApp.Models` salvo hallazgo de contrato interno faltante.
- [ ] 4.4 Crear `RadicacionCabinetIndexProvider` en `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [ ] 4.5 Consumir `IRadicacionCabinetIndexSourceService` sin SQL ni repositories directos.
- [ ] 4.6 Implementar prioridad expediente -> documento origen -> seed fallback.
- [ ] 4.7 Preservar `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` desde frontend.
- [ ] 4.8 Implementar runtime validation y warnings no bloqueantes.
- [ ] 4.9 Confirmar que no se crean repositories ni SQL en `MiApp.Repository`.
- [ ] 4.10 Registrar provider en `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [ ] 4.11 Confirmar que no se agregan registros directos en `Program.cs`.

## 5. Documentacion Tecnica

- [ ] 5.1 Crear documentacion en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-280-trd-provider-radicacion/`.
- [ ] 5.2 Crear `01-Resumen.md`.
- [ ] 5.3 Crear `02-Cambios-Tecnicos.md`.
- [ ] 5.4 Crear `03-Funciones.md`.
- [ ] 5.5 Crear `04-Contratos.md`.
- [ ] 5.6 Crear `05-Runtime-Validation.md`.
- [ ] 5.7 Crear `06-Pruebas.md`.
- [ ] 5.8 Crear `07-Observabilidad.md`.
- [ ] 5.9 Crear `08-Changelog.md`.
- [ ] 5.10 Documentar que no se ejecuta E2E si no se toca API ni flujo end-to-end.

## 6. Pruebas

- [ ] 6.1 Ejecutar `openspec.cmd validate scrum-280-trd-provider-radicacion --strict`.
- [ ] 6.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [ ] 6.3 Ejecutar tests unitarios/focales de `RadicacionCabinetIndexProvider`.
- [ ] 6.4 Ejecutar tests de document type frontend-owned.
- [ ] 6.5 Ejecutar tests de runtime validation.
- [ ] 6.6 Ejecutar tests DI si se registra provider.
- [ ] 6.7 Confirmar que no aplican contract/controller tests porque no cambia API/DTO/JSON.

## 7. Revision Arquitectonica Antes De Publish

- [ ] 7.1 Ejecutar revision contra backend-architecture-review.
- [ ] 7.2 Registrar evidencia de revision ligada al commit HEAD en `architecture-review.json`.
- [ ] 7.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.

## 8. Publicacion

- [ ] 8.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
