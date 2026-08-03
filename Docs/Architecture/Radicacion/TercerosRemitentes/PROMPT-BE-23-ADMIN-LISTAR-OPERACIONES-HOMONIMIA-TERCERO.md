# PROMPT BE-23 - API administrativa para listar operaciones de Homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en APIs de consulta paginada, Dapper, seguridad
multi-tenant, rendimiento y contratos operativos observables.

## CONTEXTO Y DEPENDENCIAS

BE-18 persiste ejecuciones; BE-19 consulta una operacion por `idEjecucion`; BE-20 reanuda; BE-21
diagnostica y BE-22 resume el estado. El mockup React incluye “Operaciones recientes”, pero ninguno
de esos cinco endpoints permite listar historial real.

Revisar modelos/tablas/repositorios creados por BE-18 a BE-22, convenciones `AppResponses<T>`,
Swagger, `DapperCrudEngine`, `QueryOptions`, aislamiento por alias/tenant, ErrorCatalog y pruebas
vigentes. No crear una segunda persistencia ni reconstruir historial desde logs.

## OBJETIVO

Implementar el sexto endpoint administrativo de solo lectura:

```http
GET /api/Radicacion/terceros/homonimia/admin/operaciones
```

Debe devolver operaciones reales paginadas y resumidas para FE-16. No sustituye el detalle BE-19,
no dispara diagnostico/backfill y no muta estado/checkpoint.

## AUTORIZACION Y AISLAMIENTO

- `[ApiController]`, `[Authorize]` y permiso `ADM_TERCEROS_HOMONIMIA_CONSULTA`.
- El permiso OPERAR no sustituye CONSULTA.
- Resolver alias/tenant desde identidad autenticada conforme al patron existente; nunca desde query.
- Aplicar aislamiento en la consulta y en el conteo total. Una pagina vacia no revela existencia de
  operaciones de otro alias/tenant.

## QUERY CONTRACTUAL

| Parametro | Regla |
|---|---|
| `page` | opcional, base 1, default 1 |
| `pageSize` | opcional, default 20, permitidos 10/20/50, maximo 50 |
| `estado` | opcional, enum canonico exacto |
| `tipo` | opcional, enum publicado: `DIAGNOSTICO` o `BACKFILL` |
| `idPlantillaValidacion` | opcional, entero positivo validado contra metadata/autorizacion |
| `codigoRegla` | opcional, codigo funcional allowlist, trim y longitud acotada |
| `sortBy` | opcional, allowlist `fechaActualizacion`, `fechaInicio`, `estado`; default `fechaActualizacion` |
| `sortDirection` | opcional, `asc`/`desc`; default `desc` |

No aceptar nombres de columna, tabla, alias, expresiones SQL, checkpoint, offset arbitrario,
`batchSize`, usuarioId ni tenant desde cliente. Traducir `sortBy` mediante mapa cerrado a columnas
conocidas; nunca interpolar directamente el texto recibido.

## ORDEN Y PAGINACION

El orden debe ser determinista. Aplicar el sort permitido y siempre agregar desempate
`idEjecucion DESC` (o clave persistida equivalente estable). El mismo filtro se aplica a items y
total. Si `page` excede el total, retornar pagina vacia con metadata coherente; frontend puede
reconciliar. No cargar todas las filas en memoria ni paginar despues de mapear.

Evaluar `OFFSET/FETCH` o mecanismo soportado por `QueryOptions` y el motor real. Para volúmenes que
hagan costoso el offset, documentar limite/alternativa de cursor, sin cambiar silenciosamente el
contrato. Agregar o justificar indice compuesto alineado con alias/tenant, filtros frecuentes y
`fechaActualizacion`/clave de desempate.

## RESPUESTA

Usar `AppResponses<T>` con una pagina tipada:

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "idEjecucion": "hom-bf-20260803-001",
        "tipo": "BACKFILL",
        "idPlantillaValidacion": 12,
        "plantillaNombre": "Terceros remitentes",
        "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
        "estado": "EN_PROCESO",
        "procesados": 10000,
        "totalEstimado": 25480,
        "errores": 0,
        "fechaActualizacion": "2026-08-03T12:00:00Z",
        "detalleDisponible": true
      }
    ],
    "page": 1,
    "pageSize": 20,
    "total": 1,
    "sortBy": "fechaActualizacion",
    "sortDirection": "desc"
  },
  "meta": { "status": "TERCEROS_HOMONIMIA_OPERACIONES_OK", "requestId": "..." }
}
```

El ejemplo es ilustrativo; nombres/tipos finales deben coincidir con modelos reales y Swagger.
`plantillaNombre` debe venir de metadata autorizada, no hardcodearse. Fechas ISO-8601 UTC. Campos
ausentes deben conservar semantica nullable; no convertir desconocido en cero.

`detalleDisponible=true` solo para ejecuciones BACKFILL consultables por BE-19. Los resumenes
DIAGNOSTICO persistidos por BE-21 usan `detalleDisponible=false`, estado terminal y nunca son
reanudables. BE-20 reanuda la misma ejecucion BACKFILL: no crea una fila ni tipo REANUDACION; la
fila conserva su `idEjecucion` y refleja la nueva `fechaActualizacion`/estado.

Estados: `PENDIENTE`, `EN_PROCESO`, `COMPLETADA`, `COMPLETADA_CON_ADVERTENCIAS`,
`FALLIDA_REANUDABLE`, `FALLIDA_NO_REANUDABLE`. No retornar detalle tecnico, checkpoint, SQL,
normalizados, payload de reason, stack trace ni datos personales.

## CAPAS E IMPLEMENTACION

- Controller canonico valida DTO/query y delega; sin SQL ni repository directo.
- Agregar caso de uso/service `ListarOperacionesAsync` con request paginado tipado.
- Repository usa `DapperCrudEngine` + `QueryOptions`, parametros y proyeccion solo de columnas
  necesarias; no `SELECT *`.
- Reutilizar el ledger/resumen operacional de BE-18 y BE-21 y los mappers/estados BE-19. No
  duplicar enums ni reconstruir diagnosticos desde logs.
- DI mediante extension modular existente; prohibido registrar servicios individualmente en
  `Program.cs`.
- CancellationToken obligatorio desde controller hasta acceso de datos.

## ERRORES

- 400 para paginacion, enum, sort o filtro invalido.
- 401/403 según autenticacion/autorizacion global.
- 200 con `items=[]` para pagina/filtro sin resultados; no 404.
- 500 sanitizado para error inesperado.

Usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `Code`, `UserMessage` y `requestId`.
Prohibido devolver `ex.Message` crudo o detalles del esquema.

## OBSERVABILIDAD Y RENDIMIENTO

Registrar de forma estructurada `requestId`, `usuarioId`, alias/tenant seguro según politica,
`durationMs`, `page`, `pageSize`, filtros presentes, `rowCount`, `total`, `metaStatus` y `errorCode`.
No registrar tokens, claims completos, reason, payloads, connection strings o SQL.

Definir presupuesto de rendimiento medible en ambiente acordado y documentar dataset/plan. Evitar
N+1 para nombre de plantilla, doble trabajo innecesario entre count/items y bloqueo de escrituras.
Validar plan/indices con volumen representativo y polling concurrente de BE-19.

## RESTRICCIONES CRITICAS

- Endpoint exclusivamente GET, idempotente y sin efectos laterales.
- No listar entre tenants/aliases ni aceptar ese alcance desde cliente.
- No interpolar sort/filtros, no SQL en controller/service y no consulta sin limite.
- No exponer `reason`, checkpoint, errores tecnicos, metadata fisica o datos de terceros.
- No crear cache global que mezcle identidades; cualquier cache requiere clave de seguridad,
  invalidacion y evidencia explícitas.
- No modificar los contratos BE-18 a BE-22 salvo compatibilidad documentada y pruebas.

## PRUEBAS OBLIGATORIAS

- Defaults, page/pageSize permitidos y limites invalidos.
- Cada filtro aislado y combinado; enum/codigo/plantilla invalido.
- Sort allowlist, direction y desempate estable con fechas iguales.
- Items/total coherentes, pagina vacia/fuera de rango y nullable correctos.
- Aislamiento alias/tenant tanto en filas como total; CONSULTA/OPERAR/403.
- Proyeccion sin campos sensibles y `plantillaNombre` desde metadata.
- diagnostico listable sin detalle/reanudacion; reanudar conserva una fila BACKFILL y el mismo ID;
- Controller/service/repository/mapper/contract/DI y CancellationToken.
- Consulta no muta ejecucion/checkpoint ni dispara diagnostico/backfill.
- Performance con volumen representativo, indice/plan y concurrencia con BE-19.
- E2E real: crear varias operaciones autorizadas, paginar, filtrar, ordenar y consultar detalle.

## CRITERIOS DE ACEPTACION

- Swagger publica query, enums, defaults, limites, pagina y errores.
- FE-16 puede reproducir la tabla del mockup sin datos locales ni contratos inventados.
- Orden/paginacion deterministas, aislamiento probado y cero campos sensibles.
- Build, unitarias, focales, contract, repository, DI, performance y E2E en PASS o bloqueo formal.
- BE-19 sigue siendo fuente del detalle y BE-23 no introduce regresiones de backfill/polling.

## DOCUMENTACION TECNICA

Actualizar el paquete existente
`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-[ID]-admin-indice-homonimia-tercero/`:
`01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`,
`05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md` y
`Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`,
`Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno, errores, paginacion, filtros,
orden, aislamiento, indices, plan/performance y relacion BE-23/FE-16.

## ENTREGABLE FINAL

Codigo, migracion/indice si aplica, Swagger, documentacion, pruebas, E2E, comandos/resultados,
evidencia de rendimiento sanitizada, archivos modificados y riesgos residuales.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
Al ser una actualizacion, ubicar y actualizar la documentacion existente; si no se encuentra,
solicitar formalmente la ruta antes de crear otra. Ruta fisica canonica del controller:
`DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.

Sanitizacion de errores tecnicos obligatoria. Prohibido devolver `ex.Message` crudo hacia
frontend; usar `Code`, `UserMessage` y `requestId`. API critica debe usar `ErrorCatalog`,
`ErrorDescriptor`, `ErrorResponseFactory`, Tests y `Sanitizacion`.

Controller sin SQL/repositorios y delegacion a service/use case. Extension DI en
`DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`;
`Program.cs` solo invoca `builder.Services.Add<Modulo>(builder.Configuration)`.

Ejecutar E2E real en `Tools/e2e-agent/` o aportar justificacion formal verificable. Prohibido
registrar tokens, passwords, connection strings, contenido documental o SQL sensible.

Si el cambio es FIX, actualizacion, refactor o deuda tecnica, ubicar documentacion existente,
actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
