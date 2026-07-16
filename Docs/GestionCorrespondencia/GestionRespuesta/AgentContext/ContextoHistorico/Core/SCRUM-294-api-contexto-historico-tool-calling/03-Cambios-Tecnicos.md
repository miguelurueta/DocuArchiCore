# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Responsabilidad | Entradas | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/.../ContextoHistorico` | `RespuestaHistoricalContextResponseDto` | Agrega `Fuentes` y coverage extendido. | Contexto preparado | DTO JSON estable | Contrato |
| MiApp.Services | `Service/.../Consulta` | `RespuestaHistoricalContextService` | Normaliza consulta, aplica limites, warnings, coverage y fuentes. | Request, alias, usuarioId, requestId | `AppResponses<T>` | Servicio |
| MiApp.Services | `Service/.../Consulta` | `RespuestaHistoricalContextErrorCatalog` | Agrega error de usuario invalido. | Codigo funcional | Descriptor | Errores |
| MiApp.Repository | `Repositorio/.../ContextoHistorico` | `RespuestaHistoricalContextReadRepository` | Consulta read models preparados con filtros seguros. | Query y ids | Modelos read-only | Persistencia |
| DocuArchiCore | `tests/...` | Unit tests | Verifica service y repository. | Mocks | Evidencia focal | Pruebas |
| DocuArchiCore | `Tools/e2e-agent/test` | E2E estatico | Verifica contrato y restricciones de codigo. | Archivos fuente | Prueba node:test | E2E |

## Detalles

`RespuestaHistoricalContextService.GetContextAsync` valida `usuarioId > 0`, respeta `IncluirResumen` e `IncluirFragmentos`, construye `Fuentes`, completa `sourceCoverage` y agrega la advertencia obligatoria de uso del historico como referencia.

`RespuestaHistoricalContextReadRepository.SearchDocumentsAsync` deja de construir `AND id_respuesta_radicado IN (...)` por concatenacion y usa `QueryOptions.MultiValueFilters`.
