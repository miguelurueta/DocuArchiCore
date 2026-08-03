# PROMPT BE-18 - API administrativa para iniciar backfill de homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore.

## CONTEXTO Y DEPENDENCIAS

BE-15 define el indice `ra_tercero_homonimia_indice`, su normalizador compartido y el backfill
interno. Este prompt expone el inicio controlado desde React sin trasladar normalizacion,
paginacion ni persistencia al frontend. Es la base de BE-19 a BE-22.

## OBJETIVO

Implementar:

```http
POST /api/Radicacion/terceros/homonimia/admin/backfill
```

La API debe validar alcance y permisos, persistir una ejecucion `PENDIENTE`, retornar
`idEjecucion` y delegar el procesamiento a un worker backend. No debe ejecutar el backfill
completo dentro de la peticion HTTP.

## CONTRATO

Request:

```json
{
  "idPlantillaValidacion": 12,
  "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "reason": "Carga inicial del indice"
}
```

Response `202 Accepted`:

```json
{
  "success": true,
  "data": { "idEjecucion": "hom-bf-001", "estado": "PENDIENTE" },
  "meta": { "status": "TERCEROS_HOMONIMIA_BACKFILL_ACEPTADO", "requestId": "..." }
}
```

Prohibido recibir tabla, columna, SQL, `valorNormalizado`, checkpoint, ultimo id, transaccion,
alias de conexion o `batchSize` sin una politica backend aprobada.

## IMPLEMENTACION POR CAPA

- Controller canonico bajo `DocuArchi.Api/Controllers/Radicacion/PlantillaValidacion/Homonimia/`.
- `[ApiController]`, `[Authorize]`, permiso `ADM_TERCEROS_HOMONIMIA_OPERAR`, claim
  `defaulalias`, usuario autenticado y `HttpContext.TraceIdentifier`.
- Controller delega exclusivamente a `ITercerosHomonimiaAdminService`.
- Service valida metadata, regla activa/indexable, `reason` y ausencia de otra ejecucion activa
  para la misma plantilla/regla.
- Persistir operacion y checkpoint inicial antes de responder.
- Worker reclama operaciones pendientes con exclusion concurrente, procesa por clave primaria,
  usa el normalizador compartido de BE-15 y confirma cada lote.
- Checkpoint avanza solamente despues del commit del lote.
- `upsert` debe ser idempotente.
- Registrar DI mediante extension method modular; no agregar registros directos en `Program.cs`.

Crear `ra_tercero_homonimia_operacion` mediante SQL MySQL 5.1 idempotente, con identificador,
plantilla, regla, estado, checkpoint, conteos, razon, usuario, requestId y fechas. Garantizar una
sola ejecucion activa por contexto mediante mecanismo compatible y prueba concurrente.

## ERRORES Y SEGURIDAD

Usar `AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`:

- `TERCEROS_HOMONIMIA_BACKFILL_REQUEST_INVALIDO` - 400.
- `TERCEROS_HOMONIMIA_BACKFILL_FORBIDDEN` - 403.
- `TERCEROS_HOMONIMIA_BACKFILL_REGLA_INVALIDA` - 409.
- `TERCEROS_HOMONIMIA_BACKFILL_YA_ACTIVO` - 409.
- `TERCEROS_HOMONIMIA_BACKFILL_NO_DISPONIBLE` - 503.

Todo error incluye `requestId`, codigo y `UserMessage`. No exponer `ex.Message`, SQL, nombres
fisicos, connection strings, tokens, stack traces ni valores normalizados sensibles.

## PRUEBAS OBLIGATORIAS

- permiso, claims y request invalidos;
- regla inexistente/inactiva/no indexable;
- `reason` vacio;
- dos inicios concurrentes: solo uno aceptado;
- respuesta 202 se produce despues de persistir la operacion;
- cerrar la peticion no detiene el worker;
- checkpoint solo avanza despues de commit;
- fallo de lote conserva estado reanudable y no duplica filas;
- contract, controller, service, repository, DI y E2E real con BD de prueba.

## DOCUMENTACION Y ACEPTACION

Actualizar Swagger/OpenAPI, contratos API, documento frontend, diagramas, despliegue y rollback.
Se acepta cuando React puede iniciar una ejecucion persistente sin conocer detalles fisicos, el
worker es independiente del navegador y la concurrencia no crea dos operaciones activas.

## RESTRICCIONES CRITICAS

No SQL/repository desde controller. Repositories usan `DapperCrudEngine` y `QueryOptions`,
identificadores validados y valores parametrizados. No hardcodear tabla dinamica, campo, empresa,
plantilla o script.

## DOCUMENTACION TECNICA

Crear o actualizar la documentacion existente en
`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-[ID]-admin-indice-homonimia-tercero/`:
`01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`,
`05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y
`Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`,
`Diagramas/04-Clases.md`. Documentar funciones, parametros, retornos y errores.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs estructurados con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`.
Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
Sanitizacion de errores tecnicos obligatoria. Prohibido devolver `ex.Message` crudo hacia
frontend. Errores con `Code`, `UserMessage` y `requestId`.

Ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
Controller sin SQL ni acceso directo a repositories y con delegacion a service/use case.
Registrar DI mediante extension method modular y limitar `Program.cs` a una llamada de alto nivel;
prohibido agregar `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directos alli.

## CRITERIOS DE ACEPTACION

- Build, pruebas unitarias y focales del backend impactado en PASS.
- Contract, repository, DI, concurrencia y persistencia ejecutados.
- E2E real en `Tools/e2e-agent/` o justificacion formal verificable si no puede ejecutarse.
- Documentacion, Swagger/OpenAPI y evidencias actualizadas.
- Operacion persistida antes del 202 y worker independiente del navegador.

## ENTREGABLE FINAL

Codigo por capa, SQL idempotente, documentacion, comandos y resultados de pruebas, evidencia E2E,
riesgos residuales y pasos de despliegue/rollback.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.
