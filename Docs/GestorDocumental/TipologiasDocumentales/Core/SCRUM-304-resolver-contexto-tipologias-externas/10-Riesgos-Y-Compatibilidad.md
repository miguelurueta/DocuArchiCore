# Riesgos Y Compatibilidad

## Compatibilidad preservada

- Endpoint existente.
- Metodo HTTP `GET`.
- Response `AppResponses<List<ResponseDropdownDto>>`.
- `ResponseDropdownDto.Id` sigue saliendo de `tipo_doc_series.Id_Tipo_Doc_Series`.
- Consultas directas de SCRUM-303 siguen funcionando.

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| SQL dinamico por tabla workflow | `DynamicTableQueryOptions` con whitelist estricta |
| Mezcla de Dapper directo y estandar nuevo | Migrar todo path tocado a `DapperCrudEngine + QueryOptions` |
| Lista vacia oculta fallo de contexto | Error funcional `TIPDOC-CTX-NOT-RESOLVED` |
| Datos vivos insuficientes para E2E | Diagnostico real y evidencia en `summary.json` |
| Duplicar fuentes de AlmacenamientoDocumental | Reutilizar provider RADICACION antes de crear SQL nuevo |
| Romper frontend por metadata nueva | No cambiar DTO publico de respuesta |
| Frontend no conoce `idRutaWf` | Resolver ruta desde `INICIO_TAREAS_WORKFLOW` usando `idTareaWf` |
| Frontend envia `idRutaWf` incorrecto | Retornar `TIPDOC-WF-ROUTE-MISMATCH` y no consultar tabla dinamica |

## Deuda tecnica prohibida

- Crear controller paralelo.
- Registrar dependencias nuevas directamente en `Program.cs`.
- Usar `IdTipoTramite = 0`.
- Exigir `IdRutaWf` al frontend cuando existe `IdTareaWf`.
- Usar Dapper directo nuevo.
- Interpolar `NombreRutaWorkflow` sin helper central.
- Retornar success con lista vacia cuando el contexto no fue resuelto.

## Decision

El cambio debe ser multi-repo compatible. El DTO se puede publicar primero porque los campos son aditivos; repository, service y API deben integrarse despues con pruebas.

## Revision Arquitectonica 2026-06-29

Veredicto: aprobado con observaciones no bloqueantes.

| Area | Resultado | Evidencia |
|---|---|---|
| Controller | Cumple | Ruta existente, `[Authorize]`, `[ApiController]`, sin SQL y delegacion a service |
| Contrato publico | Cumple | Response sigue siendo `AppResponses<List<ResponseDropdownDto>>`; campos de request son aditivos |
| Alias de datos | Cumple | `defaulalias` conserva `DA`; `defaulaliaswf` permite consultar `WF` para `configuracion_listado_ruta` y `dat_adic_tar{NombreRutaWorkflow}` |
| Repository | Cumple | Accesos tocados migrados a `IDapperCrudEngine.GetAllAsync` con `QueryOptions` |
| Tabla dinamica | Cumple | `DynamicTableQueryOptions` valida ruta/columna con `^[A-Za-z0-9_]+$` antes de construir `QueryOptions` |
| DI | Cumple | Registros nuevos en `GestorDocumentalServiceCollectionExtensions`, sin registros nuevos en `Program.cs` |
| Observabilidad | Cumple | Logs de inicio, fuente de resolucion, dispatch, resultado y errores funcionales |
| Pruebas focales | Cumple | `dotnet test ... --filter TipologiasDocumentales`: 17 superadas, 0 fallidas |
| E2E viva | Cumple | `npm.cmd --prefix Tools\e2e-agent run test -- test\tipologiasContextoResolver.live.e2e.test.js`: 1 superada, 0 fallidas, 0 omitidas |
| Documentacion | Cumple | Carpeta `SCRUM-304-resolver-contexto-tipologias-externas` y actualizaciones SCRUM-303/provider RADICACION |

Observaciones no bloqueantes:

- El patron de errores de tipologias conserva el catalogo existente del modulo y no introduce una factory nueva separada porque el endpoint ya respondia con `AppResponses<List<ResponseDropdownDto>>`; el riesgo queda acotado por pruebas de error funcional y sanitizacion.
- `defaulaliaswf` es opcional por compatibilidad con tokens existentes. Para ambientes sin claim workflow, el service usa fallback al alias principal; la E2E real confirma que el token del ambiente usado si contiene `WF`.
- Las advertencias de nulabilidad emitidas por `dotnet test` pertenecen a pruebas legacy fuera de SCRUM-304 y no bloquean este cambio.
