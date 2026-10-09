# Modelo de requerimientos

## Objetivo

Proyectar capacidades generales verificables sin duplicar ni debilitar la autorización de las operaciones reales.

## Actores

- Frontend autenticado: consulta qué acciones generales debe habilitar.
- Middleware JWT: valida autenticación y construye `ClaimsPrincipal`.
- Servicio de expedientes: proyecta claims y alcance.
- Política de alcance archivístico: resuelve `GLOBAL` o `AREAS_AUTORIZADAS` para el alias actual.

## Precondiciones

1. La solicitud porta un JWT aceptado por la API.
2. `ICurrentUserService` puede obtener usuario y alias desde el contexto autenticado.
3. La política de instrumentos puede resolver el alcance cuando el usuario no es gestor global.

## Reglas

- Crear depende exclusivamente de `gd.exp.registrar`.
- Editar depende de `gd.exp.editar` o `gd.manager.gestion`.
- Scope proviene de la política; nunca del request o de un valor predeterminado ficticio.
- Las capacidades orientan UI y no sustituyen autorización backend.

## Caso de uso CU-414-01 — Consultar capacidades

| Elemento | Detalle |
|---|---|
| Endpoint | `GET /api/gestion-expedientes/capabilities` |
| Entrada | Sin body, query ni alias |
| Servicio | `IExpedienteService.CapabilitiesAsync(requestId, cancellationToken)` |
| Resultado | `AppResponses<ExpedienteCapabilitiesDto>` |
| Autorización | `[Authorize]` y claims de permisos del JWT |

### Flujo principal

1. El controller recibe el `CancellationToken` y normaliza `requestId`.
2. El servicio obtiene `UserId` y `Alias` desde `ICurrentUserService`.
3. Evalúa los claims `gd.exp.registrar`, `gd.exp.editar` y `gd.manager.gestion`.
4. Resuelve el alcance mediante `IInstrumentoArchivisticoScopePolicy.ResolveAsync(alias)`.
5. Construye el DTO, registra duración y devuelve HTTP 200.

### Flujos alternativos y errores

| Condición | Código | HTTP | Resultado |
|---|---|---:|---|
| Usuario o alias no resoluble | `EXPEDIENTE_CAPABILITIES_CONTEXT_INVALID` | 400 | Error seguro |
| Alcance no autorizado/no resoluble | `EXPEDIENTE_CAPABILITIES_SCOPE_UNRESOLVED` | 403 | Error seguro |
| Sin autenticación | Middleware | 401 | El controller no se ejecuta |
| Error inesperado | `EXPEDIENTE_CAPABILITIES_UNEXPECTED_ERROR` | 500 | Error sanitizado |
| Solicitud cancelada | No aplica | No aplica | Se propaga `OperationCanceledException` |

## Postcondiciones

La respuesta describe capacidades generales del usuario autenticado. No otorga permisos, no sustituye la autorización de cada endpoint y no determina acceso a un expediente específico.

## Criterios de aceptación

- La matriz de seis combinaciones de claims produce los booleanos esperados.
- El scope coincide exactamente con `ScopeEfectivo`.
- 400, 403 y 500 conservan `AppResponses<T>` y detalle seguro.
- Swagger, 401 y una llamada autenticada se comprueban mediante E2E real.

## Fuera de alcance

Emisión de JWT, mantenimiento de perfiles, autorización por expediente, tablas, modelos y repositorios nuevos.

