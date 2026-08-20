## 1. Descubrimiento y alcance

- [x] 1.1 Confirmar que SCRUM-389 implementa exclusivamente el Prompt 17 y no reabre SCRUM-382, SCRUM-383 ni SCRUM-384.
- [x] 1.2 Confirmar `DocuArchiCore` como único repositorio con cambio de código; los cinco satélites quedan `traceability_only`.
- [x] 1.3 Confirmar que no aplica crear Controller, DTO, Model, Service, Repository, DI, tabla ni contrato HTTP.

## 2. Diseño y contrato

- [x] 2.1 Leer el estándar `backend-architecture-review`, el catálogo, los estados de SCRUM-383/384 y las pruebas de publicación/estado/composición.
- [x] 2.2 Especificar `orchestration-state.json` como frontera de autorización y la coherencia obligatoria de `sync.md`.
- [x] 2.3 Definir los diagnósticos de trazabilidad, PR existente y promoción no autorizada, con siguiente acción legible.
- [x] 2.4 Completar la estrategia de composición `single_repo` y su PR coordinadora.

## 3. Implementación de tooling

- [x] 3.1 Validar estado y `sync.md` antes de toda publicación satélite, con fallos seguros para estado faltante, filas faltantes, duplicadas o tipos inconsistentes.
- [x] 3.2 Restringir `Invoke-OrchestratedRepoPublish` a `implementation_required` y omitir toda mutación/consulta satélite para trazabilidad o no-código.
- [x] 3.3 Restringir `-TemporaryPublicRepos` a los repositorios autorizados para implementación.
- [x] 3.4 Preservar `implementation_required` cuando no exista diff funcional y no abrir PR vacía.

## 4. Pruebas y documentación

- [x] 4.1 Cubrir cinco satélites divergentes `traceability_only`: cero PR, branch, worktree, commit, push y cambio de visibilidad satélite.
- [x] 4.2 Cubrir PR preexistente de trazabilidad y promoción inconsistente sin mutaciones remotas.
- [x] 4.3 Mantener la cobertura de publicación autorizada con y sin diff, reintentos, Resume y AutoMerge.
- [x] 4.4 Actualizar la guía operativa para explicar que ampliar alcance requiere otro ticket.
- [x] 4.5 Ejecutar pruebas focales de publicación, estado y composición, más validación OpenSpec y revisión de whitespace.

## 5. Revisión y publicación

- [ ] 5.1 Ejecutar revisión contra `backend-architecture-review` y registrar `architecture-review.json` ligado al HEAD.
- [ ] 5.2 Corregir hallazgos bloqueantes antes de publicar.
- [ ] 5.3 Ejecutar `opsxj:orchestrate:publish` solo con revisión arquitectónica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 5.4 Entregar archivos modificados, pruebas ejecutadas, documentación actualizada y riesgos residuales. <!-- opsxj:post-publish -->
