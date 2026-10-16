# Secuencia UML implementada

Convención: `CODE:` identifica una clase o interfaz compilada; `EXT:` identifica actores o infraestructura externa; `CONCEPT:` identifica decisiones y resultados conceptuales. El flujo detallado en cajas se conserva en `02-Secuencia.md`.

```mermaid
sequenceDiagram
  autonumber
  actor Cliente as EXT:Cliente HTTP
  participant Auth as EXT:Middleware Authorize
  participant C as CODE:GestionExpedientesCreateModelController
  participant S as CODE:IExpedienteCreateModelService
  participant U as CODE:ICurrentUserService
  participant P as CODE:IInstrumentoArchivisticoScopePolicy
  participant CS as CODE:IExpedienteCatalogService
  participant TR as CODE:IExpedienteTypeCatalogRepository
  participant AR as CODE:IArchivoCatalogRepository
  participant OR as CODE:IOrganizationalStructureCatalogRepository
  participant IS as CODE:IInstrumentoArchivisticoQueryService
  participant D as CODE:IDapperCrudEngine
  participant DB as EXT:MySQL del alias defaulalias

  Cliente->>Auth: GET /api/gestion-expedientes/create-model + Bearer JWT
  alt JWT ausente o rechazado
    Auth-->>Cliente: HTTP 401 Unauthorized
  else JWT aceptado
    Auth->>C: GetCreateModel() + ClaimsPrincipal + TraceIdentifier
    C->>C: Alias() lee claim defaulalias
    C->>S: GetAsync(string alias, string requestId)
    S->>U: HasPermission("gd.exp.registrar")
    alt Sin permiso
      U-->>S: false
      S-->>C: EXPEDIENTE_CREATE_FORBIDDEN
      C-->>Cliente: HTTP 403 Forbidden
    else Con permiso
      U-->>S: true
      S->>P: ResolveAsync(string alias)
      alt Alcance no resoluble
        P-->>S: UnauthorizedAccessException
        S-->>C: EXPEDIENTE_SCOPE_FORBIDDEN
        C-->>Cliente: HTTP 403 Forbidden
      else Alcance resuelto
        P-->>S: EsGlobal + IdOrganigrama + AuthorizedAreaIds + ScopeEfectivo

        rect rgb(240, 248, 255)
          Note over S,D: Tipos de expediente
          S->>CS: ListExpedienteTypesAsync(alias, requestId)
          CS->>TR: ListActiveAsync(defaultAlias)
          TR->>D: GetAllAsync<ExpedienteTypeRow>(QueryOptions)
          D->>DB: ra_tipo_expediente, ESTADO_TIPO=1, orden nombre
          DB-->>D: filas reales
          D-->>TR: QueryResult<ExpedienteTypeRow>
          TR-->>CS: IReadOnlyList<ExpedienteTypeRow>
          CS-->>S: AppResponses<IReadOnlyList<TipoExpedienteDto>>
        end

        rect rgb(245, 245, 245)
          Note over S,D: Catálogos de archivo ejecutados secuencialmente
          S->>CS: ListDocumentUnitTypesAsync(alias, requestId)
          CS->>AR: ListDocumentUnitTypesAsync(alias)
          AR->>D: GetAllAsync<DocumentUnitTypeRow>()
          D->>DB: tipos_unidad_documental, orden nombre
          DB-->>D: filas
          D-->>AR: resultado
          AR-->>CS: filas
          CS-->>S: AppResponses<List<TipoUnidadDocumentalDto>>

          S->>CS: ListConservationUnitTypesAsync(alias, requestId)
          CS->>AR: ListConservationUnitTypesAsync(alias)
          AR->>D: GetAllAsync<ConservationUnitTypeRow>()
          D->>DB: tipo_unidad_conservacion, ACTIVO_PARA_EXPEDIENTE=1
          DB-->>D: filas
          D-->>AR: resultado
          AR-->>CS: filas
          CS-->>S: AppResponses<List<UnidadConservacionDto>>

          S->>CS: ListFondosAsync(alias, requestId)
          CS->>AR: ListFondosAsync(alias)
          AR->>D: GetAllAsync<FondoRow>()
          D->>DB: ra_de_fondo_documental, estado_ciclo_archivo=1
          DB-->>D: filas
          D-->>AR: resultado
          AR-->>CS: filas
          CS-->>S: AppResponses<List<FondoDto>>

          S->>CS: ListCyclesAsync(alias, requestId)
          CS->>AR: ListCyclesAsync(alias)
          AR->>D: GetAllAsync<ArchiveCycleRow>()
          D->>DB: ra_de_tipos_ciclos_archivo, estado_ciclo_archivo=1
          DB-->>D: filas
          D-->>AR: resultado
          AR-->>CS: filas
          CS-->>S: AppResponses<List<CicloArchivoDto>>
        end

        S->>CS: ListOrganigramasAsync(alias, requestId)
        CS->>P: ResolveAsync(alias)
        P-->>CS: alcance
        CS->>OR: ListActiveOrganigramasAsync(alias)
        OR->>D: GetAllAsync<OrganigramaRow>()
        D->>DB: registro_organigrama, ESTADO_ORGANIGRAMA=1, orden ID
        DB-->>D: filas
        D-->>OR: resultado
        OR-->>CS: organigramas activos
        alt Manager / alcance global
          CS->>CS: conserva todos los organigramas activos
        else Usuario restringido
          CS->>CS: filtra Id == scope.IdOrganigrama
        end
        CS-->>S: AppResponses<List<OrganigramaDto>>

        alt scope.IdOrganigrama > 0
          S->>CS: ListAreasAsync(scope.IdOrganigrama.Value, alias, requestId)
          CS->>P: ResolveAsync(alias)
          P-->>CS: alcance
          alt No global y organigrama solicitado distinto
            CS-->>S: EXPEDIENTE_SCOPE_FORBIDDEN
          else Organigrama autorizado
            CS->>OR: ListActiveAreasAsync(organigramaId, EsGlobal ? null : AuthorizedAreaIds, alias)
            alt AuthorizedAreaIds es colección vacía
              OR-->>CS: [] sin consulta SQL
            else Global o con áreas autorizadas
              OR->>D: GetAllAsync<OrganizationalAreaRow>(QueryOptions)
              D->>DB: organigramaId + Estado_Area=1 + Estado_Publico_Area=1 + IN autorizado opcional
              DB-->>D: filas ordenadas por Nombre_Area
              D-->>OR: resultado
              OR-->>CS: áreas
            end
            CS-->>S: AppResponses<List<AreaOrganicaDto>>
          end
        else Sin organigrama efectivo
          S->>S: areas = Responses.Ok([])
        end

        S->>IS: ListAsync(true, alias, requestId)
        IS-->>S: AppResponses<IReadOnlyList<InstrumentoArchivisticoDto>> filtrado por alcance

        alt Algún resultado success=false
          S-->>C: EXPEDIENTE_CREATE_MODEL_FAILED
          C-->>Cliente: HTTP 500 Internal Server Error
        else Todos los resultados exitosos
          S->>U: HasPermission("GA_MANAGER_GESTION")
          U-->>S: puedeVerInstrumentosGlobales
          S->>U: HasPermission("GA_EDITA_EXPEDIENTES")
          U-->>S: puedeEditar
          S->>U: ResolveUsuarioIdOrThrow() para contexto/alcance
          U-->>S: usuario autenticado
          S->>S: construye ExpedienteCreateModelDto con nueve defaults compatibles y DateTime.UtcNow.Date
          Note right of S: No incluye responsables, series ni subseries
          S-->>C: AppResponses<ExpedienteCreateModelDto> success=true
          C-->>Cliente: HTTP 200 OK + data + meta.requestId
        end
      end
    end
  end
```

La tabla, columnas, filtros, tenant y áreas autorizadas se resuelven en backend. El cliente no envía esos valores. Una colección vacía con HTTP 200 es un resultado válido.

