## Context

Este FIX parte del comportamiento integrado y archivado de `correccion-integridad-edicion-expediente`; véanse `proposal.md`, `specs/jira-scrum-402/spec.md` y el contrato vigente `openspec/specs/jira-scrum-402/spec.md`. El baseline protegido ya usa `ESTADO_EXPEDIENTE = 1`, bloquea autorregistro, deriva un organigrama único, preserva responsable histórico ante `idResponsable = null`, exige `rowVersion` y aplica `ID_EXPEDIENTE + fecha_registro` en un único `UPDATE` transaccional con el log.

La revisión as-built confirmó cuatro fronteras delicadas: `ExpedienteDetalleDto` también alimenta el endpoint de detalle; `ResolveLookupAsync` también es usado por creación; `UpdateAsync` consulta `GetForEditAsync` después del commit; y las pruebas actuales con dobles no demuestran concurrencia Dapper/MySQL real.

## Context Reference

- `openspec/context/multi-repo-context.md` define la topología y las referencias entre proyectos.
- `openspec/context/OPSXJ_BACKEND_RULES.md` fija separación de capas, contratos de error, sanitización y pruebas.
- `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md` fija rutas, documentación, OpenAPI, E2E y revisión previa a publicación.
- Dependencia de integración: `MiApp.DTOs` → `MiApp.Repository` → `MiApp.Services` → `DocuArchi.Api` → `DocuArchiCore`.
- `MiApp.Models`, `DocuArchiCore.Abstractions`, `DocuArchiCore.Web` y React quedan fuera de cambios.

## Goals / Non-Goals

**Goals:**

- Cerrar solo las siete brechas verificadas de contrato, error, OpenAPI, post-commit, observabilidad, prueba real y documentación.
- Mantener compatibilidad JSON y evitar exposición nueva de identificación personal en endpoints fuera de alcance.
- Demostrar que creación, ciclos, estado, autorregistro, permisos, responsable por omisión y transacción no sufren regresión.
- Dejar evidencia reproducible sin afirmar pruebas no ejecutadas.

**Non-Goals:**

- No reimplementar el FIX archivado ni reabrir su cambio OpenSpec.
- No modificar esquema, rutas, verbos, wrapper `AppResponses<T>`, permisos o reglas de creación.
- No resolver en este ticket el riesgo TOCTOU residual de cambios externos que no actualicen `fecha_registro`.
- No crear código productivo ni pruebas C# en `DocuArchiCore` y no tocar React.

## Decisions

### 1. Contrato específico para la frontera de edición

La identificación histórica se añadirá a una proyección/DTO específico usado por `ExpedienteEditModelDto`, conservando todos los nombres JSON actuales y agregando `identificacionResponsable` como nullable. `GET /api/gestion-expedientes/{idExpediente}` conservará exactamente su DTO/OpenAPI actual y no expondrá PII nueva. Ampliar directamente `ExpedienteDetalleDto` fue rechazado porque ese tipo es compartido con un tercer endpoint fuera de alcance.

### 2. Error de responsable aislado de creación

La edición distinguirá un `idResponsable > 0` inexistente, inactivo o ambiguo mediante una resolución tipada específica o validación focal en `EditarExpedienteUseCase`. El catálogo/factory publicará `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` con HTTP 422. No se cambiará la semántica compartida de `ResolveLookupAsync`, porque también atiende `CrearExpedienteUseCase`; las regresiones de POST deben conservar códigos, consultas y comportamiento actuales.

### 3. Resultado exitoso cerrado antes del commit

`CodigoUnico` y los demás datos de respuesta se obtendrán del registro ya cargado y validado antes de escribir. Tras confirmar la transacción, `UpdateAsync` devolverá el resultado conocido sin llamar a `GetForEditAsync`, sin ampliar la transacción y sin ejecutar un segundo `UPDATE`. Así una falla de lectura posterior no puede convertir un commit exitoso en `EXPEDIENTE_EDIT_FAILED`.

### 4. OpenAPI se valida como documento generado

El controller declarará 422 para `edit-model` con `AppResponses<ExpedienteEditModelDto>`, además de documentar `rowVersion` obligatorio/opaco y 409 en PUT. La aceptación se comprobará contra el documento OpenAPI generado, no solo contra atributos fuente.

### 5. Observabilidad estructurada sin secretos

Los caminos de éxito, error funcional, acceso denegado, concurrencia y fallo técnico registrarán `requestId`, `usuarioId` cuando exista, `stage`, `durationMs`, `errorCode`, `metaStatus` y `httpStatus`. No se registrarán `rowVersion`, claims completos, tokens, contraseñas, alias físico, connection strings, SQL, rutas físicas ni contenido documental. La respuesta pública seguirá usando catálogo/factory y nunca `ex.Message` crudo.

### 6. Evidencia real en repositorios propietarios

Las pruebas unitarias y de contrato vivirán con sus capas propietarias. La prueba de persistencia usará MySQL desechable compatible y dos actualizaciones simultáneas con el mismo token para demostrar un éxito, un conflicto, una sola mutación y un solo log; también verificará rollback conjunto si falla el log. No se usará una base compartida. Si Docker no está disponible localmente, el bloqueo se documentará y CI seguirá siendo obligatorio. El E2E se mantendrá en `Tools/e2e-agent`, después de ejecutar su inventario.

### 7. Documentación existente como fuente canónica

Se actualizará `Docs/GestorDocumental/Expedientes/Core/SCRUM-402-editar-expediente/`, incluidos sus nombres históricos `03-Cambios-Tecnicos.md` y `07-Pruebas.md`; no se duplicarán archivos para cambiar numeración. La documentación separará evidencia unitaria, MySQL, contrato HTTP y E2E, y corregirá cualquier afirmación que trate `rowVersion` como opcional.

### 8. Baseline y riesgo residual permanecen explícitos

El cambio conservará el filtro atómico mínimo `ID_EXPEDIENTE + fecha_registro`, el rollback conjunto y la ausencia de log cuando no hay actualización. Estado, autorregistro y propiedad se validan antes del `UPDATE`; si otro proceso altera esos valores sin actualizar `fecha_registro`, existe un TOCTOU residual preexistente. Se documentará como riesgo, sin presentarlo como resuelto ni ampliar silenciosamente el predicado.

## Risks / Trade-offs

- [Cambiar el tipo anidado de `ExpedienteEditModelDto` puede afectar generación de clientes] → conservar nombres y forma JSON existentes, añadir solo el campo nullable y validar serialización/OpenAPI.
- [Una validación compartida podría cambiar creación] → aislar la resolución específica de edición y cubrir POST con regresiones nulo/válido/inválido.
- [MySQL/Testcontainers no está disponible en una estación] → documentar el bloqueo local, mantener prueba automatizada y exigir su ejecución en CI autorizado antes de publicar.
- [El contexto multi-repo detecta clones locales auxiliares] → usarlos solo como inventario; las rutas canónicas declaradas en `sync.md` son las únicas autorizadas.
- [TOCTOU externo fuera del token de versión] → registrar el riesgo; no cambiar esquema ni semántica de concurrencia en SCRUM-423.

## Migration Plan

1. Implementar y validar `MiApp.DTOs` sin cambiar el endpoint de detalle.
2. Integrar `MiApp.Repository` y demostrar que no existe lectura esencial posterior al commit.
3. Integrar `MiApp.Services` con error/observabilidad focal y regresión de creación.
4. Integrar `DocuArchi.Api` con contrato OpenAPI y mapeos HTTP.
5. Actualizar documentación/E2E en `DocuArchiCore` y ejecutar reconstrucción completa solo en el PR final.
6. Fusionar en ese orden. Si una capa rompe compatibilidad o las pruebas MySQL/OpenAPI fallan, detener publicación y revertir el PR de esa capa; no hay migración de datos.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore PR #688

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Build y pruebas de serialización prueban contrato edit-only y ausencia de PII en detalle |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.DTOs merged | Build y pruebas MySQL prueban commit estable, concurrencia y rollback |
| 3 | MiApp.Services | implementation | repo_build | MiApp.DTOs y MiApp.Repository merged | Unitarias/focales prueban responsable edit-only, creación intacta y observabilidad segura |
| 4 | DocuArchi.Api | implementation | architecture_guard | MiApp.Services merged | Controller, DI y OpenAPI generado pasan contratos 422/409 y sanitización |
| 5 | DocuArchiCore | final_integration | full_reconstruct | PRs satélite merged | OpenSpec estricto, documentación/E2E y reconstrucción completa aprobados |
