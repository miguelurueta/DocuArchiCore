# SCRUM-450 — Verificación y pruebas

## Ejecutado durante refinamiento

- Inspección de código y DDL versionado en rutas/commits registrados en 02-Cambios-Tecnicos.
- Regeneración Tools/Generate-OpenSpecMultiRepoContext.ps1: completada; snapshot previo conservado. Genera también Docs/OpenSpec_Contexto_Operativo.md.
- openspec.cmd status --change scrum-450-01-ocr-almacenamiento-politica-identidad --json: schema spec-driven, apply ready. La existencia de artefactos no acredita aceptación funcional.
- openspec.cmd validate scrum-450-01-ocr-almacenamiento-politica-identidad --strict: resultado de la ejecución final en Evidencias/refinement-validation.json.
- git diff --check: resultado final registrado en la misma evidencia.

## Cobertura implementada y ejecutada

| Verificación | Entorno requerido | Aserción |
|---|---|---|
| Política | Unitarios | Default disabled, herencia/overrides, perfil/límites válidos y pausa sin backfill |
| Estados | Unitarios y DB | Matriz válida/inválida; revisión vencida no actualiza |
| Canonicalización | Unitarios | Sin ambigüedad, dominios/versiones explícitos, colisión controlada |
| Manifiesto | Unitarios | Conjunto completo, orden estable, archivo/perfil/versiones cambian identidad |
| Migración/rollback | DB aislada compatible MySQL 5.1 | Crear/revertir objetos; preservar datos ajenos; manejar DDL parcial |
| Concurrencia | DB real | Una intención equivalente, conflictos de digest no se fusionan |
| Aislamiento | DB real y scope configurado | Mismo documento entre bases/gabinetes no cruza ámbitos |
| Composición/regresión | Build/tests de afectados | Sin worker adicional ni cambios HTTP/activación OCR |
| Retención | DB real | RESTRICT protege vínculos/artefactos; versiones anteriores no se destruyen |

Resultado final: 123 pruebas aprobadas, 0 fallidas y 0 omitidas. Cinco pruebas de integración usan MySQL 5.1.37-community local y bases creadas exclusivamente por el fixture. Cubren 12 admisiones concurrentes, dos transiciones competidoras, aislamiento, auditoría, versiones, retención y rollback guardado. El predecesor DocumentProcessing se representa con esquema mínimo compatible de jobs/artefactos; no certifica el esquema productivo completo. No se modificó la base documental de la aplicación ni se inició Docker.

Inventario E2E ejecutado: no hay escenario específico SCRUM-450. Se registra el vacío y se cubre la fase interna con pruebas de dominio, composición y DB real. El recorrido completo almacenamiento -> OCR -> contexto corresponde a fases posteriores.


Evidencia vigente: Evidencias/implementation-validation.json. refinement-validation.json corresponde a planificación anterior. El primer intento DB falló por agrupar CREATE con FK en un comando en MySQL 5.1; el fixture separa cada DDL. Los fallos iniciales fueron corregidos antes del resultado final aprobado.
