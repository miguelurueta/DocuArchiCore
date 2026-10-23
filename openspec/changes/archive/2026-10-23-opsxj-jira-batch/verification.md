# Evidencia local — opsxj-jira-batch

Fecha: 2026-10-23. Alcance: código y contratos del CLI en el coordinador. No se publicaron tickets, sprints ni vínculos de prueba en Jira real; no se ejecutaron CI/workflows ni push/merge.

Prueba posterior solicitada por el usuario: [planificación contra Jira real](live-plan-verification.md). Permitió corregir la colección de metadatos `fields` y confirmó una limitación de adopción de SCRUM-456 por tamaño; no se ejecutó apply.

| Comando ejecutado | Resultado |
|---|---|
| `npm.cmd --prefix Tools/jira-open run opsxj:test-jira-batch` | PASS: 30 pruebas locales, sin omisiones en Windows |
| Misma suite tras implementar `--adopt-existing` | PASS: 37 pruebas, incluidas preservación, referencias ambiguas, hash/texto alterados, recuperación de PUT y update posterior |
| `npm.cmd --prefix Tools/jira-open test` (revisión final para entrega) | PASS: suite completa de orquestación, incluida la nueva suite batch de 37 pruebas |
| `npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- --help` | PASS: entrada npm/PowerShell/Node y ayuda sin autenticación |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-pending` | PASS: consulta existente sin efectos laterales |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-stability` | PASS: estabilidad, archive idempotente, reapertura y lock existentes |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-tooling-governance` | PASS: guard con evidencia estructurada |
| `npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review` | PASS: fixtures de prompts y exit codes; incluye 27 casos API y 21 de evidencia/gate |
| `openspec.cmd validate opsxj-jira-batch --strict` | PASS |
| `git diff --check` | PASS |

La suite nueva comprueba descubrimiento, anexos/grupos, configuración, ciclos locales/remotos, límites, revisiones MAJOR aun con PASS, hashes, permisos/esquema Jira, sprint/tablero, errores sanitizados, GET paginado, ausencia de reintento POST, pérdida de respuesta de issue/sprint/PUT/link, recuperación, veto de otro plan sobre operaciones inciertas, lock, preservación de campos y texto manual, adopción, conflictos, deriva en verify, dirección de vínculos y wrapper con credenciales ficticias. El repositorio HTTP se prueba con respuestas simuladas; los escenarios de lote usan un repositorio en memoria.

Limitaciones explícitas: falta una publicación operativa en el Jira real para confirmar permisos y configuración efectivos de sus proyectos. Las pruebas no demuestran semántica de los prompts publicados. No hay compare-and-swap remoto ni lock distribuido; ver las condiciones de operación en [implementation.md](implementation.md).

Validación real posterior: el plan de adopción de SCRUM-456 se generó correctamente con 27029 caracteres. Se verificaron permisos de edición y contenido actual mediante lecturas; sigue pendiente ejecutar una escritura real. Ver la sección final de [live-plan-verification.md](live-plan-verification.md).

Actualización posterior autorizada: se ejecutaron apply y verify del plan `bd09d474-991f-4cf7-aac6-b430bf93ea0f` sobre SCRUM-456 con resultado satisfactorio. La comparación anterior/posterior confirmó preservación de introducción, contrato y campos consultados, además de mapping/journal correctos. La adopción real ya está verificada; la creación masiva sigue sin probarse en producción. El registro cronológico completo está en [live-plan-verification.md](live-plan-verification.md).

Los archivos revisados y sus hashes están en [architecture-review.json](architecture-review.json); la autorización de tooling se registra en [tooling-governance.json](tooling-governance.json). La revisión corresponde al árbol preparado para publicación; los commits de entrega se pueden localizar en el historial Git del cambio.
