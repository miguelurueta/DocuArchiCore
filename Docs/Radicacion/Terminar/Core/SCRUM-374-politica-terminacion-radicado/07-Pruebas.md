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

En el baseline P00 no aplicaba E2E viva porque el contrato Workflow aún no existía y la feature
permanecía deshabilitada. La integración posterior conserva como evidencia canónica los E2E reales
de SCRUM-390 para autorización y preview read-only, y de SCRUM-379 para terminación y replay. El
incremento SCRUM-417 no agrega ni ejecuta un comando de terminación.

## Evidencia y Resultado

La evidencia local de P00 son los 10 tests focalizados correctos, la compilación correcta y la
validación OpenSpec estricta. Para el estado integrado, consultar la evidencia SCRUM-417 siguiente
y los reportes canónicos SCRUM-379/390; no se presenta su reutilización como una nueva corrida del
GET compuesto.

## Evidencia SCRUM-417

La validación aislada del incremento ejecutó 23 pruebas: contrato público, propagación del contexto
interno, composición DI para MySQL y SQL Server, autorización denegada, cero/múltiples tareas,
propietario ajeno, relación Radicación ausente/ambigua/distinta, URI canónica, delegación del modo
gestionado, fallback indisponible y cancelación. Resultado: 23 aprobadas, 0 fallidas y 0 omitidas.

Los builds focales de `MiApp.Models`, `MiApp.Services` y `DocuArchi.Api` terminaron con 0 errores.
Persisten advertencias preexistentes y `NU1900` al consultar el índice de vulnerabilidades; no se
usó una base real porque SCRUM-417 sólo compone repositorios de lectura ya cubiertos y no ejecuta
mutaciones.
