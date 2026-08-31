## Why

El contrato archivado de SCRUM-391 exige que el preview de copiar datos devuelva
las referencias técnicas de remitente y destinatario, pero las fuentes locales
de DTO, modelo, repositorio y servicio no implementan ese recorrido. El cliente
recibe el texto visible sin el ID que necesita para aplicar la copia atómica.

## What Changes

- Implementar la referencia opcional `campos[].referencia` ya definida por
  SCRUM-391: DTO/modelo, lectura parametrizada, validación y composición final.
- Resolver únicamente los pares autorizados: `remitente → tercero_externo` y
  `destinatario → remitente_interno`.
- Materializar y verificar los SHAs reales de los cuatro repositorios antes de
  compilar, porque los clones locales actuales no contienen los SHAs declarados
  por el manifest histórico.
- Añadir pruebas focales de ambos IDs, negativos y E2E real de respuesta.

## Capabilities

### New Capabilities

- None.

### Modified Capabilities

- None. `jira-scrum-391` ya describe exactamente el comportamiento requerido;
  este cambio corrige su implementación incompleta. `skip_specs` está declarado
  para evitar redefinir un contrato que no cambia.

## Impact

- Código: `MiApp.DTOs`, `MiApp.Models`, `MiApp.Repository` y `MiApp.Services`.
- Coordinación y pruebas: `DocuArchiCore` y `Tools/e2e-agent`.
- No cambia ruta HTTP, request, autorización, OpenAPI, SQL de escritura ni
  contratos no relacionados.
- Referencias: `openspec/context/multi-repo-context.md`,
  `openspec/context/OPSXJ_BACKEND_RULES.md` y
  `openspec/specs/jira-scrum-391/spec.md`.
