# PROMPT BE-22 - API administrativa de estado del indice de homonimia

## ROL ESPERADO

Actua como arquitecto senior .NET especializado en APIs de estado operacional livianas.

## CONTEXTO Y DEPENDENCIAS

BE-18 a BE-21 implementan ejecucion, progreso, reanudacion y diagnostico. React necesita una
consulta inicial rapida que resuma cobertura y enlace la ultima ejecucion sin disparar un
diagnostico completo en cada carga de pagina.

## OBJETIVO

Implementar:

```http
GET /api/Radicacion/terceros/homonimia/admin/estado
```

Filtros opcionales permitidos: `idPlantillaValidacion` y `codigoRegla`, ambos validados contra
metadata. Si se omiten, devolver agregados autorizados y acotados.

## RESPUESTA MINIMA

```json
{
  "success": true,
  "data": {
    "elegibles": 25480,
    "indexados": 24000,
    "pendientes": 1480,
    "inconsistenciasCriticas": 0,
    "estado": "BACKFILL_EN_PROCESO",
    "ultimaEjecucionId": "hom-bf-001",
    "ultimaActualizacion": "2026-08-03T12:00:00Z",
    "stale": false,
    "contextosDisponibles": [
      {
        "idPlantillaValidacion": 12,
        "plantillaNombre": "Terceros remitentes",
        "reglas": [
          { "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL", "reglaNombre": "Homonimia empresarial" }
        ]
      }
    ]
  },
  "meta": { "status": "TERCEROS_HOMONIMIA_ESTADO_OK", "requestId": "..." }
}
```

## REGLAS

- La consulta debe ser liviana; usar conteos/materializacion operativa de BE-18 o ultimo
  diagnostico de BE-21, indicando `ultimaActualizacion`.
- No ejecutar automaticamente un diagnostico completo por cada polling o carga de pagina.
- `pendientes` debe tener semantica documentada: elegibles menos filas vigentes consistentes,
  no solo diferencia bruta de conteos.
- Estado permitido: `NO_PREPARADA`, `BACKFILL_EN_PROCESO`, `PENDIENTE_RECONCILIACION`,
  `LISTA_PARA_ACTIVAR`, `ACTIVA` o `DEGRADADA`.
- Si los datos estan vencidos, informar `stale=true` o estado equivalente; no presentar falsa
  precision.
- `/estado` es la fuente contractual del catalogo UI. `contextosDisponibles` debe contener solo
  plantillas/reglas activas y autorizadas para el alias/tenant autenticado, con IDs/codigos
  funcionales y etiquetas visibles. No retornar tabla, columna, normalizador ni metadata fisica.
- Si no hay contextos autorizados, retornar `contextosDisponibles=[]`; no hardcodear fallbacks en
  React. Los filtros recibidos deben pertenecer a este mismo catalogo.

## CAPAS, SEGURIDAD Y ERRORES

Controller canonico, `[ApiController]`, `[Authorize]`, permiso
`ADM_TERCEROS_HOMONIMIA_CONSULTA`, claims reales y delegacion exclusiva. Repository con
`DapperCrudEngine`/`QueryOptions`, filtros parametrizados y alias autorizado.

Usar `AppResponses<T>`, `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory`, `requestId`,
codigo y `UserMessage`. No `ex.Message` crudo, SQL, nombres fisicos, secretos ni normalizados.

## PRUEBAS OBLIGATORIAS

- estado sin ejecuciones, durante backfill, completado y degradado;
- conteos y `ultimaActualizacion` coherentes;
- estado stale cuando corresponde;
- filtros validos/invalidos y aislamiento por alias;
- catalogo con multiples/unico/vacio, combinacion plantilla-regla y aislamiento por alias/tenant;
- usuario sin permiso;
- consulta repetida no muta ni dispara diagnostico/backfill;
- tiempo de respuesta y carga de BD acotados;
- contract/controller/service/repository/DI y E2E con transiciones reales.

## ACEPTACION

Actualizar Swagger y documento frontend. Se acepta si la pagina React obtiene un resumen rapido,
recupera `ultimaEjecucionId`, obtiene el catalogo funcional para diagnostico y puede navegar a
BE-19 sin ejecutar trabajo pesado ni exponer detalles internos.

## RESTRICCIONES CRITICAS

No mezclar esta API con mantenimiento del indice. Controller sin SQL/repositorios, sin nombres
hardcodeados y con observabilidad sanitizada de duracion, estado y requestId.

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
errores tecnicos obligatoria; no `ex.Message` crudo hacia frontend. Errores con `Code`,
`UserMessage` y `requestId`.

Ruta fisica canonica: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`. Controller sin SQL ni
acceso directo a repositories, delega a service/use case. DI por extension method modular;
`Program.cs` limitado a una llamada de alto nivel y sin registros directos `AddScoped`,
`AddTransient`, `AddSingleton` o `AddHostedService`.

## CRITERIOS DE ACEPTACION

- Build, unitarias, focales, contract, repository, DI y performance en PASS.
- E2E real en `Tools/e2e-agent/` para transiciones de estado o justificacion formal.
- Swagger, `05-Contratos-Api.md` y `06-Documento-Tecnico-Frontend.md` actualizados.
- Resumen liviano, vigente y sin efectos laterales.

## ENTREGABLE FINAL

Codigo, documentacion, evidencia de build/tests/E2E, metricas de respuesta y riesgos residuales.

## ANEXO OPSXJ OBLIGATORIO

Ruta obligatoria: `Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/`.
Ubicar documentacion existente, actualizar documentacion existente y solicitar ruta al usuario si no se encuentra.
No ex.Message crudo hacia frontend; usar mensaje sanitizado y UserMessage.
No SQL, no acceso directo a repositorios; delegar a service/use case.
Extension DI: `DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs`.
Program.cs solo contiene `builder.Services.Add<Modulo>(builder.Configuration)`.
