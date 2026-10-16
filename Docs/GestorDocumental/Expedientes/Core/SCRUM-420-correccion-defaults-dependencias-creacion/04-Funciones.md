# Funciones y responsabilidades

| Ruta | Firma/Pieza | Responsabilidad | Parametros | Retorno | Errores | Dependencias | Observabilidad | Pruebas |
|---|---|---|---|---|---|---|---|---|
| `Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs` | `GetCreateModelAsync(...)` | Separar alcance de contexto personal y componer nueve defaults compatibles | usuario, tenant, alias | `AppResponses<ExpedienteCreateModelDto>` | 403/500 sanitizados | repositorios de permisos y catálogos | `RequestId`, fase, duración | unitarias de defaults y alcance; E2E create-model |
| `Repositorio/GestorDocumental/Expedientes` | resolutores de scope/contexto | Obtener área principal y conjunto autorizado sin fallback arbitrario | usuario, organigrama, tenant | contexto y IDs autorizados | vacío válido / infraestructura | `DapperCrudEngine`, `QueryOptions` | sin PII/SQL en logs | contratos Repository y E2E restringido |
| `Repositorio/GestorDocumental/InstrumentosArchivisticos` | queries contextuales | Filtrar instrumentos, series, subseries y ciclos por tuplas reales | IDs, scope, alias | filas internas ordenadas | vacío, no encontrado contextual | MySQL parametrizado | conteos y duración | contratos Repository; E2E por API |
| `Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs` | `ExecuteAsync(...)` | Revalidar toda la jerarquía antes del consecutivo/transacción | request, usuario, tenant | resultado de creación | 400/403/404/422/500 | servicios de clasificación y write repository | `RequestId`, fase, código funcional | unitarias y E2E 201/negativos |
| `Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` | escritura transaccional | Insertar expediente, avanzar consecutivo y registrar log | comando ya validado | identidad y códigos | rollback/compensación | transacción MySQL e índice XML | etapa sin contenido sensible | E2E persistencia, consecutivo, log, XML y rollback |
| `Service/GestorDocumental/Expedientes` | `AutocompleteAsync(...)` | Aplicar allowlist, alcance, prefijo escapado y límite | campo, texto, límite | items deduplicados y `hasMore` | 400/403/500 | query repository | campo, duración y cantidad; nunca texto/PII | unitarias, contract test y E2E p95 |
| `Controllers/GestorDocumental` | ocho actions HTTP | Autenticación, binding, envelope y traducción HTTP; no decidir reglas | JWT + route/query/body | `AppResponses<T>` | mapa HTTP funcional | Services y DI | `RequestId` | 15 pruebas API/OpenAPI |

El frontend presenta y limpia estado dependiente; nunca amplía opciones ni reemplaza validaciones backend.
