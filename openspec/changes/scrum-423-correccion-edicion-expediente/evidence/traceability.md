# Trazabilidad final SCRUM-423

| Brecha | Causa | Corrección | Evidencia/prueba |
|---|---|---|---|
| Identificación histórica ausente en `edit-model` | El mapper usaba el DTO general sin el campo | Proyección edit-only aditiva con valor persistido | DTO: 2/2 PASS; Services mapping PASS; E2E real PASS |
| Responsable positivo sin código específico | La validación compartida devolvía referencia genérica | Resolver edit-only activo/único y `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` 422 | Services 21/21 PASS; API matriz 422 PASS |
| OpenAPI incompleto | GET no declaraba 422 y `rowVersion` no expresaba obligatoriedad | Atributo 422 + anotaciones Required/StringLength | OpenAPI generado dentro de API tests: PASS |
| Fallo aparente después del commit | `UpdateAsync` releía `CodigoUnico` tras confirmar | Resultado construido con datos confiables previos; sin lectura posterior | Unit test con engine que rechaza lecturas; Services PASS |
| Observabilidad desigual/sensible | Caminos sin todos los campos y excepción completa | Logs estructurados con tipo sanitizado | Tests de logger/contrato público: PASS |
| Concurrencia/rollback sólo simulados | Engine y conexión falsos | Testcontainers con dos conexiones y fallo de log | MySQL desechable 2/2 PASS |
| Documentación contradictoria | `rowVersion` descrito como opcional y evidencia mezclada | Documentos/diagramas canónicos actualizados | Búsqueda confirma eliminación de “si viene informado” |

## Evidencia ejecutada

- MiApp.DTOs: 2 aprobadas, 0 fallidas.
- MiApp.Services: 21 aprobadas, 0 fallidas.
- DocuArchi.Api: 11 aprobadas, 0 fallidas.
- Runner E2E: sintaxis e inventario aprobados; ejecución real 1/1, 15 escenarios, 0 fallos.

## Evidencia bloqueada o pendiente

- Validación exacta MySQL 5.1: pendiente; la imagen automatizada preparada es 5.7 usando un subconjunto compatible.
- Builds finales, OpenSpec estricto, revisiones arquitectónicas y publicación: corresponden a las puertas de la sección 8.
