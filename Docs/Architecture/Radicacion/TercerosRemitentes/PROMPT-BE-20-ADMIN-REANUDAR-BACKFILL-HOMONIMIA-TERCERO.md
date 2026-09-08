# PROMPT BE-20 - API administrativa para reanudar backfill de homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en jobs reanudables, idempotencia y concurrencia.

## CONTEXTO Y DEPENDENCIAS

BE-18 crea ejecuciones persistentes y BE-19 expone `puedeReanudar`. Este prompt implementa la
accion solicitada desde React sin permitir que el cliente altere checkpoints.

## OBJETIVO

Implementar:

```http
POST /api/Radicacion/terceros/homonimia/admin/operaciones/{idEjecucion}/reanudar
```

Request minimo:

```json
{ "reason": "Reanudacion posterior a correccion operativa" }
```

Retornar `202 Accepted` con el mismo `idEjecucion` y estado `PENDIENTE` o un nuevo id enlazado
explicitamente al anterior; escoger una politica unica y documentarla.

## REGLAS

- Solo `FALLIDA_REANUDABLE` puede reanudarse.
- `reason` obligatorio.
- Checkpoint se lee exclusivamente de backend.
- No aceptar ultimo id, conteos, tabla, campo, normalizado ni `force` implicito desde React.
- Usar compare-and-set/actualizacion condicional para impedir doble reanudacion concurrente.
- Revalidar que plantilla y regla siguen activas y compatibles con la version del normalizador.
- Si cambio regla/metadata/normalizador, retornar fallo controlado que exija nuevo diagnostico o
  reconstruccion; no continuar con un checkpoint incompatible.
- El worker reutiliza idempotencia y commits por lote de BE-18.

## CAPAS, SEGURIDAD Y ERRORES

Controller canonico con `[ApiController]`, `[Authorize]`, permiso
`ADM_TERCEROS_HOMONIMIA_OPERAR`, claims reales y delegacion exclusiva al service.
`AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `requestId`, codigo
y `UserMessage` obligatorios. Codigos minimos:

- `TERCEROS_HOMONIMIA_REANUDACION_INVALIDA` - 400.
- `TERCEROS_HOMONIMIA_OPERACION_NO_ENCONTRADA` - 404.
- `TERCEROS_HOMONIMIA_OPERACION_NO_REANUDABLE` - 409.
- `TERCEROS_HOMONIMIA_REANUDACION_YA_SOLICITADA` - 409.
- `TERCEROS_HOMONIMIA_REANUDACION_ACEPTADA` - 202.

No exponer `ex.Message`, SQL, stack traces, rutas, secretos ni detalles de conexion.

## PRUEBAS OBLIGATORIAS

- reanuda desde checkpoint confirmado;
- no repite ni duplica filas por `upsert`;
- rechaza todos los estados no reanudables;
- dos solicitudes concurrentes producen una sola reanudacion;
- razon vacia y permiso insuficiente;
- cambio incompatible de configuracion;
- fallo del primer lote reanudado mantiene checkpoint anterior;
- contract/controller/service/repository/DI y E2E real hasta completar.

## ACEPTACION

Actualizar Swagger y documento frontend. Se acepta cuando React solo envia razon, backend decide
reanudabilidad y checkpoint, y una ejecucion puede completar despues de fallo sin duplicar ni
omitir registros.

## RESTRICCIONES CRITICAS

No logica de negocio en controller; repositories mediante `DapperCrudEngine`/`QueryOptions`,
transacciones explicitas, identificadores validados y valores parametrizados.

## DOCUMENTACION TECNICA

Ubicar y actualizar la documentacion existente en
`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-[ID]-admin-indice-homonimia-tercero/`:
`01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`,
`05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y
`Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`,
`Diagramas/04-Clases.md`. Documentar funciones, parametros, retornos y errores.

## OBSERVABILIDAD Y ESTANDAR ENTERPRISE

Logs con `requestId`, `usuarioId`, `durationMs`, `errorCode` y `metaStatus`. Prohibido registrar
tokens, passwords, connection strings, contenido documental o SQL sensible. Sanitizacion de
errores tecnicos obligatoria. Prohibido `ex.Message` crudo hacia frontend. Todo error incluye
`Code`, `UserMessage` y `requestId`.

Ruta fisica canonica: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Controller sin SQL ni
acceso directo a repositories y con delegacion a service/use case. DI mediante extension method
modular; `Program.cs` solo hace llamada de alto nivel y no registra `AddScoped`, `AddTransient`,
`AddSingleton` ni `AddHostedService` directos.

## CRITERIOS DE ACEPTACION

- Build, unitarias, focales, contract, repository, DI y concurrencia en PASS.
- E2E real en `Tools/e2e-agent/` desde fallo reanudable hasta completada o justificacion formal.
- Swagger, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` actualizados.
- Reanudacion idempotente usa checkpoint backend y no duplica/omite filas.

## ENTREGABLE FINAL

Codigo, documentacion, pruebas y E2E, comandos, estado final de BD y riesgos residuales.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.
