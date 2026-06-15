## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-278 y confirmar alcance.
- [x] 1.2 Leer el prompt fuente `PROMPT-01-contrato-radicacion-seed-trd.md`.
- [x] 1.3 Confirmar que el cambio es consolidacion de contrato interno, no API nueva ni proceso end-to-end.
- [x] 1.4 Confirmar que no se requiere estructura de tabla ni modelo de persistencia nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas canonicas antes de crear archivos.
- [x] 2.4 Confirmar que Controllers, Repositories, SQL y DI nuevo quedan fuera de alcance.
- [x] 2.5 Confirmar ruta de documentacion tecnica `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/`.

## 3. Especificacion

- [x] 3.1 Refinar `proposal.md` con alcance real, no-alcance y estrategia de PR.
- [x] 3.2 Refinar `design.md` con estado actual del contrato, rutas y decisiones.
- [x] 3.3 Completar `specs/jira-scrum-278/spec.md` con requisitos finales y escenarios testables.
- [x] 3.4 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.

## 4. Verificacion De Implementacion Existente

- [x] 4.1 Verificar contrato publico `AlmacenarDocumentoRequest`, `TrdStorageDto` y `CabinetIndexSeedEnvelope`.
- [x] 4.2 Verificar modelos internos `StorageTrdInputModel` y `StorageCabinetIndexSeedModel`.
- [x] 4.3 Verificar transporte en `StorageContext`.
- [x] 4.4 Verificar mapping oficial en `StorageCommandManualMapper`.
- [x] 4.5 Verificar validacion de seed en `CabinetIndexSeedEnvelopeValidationService`.
- [x] 4.6 Verificar builder de contexto en `CabinetIndexProviderExecutionContextBuilder`.
- [x] 4.7 Confirmar que no se requieren controllers, repositories, SQL ni DI nuevo.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-278-contrato-proveedor-radicacion/`.
- [x] 5.2 Crear `01-Resumen.md`.
- [x] 5.3 Crear `02-Cambios-Tecnicos.md`.
- [x] 5.4 Crear `03-Funciones.md`.
- [x] 5.5 Crear `04-Contratos.md`.
- [x] 5.6 Crear `05-Pruebas.md`.
- [x] 5.7 Crear `06-Observabilidad.md`.
- [x] 5.8 Actualizar documentacion existente de Cabinet Index Providers si cambia una regla general. No aplica: SCRUM-278 consolida contrato existente sin cambiar regla general.

## 6. Pruebas

- [x] 6.1 Ejecutar `openspec.cmd validate scrum-278-implementacion-contrato-proveedor-radica --strict`.
- [x] 6.2 Ejecutar build.
- [x] 6.3 Ejecutar tests focales de mapping y Cabinet Index contract/flow.
- [x] 6.4 Documentar que contract tests existentes cubren shape DTO/Model interno.
- [x] 6.5 Documentar que DI tests no aplican porque no hay DI nuevo.
- [x] 6.6 Documentar que E2E no aplica porque no se toca API ni flujo funcional end-to-end.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en `architecture-review.json`.
- [x] 7.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`. Sin hallazgos bloqueantes.

## 8. Publicacion

- [ ] 8.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
