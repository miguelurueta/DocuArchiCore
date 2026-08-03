# PROMPT BE-19 - API administrativa para consultar operacion de homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en APIs operativas de consulta y observabilidad.

## CONTEXTO Y DEPENDENCIA

BE-18 persiste ejecuciones y checkpoints del backfill. React necesita recuperar el progreso aun
despues de cerrar o recargar el navegador.

## OBJETIVO

Implementar:

```http
GET /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}
```

## RESPUESTA MINIMA

Retornar `idEjecucion`, plantilla, codigo de regla, estado, total estimado, procesados,
insertados, actualizados, inactivados, errores, checkpoint resumido, inicio, actualizacion, fin,
`puedeReanudar` y `requestId`. No retornar valores normalizados, SQL ni error tecnico crudo.

Estados permitidos: `PENDIENTE`, `EN_PROCESO`, `COMPLETADA`,
`COMPLETADA_CON_ADVERTENCIAS`, `FALLIDA_REANUDABLE` y `FALLIDA_NO_REANUDABLE`.

## IMPLEMENTACION

- Controller en ruta canonica, `[ApiController]`, `[Authorize]` y
  `ADM_TERCEROS_HOMONIMIA_CONSULTA`.
- Validar `idEjecucion` opaco con longitud/formato limitado.
- Delegar a `ITercerosHomonimiaAdminService.ObtenerOperacionAsync`.
- Repository consulta por id y alias autorizado mediante `DapperCrudEngine`/`QueryOptions`.
- `puedeReanudar` lo decide backend; React no infiere estados reparables.
- Permitir polling acotado con respuesta liviana y sin efectos laterales.
- `404 TERCEROS_HOMONIMIA_OPERACION_NO_ENCONTRADA` si no existe en el tenant/alias permitido.

## ERRORES Y CONTRATO

Responder con `AppResponses<T>`, `requestId`, codigo y `UserMessage`; usar `ErrorCatalog`,
`ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion. Mantener 400 para id invalido, 403 para
permiso insuficiente, 404 para inexistente y 500 sanitizado para error inesperado. Prohibido
devolver `ex.Message` crudo.

## PRUEBAS OBLIGATORIAS

- estados y conteos se serializan correctamente;
- operacion inexistente no filtra informacion de otro alias;
- usuario sin permiso recibe 403;
- id invalido recibe 400;
- consulta no muta checkpoint ni estado;
- `puedeReanudar` solo es true para estado permitido;
- polling repetido es estable;
- contract/controller/service/repository/DI y E2E durante un backfill real.

## ACEPTACION

Swagger y documento frontend quedan actualizados. Se acepta si el navegador puede recuperar el
estado persistido por `idEjecucion`, sin depender de memoria React ni exponer datos sensibles.

## RESTRICCIONES CRITICAS

Controller sin SQL ni repositories directos. Identificadores validados, filtros parametrizados,
`AppResponses<T>` obligatorio y observabilidad sanitizada con duracion y rowCount.

## DOCUMENTACION TECNICA

Ubicar y actualizar la documentacion existente en
`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-[ID]-admin-indice-homonimia-tercero/`:
`01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`,
`05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y los diagramas
`Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`,
`Diagramas/04-Clases.md`. Documentar funciones, parametros, retornos y errores.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs con `requestId`, `usuarioId`, `durationMs`, `errorCode`, `metaStatus` y rowCount. Prohibido
registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
Sanitizacion de errores tecnicos obligatoria; no `ex.Message` crudo hacia frontend. Errores con
`Code`, `UserMessage` y `requestId`.

Ruta fisica canonica: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Controller sin SQL ni
repositories directos; debe delegar a service/use case. DI por extension method modular y
`Program.cs` limitado a una llamada de alto nivel, sin registros `AddScoped`, `AddTransient`,
`AddSingleton` o `AddHostedService` directos.

## CRITERIOS DE ACEPTACION

- Build, unitarias, focales, contract, repository y DI en PASS.
- E2E real en `Tools/e2e-agent/` durante una operacion activa o justificacion formal.
- `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y Swagger actualizados.
- Estado recuperable por id, sin mutaciones ni fuga entre aliases.

## ENTREGABLE FINAL

Codigo, documentacion, evidencia de pruebas/E2E, comandos ejecutados y riesgos residuales.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.
