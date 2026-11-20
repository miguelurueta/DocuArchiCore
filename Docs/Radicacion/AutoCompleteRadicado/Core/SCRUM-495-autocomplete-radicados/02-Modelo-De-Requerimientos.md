# Modelo de requerimientos — SCRUM-495

El controller declara ApiController/Authorize. Se conserva el mecanismo global JWT y se leen defaulalias/usuarioid con IClaimValidationService. Actor positivo int; no política de propietario nueva. 401/403 pueden tener cuerpo vacío y OpenAPI los declara void explícito. Revisar Program.cs como contexto global, no como API reimplementada.

JSON global PropertyNamingPolicy=null conservado. DTO nuevos fijan camelCase y números Strict. El filtro local de orden -3000 anticipa binding automático sólo en esta acción. Id positivo seguro, texto trim 2..60, tipo trim/minúsculas entrante|saliente, límite omitido 10 o entero 1..20; null explícito inválido. DeclaredRequired no acredita obligatoriedad funcional: validar DTO, filtro y servicio conjuntamente.

## UC-01

actors: Usuario autenticado de Radicación.

preconditions: Contexto válido; plantilla seleccionada coincide con única activa/default de dirección; esquema compatible.

mainFlow: Validar request; acreditar selección/tabla/dirección; consultar lote literal ordenado; contrastar identidad; proyectar página y contexto.

alternatives: Sin coincidencias es éxito vacío; entrada/salida consultan su propia tabla/plantilla; tabla compartida sigue filtrada.

errors: Sin éxito parcial por identidad incoherente o fallo de proveedor.

results: 200 con items/hasMore y metadatos exactos, sin escrituras.

Firmas:

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

`BuscarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, aliasDa: string, usuarioId: int, requestId: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>>`

`ConsultarCoincidenciasRadicadosAsync(criterios: MiApp.Models.Models.Radicacion.Radicados.Autocomplete.CriteriosBusquedaRadicados, aliasDa: string, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.Radicacion.Radicados.Autocomplete.ResultadoBusquedaRadicados>`

## UC-02

actors: Consumidor HTTP y administrador de configuración existente.

preconditions: Request inválido, plantilla ausente, dirección cruzada o configuración activa/default incoherente.

mainFlow: Validar binding/contrato/contexto/selección antes de leer documentos.

alternatives: ID seguro mayor que int no se trunca y produce plantilla no encontrada; no se sustituye selección por otra.

errors: 400 de campo/contexto, 404 de plantilla, 500 CONFIGURACION_INVALIDA para ausencia/duplicidad/marca incoherente.

results: AppResponses funcional de fallo, nunca vacío exitoso como sustituto.

Firmas:

`OnActionExecuting(context: Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext): void`

`ValidarSolicitudSugerenciasRadicados(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?): string?`

## UC-03

actors: Consumidor y soporte mediante correlación segura.

preconditions: Identidad ambigua, referencia contradictoria, esquema incompatible o dependencia fallida.

mainFlow: Diferenciar motivo; conservar causa principal y secundaria; proyectar catálogo, diagnóstico seguro y log correlacionado.

alternatives: Fallo sin excepción mantiene código técnico nulo si no se conoce causa; timeout por sí solo no acredita dependencia caída.

errors: 409 identidad, 500 configuración/consulta o 503 sólo para indisponibilidad acreditada.

results: Sin SQL, PII, rutas, stack o secretos en HTTP/log; Production conserva diagnóstico seguro.

Firmas:

`CrearErrorSugerenciasRadicados(codigo: string, requestId: string?, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics? = null, codigoTecnico: string? = null, usuarioId: int? = null, duracionMs: long = 0): MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.ResultadoSugerenciasRadicadosDto>`

`ProyectarCausaTecnicaSugerencias(causa: System.Exception?): (string? Codigo, string Detalle, bool NoDisponible)`

## UC-04

actors: Usuario autenticado o petición sin autenticación/cancelada.

preconditions: Falta autorización/contexto o el cliente cancela; búsqueda repetida permitida.

mainFlow: Aplicar seguridad existente y observar cancelación antes/después de acceso heredado y entre lecturas.

alternatives: Conexión propia se libera y fallo de liberación no eclipsa primaria; no se promete interrumpir SQL heredado ya enviado.

errors: 401/403 del mecanismo global o CONTEXTO_INVALIDO; cancelación se propaga.

results: Sin DML, relaciones nuevas, consumo de consecutivos ni reparación de datos/configuración.

Firmas:

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

`ConsultarLoteDocumentalAsync<T>(opciones: MiApp.Repository.DataAccess.QueryOptions, conexion: System.Data.IDbConnection, diagnostico: MiApp.Repository.Repositorio.DataAccess.DatabaseOperationDiagnostics, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<T>>`

## Endpoint

POST /api/radicacion/radicados/autocomplete | Auth: Microsoft.AspNetCore.Authorization.AuthorizeAttribute

`ConsultarSugerenciasRadicadosAsync(solicitud: MiApp.DTOs.DTOs.Radicacion.Radicados.Autocomplete.SolicitudSugerenciasRadicadosDto?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`

## Objetivo y actores

Permitir al usuario autenticado buscar un radicado por fragmento de consecutivo y conservar su identidad para seleccionar o abrir el detalle. Actores: usuario de Radicación, consumidor HTTP y soporte con correlación segura. La administración de plantillas existe fuera de este endpoint.

## Precondiciones y postcondiciones

La autenticación usa el mecanismo existente; la lectura exige alias DA y usuario positivo, plantilla seleccionada de la dirección solicitada y configuración operativa coherente. El esquema de la tabla resuelta debe contener las columnas documentales fijas. En éxito se devuelven identidades verificadas sin mutación; en fallo se conserva la causa mediante diagnóstico seguro y no se disfraza como lista vacía.

## Reglas de negocio y validaciones

La única plantilla activa de la dirección debe ser también la predeterminada y coincidir con la selección. El resolver no sustituye una selección inválida. El consecutivo se trata como texto, conserva ceros y se compara mediante contiene literal parametrizado. Las cardinalidades documental y de índice general deben identificar exactamente el mismo documento. `hasMore` procede de leer hasta límite más uno; no es un conteo global.

## Criterios de aceptación

| Caso | Criterio | Comprobación y límite |
|---|---|---|
| UC-01 | 200, ocho campos, orden estable, límite/hasMore, null legítimo y cero escrituras. | Controladas y flujos reales entrante/saliente aprobados; ver evidencia de ambas direcciones. |
| UC-02 | 400 de campo/contexto, 404 inexistente y 500 de configuración sin cambiar selección. | HTTP controlado y errores reales; el rechazo saliente por marca incoherente quedó registrado antes del ajuste autorizado. |
| UC-03 | 409 sin identidad parcial; causa conocida/desconocida y 503 sólo acreditado; sanitización Production. | Controladas aprobadas; ambigüedad real y correlación comprobadas. |
| UC-04 | Seguridad existente, cancelación y liberación sin mutaciones; separación por contexto. | Controladas y snapshots reales aprobados; segundo contexto real pendiente. |

Los identificadores de decisiones/requisitos y tareas se conservan en OpenSpec; la [matriz de aceptación actualizada](Evidencias/matriz-aceptacion-actualizada.json) registra cobertura por evidencia sin convertir pendientes en aprobados.

## Dependencias, restricciones y exclusiones

Depende de resolución compartida SCRUM-491/496, claims existentes, motor DapperCrudEngine y configuración/tabla de cada plantilla. Sólo MySQL tiene evidencia ejecutada. La cancelación se observa entre llamadas; no se garantiza interrumpir SQL heredado ya enviado. No incluye escritura, configuración de plantillas, React, filtros de Consulta Previa ni migración de contratos previos. La [compatibilidad y los riesgos](09-Riesgos-Y-Compatibilidad.md) detallan los límites.
