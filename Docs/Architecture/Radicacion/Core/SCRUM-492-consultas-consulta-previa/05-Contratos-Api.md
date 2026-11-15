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

Los mensajes del proveedor, SQL, secretos, rutas y datos documentales no se incorporan al diagnóstico. Las acciones de escritura/copiar conservan su implementación previa; este cambio no certifica su adopción del nuevo resolvedor. La evidencia de compatibilidad HTTP se contrasta con [baseline-http.json](Evidencias/baseline-http.json); la aceptación del alcance autorizado y sus exclusiones se registra en [aceptacion-e2e.json](Evidencias/aceptacion-e2e.json).

## Selecciones de población y recepción

Para campos visibles y acreditados, GRUPOSOCIAL publica tipoPoblacion y MEDIORECEPCION publica tipoRecepcion. La estructura conserva el DTO existente con Control=select, Operador=equals y Opciones Value/Label. Value es el ID positivo del catálogo como string; Label es la descripción recortada. Los duplicados semánticos del mismo campo comparten una opción con el menor ID, sin mezclar otros campos/plantillas.

Query acepta equals con Value o un ID/texto histórico acreditado inequívocamente. Selección vacía no aplica predicado; valores ajenos y operadores distintos se rechazan con validación existente. No se convierten strings documentales arbitrarios a números. La ambigüedad de catálogo o un fallo técnico se rechaza con causa/motivo seguro; un catálogo leído correctamente sin filas tiene cero opciones.

La aceptación HTTP corregida está en [07-Resultados-Seleccion.md](07-Resultados-Seleccion.md). Las pruebas de clic/selección de React y revisiones finales conservan su estado propio. No se crean rutas, DTOs públicos ni opciones desde documentos y no se reparan datos históricos.
