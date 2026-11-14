# SCRUM-492 — Contratos de Consulta Previa

Las rutas conservan `[Authorize]`, claims `defaulalias`/`usuarioid` y serialización con `PropertyNamingPolicy=null`. El alias y los identificadores de tabla/columna no se aceptan desde el body para elegir la fuente física. No se crean endpoints.

| Operación | Ruta | Entrada principal | Salida de éxito |
|---|---|---|---|
| Listado | `POST /api/radicacion/consulta-previa/query` | IdPlantilla, Tipo, Filtros, Search, Page, PageSize, SortField/SortDir | `AppResponses<DynamicUiTableDto>` con Rows/Pagination/Sorting |
| Detalle | `GET /api/radicacion/consulta-previa/{radicado}/detalle` | query idPlantilla, tipo | `AppResponses<ConsultaPreviaRadicadoDetalleDto>` con Campos visibles |
| Sugerencias | `POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete` | Tipo, Texto, Limite, Contexto | `AppResponses<ConsultaPreviaRadicadoAutocompleteResponseDto>` con Items y HasMore |
| Estructura | `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura` | query tipo | `AppResponses<ConsultaPreviaRadicadoEstructuraDto>` con Campos y configuración de autocomplete |

El envelope mantiene `success`, `message`, `data`, `errors` y `meta`; los DTOs internos conservan su casing PascalCase. El listado mantiene menú/acciones y metadatos de AppTable. Autocomplete conserva default 20, máximo 50, catálogo de estrategias y validaciones; Texto se busca por contenido. Detalle no requiere listado previo y mantiene longitud máxima de 60 caracteres. Los IDs long se validan contra el rango int antes de llamar al resolvedor compartido.

## Compatibilidad de errores

Se mantienen los códigos `CONSULTA_PREVIA_*`, `errors[].Code`, `UserMessage`, significado técnico de `message` y `meta.RequestId`. Se añade diagnóstico seguro en `meta.Metadata`: Stage, Operation, TechnicalCode, TechnicalDetail, también en Production. El código técnico compartido aporta causa controlada; no sustituye al código funcional público.

| Condición | Comportamiento |
|---|---|
| Sin JWT | 401 del middleware |
| Solicitud/claims inválidos | 400 del catálogo existente |
| Consecutivo sin referencia o identidad válida ajena a plantilla/dirección solicitada | DetalleNotFound, 404 |
| Índice/configuración/fila contradictorios o esquema incompatible | Error técnico del consumidor, 500 |
| Fallo técnico de estructura en autocomplete | Error técnico, 500; no se degrada a campo no permitido |

Los mensajes del proveedor, SQL, secretos, rutas y datos documentales no se incorporan al diagnóstico. Las acciones de escritura/copiar conservan su implementación previa; este cambio no certifica su adopción del nuevo resolvedor. La evidencia de compatibilidad HTTP se contrasta con [baseline-http.json](Evidencias/baseline-http.json); la aprobación final exige completar las pruebas pendientes.
