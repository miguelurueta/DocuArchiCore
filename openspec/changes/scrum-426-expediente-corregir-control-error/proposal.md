## Why

El POST `/api/gestion-expedientes` conserva un código público seguro, pero descarta la etapa y la causa disponible de fallos técnicos. En IIS/Production sin stdout, Network solo muestra `EXPEDIENTE_CREATE_FAILED`, lo que impide distinguir consulta, transacción y XML. SCRUM-426 debe mejorar ese diagnóstico sin afirmar resuelto el incidente histórico ni alterar las reglas de creación.

## What Changes

- Extender de forma compatible el catálogo/fábrica de creación para agregar diagnóstico sanitizado en `meta.Metadata` solamente en fallos técnicos.
- Conservar la causa disponible entre Dapper, repositorio y caso de uso, sin publicar ni registrar excepciones crudas.
- Identificar operaciones de conexión, transacción, consecutivo, inserción, auditoría, XML y commit, separando fallos secundarios de limpieza.
- Mantener `message`, códigos públicos, `UserMessage`, éxito y validaciones; corregir explícitamente la clasificación de acceso denegado al filesystem como infraestructura 500.
- Comprobar compatibilidad del consumidor React mediante inspección y pruebas del contrato; reutilizar tests/E2E existentes y registrar sus límites reales.
- Actualizar documentación existente del componente y OpenAPI del POST canónico.

## Capabilities

### New Capabilities
- jira-scrum-426: Diagnóstico técnico seguro y correlacionado de los fallos de creación de expedientes.

### Modified Capabilities
- None.

## Impact

- Jira issue: https://contasoftcompany.atlassian.net/browse/SCRUM-426
- OpenSpec change path: openspec/changes/scrum-426-expediente-corregir-control-error/
- Backend rules reference: openspec/context/OPSXJ_BACKEND_RULES.md
- Backend architecture review standard: Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md
- Multi-repo context: openspec/context/multi-repo-context.md
- Norma aplicable: Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md, ERR-01..08, API existente.
- MiApp.Repository: conservación puntual de causas y contexto de operación.
- MiApp.Services: proyección segura, respuesta aditiva y logs correlacionados.
- DocuArchi.Api: documentación OpenAPI, con la misma ruta y resolución de HTTP status.
- DocuArchiCore: pruebas, documentación, OpenSpec y coordinación.
- MiApp.DTOs, MiApp.Models, Abstractions y React: consulta; no se proponen cambios.

## Non-goals

No modificar esquema MySQL, reglas TRD/TVD, autorización, payload, edición de expedientes, almacenamiento ni configuración productiva IIS. No implementar una migración general de errores de APIs ni declarar corregida una causa histórica sin reproducirla.

## Estado del flujo

El usuario revisó el plan canónico y autorizó continuar. Implementación local verificada mediante 137 casos .NET distintos con resultado final passed, integración MySQL 5.7/8.0, HTTP Production y ciclo live con 84 solicitudes. La evidencia distingue pruebas con dobles, Docker y registros reales. PR coordinadora #718; publicación e integración siguen los gates del flujo, sin atribuir resolución al incidente remoto.
