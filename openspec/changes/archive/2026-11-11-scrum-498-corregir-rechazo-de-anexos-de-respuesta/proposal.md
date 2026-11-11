## Why

El validador de anexos de StorageEngine rechaza una respuesta existente cuyo ESTADO_RESPUESTA=0, aunque el alta utiliza ese estado inicial y la decisión funcional permite adjuntar durante preparación. Las pruebas actuales consolidan esa interpretación incorrecta.

## What Changes

- Aceptar el estado inicial 0 sin debilitar restricciones independientes.
- Corregir el detalle de no elegibilidad y preservar el contrato público.
- Probar inserción, commit, rollback y cinco E2E reales aisladas; documentar H-01 sin alterar HTTP implícitamente.

## Capabilities

### New Capabilities
- jira-scrum-498: elegibilidad de anexos de respuesta durante preparación y evidencia de compatibilidad.

### Modified Capabilities
- None. La documentación de SCRUM-250 se enlaza y mantiene sin reescribir su especificación histórica.

## Impact

Repository conserva la causa de persistencia. Services corrige la elegibilidad y controla el diagnóstico y los logs de anexos. Core contiene las pruebas, el arnés y la evidencia. API, DTOs, Models y Abstractions aportan contexto.

Ticket: https://contasoftcompany.atlassian.net/browse/SCRUM-498. Diseño: design.md; decisiones: refinement.md.
