# PROMPT BE-21 - API administrativa de diagnostico del indice de homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en consistencia de read models y diagnostico.

## CONTEXTO

React debe medir el impacto antes del backfill y verificar el resultado al finalizar. El
diagnostico compara la fuente real con el indice, pero nunca repara ni modifica datos.

## OBJETIVO

Implementar:

```http
POST /api/Radicacion/terceros/homonimia/admin/diagnosticar
```

Request:

```json
{
  "idPlantillaValidacion": 12,
  "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL"
}
```

Respuesta minima: `idDiagnostico`, elegibles, indexados, faltantes, huerfanos, desactualizados,
inactivosIncorrectos, inconsistenciasCriticas, fecha y `requestId`.

## REGLAS

- Resolver tabla/campo/normalizador desde metadata backend validada.
- Recalcular con el normalizador compartido de BE-15.
- Ejecutar por lotes/paginacion por clave si el volumen lo exige.
- Ser estrictamente solo lectura: no crear operacion de backfill, no hacer `upsert`, no
  desactivar filas y no cambiar configuracion.
- El resultado debe representar un snapshot suficientemente consistente; documentar aislamiento
  o marca temporal y advertir cambios concurrentes.
- Persistir obligatoriamente un resumen operacional de diagnostico para trazabilidad BE-23, con
  `idDiagnostico` opaco y estable, `tipo=DIAGNOSTICO`, plantilla/regla, estado terminal,
  conteos resumidos, alias/tenant, inicio y actualizacion. Esta persistencia auditable no modifica
  el indice ni crea una operacion de backfill.
- El diagnostico persistido aparece en operaciones recientes, pero no es reanudable y no requiere
  detalle/polling BE-19. Nunca persistir payload sensible, filas comparadas o normalizados.

## CAPAS Y SEGURIDAD

Controller canonico, `[ApiController]`, `[Authorize]`, permiso
`ADM_TERCEROS_HOMONIMIA_CONSULTA`, `defaulalias`, usuario y `requestId`. Delegar a service;
repositories usan `DapperCrudEngine` y `QueryOptions`.

Usar `AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y errores
sanitizados. Codigos minimos: diagnostico OK, request invalido, regla invalida, forbidden y error
controlado. Prohibido `ex.Message` crudo, SQL, tablas fisicas, connection strings o normalizados.

## PRUEBAS OBLIGATORIAS

- detecta faltantes, huerfanos, desactualizados e inactivos incorrectos;
- cero diferencias despues de backfill completo;
- no modifica ninguna tabla funcional ni operativa;
- regla/metadata invalida falla cerrado;
- mas de 1000 registros no afecta precision;
- permiso y aislamiento por alias;
- concurrencia produce snapshot/advertencia segun politica documentada;
- resumen DIAGNOSTICO persistido, listable por BE-23, aislado por alias y no reanudable;
- contract/controller/service/repository/DI, performance focal y E2E con BD real de prueba.

## ACEPTACION

Swagger y frontend documentados. Se acepta si el mismo endpoint sirve como diagnostico previo y
verificacion final, entrega conteos confiables, deja trazabilidad resumida para BE-23 y se demuestra
que no produce mutaciones funcionales sobre el indice.

## RESTRICCIONES CRITICAS

No usar `LIKE` ni muestreo de 1000 como criterio funcional. No hardcodear tabla, campo, plantilla,
script o empresa. No ejecutar SQL ni repositories desde controller.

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
Sanitizacion de errores tecnicos; no devolver `ex.Message` crudo hacia frontend. Errores con
`Code`, `UserMessage` y `requestId`.

Ruta fisica canonica: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Controller sin SQL ni
repositories y delegacion exclusiva a service/use case. DI mediante extension method modular;
`Program.cs` solo llamada de alto nivel, sin `AddScoped`, `AddTransient`, `AddSingleton` o
`AddHostedService` directos.

## CRITERIOS DE ACEPTACION

- Build, unitarias, focales, contract, repository, DI y performance en PASS.
- E2E real en `Tools/e2e-agent/` con mas de 1000 registros o justificacion formal.
- Swagger, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` actualizados.
- Diagnostico demuestra cero mutaciones y conteos confiables.

## ENTREGABLE FINAL

Codigo, documentacion, evidencia de build/tests/E2E, conteos sanitizados y riesgos residuales.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente,
actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.
