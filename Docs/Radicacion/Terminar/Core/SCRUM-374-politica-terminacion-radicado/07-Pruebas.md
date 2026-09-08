# Pruebas y validación

## Ejecutado

| Validación | Resultado |
|---|---|
| `dotnet build DocuArchi.Api/DocuArchi.Api.csproj --no-restore` | Correcta; 18 advertencias preexistentes. |
| `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "...RadicationCompletionPolicy..."` | 10 correctas, 0 con error. |
| `openspec validate scrum-374-politica-terminacion-radicado --strict` | Correcta antes de implementar P00; se repetirá al cierre de la tarea. |

La restauración puede reportar una advertencia de disponibilidad de la fuente NuGet para datos de vulnerabilidad; no invalida las pruebas ya restauradas.

## Cobertura focal

- Feature deshabilitada: `503`, sin consulta de claims ni servicio.
- Contrato de éxito: política declarativa y `AppResponses<T>`.
- Cierre directo: no invoca el puerto Workflow.
- Conector: entrega únicamente la URI de preview.
- Destino gestionado no disponible: falla sin comando.
- Conflicto y falta de pertenencia: fallan cerrados, sin Workflow.
- Repositorio: validación de entrada, alias/filtro/límite y sanitización del error del motor.

No se ejecutan pruebas de integración Workflow en P00 porque sus módulos no existen todavía.

## E2E

No aplica E2E viva en P00: el contrato Workflow que permitiría completar una tarea aún no existe y la feature queda deshabilitada. Esta es evidencia explícita de no activación, no una sustitución de la integración futura.

## Evidencia y Resultado

La evidencia local son los 10 tests focalizados correctos, la compilación correcta y la validación OpenSpec estricta. Al integrar los Prompts 01–03 se agregará evidencia E2E por tenant/ruta antes de habilitar la bandera.
