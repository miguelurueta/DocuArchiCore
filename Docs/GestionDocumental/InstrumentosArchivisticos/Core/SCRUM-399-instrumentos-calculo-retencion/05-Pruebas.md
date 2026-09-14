# Pruebas y evidencia reutilizada

## Decisión E2E

SCRUM-399 no modifica `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, composición DI, contrato HTTP ni persistencia del cálculo de retención. Los checkouts inspeccionados permanecen limpios en los commits funcionales de SCRUM-398:

| Repositorio | Commit inspeccionado |
|---|---|
| DocuArchi.Api | `3c2f44e` |
| MiApp.Services | `37bedd0` |
| MiApp.Repository | `58b9934` |
| MiApp.DTOs | `a444a4f` |

Por tanto, la E2E no se repitió. Se reutiliza la [evidencia real de SCRUM-398](../SCRUM-398-instrumentos-calculo-retencion/Evidencias/e2e-real-payload.json), cuya ejecución aprobó TRD, TVD con subserie, configuración ausente sin fechas inventadas y respuestas 400, 401 y 404 contra API y MySQL reales.

La E2E debe repetirse si un cambio posterior altera Controller, Service, Repository, DTO, DI, configuración, esquema o datos necesarios para esos escenarios.

## Validación propia de SCRUM-399

| Validación | Resultado |
|---|---|
| `opsxj:workspace:reconstruct -- -NonInteractive` | `Build: PASS`, `ApiValidation: PASS`, 0 errores |
| `InstrumentosArchivisticosDocumentationContractTests` | 4 aprobadas, 0 fallidas, 0 omitidas |
| OpenSpec estricto | Válido |

La reconstrucción reportó tres advertencias operativas: higiene, guard y doctor. No fueron errores de compilación o API. La prueba documental valida existencia de archivos, sintaxis Mermaid y correspondencia estructural de tipos, propietarios, parámetros y retornos; no demuestra por sí sola comportamiento funcional ni sustituye la E2E real reutilizada.
