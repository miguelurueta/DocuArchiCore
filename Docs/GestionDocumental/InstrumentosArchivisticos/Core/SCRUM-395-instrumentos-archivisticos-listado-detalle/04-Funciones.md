# SCRUM-395 — Funciones

Cada función documenta Ruta, Firma, Responsabilidad, Parametros, Retorno, Errores, Dependencias, Observabilidad y Pruebas.

## Controller

### `List(bool soloActivos = true)`

- Ruta: `GET /api/instrumentos-archivisticos`.
- Firma: `Task<ActionResult<AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>>>> List(bool soloActivos = true)`.
- Responsabilidad: delegar listado con identidad autenticada y traducir error funcional a HTTP.
- Parámetros: `soloActivos`; alias y requestId provienen del contexto.
- Retorno: wrapper contractual de lista.
- Dependencias: query service e `ICurrentUserService`.
- Observabilidad: propaga `HttpContext.TraceIdentifier` como `requestId`.
- Pruebas: éxito y errores sanitizados en batería focal/E2E.

### `GetById(int idInstrumento)`

- Ruta: `GET /api/instrumentos-archivisticos/{idInstrumento}`.
- Firma: `Task<ActionResult<AppResponses<InstrumentoArchivisticoDetalleDto>>> GetById(int idInstrumento)`.
- Responsabilidad: consultar detalle dentro del scope efectivo.
- Parámetros: ID de ruta; alias y requestId del contexto.
- Retorno: detalle, 400 para ID inválido o 404 si no existe/no pertenece al scope.
- Dependencias: query service e identidad actual.
- Observabilidad: conserva requestId en respuesta.
- Pruebas: ID inválido, inexistente y detalle real.

## Service y policy

### `InstrumentoArchivisticoScopePolicy.ResolveAsync(string alias)`

Retorna scope global si existe el permiso manager. En otro caso consulta el organigrama activo mediante el repository. No recibe scope ni organigrama del cliente.

Ruta: Service. Firma: `Task<InstrumentoArchivisticoScope> ResolveAsync(string alias)`. Responsabilidad: autorización de alcance. Parámetros: alias backend. Retorno: scope efectivo. Dependencias: repository. Observabilidad: error funcional correlacionado por el service. Pruebas: manager, restringido y scope forzado.

### `InstrumentoArchivisticoQueryService.ListAsync(bool soloActivos, string alias, string requestId)`

Resuelve scope, consulta filas y mapea DTOs, incluidos tipo, activo y scope efectivo.

Ruta: Service. Firma: la indicada en el título. Responsabilidad: orquestación del listado. Parámetros: filtro, alias y requestId. Retorno: `AppResponses<IReadOnlyList<...>>`. Dependencias: policy, repository y error factory. Observabilidad: requestId y código funcional. Pruebas: activos, scope y mapeo.

### `InstrumentoArchivisticoQueryService.GetByIdAsync(int idInstrumento, string alias, string requestId)`

Valida ID, existencia y pertenencia al organigrama efectivo antes de mapear el detalle.

Ruta: Service. Firma: la indicada en el título. Responsabilidad: orquestación del detalle. Parámetros: ID, alias y requestId. Retorno: wrapper de detalle. Dependencias: policy, repository y error factory. Observabilidad: requestId y código funcional. Pruebas: 400, 404 y éxito.

## Repository

Las tres funciones tienen ruta en la capa Repository, dependen de `IDapperCrudEngine`, reciben parámetros tipados, retornan tareas con filas/ID, conservan observabilidad mediante el requestId del service y están cubiertas por pruebas focales de filtros y resultados.

### `ListAsync(int? idOrganigrama, bool soloActivos, string defaultAlias)`

Construye filtros parametrizados mediante `QueryOptions` y ordena por tipo e ID.

### `GetByIdAsync(int idInstrumento, string defaultAlias)`

Consulta parametrizada con límite uno.

### `GetActiveOrganigramaAsync(string defaultAlias)`

Obtiene el primer organigrama activo del tenant backend sin aceptar alias o ID desde frontend.

## Errores

`InstrumentoArchivisticoErrorResponseFactory.Build<T>` crea el wrapper fallido, asigna `Code`, `UserMessage`, `meta.status` y `requestId`. Los detalles técnicos solo atraviesan el sanitizador y no se retornan.
