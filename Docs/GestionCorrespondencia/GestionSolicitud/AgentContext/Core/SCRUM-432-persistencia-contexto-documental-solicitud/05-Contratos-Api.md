# Contratos e identificacion de errores

Esta fase no agrega endpoint, campo HTTP ni codigo HTTP. El contrato vigente permanece en [SCRUM-431 / Contratos](../SCRUM-431-base-contratos-contexto-documental/05-Contratos-Api.md), con POST /api/GestionCorrespondencia/solicitudes/contexto-documental e IdRespuestaRadicado opcional. id_solicitud de la tabla no se incorpora al request.

Las entradas internas reales estan en [entradas.json](Evidencias/E2E-Persistencia/20261218T204101Z/entradas.json), y las salidas en [salidas.json](Evidencias/E2E-Persistencia/20261218T204101Z/salidas.json). Se registran tambien los objetos completos y snapshots por paso. Estos JSON muestran la serializacion de comandos internos para evidencia; no constituyen nuevos DTOs HTTP.

| Error controlado | Origen real | Resultado |
|---|---|---|
| SOLICITUD_CONTEXTO_REFERENCIA_INVALIDA | SolicitudContextoReglas.ValidarReferencia | Rechaza alfabeto/rutas/controles antes de escribir |
| SOLICITUD_CONTEXTO_PROYECCION_INVALIDA | ValidarProyeccion | Revision, IDs o limites invalidos |
| SOLICITUD_CONTEXTO_DOCUMENTO_INVALIDO | ValidarProyeccion | Scope ajeno, documento duplicado o estado invalido |
| SOLICITUD_CONTEXTO_EXTRACCION_INVALIDA | ValidarProyeccion | Referencias sin version/extraccion o estado incompatible |
| SOLICITUD_CONTEXTO_FRAGMENTO_INVALIDO | ValidarProyeccion / ConsultarContextoAsync | Extraccion, ID/orden duplicado o pagina/tokens invalidos |
| SOLICITUD_CONTEXTO_CHECKPOINT_INVALIDO | ValidarProyeccion | Cursor/revision negativos |
| SOLICITUD_CONTEXTO_CONEXION_INVALIDA | EjecutarTransaccionAsync | Alias no disponible o proveedor distinto de mysql |
| SOLICITUD_CONTEXTO_IDENTIDAD_CONFLICTO | ValidarIdentidadOriginal | Digest coincidente con identidad original incompatible |
| SOLICITUD_CONTEXTO_EVENTO_CONFLICTO | GuardarLoteAsync | Mismo evento con otro payload |
| SOLICITUD_CONTEXTO_REVISION_CONFLICTO | GuardarLoteAsync / ActualizarFilaAsync | Revision obsoleta o actualizacion distinta de una fila |
| SOLICITUD_CONTEXTO_CHECKPOINT_CONFLICTO | AvanzarCheckpointAsync | Revision de particion distinta |
| SOLICITUD_CONTEXTO_CURSOR_RETROCESO | AvanzarCheckpointAsync | Cursor menor: rollback completo |
| SOLICITUD_CONTEXTO_LIMITE_EXCEDIDO | ConsultarFilasAsync / GuardarLoteAsync | Exceso detectado sin truncar en silencio |
| SOLICITUD_CONTEXTO_DUPLICADO | ValidarResultado | Unicidad del motor; causa privada preservada |
| SOLICITUD_CONTEXTO_BASE_DATOS_FALLO | ValidarResultado | Success=false del motor con causa disponible o ausente |
| SOLICITUD_CONTEXTO_MOTOR_REQUERIDO | Sesion | Faltan capacidades de escritura/borrado del motor |
| SOLICITUD_CONTEXTO_AMBITO_INVALIDO / TABLA_INVALIDA / REVISION_INVALIDA / FILTRO_INVALIDO | Helpers y motor exacto | Invariante interna violada; no se publica SQL ni valores |
| SOLICITUD_CONTEXTO_CANCELADO | EjecutarTransaccionAsync | OperationCanceledException con token y diagnostico privado; no se inventa HTTP 499 |

Required/Document/Hash compartidos pueden propagar STORAGE_PROCESSING_VALUE_INVALID o STORAGE_PROCESSING_IDENTITY_INVALID; errores inesperados, JSON persistido corrupto y fallos de conexion conservan su causa privada. No se promete que todo fallo del proveedor tenga un codigo de negocio especifico. Una futura frontera usara el catalogo/factory existente y ERR-01..08; esta entrega no publica Diagnostic ni ex.Message.
