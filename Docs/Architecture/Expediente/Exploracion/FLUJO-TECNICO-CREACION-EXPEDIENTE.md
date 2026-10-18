# Flujo técnico completo de creación de expediente

## Estado del documento

- Tipo: exploración arquitectónica.
- Alcance: recorrido Cliente → Controller → Service → Repository → Respuesta.
- Operación: preparación dinámica y creación de expediente.
- Representación: diagramas de texto, decisiones y dependencias.
- Fecha: 2026-10-15.
- Naturaleza: diagnóstico del comportamiento actual y señalamiento de ajustes recomendados; no representa implementación aprobada.

## Exploraciones relacionadas

- [`DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md`](./DIAGNOSTICO-EXPEDIENTE-CREATE-FAILED.md):
  rama de diagnóstico del HTTP 500 genérico en la etapa de creación, con
  puntos de captura por `Stage`, comprobaciones DB/XML y protocolo de
  reproducción.

## APIs del flujo principal

```text
1. GET  /api/gestion-expedientes/create-model
2. GET  /api/estructura-organica/areas?organigramaId={id}
3. GET  /api/instrumentos-archivisticos?soloActivos=true&organigramaId={idOrganigrama}&areaId={idArea}
4. GET  /api/instrumentos-archivisticos/{idInstrumento}/ciclos
5. GET  /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}
6. GET  /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries
7. POST /api/gestion-expedientes/campos/autocomplete
8. POST /api/gestion-expedientes
```

## Flujo completo de apertura

```text
┌──────────────────────────────────────────────────────────────┐
│ CLIENTE: abrir formulario de creación                        │
│ - Envía JWT/cookie                                           │
│ - Genera RequestId                                           │
└──────────────────────────────┬───────────────────────────────┘
                               │
                               ▼
┌──────────────────────────────────────────────────────────────┐
│ API 1                                                        │
│ GET /api/gestion-expedientes/create-model                    │
└──────────────────────────────┬───────────────────────────────┘
                               │
                               ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller                                                   │
│ GestionExpedientesCreateModelController.GetCreateModel()     │
│                                                              │
│ Extrae: alias del tenant, usuario autenticado y RequestId    │
└──────────────────────────────┬───────────────────────────────┘
                               │
                               ▼
                    ┌───────────────────────┐
                    │ ¿Usuario autenticado? │
                    └──────────┬────────────┘
                         NO    │     SÍ
                   ┌───────────┘     └───────────┐
                   ▼                             ▼
        ┌──────────────────┐       ┌───────────────────────────┐
        │ HTTP 401         │       │ ExpedienteCreateModel-    │
        │ Unauthorized     │       │ Service.GetAsync()        │
        └──────────────────┘       └─────────────┬─────────────┘
                                                │
                                                ▼
                              ┌────────────────────────────────┐
                              │ ¿Tiene GA_REGISTRA_EXPEDIENTES?│
                              └───────────────┬────────────────┘
                                      NO     │      SÍ
                              ┌──────────────┘      └───────────┐
                              ▼                                 ▼
                   ┌──────────────────┐            ┌──────────────────────┐
                   │ HTTP 403         │            │ Resolver alcance     │
                   │ CREATE_FORBIDDEN │            │ GLOBAL o restringido │
                   └──────────────────┘            └──────────┬───────────┘
                                                             │
                                                             ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ Service: consulta de catálogos                                           │
│                                                                          │
│ ExpedienteCatalogService                                                 │
│ ├── tipos de expediente                                                  │
│ ├── tipos de unidad documental                                           │
│ ├── unidades de conservación                                             │
│ ├── fondos                                                               │
│ ├── organigramas                                                         │
│ └── áreas iniciales, si existe organigrama inicial                       │
│                                                                          │
│ InstrumentoArchivisticoQueryService                                      │
│ └── instrumentos visibles según alcance                                  │
│                                                                          │
│ ExpedienteCycleContextService                                            │
│ └── ciclos compatibles por cada tipo de instrumento visible             │
└──────────────────────────────┬───────────────────────────────────────────┘
                               │
                               ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ Repositories y tablas                                                    │
│                                                                          │
│ ExpedienteTypeCatalogRepository                                          │
│ └── ra_tipo_expediente                                                   │
│                                                                          │
│ ArchivoCatalogRepository                                                 │
│ ├── tipos_unidad_documental                                              │
│ ├── tipo_unidad_conservacion                                             │
│ └── ra_de_fondo_documental                                               │
│                                                                          │
│ OrganizationalStructureCatalogRepository                                 │
│ ├── registro_organigrama                                                 │
│ └── areas_depart_radicacion                                              │
│                                                                          │
│ InstrumentoArchivisticoRepository                                        │
│ └── ra_registro_instrumento_archivistico                                 │
│                                                                          │
│ InstrumentoArchivisticoCicloRepository                                   │
│ └── ra_de_tipos_ciclos_archivo                                           │
│                                                                          │
│ ScopePolicy                                                              │
│ ├── remit_dest_interno                                                   │
│ ├── ra_area_departamento_permitida_usuario_gestion                       │
│ └── areas_depart_radicacion                                              │
└──────────────────────────────┬───────────────────────────────────────────┘
                               │
                               ▼
                    ┌────────────────────────┐
                    │ ¿Todas las consultas   │
                    │ fueron satisfactorias? │
                    └───────────┬────────────┘
                         NO     │      SÍ
              ┌────────────────┘      └────────────────┐
              ▼                                        ▼
┌────────────────────────────┐        ┌───────────────────────────────────┐
│ HTTP 500                   │        │ HTTP 200                         │
│ CREATE_MODEL_FAILED        │        │ AppResponses<CreateModelDto>     │
└────────────────────────────┘        │                                   │
                                      │ - capabilities                    │
                                      │ - tiposExpediente                 │
                                      │ - tiposUnidadDocumental           │
                                      │ - unidadesConservacion            │
                                      │ - fondos                          │
                                      │ - ciclos                          │
                                      │ - organigramas                    │
                                      │ - areasIniciales                  │
                                      │ - instrumentosIniciales           │
                                      │ - defaults                        │
                                      └─────────────────┬─────────────────┘
                                                        │
                                                        ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ CLIENTE: hidratar formulario                                             │
│                                                                          │
│ Durante la hidratación no ejecutar manejadores de limpieza.              │
│ Orden: organigrama → área → instrumento → ciclo → serie → subserie       │
└──────────────────────────────────────────────────────────────────────────┘
```

## Cambio de organigrama y carga de áreas

```text
┌──────────────────────────────────────────────┐
│ CLIENTE: usuario cambia organigrama          │
└──────────────────────┬───────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────────┐
│ Limpiar                                      │
│ - área                                       │
│ - instrumento                                │
│ - ciclo                                      │
│ - serie                                      │
│ - subserie                                   │
└──────────────────────┬───────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ API 2                                                        │
│ GET /api/estructura-organica/areas                           │
│     ?organigramaId={idOrganigrama}                           │
└──────────────────────┬───────────────────────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller: EstructuraOrganicaController.Areas()             │
└──────────────────────┬───────────────────────────────────────┘
                       │
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service: ExpedienteCatalogService.ListAreasAsync()           │
│ 1. Valida organigramaId > 0                                  │
│ 2. Resuelve alcance del usuario                              │
│ 3. Verifica acceso al organigrama                            │
└──────────────────────┬───────────────────────────────────────┘
                       │
                       ▼
             ┌──────────────────────────┐
             │ ¿Organigrama autorizado? │
             └────────────┬─────────────┘
                    NO    │     SÍ
          ┌───────────────┘     └───────────────┐
          ▼                                     ▼
┌────────────────────┐             ┌───────────────────────────┐
│ HTTP 403           │             │ OrganizationalStructure-  │
│ SCOPE_FORBIDDEN    │             │ CatalogRepository         │
└────────────────────┘             │                           │
                                   │ Tabla:                    │
                                   │ areas_depart_radicacion   │
                                   │                           │
                                   │ Filtros:                  │
                                   │ - organigrama             │
                                   │ - área activa             │
                                   │ - áreas autorizadas       │
                                   └──────────────┬────────────┘
                                                  │
                                                  ▼
                                   ┌───────────────────────────┐
                                   │ HTTP 200                  │
                                   │ Lista de áreas válidas    │
                                   └───────────────────────────┘
```

## Recarga de instrumentos

```text
┌──────────────────────────────────────────────────────────────┐
│ API 3                                                        │
│ GET /api/instrumentos-archivisticos?soloActivos=true         │
│     &organigramaId={idOrganigrama}&areaId={idArea}           │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller: InstrumentosArchivisticosController.List()       │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service: InstrumentoArchivisticoQueryService                 │
│          .ListForCreationAsync(organigramaId, areaId)        │
│ - valida alcance efectivo y contexto                         │
│ - exige instrumentos activos con series seleccionables       │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Repository: InstrumentoArchivisticoRepository                │
│             .ListForCreationAsync(organigramaId, areaId)     │
│ - filtra instrumento por organigrama + área                  │
│ - excluye instrumento sin serie pública seleccionable        │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ HTTP 200                                                     │
│ Instrumentos seleccionables para organigrama + área          │
│ El cliente no reconstruye ni amplía el alcance               │
└──────────────────────────────────────────────────────────────┘
```

Contrato implementado:

```text
GET /api/instrumentos-archivisticos
    ?soloActivos=true
    &organigramaId={idOrganigrama}
    &areaId={idArea}

organigramaId y areaId se envían juntos.
Omitir ambos conserva el listado global para otros consumidores,
pero ese modo no se usa para poblar el selector de creación.
```

## Cambio de instrumento

```text
┌──────────────────────────────────────────────┐
│ CLIENTE: usuario cambia instrumento          │
└──────────────────────┬───────────────────────┘
                       ▼
┌──────────────────────────────────────────────┐
│ Limpiar ciclo, serie y subserie              │
└──────────────────────┬───────────────────────┘
                       ├──────────────────────────────┐
                       ▼                              ▼
              ┌─────────────────┐           ┌─────────────────┐
              │ Cargar ciclos   │           │ Cargar series   │
              │ API 4           │           │ API 5           │
              └─────────────────┘           └─────────────────┘
```

### API 4: ciclos del instrumento

```text
┌──────────────────────────────────────────────────────────────┐
│ GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos  │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller: InstrumentosArchivisticosController.ListCycles() │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service: InstrumentoArchivisticoCicloService                 │
│ 1. Valida idInstrumento                                      │
│ 2. Consulta instrumento                                      │
│ 3. Obtiene idTipoInstrumento                                 │
│ 4. Verifica visibilidad                                      │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
               ┌──────────────────────┐
               │ ¿Instrumento existe  │
               │ y está autorizado?   │
               └──────────┬───────────┘
                     NO   │    SÍ
            ┌─────────────┘    └────────────────┐
            ▼                                   ▼
┌──────────────────────┐          ┌────────────────────────────┐
│ HTTP 404/403         │          │ CicloRepository            │
└──────────────────────┘          │ Tabla:                     │
                                  │ ra_de_tipos_ciclos_archivo │
                                  │ Filtro:                    │
                                  │ estado_ciclo_archivo =     │
                                  │ idTipoInstrumento          │
                                  └──────────────┬─────────────┘
                                                 ▼
                                  ┌────────────────────────────┐
                                  │ HTTP 200                   │
                                  │ Ciclos compatibles         │
                                  │ TRD → Archivo Gestión      │
                                  │ TVD → Archivo Central      │
                                  └────────────────────────────┘
```

### API 5: series del instrumento

```text
┌──────────────────────────────────────────────────────────────┐
│ GET /api/instrumentos-archivisticos/{idInstrumento}/series  │
│     ?areaId={idArea}                                         │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller: InstrumentosArchivisticosController.ListSeries() │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service: InstrumentoArchivisticoQueryService                 │
│          .ListSeriesAsync(idInstrumento, idArea)             │
│ 1. Valida instrumento y área                                 │
│ 2. Resuelve alcance                                          │
│ 3. Verifica organigrama, autorización y seleccionabilidad    │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Repository: InstrumentoArchivisticoRepository                │
│             .ListSeriesAsync(idInstrumento, idArea)          │
│ Tabla: series_documentales                                   │
│ Filtros obligatorios:                                        │
│ - serie.idInstrumento = idInstrumento                        │
│ - serie.idArea = idArea                                      │
│ - área autorizada y serie pública/seleccionable              │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ HTTP 200: solo series compatibles                           │
│ HTTP 403/404: área o contexto no permitido                  │
└──────────────────────────────────────────────────────────────┘
```

Contrato implementado:

```text
GET /api/instrumentos-archivisticos/{idInstrumento}/series
    ?areaId={idArea}

Controller, Service y Repository validan:

serie.idInstrumento = idInstrumento
serie.idArea        = areaId
area autorizada     = true
```

## Cambio de serie

```text
┌──────────────────────────────────────────────┐
│ CLIENTE: usuario cambia serie                │
└──────────────────────┬───────────────────────┘
                       ▼
┌──────────────────────────────────────────────┐
│ Limpiar subserie                             │
└──────────────────────┬───────────────────────┘
                       ▼
┌───────────────────────────────────────────────────────────────────────┐
│ API 6                                                                 │
│ GET /api/instrumentos-archivisticos/{idInstrumento}                  │
│     /series/{idSerie}/subseries                                       │
└──────────────────────┬────────────────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller: InstrumentosArchivisticosController              │
│             .ListSubSeries()                                 │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service: InstrumentoArchivisticoQueryService                 │
│          .ListSubSeriesAsync()                               │
│ 1. Valida idInstrumento                                      │
│ 2. Valida idSerie                                            │
│ 3. Verifica visibilidad del instrumento                      │
│ 4. Comprueba que la serie pertenece al instrumento           │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
              ┌────────────────────────┐
              │ ¿Serie válida para el  │
              │ instrumento y alcance? │
              └───────────┬────────────┘
                     NO   │    SÍ
            ┌─────────────┘    └────────────────┐
            ▼                                   ▼
┌──────────────────────┐          ┌────────────────────────────┐
│ HTTP 404             │          │ Repository                 │
│ SERIES_NOT_FOUND     │          │ ListSubSeriesAsync()       │
└──────────────────────┘          │ Tabla:                     │
                                  │ subseries_documentales     │
                                  │ Filtros:                   │
                                  │ - idInstrumento            │
                                  │ - idSerie                  │
                                  └──────────────┬─────────────┘
                                                 ▼
                                  ┌────────────────────────────┐
                                  │ HTTP 200                   │
                                  │ Lista de subseries         │
                                  └────────────────────────────┘
```

## Decisión por tipo de expediente

```text
┌──────────────────────────────────────────────┐
│ CLIENTE: selecciona tipo de expediente       │
└──────────────────────┬───────────────────────┘
                       ▼
             ┌─────────────────────────────┐
             │ ¿requiereUnidadConservacion?│
             └────────────┬────────────────┘
                    SÍ    │    NO
          ┌───────────────┘    └───────────────┐
          ▼                                    ▼
┌─────────────────────────┐        ┌──────────────────────────┐
│ Habilitar y exigir      │        │ Limpiar y deshabilitar   │
│ unidad de conservación  │        │ unidad de conservación   │
└─────────────────────────┘        └──────────────────────────┘
```

No necesita otra llamada: las unidades ya vienen en `create-model`.

## Creación definitiva

```text
┌──────────────────────────────────────────────────────────────┐
│ CLIENTE: enviar formulario                                   │
│ API 8: POST /api/gestion-expedientes                         │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Controller                                                   │
│ GestionExpedientesCreateModelController.Create()             │
│ Recibe CrearExpedienteRequestDto                             │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Service / Use Case                                           │
│ CrearExpedienteUseCase.ExecuteAsync()                        │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
              ┌─────────────────────────┐
              │ ¿Tiene permiso para     │
              │ registrar expedientes?  │
              └────────────┬────────────┘
                     NO    │    SÍ
          ┌────────────────┘    └────────────────┐
          ▼                                      ▼
┌────────────────────┐               ┌─────────────────────────┐
│ HTTP 403           │               │ Validar contrato        │
│ CREATE_FORBIDDEN   │               │ - IDs obligatorios      │
└────────────────────┘               │ - nombre                │
                                     │ - fechas                │
                                     │ - folios                │
                                     └────────────┬────────────┘
                                                  ▼
                                      ┌─────────────────────────┐
                                      │ ¿Contrato válido?       │
                                      └────────────┬────────────┘
                                             NO   │    SÍ
                                   ┌──────────────┘    └─────────────┐
                                   ▼                                 ▼
                         ┌────────────────────┐          ┌────────────────────┐
                         │ HTTP 400           │          │ Validar scope      │
                         │ REQUEST_INVALID    │          │ organigrama + área │
                         └────────────────────┘          └─────────┬──────────┘
                                                                  ▼
                                                        ┌────────────────────┐
                                                        │ ¿Autorizado?       │
                                                        └─────────┬──────────┘
                                                             NO   │   SÍ
                                                   ┌──────────────┘   └───────┐
                                                   ▼                          ▼
                                         ┌───────────────────┐   ┌──────────────────────┐
                                         │ HTTP 403          │   │ Consultar retención │
                                         │ SCOPE_FORBIDDEN   │   └──────────┬───────────┘
                                         └───────────────────┘              ▼
┌──────────────────────────────────────────────────────────────────────────┐
│ InstrumentoArchivisticoRetencionRepository                               │
│ 1. Obtiene instrumento                                                   │
│ 2. Obtiene retención de serie o subserie                                 │
│ 3. Calcula fecha de retención en gestión                                 │
│ 4. Calcula fecha de retención central                                    │
└──────────────────────────────┬───────────────────────────────────────────┘
                               ▼
                    ┌─────────────────────────┐
                    │ ¿Clasificación válida y │
                    │ retención configurada?  │
                    └────────────┬────────────┘
                           NO    │    SÍ
                 ┌───────────────┘    └────────────────┐
                 ▼                                     ▼
┌─────────────────────────────┐        ┌───────────────────────────────────┐
│ HTTP 404/422                │        │ ExpedienteWriteRepository         │
│ INSTRUMENT_NOT_FOUND        │        │ ResolveLookupAsync()              │
│ CLASSIFICATION_INVALID      │        └──────────────────┬────────────────┘
│ RETENTION_NOT_CONFIGURED    │                           ▼
└─────────────────────────────┘
```

## Validación relacional antes de insertar

```text
┌──────────────────────────────────────────────────────────────────────────┐
│ Repository.ResolveLookupAsync()                                          │
│                                                                          │
│ tipo de expediente activo                                                │
│ └── determina si exige unidad de conservación                           │
│                                                                          │
│ tipo de unidad documental existente                                      │
│                                                                          │
│ instrumento activo                                                       │
│ └── pertenece al organigrama                                             │
│                                                                          │
│ ciclo                                                                    │
│ └── corresponde al tipo del instrumento                                  │
│                                                                          │
│ área activa                                                              │
│ └── pertenece al organigrama                                             │
│                                                                          │
│ serie                                                                    │
│ ├── pertenece al instrumento                                             │
│ └── pertenece al área                                                    │
│                                                                          │
│ subserie, si existe                                                      │
│ └── pertenece a la serie                                                 │
│                                                                          │
│ fondo, si existe                                                         │
│ └── está activo                                                          │
│                                                                          │
│ responsable textual opcional                                             │
│ ├── nombre/identificación normalizados con Trim                          │
│ └── idResponsable no forma parte del contrato                            │
│                                                                          │
│ creador + empresa + ruta física                                          │
└──────────────────────────────┬───────────────────────────────────────────┘
                               ▼
                    ┌─────────────────────────┐
                    │ ¿Todas las referencias  │
                    │ son compatibles?        │
                    └────────────┬────────────┘
                           NO    │    SÍ
                ┌────────────────┘    └────────────────┐
                ▼                                     ▼
┌─────────────────────────────┐       ┌─────────────────────────────┐
│ HTTP 422                    │       │ Construir WriteCommand      │
│ REFERENCE_INVALID           │       └──────────────┬──────────────┘
└─────────────────────────────┘                      ▼
```

## Transacción de persistencia

```text
┌──────────────────────────────────────────────────────────────┐
│ ExpedienteWriteRepository.CreateAsync()                      │
│ BEGIN TRANSACTION - ReadCommitted                            │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ SELECT ra_consecutivo_expediente_archivo FOR UPDATE          │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
              ┌──────────────────────┐
              │ ¿Secuencia existe?   │
              └──────────┬───────────┘
                    NO   │    SÍ
          ┌──────────────┘    └────────────────┐
          ▼                                    ▼
┌──────────────────────┐          ┌────────────────────────────┐
│ ROLLBACK             │          │ Calcular                   │
│ CREATE_FAILED        │          │ - consecutivo              │
└──────────────────────┘          │ - código corto             │
                                  │ - código único             │
                                  └──────────────┬─────────────┘
                                                 ▼
┌──────────────────────────────────────────────────────────────┐
│ INSERT expediente_archivo                                   │
│ Guarda IDs y snapshots textuales de:                         │
│ - área                                                       │
│ - serie y subserie                                           │
│ - fondo                                                      │
│ - ciclo                                                      │
│ - unidad documental/conservación                             │
│ - responsable                                                │
│ - instrumento                                                │
│ - creador                                                    │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ UPDATE ra_consecutivo_expediente_archivo                     │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ INSERT ra_log_expediente                                     │
│ Operación: CREA EXPEDIENTE                                   │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
┌──────────────────────────────────────────────────────────────┐
│ Inicializar índice XML del expediente                        │
└──────────────────────┬───────────────────────────────────────┘
                       ▼
              ┌──────────────────────┐
              │ ¿Todo fue exitoso?   │
              └──────────┬───────────┘
                    NO   │    SÍ
          ┌──────────────┘    └────────────────┐
          ▼                                    ▼
┌──────────────────────────┐      ┌────────────────────────────┐
│ ROLLBACK                 │      │ COMMIT                     │
│ Compensar XML si aplica  │      └──────────────┬─────────────┘
│ HTTP 500                 │                     ▼
└──────────────────────────┘      ┌────────────────────────────┐
                                  │ HTTP 201 Created           │
                                  │ - idExpediente             │
                                  │ - codigoUnico              │
                                  │ - codigoCorto              │
                                  │ - consecutivo              │
                                  │ - aliasExpediente          │
                                  │ - fechas de retención      │
                                  └────────────────────────────┘
```

## Flujo resumido del cliente

```text
[ABRIR FORMULARIO]
        │
        ▼
GET create-model
        │
        ▼
[HIDRATAR DEFAULTS SIN DISPARAR LIMPIEZAS]
        │
        ▼
[ESCRIBIR CAMPO TEXTUAL]
        │ desde 2 caracteres
        ├── POST campos/autocomplete
        ├── ignorar respuesta obsoleta
        └── sugerencia opcional; texto libre permitido
        │
        ▼
¿Cambia organigrama?
        │ SÍ
        ├── limpiar área/instrumento/ciclo/serie/subserie
        ├── GET áreas
        ├── dejar área sin selección
        └── al seleccionar área: GET instrumentos con organigrama + área
        │
        ▼
¿Cambia instrumento?
        │ SÍ
        ├── limpiar ciclo/serie/subserie
        ├── GET ciclos ──────────────┐
        └── GET series ──────────────┤ pueden ejecutarse en paralelo
                                     │
        ▼                            │
¿Cambia serie?                       │
        │ SÍ                         │
        ├── limpiar subserie         │
        └── GET subseries            │
        │                            │
        ▼                            │
¿Tipo exige unidad?                  │
        ├── SÍ: unidad obligatoria   │
        └── NO: unidad = null        │
        │                            │
        ▼                            │
[VALIDAR COMBINACIÓN COMPLETA] ◄─────┘
        │
        ▼
POST /api/gestion-expedientes
        │
        ▼
Controller
        │
        ▼
CrearExpedienteUseCase
        │
        ├── autorización
        ├── contrato
        ├── alcance
        ├── retención
        └── referencias
        │
        ▼
ExpedienteWriteRepository
        │
        ├── consecutivo
        ├── expediente_archivo
        ├── ra_log_expediente
        └── índice XML
        │
        ▼
201 Created / error funcional
```

## APIs existentes que no deben duplicar el flujo normal

Estas rutas existen, pero `create-model` ya agrega sus datos:

```text
GET /api/estructura-organica/organigramas
GET /api/gestion-expedientes/tipos-expediente
GET /api/archivo/fondos
GET /api/archivo/ciclos
GET /api/archivo/unidades-conservacion
GET /api/archivo/tipos-unidad-documental
```

No deben llamarse nuevamente al abrir el formulario salvo que exista una necesidad explícita de refresco.

La ruta heredada de Radicación:

```text
POST /api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado
```

no pertenece al flujo de creación: busca expedientes completos y retorna identidad/código del expediente. Tampoco debe usarse una búsqueda relacional de usuarios, porque `idResponsable` fue eliminado y el responsable sigue siendo un snapshot textual opcional.

La única ayuda aprobada para los campos textuales genéricos es:

```text
API 7: POST /api/gestion-expedientes/campos/autocomplete
```

Admite únicamente `nombreExpediente`, `aliasExpediente`, `nombreResponsable` e `identificacionResponsable`; backend resuelve columnas mediante allowlist fija, aplica tenant y alcance de áreas, y empareja nombre/identificación desde la misma fila. No aplica a fechas, folios ni selectores jerárquicos.

## Lectura arquitectónica final

Las APIs 3 y 5 ya expresan sus dependencias completas: instrumentos recibe `organigramaId + areaId` y series recibe `idInstrumento + areaId`. El servidor filtra y autoriza; el cliente no filtra para compensar ni amplía resultados. `POST /api/gestion-expedientes` continúa siendo la última barrera de integridad y revalida la combinación completa.

El flujo de estado correcto es:

```text
Organigrama
 ├── Área
 │    └── Serie
 │         └── Subserie
 │
 └── Instrumento
      ├── Serie
      │    └── Subserie
      └── Tipo de instrumento
           └── Ciclo
```

La hidratación inicial debe aplicar un conjunto coherente sin activar invalidaciones. Los cambios interactivos posteriores sí deben limpiar todos los descendientes afectados antes de consultar y aplicar nuevas opciones.
