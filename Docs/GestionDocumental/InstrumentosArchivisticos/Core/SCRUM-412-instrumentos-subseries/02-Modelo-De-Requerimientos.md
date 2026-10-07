# Casos de uso implementados

## UC-01 — Listar subseries de una serie visible

| Campo | Detalle |
|---|---|
| Actor | cliente autenticado con JWT |
| Precondiciones | `idInstrumento > 0`, `idSerie > 0`; alias/usuario resolubles desde claims |
| Endpoint | `GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries` |
| Participantes | `InstrumentosArchivisticosController.ListSubSeries` → `IInstrumentoArchivisticoQueryService.ListSubSeriesAsync` → `IInstrumentoArchivisticoScopePolicy.ResolveAsync` → `IInstrumentoArchivisticoRepository.GetByIdAsync/GetSeriesAsync/ListSubSeriesAsync` |
| Flujo principal | valida IDs; resuelve scope; comprueba instrumento y serie; consulta subseries; mapea código, nombre y seleccionabilidad; devuelve `200` |
| Alternativas | relación válida sin subseries: `200` con `data=[]`; código vacío: usa `ConsecutivoSubSerie`; inactiva/no pública: `seleccionable=false` |
| Errores | `400` IDs inválidos; `403` scope no resuelto; `404` instrumento/serie no visible; `500` fallo interno sanitizado |
| Resultado | lectura sin mutación, ordenada por nombre ascendente e ID como desempate estable |

## UC-02 — Listar ciclos con visibilidad de instrumento

Actor y precondiciones: cliente JWT, `idInstrumento > 0`. `GET /api/instrumentos-archivisticos/{idInstrumento:int}/ciclos` ejecuta `InstrumentosArchivisticosController.ListCycles` y `IInstrumentoArchivisticoCicloService.ListCyclesAsync`. El servicio resuelve scope y valida el instrumento antes de obtener su tipo y consultar ciclos. Un instrumento ausente/fuera de alcance produce `404`; scope no resuelto, `403`; otros fallos, `500`.

## UC-03 — Calcular retención con visibilidad de instrumento

Actor y precondiciones: cliente JWT; instrumento/serie positivos; `fechaBase` ISO válida; `idSubSerie` opcional positivo. `GET /api/instrumentos-archivisticos/{idInstrumento:int}/retencion` ejecuta `GetRetention` y `IInstrumentoArchivisticoRetencionService.CalculateAsync`. Antes de leer configuración de serie/subserie, valida visibilidad del instrumento. Puede responder `400`, `403`, `404`, `422` o `500` según catálogo de errores; no persiste datos.

## UC-04 — Recuperar selección vigente al editar expediente

Actor y precondiciones: usuario JWT con acceso al expediente. `GET /api/gestion-expedientes/{idExpediente:int}/edit-model` ejecuta `GetEditModel`, `IExpedienteEditModelService.GetAsync` e `IExpedienteWriteRepository.GetForEditAsync`. El repositorio lee `TIPO_UNIDAD_ID_TIPO` como `IdUnidadConservacion`; además busca hasta dos responsables activos por la identificación almacenada. Solo una ID positiva distinta produce `idResponsable`; cero o varias producen `null`. El servicio adjunta catálogos, capacidades y `rowVersion`.

## UC-05 — Obtener tipos de unidad de conservación

Actor y precondiciones: cliente JWT y alias del tenant. Está implementado por tres accesos equivalentes al mismo catálogo: `data.unidadesConservacion` de create-model, `data.unidadesConservacion` de edit-model y `GET /api/archivo/unidades-conservacion`. Las opciones contienen `idTipoUnidadConservacion`, `nombre`, `descripcion` y `activoParaExpediente`. El selector de edición empareja `data.expediente.idUnidadConservacion` con el primer campo.

## Fuera de alcance y no verificado

No se verificó una UI frontend ni su estado local; no existe código frontend en los repositorios revisados. Tampoco se verificaron datos de una base real ni el E2E live por falta de credenciales/conexión. No se crean tablas, migraciones ni funcionalidades de unidades físicas.
