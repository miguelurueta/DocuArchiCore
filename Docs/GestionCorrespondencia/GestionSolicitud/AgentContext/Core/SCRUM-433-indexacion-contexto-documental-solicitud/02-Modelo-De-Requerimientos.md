Implementación vigente: [admisión y reconciliación](21-Admision-Y-Reconciliacion.md). Seguimiento durable integrado en los workers existentes; E2E real de recuperación automática aprobada para dos documentos. Regresión249, focal53 y aceptación MySQL controlada aprobadas; Office/multiarchivo, invalidaciones de negocio E2E y CI/reconstrucción siguen pendientes. Los documentos13/15/18/19/20 conservan resultados históricos de sus propios snapshots.

# Requerimientos y casos

| Caso | Comportamiento y evidencia disponible |
|---|---|
| UC-01 | Indexar RA con inventario completo autorizado; integración real sobre 19 documentos existentes. |
| UC-02 | Resolver WF con solo tarea derivando ruta/radicado del servidor; unidad ejecutada, E2E WF pendiente. |
| UC-03 | Resolver ID_RESPUESTA_RADICADO opcional; unidad y regresión HTTP existentes ejecutadas. No restringe RA/WF a esta tabla. |
| UC-04 | Reutilizar referencias comunes y preparar un único documento de forma durable; unidad, MySQL y E2E de indexador/OCR ejecutados. Estados pending→ready→ready y referencias/versiones coincidentes; Office no ejecutado en este recorrido. Sin laboratorio SQL nuevo. |
| UC-05 | Reintentar evento exacto sin nuevas escrituras y reconciliar con evento nuevo; dos ejecuciones reales y checkpoint comprobados. |
| UC-06 | Rechazar inventario incompleto/201, conflictos de observación, revocación y cancelación; unidad ejecutada. Invalidación completa por borrado/reemplazo/revocación y su automatización pendientes de aceptación integral. |

La referencia interna IdSolicitud de la proyección se informa con ID_RESPUESTA_RADICADO cuando existe esa fuente; permanece null en RA/WF sin referencia de respuesta. No se añade un campo idSolicitud al JSON público.

La identidad del contexto incluye origen, gabinete/radicado/tipo efectivos, ruta/tarea y actor DocuArchi. Para GESTION_RESPUESTA incluye la fila efectiva; una referencia adicional de respuesta no cambia la identidad RA/WF. La separación por actor evita que un inventario autorizado limitado a un usuario sobrescriba la cobertura de otro; la extracción común continúa compartida por documento.

## Detalle contrastable por caso

Estos casos describen la base actual; sus alternativas y límites no acreditan el scheduler ni invalidaciones pendientes.

### UC-01

Actores: Invocador interno autorizado.

Precondiciones: Principal actual y referencias RA acreditables; esquema de 432 aplicado.

Flujo: Autorizar, listar completo, consultar disponibilidad, revalidar y confirmar proyección.

Alternativas: Vacío autorizado produce empty; fallo/incompleto rechaza sin escribir.

Errores: SOL_CTX_*; SOLICITUD_INDEXACION_INVENTARIO_INCOMPLETO.

Resultados: Contexto y cursor confirmados o sin avance.

Participantes y firmas reales:

- `IndexarContextoSolicitudAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, eventoOrigen: string, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>` — `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`.

### UC-02

Actores: Invocador interno con tarea WF.

Precondiciones: Actor, alias WF y tarea representable.

Flujo: Resolver identidad/ruta, obtener radicado candidato, reutilizar resolutor de asignación/estado y listado.

Alternativas: Ruta aportada en conflicto rechaza.

Errores: FORBIDDEN, TAREA_NO_RESUELTA, RUTA_INVALIDA.

Resultados: No se modifica el contrato online de 431.

Participantes y firmas reales:

- `CompletarReferenciaTareaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto>` — `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`.
- `ConsultarRadicadoTareaAsync(idRuta: int, idTarea: int, aliasWorkflow: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<string>` — `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ReferenciaTareaIndexacionRepository.cs`.

### UC-03

Actores: Responsable de respuesta.

Precondiciones: Referencia opcional de respuesta o radicado inequívoco.

Flujo: Acreditar ID, radicado, responsable, área y empresa de respuesta; resolver el contexto desde RA/WF acreditados sin las cuatro columnas legacy.

Alternativas: RA/WF sin respuesta no consulta esa fuente.

Errores: NOT_FOUND, AMBIGUOUS, REFERENCE_CONFLICT, FORBIDDEN.

Resultados: IdSolicitud interno nullable mapea la fila acreditada.

Participantes y firmas reales:

- `ConsultarContextoSolicitudAsync(solicitud: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto?, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextResponseDto>>` — `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`.
- `ResolverRespuestaAutorizadaAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, usuarioId: int, alias: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>` — `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`.

### UC-04

Actores: Indexador y núcleo común.

Precondiciones: Documento autorizado y política vigente.

Flujo: Reutilizar resultado o demanda activa; admitir una demanda acotada cuando falta.

Alternativas: Política apagada excluye ausencia; no bloquea resultado previo.

Errores: OBSERVATION_CONFLICT; presupuestos o fallo de preparación.

Resultados: Sin texto duplicado, OCR propio ni cola por solicitud.

Participantes y firmas reales:

- `ConsultarDisponibilidadPersistidaAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, limiteFragmentos: int, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.DisponibilidadPersistidaDocumento>` — `MiApp.Services/Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/DisponibilidadPersistidaProcesamientoService.cs`.
- `SolicitarPreparacionDocumentoAsync(identidad: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIdentity, generacion: string, usuarioId: int, requestId: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfill?>` — `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/PreparacionDocumentoProcesamientoRepository.cs`.

### UC-05

Actores: Invocador de reintento/reconciliación.

Precondiciones: Evento estable retenido y principal revalidado.

Flujo: Lookup exacto de evento; nuevo evento revalida y confirma CAS/cursor.

Alternativas: Reintento confirmado devuelve actual sin escritura.

Errores: REVISION_CONFLICTO, CHECKPOINT_CONFLICTO, INVENTARIO_CAMBIO.

Resultados: No avanza cursor por rollback.

Participantes y firmas reales:

- `ConsultarEventoOrigenAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, eventoOrigen: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudEventoFila?>` — `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs`.
- `ConsultarCheckpointAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>` — `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs`.

### UC-06

Actores: Invocador y actor con permisos vigentes.

Precondiciones: Presupuestos, contexto y observaciones comprobables.

Flujo: Rechazar inválidos, aislar fallos individuales controlados y revalidar antes de commit.

Alternativas: Cancelación se propaga; invalidaciones completas aún pendientes.

Errores: Codes controlados del flujo textual.

Resultados: No certificar cierre con casos de aceptación pendientes.

Participantes y firmas reales:

- `ConsultarInventarioIndexacionAsync(entrada: MiApp.DTOs.DTOs.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudDocumentalContextRequestDto, actor: System.Security.Claims.ClaimsPrincipal, requestId: string, cancelacion: System.Threading.CancellationToken): System.Threading.Tasks.Task<MiApp.Services.Service.GestionCorrespondencia.GestionSolicitud.AgentContext.InventarioContextoSolicitud>` — `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/SolicitudDocumentalContextIndexingService.cs`.


Participante adicional de UC-03: ConsultarContextosRespuestaAsync(radicado: string?, idRespuestaRadicado: long?, alias: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudRespuestaContextoRow>> — MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextRepository.cs. SELECT restringido a las cuatro columnas válidas.
