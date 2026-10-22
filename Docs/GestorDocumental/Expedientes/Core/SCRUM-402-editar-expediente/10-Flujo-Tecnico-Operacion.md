# Flujo tecnico de operacion

Este diagrama muestra el recorrido completo de la operacion de edicion de expediente desde cliente hasta respuesta, incluyendo las decisiones principales de validacion, negocio, persistencia y error.

```text
┌──────────────────────────────────────────────┐
│ CLIENTE / FRONTEND                           │
│ - Carga formulario de edicion                │
│ - Conserva idExpediente y rowVersion         │
└───────────────────────┬──────────────────────┘
                        │
                        │ GET /api/gestion-expedientes/{id}/edit-model
                        ▼
┌──────────────────────────────────────────────┐
│ CONTROLLER                                   │
│ GestionExpedientesCreateModelController      │
│ Accion: GetEditModel(idExpediente)           │
│ - [ApiController]                            │
│ - [Authorize]                                │
│ - Resuelve alias desde claim defaulalias     │
│ - Usa HttpContext.TraceIdentifier            │
└───────────────────────┬──────────────────────┘
                        │
                        │ llama
                        ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ ExpedienteEditModelService.GetAsync          │
│ - Valida idExpediente > 0                    │
│ - Carga expediente                           │
│ - Evalua permiso                             │
│ - Evalua auto-registro                       │
│ - Evalua estado editable                     │
│ - Evalua propiedad/responsable               │
│ - Carga instrumentos visibles                │
│ - Agrupa por tipo y carga ciclos una vez/tipo│
│ - Compone contexto (instrumento, ciclo)       │
│ - Valida la pareja persistida                 │
│ - Carga los demás catalogos necesarios       │
└───────────────────────┬──────────────────────┘
                        │
                        │ consulta
                        ▼
┌──────────────────────────────────────────────┐
│ REPOSITORY                                   │
│ ExpedienteWriteRepository.GetForEditAsync    │
│ - Lee expediente_archivo                     │
│ - Retorna ExpedienteEditRecord               │
│ - No escribe                                 │
└───────────────────────┬──────────────────────┘
                        │
                        ▼
┌──────────────────────────────────────────────┐
│ DECISION: ¿Expediente existe?                │
└───────────────┬──────────────────────┬───────┘
                │ Si                   │ No
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Continua evaluacion          │   │ AppResponses error            │
│ de capabilities              │   │ Code: EXPEDIENTE_EDIT_NOT_FOUND│
└───────────────┬──────────────┘   └──────────────┬───────────────┘
                │                                 │
                ▼                                 ▼
┌──────────────────────────────────────────────┐
│ SERVICE arma ExpedienteEditModelDto           │
│ - expediente                                  │
│ - capabilities                                │
│ - camposSoloLectura                           │
│ - razonesBloqueo                              │
│ - catalogos                                   │
│ - rowVersion                                  │
└───────────────────────┬──────────────────────┘
                        │
                        ▼
┌──────────────────────────────────────────────┐
│ CONTROLLER                                   │
│ - Mapea status HTTP                          │
│ - Retorna AppResponses<ExpedienteEditModelDto>│
└───────────────────────┬──────────────────────┘
                        │
                        ▼
┌──────────────────────────────────────────────┐
│ CLIENTE                                      │
│ - Renderiza formulario                       │
│ - Bloquea campos segun capabilities          │
│ - Envia PUT si PuedeEditar = true            │
└───────────────────────┬──────────────────────┘
                        │
                        │ PUT /api/gestion-expedientes/{id}
                        ▼
┌──────────────────────────────────────────────┐
│ CONTROLLER                                   │
│ Accion: Update(idExpediente, request)         │
│ - Recibe EditarExpedienteRequestDto           │
│ - No acepta idExpediente ni codigoUnico body │
│ - Usa id de ruta como autoridad              │
│ - Captura IP y requestId                     │
└───────────────────────┬──────────────────────┘
                        │
                        │ llama
                        ▼
┌──────────────────────────────────────────────┐
│ SERVICE / USE CASE                           │
│ EditarExpedienteUseCase.ExecuteAsync          │
│ Stage: authorize                             │
│ - Valida permiso GA_EDITA_EXPEDIENTES         │
│ - Permite override con GA_MANAGER_GESTION     │
│ - Resuelve usuario, alias, login, empresa     │
└───────────────────────┬──────────────────────┘
                        │
                        ▼
┌──────────────────────────────────────────────┐
│ DECISION: ¿Tiene permiso?                    │
└───────────────┬──────────────────────┬───────┘
                │ Si                   │ No
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Continua                     │   │ 403 AppResponses              │
│                              │   │ EXPEDIENTE_EDIT_FORBIDDEN     │
└───────────────┬──────────────┘   └──────────────────────────────┘
                ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ Stage: validate                              │
│ ExpedienteUpdateValidator                    │
│ - nombre requerido                           │
│ - ids positivos                              │
│ - fechas validas                             │
│ - folios >= 0                                │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ Stage: load                                  │
│ - Carga expediente actual desde repository   │
│ - Exige y valida rowVersion opaco             │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ DECISION: ¿rowVersion vigente?               │
└───────────────┬──────────────────────┬───────┘
                │ Si                   │ No
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Continua                     │   │ 409 AppResponses              │
│                              │   │ EXPEDIENTE_EDIT_CONCURRENCY   │
└───────────────┬──────────────┘   └──────────────────────────────┘
                ▼
┌──────────────────────────────────────────────┐
│ DECISIONES DE NEGOCIO LEGACY                 │
│ - ¿Auto-registro bloquea?                    │
│ - ¿Estado editable?                          │
│ - ¿Propietario valido?                       │
└───────────────┬──────────────────────┬───────┘
                │ Todo OK              │ Alguna falla
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Continua                     │   │ 409 AppResponses              │
│                              │   │ AUTOREG / STATE / OWNER       │
└───────────────┬──────────────┘   └──────────────────────────────┘
                ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ Stage: scope                                 │
│ - Valida organigrama y area contra alcance   │
│ - Usa InstrumentoArchivisticoScopePolicy     │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ Stage: retention                             │
│ ExpedienteRetencionService                   │
│ - Valida instrumento activo                  │
│ - Valida serie/subserie                      │
│ - Recalcula fecha_ret_gestion                │
│ - Recalcula fecha_ret_central                │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ DECISION: ¿Retencion valida?                 │
└───────────────┬──────────────────────┬───────┘
                │ Si                   │ No
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Continua                     │   │ 422 AppResponses              │
│                              │   │ RETENTION / CLASSIFICATION    │
└───────────────┬──────────────┘   └──────────────────────────────┘
                ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ Stage: lookup                                │
│ Repository.ResolveLookupAsync                │
│ - Valida tipo expediente                     │
│ - Valida tipo unidad documental              │
│ - Valida instrumento                         │
│ - Valida ciclo, fondo, organigrama, area     │
│ - Valida serie/subserie                      │
│ - Valida responsable                         │
│ - Valida unidad conservacion                 │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ DECISION: ¿Referencias compatibles?          │
└───────────────┬──────────────────────┬───────┘
                │ Si                   │ No
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Construye                    │   │ 422 AppResponses              │
│ ExpedienteEditCommand         │   │ EXPEDIENTE_EDIT_REFERENCE_INVALID│
└───────────────┬──────────────┘   └──────────────────────────────┘
                ▼
┌──────────────────────────────────────────────┐
│ REPOSITORY                                   │
│ ExpedienteWriteRepository.UpdateAsync         │
│ - Abre conexion                              │
│ - Inicia transaccion                         │
│ - UPDATE expediente_archivo                  │
│ - INSERT ra_log_expediente                   │
│ - Commit                                    │
└───────────────┬──────────────────────┬───────┘
                │ OK                   │ Error
                ▼                      ▼
┌──────────────────────────────┐   ┌──────────────────────────────┐
│ Retorna                      │   │ Rollback                      │
│ ExpedienteEditResult          │   │ Lanza error controlado        │
└───────────────┬──────────────┘   └──────────────┬───────────────┘
                │                                 │
                ▼                                 ▼
┌──────────────────────────────────────────────┐
│ SERVICE                                      │
│ - Registra log de observabilidad             │
│ - requestId                                  │
│ - usuarioId                                  │
│ - stage                                      │
│ - durationMs                                 │
│ - errorCode                                  │
│ - metaStatus                                 │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ SERVICE arma respuesta                       │
│ AppResponses<EditarExpedienteResponseDto>     │
│ - success                                    │
│ - message / code                             │
│ - data                                       │
│ - errors[].Code                              │
│ - errors[].UserMessage                       │
│ - meta.RequestId                             │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ CONTROLLER                                   │
│ - ResolveStatus(result)                      │
│ - 200 / 400 / 403 / 404 / 409 / 422 / 500    │
│ - Retorna AppResponses<T>                    │
└───────────────────────┬──────────────────────┘
                        ▼
┌──────────────────────────────────────────────┐
│ CLIENTE / FRONTEND                           │
│ - Si success=true: muestra actualizado        │
│ - Si error: muestra errors[0].UserMessage     │
│ - Conserva meta.RequestId para soporte        │
└──────────────────────────────────────────────┘
```

SCRUM-423: si `idResponsable` es `null`, el flujo conserva nombre e identificación persistidos. Si es positivo, resuelve una única identidad activa o retorna 422. Tras UPDATE + log, el commit se confirma y la respuesta se construye con `CodigoUnico` ya conocido; no existe una lectura imprescindible posterior al commit.


## Actualización SCRUM-429

La lectura completa del GET, las fuentes/null del DTO y el diagnóstico aditivo se documentan separadamente en [SCRUM-429](../SCRUM-429-expediente-actualizar-detalle/05-Contratos-Api.md). El tipo lee la FK RA y la versión lee fecha_registro (null si ausente). El algoritmo reside en Repository/ExpedienteRowVersionTokenCodec; Services conserva la fachada ExpedienteRowVersionCodec. Detalle y edit-model reutilizan DISTINCT de organigramas positivos y solo aceptan un ID distinto. No cambian las políticas de edición/escritura. Esta nota no sustituye las evidencias históricas de este documento.
