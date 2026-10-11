## Why

La edición de expedientes usa el estado físico como autorización funcional, no reconstruye el organigrama persistido, puede borrar responsables históricos y aplica una verificación de concurrencia no atómica. Estos defectos permiten ediciones indebidas y pérdida silenciosa de datos, por lo que deben corregirse antes de ampliar capacidades o catálogos.

## What Changes

- Autorizar edición únicamente cuando `expediente_archivo.ESTADO_EXPEDIENTE = 1`, conservando el bloqueo por autorregistro y sin usar `ESTADO_ARCHIVO_EXPEDIENTE` como sustituto.
- Derivar `IdOrganigrama` desde `CODIGO_AREA_TRD` mediante `areas_depart_radicacion` y rechazar relaciones inexistentes o ambiguas.
- Preservar nombre e identificación del responsable histórico cuando `IdResponsable` sea nulo; un identificador positivo representa un cambio explícito.
- Hacer obligatorio y opaco `RowVersion`, validarlo antes de escribir y aplicarlo en el mismo `UPDATE` que modifica el expediente.
- Distinguir actualización, conflicto de concurrencia y fallo técnico; insertar el log funcional únicamente tras una actualización efectiva dentro de la misma transacción.
- Añadir pruebas unitarias, contractuales y de integración focal para estado, autorregistro, organigrama, responsable y concurrencia.
- Mantener sin cambios las rutas públicas, el wrapper `AppResponses<T>` y la identidad contextual `(IdInstrumento, IdCiclo)`.

## Capabilities

### New Capabilities

Ninguna.

### Modified Capabilities

- `jira-scrum-402`: Endurece los requisitos de precarga y actualización de expedientes para estado funcional, contexto organizacional, preservación del responsable y concurrencia optimista atómica.

## Impact

- Referencias obligatorias: `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.
- Endpoints afectados: `GET /api/gestion-expedientes/{idExpediente}/edit-model` y `PUT /api/gestion-expedientes/{idExpediente}`.
- Repositorios afectados:
  - `MiApp.DTOs`: obligatoriedad y contrato de `RowVersion`.
  - `MiApp.Repository`: lectura del estado funcional, resolución de organigrama, preservación de responsable y actualización condicional.
  - `MiApp.Services`: políticas, validación del token, mapeo y manejo del conflicto.
  - `DocuArchi.Api`: traducción estable del conflicto a HTTP 409 y documentación OpenAPI, si la ruta actual no lo hace.
  - `DocuArchiCore`: OpenSpec, documentación técnica y pruebas coordinadas; sin código productivo.
- No requiere cambios de esquema de base de datos ni modifica reglas de creación de expedientes.
