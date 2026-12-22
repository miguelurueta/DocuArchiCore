Implementación vigente: [perfiles Office/OCR y resultados reales](26-Resultado-Perfiles-Office-Y-Regresion.md).604 pruebas aprobadas/0fallos/59guardas omitidas,LEG112 y E2E Office/OCR reales aprobadas. Pendientes del SCRUM: multiarchivo mixto, invalidaciones de negocio E2E, revisión visual integral y CI/reconstrucción inmutable. Los documentos previos conservan resultados históricos de sus snapshots.

# Contratos HTTP e internos

POST /api/GestionCorrespondencia/solicitudes/contexto-documental conserva el contrato de SCRUM-431: radicado, resolutionSource, tipo, idRutaWorkflow, idTareaWorkflow, workflowAccessMode, idRespuestaRadicado y limits. No recibe alias/base, identidad del actor, referencias SQL ni permiso de preparación. Su salida sigue siendo AppResponses<SolicitudDocumentalContextResponseDto> con metadata autorizada partial/empty y sin texto preparado integrado.

SCRUM-433 no crea una API. Contrato interno real:

    Task<SolicitudContextoFila> IndexarContextoSolicitudAsync(
        SolicitudDocumentalContextRequestDto entrada, ClaimsPrincipal actor,
        string eventoOrigen, string requestId, CancellationToken cancelacion = default)

Actor proviene del servidor, eventoOrigen es estable y opaco (máximo 120), requestId admite letras/números/dos puntos/guion/guion bajo (máximo 120). El resultado es una fila interna de contexto confirmada; no se publica como nuevo JSON HTTP.

Entradas/salidas reales: Evidencias/Integracion-MySql/20261219T003246Z/entrada.json y resultado.json; snapshots en la misma carpeta. La ejecución previa 20261219T001537Z muestra creación desde cero. No son ejemplos ni contratos frontend nuevos.

Errores internos principales: SOL_CTX_UNAUTHORIZED/FORBIDDEN/INVALID_REQUEST y códigos preservados de resolución/listado; SOLICITUD_INDEXACION_INVENTARIO_INCOMPLETO, INVENTARIO_CAMBIO, CORRELACION_INVALIDA; STORAGE_PROCESSING_OBSERVATION_CONFLICT; presupuestos y conflictos de persistencia de 432. Las excepciones internas no tienen HTTP propio. Cancelación se propaga.

La API existente conserva sus HTTP 400/401/403/404/409/500 según catálogo. ResultadoConsultaConInventario y ResultadoConsultaConCausa transportan datos solo dentro de Services; JsonIgnore excluye Inventario/Causa y la prueba de serialización verifica ese límite. No se usa required en la propiedad ignorada, por compatibilidad del serializador.


## Complemento tarea 9.13

PageNumber/pageNumber conserva la página física positiva publicada por el productor; no es la página de paginación HTTP. Puede ser null si no se acredita, especialmente en históricos o formatos sin paginación. El mapa interno Paginas no se serializa; ChunkAsync conserva firma y comportamiento previo sin mapa. Nuevos errores OCR_CHUNK_PAGE_MAP_INVALID/UNSUPPORTED son internos al procesamiento y no crean estados HTTP.


## Aclaración de campos de respuesta — tarea9.14

El DTO público no cambia. Para Workflow se deben suministrar referencias válidas del origen y el resolutor mantiene estado/asignación. Gestión de respuesta con solo idRespuestaRadicado resuelve por RA autorizada; no infiere WF desde la fila. Un par WF explícito incompleto se rechaza con SOL_CTX_REFERENCE_CONFLICT. Se conservan errores de denegación sin fallback para evitarlos.

## Compatibilidad de política Office

PUT /api/document-processing/storage/policy admite profileKey del catálogo Office existente. Conserva DTO, expectedRevision, capacidades administrativas y sobres. No agrega ProcessorType al JSON público. Servicio real/Production:200 perfil activo,400 STORAGE_PROCESSING_PROFILE_INVALID para perfil inactivo y500 STORAGE_PROCESSING_REQUEST_FAILED si falla la consulta.401/403 y conflictos conservan pruebas previas. Entradas/salidas reales en26, no ejemplos sustitutos de E2E. No se crea endpoint de indexación.
