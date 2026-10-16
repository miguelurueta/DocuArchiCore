# Contratos API

Todos los endpoints requieren JWT por `[Authorize]` y responden `AppResponses<T>` con `success`, `message`, `data`, `errors` y `meta.requestId`.

| Verbo | Ruta | Entrada | Salida 200 | Errores implementados |
|---|---|---|---|---|
| GET | `/api/gestion-expedientes/create-model` | claim `defaulalias`; permiso `gd.exp.registrar` | `ExpedienteCreateModelDto` | 401 middleware; 403 `EXPEDIENTE_CREATE_FORBIDDEN` o `EXPEDIENTE_SCOPE_FORBIDDEN`; 500 `EXPEDIENTE_CREATE_MODEL_FAILED` |
| GET | `/api/gestion-expedientes/tipos-expediente` | claim `defaulalias` | lista `TipoExpedienteDto` | 401; 500 |
| GET | `/api/archivo/fondos` | claim | lista `FondoDto` | 401; 500 |
| GET | `/api/archivo/ciclos` | claim | lista `CicloArchivoDto` | 401; 500 |
| GET | `/api/archivo/unidades-conservacion` | claim | lista `UnidadConservacionDto` | 401; 500 |
| GET | `/api/archivo/tipos-unidad-documental` | claim | lista `TipoUnidadDocumentalDto` | 401; 500 |
| GET | `/api/estructura-organica/organigramas` | claim | lista `OrganigramaDto` limitada por alcance | 401; 403; 500 |
| GET | `/api/estructura-organica/areas?organigramaId={int}` | `organigramaId > 0` | lista `AreaOrganicaDto` | 400 id inválido; 401; 403 fuera de alcance; 500 |
| POST | `/api/gestion-expedientes/campos/autocomplete` | `{campo,texto,limite}`; cuatro campos; mínimo 2; límite 1..20 | `{campo,items,hasMore}` | 400 texto/campo; 403 alcance; 500 |

`create-model` incluye capacidades, catálogos iniciales y nueve defaults. Series/subseries se cargan por jerarquía; nombre, alias y responsable son textos libres opcionalmente sugeridos por autocomplete.

En una respuesta exitosa de `create-model`, cada elemento de `ciclos` es contextual a un instrumento visible y contiene `idCiclo > 0`, `nombreCiclo` no vacío, `idInstrumento > 0`, `idTipoInstrumento > 0` y `tipoInstrumento` no vacío. La identidad que debe usar el cliente es `(idInstrumento, idCiclo)`. `estado_ciclo_archivo` se interpreta como discriminador del tipo de instrumento para este agregado, no como un booleano de actividad.
