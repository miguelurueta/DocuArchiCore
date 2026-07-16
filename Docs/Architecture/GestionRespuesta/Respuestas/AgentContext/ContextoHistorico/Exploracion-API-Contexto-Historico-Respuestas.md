# Exploracion: API de contexto historico de respuestas para agentes

Estado: exploracion viva, no implementacion.

## Objetivo

Explorar una API que consolide el contexto historico de la gestion de respuestas para que un agente de IA pueda usarla mediante tool calling y tomar decisiones frente a una solicitud.

La fuente principal identificada es:

- Tabla: `ra_respuesta_radicado`
- Campo agrupador clave: `TRAMITE_DOCUMENTO` / `TramiteDocumento`

La intencion no es solo listar respuestas, sino entregar un contexto operativo consumible por agente: historial, documentos principales, anexos, estados, fechas relevantes y senales utiles para decision.

## Hallazgos actuales

### Modelo disponible

Existe modelo actual:

- `MiApp.Models/Models/GestionCorrespondencia/Core/RaRespuestaRadicado.cs`

Campos relevantes identificados:

- `IdRespuestaRadicado`
- `Radicado`
- `IdTareaWf`
- `FechaRegistro`
- `FechaVence`
- `FechaRespueta`
- `RadicadoRespuesta`
- `MedioEnvio`
- `EmpresaEnvio`
- `GuiaEnvio`
- `FechaEnvio`
- `IdImagen`
- `Gabinete`
- `NotaRespuesta`
- `Destinatario`
- `DireccionDestinatario`
- `TramiteDocumento`
- `EstadoEnvio`
- `EstadoRespuesta`
- `EstadoAprobacion`
- `Asunto`
- `AreaResponsable`
- `CargoResponsable`
- `UsuarioResponsable`
- `IdImagenRespuesta`
- `GabineteRespuesta`
- `TipoRespuesta`
- `TipoRadicado`
- `IdTipoRadicado`

### APIs reutilizables

#### Estructura de respuesta por tarea

Endpoint existente:

```text
GET api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={id}
```

Archivos:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs`

Uso actual:

- Consulta `ra_respuesta_radicado` por `ID_TAREA_WF`.
- Si no encuentra por tarea, intenta resolver radicado desde workflow y sincronizar `ID_TAREA_WF`.
- Retorna `AppResponses<List<RaRespuestaRadicado>>`.

Valor para la nueva API:

- Puede reutilizarse como base cuando el agente trabaje desde una tarea workflow.
- Ya contiene logica de fallback/sincronizacion entre workflow y respuesta.

Limitacion:

- No cubre directamente busqueda por `TRAMITE_DOCUMENTO`.
- Devuelve entidad/modelo amplio, no un DTO optimizado para agente.

#### Documentos anexos de respuesta

Endpoint existente:

```text
GET api/GestionCorrespondencia/solicita-documentos-adjuntos-respuesta-radicado?idRespuestaRadicado={id}
```

Archivos:

- `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs`
- `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs`
- `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs`
- `MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs`

Uso actual:

- Consulta `ra_anexos_respuesta`.
- Filtra por `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`.
- Retorna anexos con:
  - `IdAnexoRespuesta`
  - `IdRespuestaRadicado`
  - `IdImagen`
  - `Gabinete`
  - `NombreArchivo`

Valor para la nueva API:

- Permite adjuntar documentos secundarios a cada respuesta historica.
- Ya respeta `Service -> Repository -> IDapperCrudEngine`.

#### Visualizacion de documento

Endpoint existente:

```text
POST api/gestor-documental/documentos/visualizacion/resolve
```

Archivos:

- `DocuArchi.Api/Controllers/GestorDocumental/Documentos/VisualizacionDocumentoController.cs`
- `MiApp.Services/Service/GestorDocumental/Documentos/VisualizacionDocumento/IVisualizacionDocumentoService.cs`
- DTOs en `MiApp.DTOs/DTOs/GestorDocumental/Documentos/VisualizacionDocumento/`

Uso actual:

- Recibe `NombreGabinete` e `IdDocumento`.
- Resuelve ruta fisica.
- Maneja TIF/TIFF y conversion temporal a PDF.
- Devuelve URL temporal de descarga/visualizacion.

Valor para la nueva API:

- Puede resolver URLs temporales para documento principal y anexos.
- Ayuda a ubicar el documento sin exponer path fisico.

Limitacion para tool calling:

- No conviene devolver bytes ni archivos completos al agente.
- Para decisiones automatizadas, hace falta metadata o texto extraido/resumido.

## Diseno arquitectonico posible

### API propuesta

Endpoint canonico recomendado:

```text
POST api/GestionCorrespondencia/respuestas/contexto-historico
```

La ruta `contexto-agente` queda descartada para evitar ambiguedad: este componente es proveedor de contexto historico, no el agente redactor. Se recomienda `POST` porque el request puede incluir filtros, limites y flags de consumo.

Parametros posibles:

```text
tramiteDocumento
idTareaWf?
radicado?
idRespuestaRadicado?
limite?
incluirDocumentos=true
incluirAnexos=true
incluirUrlsTemporales=false
incluirTexto=false
```

Regla inicial recomendada:

- `tramiteDocumento` debe ser el agrupador principal.
- `idTareaWf`, `radicado` o `idRespuestaRadicado` pueden acotar el contexto.
- `limite` debe existir para evitar respuestas gigantes para agentes.

### Flujo

```text
Controller
  |
  v
Service / UseCase de contexto de agente
  |
  +--> Repository: historial ra_respuesta_radicado por TramiteDocumento
  |
  +--> Service/Repository existente: anexos por IdRespuestaRadicado
  |
  +--> VisualizacionDocumentoService opcional: URL temporal por documento
  |
  v
ContextBuilder
  |
  v
AppResponses<RespuestaRadicadoAgentContextDto>
```

### DTO conceptual

```text
RespuestaRadicadoAgentContextDto
- TramiteDocumento
- Radicado
- IdTareaWf
- TotalRespuestas
- Respuestas[]
  - IdRespuestaRadicado
  - FechaRegistro
  - FechaVence
  - FechaRespuesta
  - RadicadoRespuesta
  - EstadoRespuesta
  - EstadoAprobacion
  - Asunto
  - NotaRespuesta
  - Destinatario
  - DireccionDestinatario
  - AreaResponsable
  - UsuarioResponsable
  - TipoRespuesta
  - TipoRadicado
  - DocumentoPrincipal
    - IdImagenRespuesta
    - GabineteRespuesta
    - UrlTemporal
  - Anexos[]
    - IdAnexoRespuesta
    - IdImagen
    - Gabinete
    - NombreArchivo
    - UrlTemporal
- ResumenOperativo
  - UltimaRespuesta
  - TieneDocumentoRespuesta
  - TieneAnexos
  - EstadosEncontrados[]
  - FechasClave[]
  - Observaciones[]
```

## Persistencia

### Fase 1: sin persistencia nueva

Recomendacion inicial:

- Consultar en vivo.
- Consolidar contexto bajo demanda.
- No guardar resumen ni respuesta de agente.
- Evitar crear tablas antes de validar consumo real.

Ventajas:

- Menos riesgo.
- Sin sincronizacion adicional.
- Mantiene fuente de verdad en tablas existentes.

Riesgos:

- Puede ser costoso si el historial crece mucho.
- Puede repetir trabajo para tool calls frecuentes.

### Fase 2: read model/cache

Si el consumo del agente se vuelve frecuente o se incorpora texto extraido/OCR, considerar tabla nueva:

```text
agent_respuesta_context_cache
```

Campos posibles:

```text
id
tramite_documento
id_tarea_wf
id_respuesta_radicado
context_json
context_hash
source_updated_at
created_at
expires_at
created_by
version
```

Uso:

- Cachear contexto consolidado.
- Invalidar por cambio en `ra_respuesta_radicado` o anexos.
- Guardar resumen deterministico o texto extraido.

No se recomienda guardar decisiones del agente en esta misma tabla. Las decisiones deberian tener bitacora separada.

## Tool calling

El endpoint debe ser apto para herramientas de agente:

- Respuesta acotada.
- Sin bytes de documentos.
- Sin paths fisicos.
- Sin secretos ni connection strings.
- Sin datos innecesarios.
- Con IDs estables para que el agente pueda pedir detalle si lo necesita.

Patron sugerido:

1. Tool A: obtener contexto historico consolidado.
2. Tool B: resolver visualizacion de documento puntual.
3. Tool C futura: extraer/resumir texto documental puntual.

No mezclar todo en una sola llamada pesada.

## Riesgos y preguntas abiertas

- Confirmar si `TRAMITE_DOCUMENTO` es suficientemente estable como agrupador unico.
- Definir si el agente trabajara por `tramiteDocumento`, por `idTareaWf`, por `radicado` o combinacion.
- Definir si se requiere texto de documentos o solo metadata.
- Definir permisos: el agente debe ver exactamente lo que el usuario autenticado puede ver.
- Definir limites de historial: cantidad maxima de respuestas y anexos por llamada.
- Definir si URLs temporales deben generarse por defecto o solo bajo demanda.
- Evaluar si `ra_respuesta_radicado` tiene fecha de actualizacion confiable para cache.
- Evaluar si se necesita auditoria de cada tool call.

## Recomendacion actual

Crear una API nueva de contexto consolidado, no duplicar endpoints existentes.

Primera version recomendada:

- Buscar historial en `ra_respuesta_radicado` por `TRAMITE_DOCUMENTO`.
- Permitir filtros por `idTareaWf`, `radicado`, `idRespuestaRadicado`.
- Reutilizar consulta de anexos por respuesta.
- Incluir documentos principales como metadata.
- No devolver bytes.
- No extraer texto todavia.
- No crear persistencia nueva inicialmente.

Segunda version:

- Incorporar extraccion textual/OCR si el agente necesita leer contenido.
- Agregar cache/read model si el costo o latencia lo justifican.
- Agregar auditoria especifica para decisiones del agente.
