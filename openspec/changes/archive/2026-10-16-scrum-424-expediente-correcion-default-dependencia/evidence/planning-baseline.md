# SCRUM-424 — Línea base contractual y de datos

## Avance de implementación 2026-10-16

- DTOs: contrato sin `idResponsable`, nueve defaults y autocomplete cerrado; 16/16 pruebas aprobadas.
- Repository: compilación aprobada y 3/3 pruebas focales de contratos SQL aprobadas.
- Services: compilación aprobada y 23/23 pruebas unitarias aprobadas.
- API: compilación aprobada y 11/11 pruebas aprobadas.
- Commits locales: DTOs `f8775d4` (sobre `15e8c2f`), Repository `d3b9a62`, Services `b643657` (sobre `19b428a`), API `99e64ab`.
- Gate MySQL/Testcontainers pendiente: Docker no está disponible en `npipe://./pipe/docker_engine`; por esta razón no se marcaron como completas las tareas cuya verificación exige MySQL/E2E.

Fecha de captura: 2026-10-16. Evidencia sanitizada: no contiene valores de negocio, credenciales ni PII.

## 1. Inventario de `idResponsable`

No se encontró un consumidor vigente que obligue compatibilidad. Las referencias encontradas forman parte del contrato backend moderno, su implementación, pruebas o documentación; el frontend canónico utilizará `nombreResponsable` e `identificacionResponsable` como textos opcionales.

| Repositorio/capa | Ruta o símbolo | Clasificación | Acción SCRUM-424 |
|---|---|---|---|
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs` | Defaults, comandos/modelos internos y `ResponsableGestionDto` | Eliminar `IdResponsable`; conservar/agregar textos nulables; retirar DTO del catálogo obsoleto |
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` | Contrato de detalle/lectura | Eliminar `IdResponsable`; conservar responsable textual |
| MiApp.Repository | `ExpedienteCreateCatalogRepositories.cs`: `IResponsableGestionRepository`, `ResponsableGestionRepository`, rows asociados | Catálogo relacional obsoleto | Eliminar interfaz, implementación y rows |
| MiApp.Repository | `ExpedienteWriteRepository.cs`: records de lookup/write y consulta a `remit_dest_interno` | Resolución y persistencia relacional | Eliminar lookup por ID; persistir textos normalizados o `NULL` |
| MiApp.Repository | `ExpedienteRepository.cs`: `ExpedienteDetailRow.IdResponsable` | Lectura del contrato obsoleto | Eliminar proyección y mapeo del ID |
| MiApp.Repository | `ExpedienteWriteRepositoryMySqlTests.cs` | Prueba de persistencia vigente | Reescribir aserciones para creador separado y responsable textual |
| MiApp.Services | `ExpedienteCreateModelService.cs`: `SearchResponsablesAsync`, dependencia y default | Catálogo/default obsoleto | Eliminar método, dependencia, mapeo y default |
| MiApp.Services | `CrearExpedienteUseCase.cs` | Validación/lookup del ID | Eliminar ID y normalizar textos opcionales |
| MiApp.Services | `EditarExpedienteUseCase.cs`, `EditarExpedienteErrors.cs` | Edición y errores asociados al ID | Eliminar semántica relacional; preservar snapshots textuales |
| MiApp.Services | `ExpedienteEditGapClosureTests.cs` | Pruebas del contrato anterior | Migrar a escenarios textuales/nulos |
| DocuArchi.Api | `Controllers/Usuarios/ResponsablesGestionController.cs` | Endpoint relacional obsoleto | Eliminar controller |
| DocuArchi.Api | `GestionExpedientesServiceCollectionExtensions.cs` | Registro DI obsoleto | Eliminar registro del repositorio de responsables |
| DocuArchi.Api | `Program.cs`: clasificación `api/usuarios/responsables/` | Clasificación de ruta obsoleta | Eliminar entrada al retirar el endpoint |
| DocuArchiCore | prompts, documentación SCRUM-394/400/401/402/412 y pruebas/E2E activas | Contrato, ejemplos y evidencia | Actualizar documentación propietaria y pruebas vigentes; conservar archivos OpenSpec archivados como historia |

Decisión: `ID_USUARIO_GESTION` sigue identificando al creador. `NOMBRE_RESPONSABLE_EXPEDIENTE` e `IDENFICACION_RESPONSABLE_EXPEDIENTE` son snapshots textuales opcionales. No se crea FK ni adaptador de compatibilidad.

## 2. Línea base de `expediente_archivo`

Consulta ejecutada contra MySQL real mediante el helper E2E existente y la conexión local configurada para el alias `DA`.

| Columna | Tipo | Nullable | Distintos no vacíos |
|---|---|---:|---:|
| `TEMA_EXPEDIENTE` | `longtext` | Sí | 24 |
| `ALEAS_EXPEDIENTE` | `varchar(120)` | Sí | 186 |
| `NOMBRE_RESPONSABLE_EXPEDIENTE` | `longtext` | Sí | 11 |
| `IDENFICACION_RESPONSABLE_EXPEDIENTE` | `varchar(120)` | Sí | 10 |
| `CODIGO_AREA_TRD` | `int(10) unsigned` | No | No aplica |

Volumen observado: 430 expedientes.

Índices relevantes:

| Índice | Columna | Conclusión |
|---|---|---|
| `expediente_area_ibfk_1` | `CODIGO_AREA_TRD` | Permite restringir primero por las áreas autorizadas |
| Ninguno | Los cuatro campos textuales | El prefijo se evalúa después del filtro de área; no se agrega DDL en SCRUM-424 |

`EXPLAIN` se ejecutó para nombre, alias, nombre de responsable e identificación con filtro de área, prefijo y `LIMIT 20`. Los cuatro planes usaron acceso `ref` por `expediente_area_ibfk_1` y reportaron `Using where; Using temporary`. Esto autoriza la implementación inicial sin cambio físico, pero exige el gate final p95 < 1000 ms, límite máximo 20 y ausencia de N+1. Si falla, la indexación se diseña en un cambio/ADR separado.

## 3. Inventario as-built de contexto y alcance

| Responsabilidad actual | Función as-built | Reutilización/corrección |
|---|---|---|
| Resolver permiso global o restringido | `InstrumentoArchivisticoScopePolicy.ResolveAsync` | Conservar decisión de permiso; devolver `AuthorizationScope` sin convertirlo en contexto inicial |
| Elegir organigrama activo | `InstrumentoArchivisticoRepository.GetActiveOrganigramaAsync` | Sustituir `Limit=1`/primer ID por resolución del organigrama del área principal o unicidad activa demostrada |
| Obtener área principal | Consulta de `remit_dest_interno.Areas_Dep_Radicacion_id_Areas_Dep` dentro de `GetAuthorizedAreaIdsAsync` | Extraer como dato propio de `InitialExpedienteContext`; no mezclarlo con permitidas |
| Obtener áreas explícitamente permitidas | Consulta a `ra_area_departamento_permitida_usuario_gestion` en `GetAuthorizedAreaIdsAsync` | Reutilizar como conjunto adicional, nunca como sustituto del área principal |
| Restringir por organigrama | Consulta a `areas_depart_radicacion.Registro_Organigrama_Id_Organigrama` | Añadir estado activo/público y usarla para intersectar principal+permitidas |
| Listar áreas visibles | `OrganizationalStructureCatalogRepository.ListActiveAreasAsync` | Reutilizar filtros activo/público y `AuthorizedAreaIds`; global pasa `null` únicamente después de fijar organigrama |
| Listar organigramas/áreas para formulario | `ExpedienteCatalogService.ListOrganigramasAsync` / `ListAreasAsync` | Consumir scope y contexto separados; conservar errores sanitizados |
| Construir create-model | `ExpedienteCreateModelService.GetAsync` | Eliminar `AuthorizedAreaIds.FirstOrDefault()` y componer defaults compatibles |
| Filtrar series por alcance | `InstrumentoArchivisticoRepository.ListSeriesAsync` / `GetSeriesAsync` | Extender la validación a instrumento+área exacta y conservar filtro parametrizado |
| Validar consultas de series/subseries | `InstrumentoArchivisticoQueryService` | Reutilizar el servicio, propagando área/contexto completo y 404 contextual |
| Resolver ciclos por tipo | `ExpedienteCycleContextService` e `InstrumentoArchivisticoCicloRepository` | Conservar resolución por `idTipoInstrumento`; elegir primer compatible solo bajo orden explícito |

Conclusión: existen piezas reutilizables, pero el scope actual mezcla autorización con selección inicial. La corrección requiere separar ambos modelos; no exige duplicar repositorios ni rutas.
