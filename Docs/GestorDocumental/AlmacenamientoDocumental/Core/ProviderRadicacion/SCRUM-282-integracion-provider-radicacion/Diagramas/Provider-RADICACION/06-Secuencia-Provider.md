# Secuencia Provider RADICACION

Este diagrama describe la secuencia interna del componente `RadicacionCabinetIndexProvider` desde que `CabinetIndexResolutionPoint` lo invoca hasta que retorna `StorageCabinetIndexResolution`.

```mermaid
sequenceDiagram
    autonumber
    participant RP as CabinetIndexResolutionPoint
    participant Provider as RadicacionCabinetIndexProvider
    participant Source as RadicacionCabinetIndexSourceService
    participant Legacy as IRadicacionLegacySourceRepository
    participant Strategy as IRadicacionExpedienteResolverStrategy
    participant ExpRepo as IRadicacionExpedienteValueRepository
    participant DocRepo as IRadicacionDocumentoOrigenIndexRepository
    participant Log as ILogger

    RP->>Provider: BuildAsync(CabinetIndexProviderExecutionContext)
    Provider->>Provider: ValidateContext(context)
    Provider->>Log: RADICACION provider start
    Provider->>Source: ResolveAsync(context, defaultDbAlias)
    Source->>Legacy: TryGetPlantillaGabineteIndexFieldsAsync(gabinete, radicado, db)
    Legacy-->>Source: LegacyIndexFields + fallback RADICADO/ENLASE
    Source->>Source: Crear RadicacionExpedienteStrategyContext

    loop Estrategias ordenadas por Priority
        Source->>Strategy: CanResolve(strategyContext)
        alt Estrategia no aplica
            Strategy-->>Source: false
        else Estrategia aplica
            Strategy-->>Source: true
            Source->>Strategy: ResolveAsync(strategyContext)
            alt ExplicitExpedienteStrategy
                Strategy->>ExpRepo: TryGetTrdHeredableAsync(idExpediente, gabinete, db)
                ExpRepo-->>Strategy: RadicacionTrdHerenciaResult
            else InternalRadicadoPlantillaStrategy
                Strategy->>Legacy: TryResolveExpedienteFromInternalRadicadoAsync(radicado, db)
                Legacy-->>Strategy: idExpediente?
                Strategy->>ExpRepo: TryGetTrdHeredableAsync(idExpediente, gabinete, db)
                ExpRepo-->>Strategy: RadicacionTrdHerenciaResult
            else ProviderSpecificExternalStrategy
                Strategy->>Legacy: TryResolveExpedienteFromProviderExternalAsync(...)
                Legacy-->>Strategy: idExpediente?
                Strategy->>ExpRepo: TryGetTrdHeredableAsync(idExpediente, gabinete, db)
                ExpRepo-->>Strategy: RadicacionTrdHerenciaResult
            else WorkflowRelationStrategy
                Strategy->>Legacy: TryResolveExpedienteFromWorkflowRelationAsync(idTarea, idRuta, db)
                Legacy-->>Strategy: idExpediente?
                Strategy->>ExpRepo: TryGetTrdHeredableAsync(idExpediente, gabinete, db)
                ExpRepo-->>Strategy: RadicacionTrdHerenciaResult
            else DocumentoOrigenGabineteStrategy
                Strategy->>Legacy: TryResolveDocumentoOrigenAsync(idRespuesta, idTarea, db)
                Legacy-->>Strategy: gabineteOrigen + idImagenOrigen?
                Strategy->>DocRepo: TryGetTrdHeredableAsync(gabineteOrigen, idImagenOrigen, db)
                DocRepo-->>Strategy: resultado documento origen
                Strategy->>ExpRepo: TryGetTrdHeredableAsync(idExpediente, gabinete, db)
                ExpRepo-->>Strategy: RadicacionTrdHerenciaResult
            end
            Strategy-->>Source: RadicacionTrdHerenciaResult?
            Source->>Log: RADICACION source resolved strategyName/sourceName
        end
    end

    alt Resultado Found
        Source->>Source: MergeSourceResults(resultado, legacyFields, warnings)
        Source-->>Provider: RadicacionTrdHerenciaResult Found
    else Solo campos legacy sin expediente
        Source->>Source: BuildLegacyIndexResult(legacyFields)
        Source-->>Provider: RadicacionTrdHerenciaResult Found/NotFound con campos legacy
    else Error tecnico o input invalido
        Source-->>Provider: RadicacionTrdHerenciaResult TechnicalError/InvalidInput/Ambiguous
    end

    Provider->>Provider: ValidateSourceResult(sourceResult)
    Provider->>Provider: AddTrdFields(fields, warnings, sourceResult, trd)
    Provider->>Provider: AddInheritedIndexFields(fields, sourceResult)
    Provider->>Provider: AddFrontendDocumentType(fields, trd)
    Provider->>Provider: ValidateGeneratedFields(fields)
    Provider->>Provider: BuildResolvedExpediente(sourceResult)
    Provider->>Log: RADICACION provider built
    Provider-->>RP: StorageCabinetIndexResolution
```

## Descripcion Literal Del Diagrama De Secuencia

1. `CabinetIndexResolutionPoint` invoca `RadicacionCabinetIndexProvider.BuildAsync` con un `CabinetIndexProviderExecutionContext` ya armado por el flujo Cabinet Index.
2. El provider valida el contexto minimo: `RequestId`, `DefaultDbAlias`, `NombreGabinete`, policy, `SourceModule=RADICACION` y datos TRD obligatorios.
3. El provider registra el inicio de la resolucion con `RADICACION provider start`.
4. El provider delega la busqueda documental a `RadicacionCabinetIndexSourceService.ResolveAsync`.
5. El source service intenta leer campos de plantilla legacy mediante `TryGetPlantillaGabineteIndexFieldsAsync`. Esta lectura tambien arma fallback para radicado y `ENLASE`.
6. El source service crea un `RadicacionExpedienteStrategyContext` con contexto comun, payload especializado, radicado, alias de base y lista acumulada de warnings.
7. El source service recorre las estrategias ordenadas por prioridad. Cada estrategia primero responde `CanResolve`.
8. Si una estrategia no aplica, el source service continua con la siguiente sin tocar repositorios innecesarios.
9. Si aplica `ExplicitExpedienteStrategy`, se usa `Expediente.IdExpediente` del contrato comun y se consulta `expediente_archivo` por medio de `IRadicacionExpedienteValueRepository`.
10. Si aplica `InternalRadicadoPlantillaStrategy`, se resuelve primero el expediente desde el radicado interno y despues se consulta la estructura heredable del expediente.
11. Si aplica `ProviderSpecificExternalStrategy`, se usan datos especializados del payload, como `ProveedorExterno`, `RadicadoExterno` o `MatriculaSII`, para ubicar el expediente externo y luego consultar sus valores heredables.
12. Si aplica `WorkflowRelationStrategy`, se usan `IdTareaWorkflow` e `IdRutaWorkflow` para resolver la relacion workflow-expediente.
13. Si aplica `DocumentoOrigenGabineteStrategy`, se intenta ubicar el documento origen desde respuesta/workflow o payload, se lee su indice y si contiene expediente se consulta `expediente_archivo`.
14. Cuando una estrategia retorna resultado, el source service registra la fuente con `RADICACION source resolved`, incluyendo `strategyName`, `sourceName` e `idExpediente` cuando exista.
15. Si el resultado es `Found`, el source service mezcla los campos del expediente con los campos de plantilla/radicado previamente resueltos.
16. Si ninguna estrategia encuentra expediente, pero hay campos legacy, el source service retorna un resultado basado en esos campos para que el provider pueda llenar radicado/ENLASE u otros campos disponibles.
17. Si aparece un error tecnico, input invalido o ambiguedad, el source service retorna ese estado al provider para que el provider lo convierta en error Cabinet Index.
18. El provider valida el `RadicacionTrdHerenciaResult`. Estados tecnicos o ambiguos detienen el flujo con `StorageValidationException`.
19. El provider agrega campos TRD heredables (`ID_AREA`, `ID_SERIE`, `ID_SUB_SERIE`, nombres) priorizando fuente RADICACION y usando seed como fallback cuando aplique.
20. El provider agrega campos heredados del indice legacy o expediente, omitiendo `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` porque esos son propiedad del frontend/TRD.
21. El provider agrega obligatoriamente `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` desde `Trd`.
22. El provider valida que se hayan generado campos y que el tipo documental frontend exista.
23. El provider construye `ResolvedExpediente` con `IdExpediente`, `IdTipoExpediente`, `IdTipoUnidadDocumental`, `IdClaseDocumento`, `NombreExpediente` y `ClaseDocumento` cuando la fuente lo permite.
24. El provider registra `RADICACION provider built` con conteo de campos, fuentes y warnings.
25. El provider retorna `StorageCabinetIndexResolution` al `CabinetIndexResolutionPoint`, que continuara con validacion, ownership merge y filtro contra metadata indexable del gabinete destino.
