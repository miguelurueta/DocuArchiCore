# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoArchitectureTests.cs` | Tests xUnit | Validar arquitectura, contratos, DI, repositories y deuda legacy | Codigo productivo Consulta Previa | PASS/FAIL focal | Nuevo |
| DocuArchiCore | `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-355-pruebas-consulta-previa/` | Documentacion | Consolidar cierre tecnico y evidencias | SCRUM-350 a SCRUM-354 | Markdown + diagramas | Nuevo |
| DocuArchiCore | `openspec/changes/scrum-355-pruebas-consulta-previa/` | OpenSpec | Requisitos testeables y estrategia PR | Jira SCRUM-355 | Change valido | Actualizado |

## Decision Arquitectonica

SCRUM-355 es un ticket de pruebas y documentacion. No se modifica runtime en `DocuArchi.Api`, `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` ni `MiApp.Services`.

Los repos satelite quedan como `traceability_only` porque SCRUM-355 valida la arquitectura entregada por SCRUM-350 a SCRUM-354 sin introducir cambios funcionales nuevos.

## Prueba Transversal Nueva

Nombre: `ConsultaPreviaRadicadoArchitectureTests`

Responsabilidades:

- Validar `[ApiController]`, `[Authorize]`, ruta base y retornos `Task<ActionResult<AppResponses<T>>>`.
- Confirmar que el controller no inyecta repositories.
- Verificar que los repositories de Consulta Previa usan `DapperCrudEngine` y `QueryOptions`.
- Verificar transacciones controladas para mutaciones de relacion.
- Bloquear artefactos legacy WebForms en codigo productivo moderno.
- Bloquear archivos `.cs` directamente en la raiz de `MiApp.Services/Service/Radicacion/ConsultaPrevia/`.
- Validar codigos unicos y descriptores completos del catalogo de errores.

## Evidencia E2E Real

Las pruebas E2E se ejecutaron contra `http://localhost:5288` con API real, base de datos real y flags explicitos de Consulta Previa:

- `RUN_CONSULTA_PREVIA_ESTRUCTURA_LIVE_E2E=1`
- `RUN_CONSULTA_PREVIA_QUERY_LIVE_E2E=1`
- `RUN_CONSULTA_PREVIA_DETALLE_LIVE_E2E=1`
- `RUN_CONSULTA_PREVIA_COPIAR_DATOS_LIVE_E2E=1`
- `RUN_CONSULTA_PREVIA_ACCIONES_LIVE_E2E=1`

Resultado: 5 pruebas PASS, 0 fallidas.

## Fuera De Alcance

- Crear endpoints nuevos.
- Cambiar contratos HTTP.
- Cambiar persistencia.
- Agregar flujo documental de documentos, que hoy queda representado como capacidad de detalle `PuedeVerDocumentos` y no como endpoint independiente de Consulta Previa.
