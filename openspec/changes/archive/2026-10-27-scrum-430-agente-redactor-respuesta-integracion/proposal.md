## Why

SCRUM-430 normaliza el contrato AgentContext sobre el histórico existente. El endpoint ya funciona con DTOs consumidos, pero carece de envelope versionado común y la identidad pública de fragmento se genera localmente; una correlación requestId tampoco acredita qué versión se consultó.

## What Changes

- Añadir un bloque AgentContext versionado al histórico sin renombrar Fuentes, DatosFaltantes ni otros campos existentes.
- Definir DTOs, interfaces reutilizables, SourceRef y resolución exacta de evidencia con autorización vigente.
- Persistir referencias y hashes de cada consulta, sin otra copia de texto; indicar explícitamente versiones no resolubles y truncamiento.
- Adaptar incrementalmente causas, diagnóstico seguro y correlación según ERR-01 a ERR-08; conservar códigos, message y HTTP status actuales.
- Entregar fixtures de contrato para solicitud/solicitante, sin construir esos proveedores ni el agente redactor.

## Capabilities

### New Capabilities
- jira-scrum-430: Contrato transversal compatible, versionado y trazable para proveedores AgentContext.

### Modified Capabilities
- None. La capacidad nueva documenta la extensión compatible; los contratos previos quedan identificados como baseline, sin retirar requisitos históricos.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-430; coordinador PR https://github.com/miguelurueta/DocuArchiCore/pull/746.
- MiApp.DTOs: envelope común y SourceRef; propiedad aditiva en respuesta histórica.
- MiApp.Models: referencias internas de consulta e identidad/versionado de evidencia.
- MiApp.Repository: lectura de versiones y persistencia por ámbito con DapperCrudEngine/QueryOptions.
- MiApp.Services: adaptador, resolución y autorización de fuentes, diagnóstico y logging del histórico.
- DocuArchi.Api: endpoint existente, serialización, composición modular y errores compatibles.
- DocuArchiCore: SQL propuesto, contratos, pruebas, documentación y evidencias propias.
- DocuArchiCore.Abstractions: reutilizar sesiones existentes; no introducir dependencia de DTOs ni cambiarlo por defecto. Web sin cambios previstos.
- Contexto regenerado: openspec/context/multi-repo-context.md. Reglas: openspec/context/OPSXJ_BACKEND_RULES.md y Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md.
- Antecedente: SCRUM-450 ya archivado. Identidad y política del núcleo reutilizables; worker/consulta autorizada completa de SCRUM-451..453 no se declaran existentes.
- Documentación propia: Docs/GestionCorrespondencia/GestionRespuesta/AgentContext/Core/SCRUM-430-agentcontext-contrato-transversal/.
