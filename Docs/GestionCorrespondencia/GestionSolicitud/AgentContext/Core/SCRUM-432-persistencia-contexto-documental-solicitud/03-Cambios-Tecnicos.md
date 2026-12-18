# Cambios tecnicos

| Repo | Archivo | Responsabilidad |
|---|---|---|
| MiApp.Models | Models/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudContextoFilas.cs | Cinco proyecciones exactas de las 100 columnas SQL |
| MiApp.Models | Models/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudContextoProyeccion.cs | Instantanea, referencias, avance, resultado y validacion previa |
| MiApp.Repository | Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs | Interfaz y escritura/lectura del contexto |
| MiApp.Repository | Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextEventRepository.cs | Interfaz, auditoria y checkpoint transaccional |
| MiApp.Repository | Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/PersistenciaContextoSolicitud.cs | Sesion, lista fija de tablas, parametros, revisiones y diagnostico |
| MiApp.Repository | Repositorio/DataAccess/DapperCrudEngine.ContextoSolicitud.cs | Partial del motor existente para DELETE exacto con causa/token |

StorageProcessingCanonicalIdentity codifica ambito/contexto/documento. scope_key SQL deriva de toda ScopeKey, no la trunca. source_key y stable_source_id usan Document(identity). Identidad original se conserva en JSON controlado para contrastar colisiones. Contexto recibe identidad ya resuelta; radicado/id_tarea_wf/id_solicitud son referencias nullable de consulta, no clave principal ni nuevo contrato publico.

Write: bloqueo del contexto, evento compatible, revision esperada, asociaciones en orden de source_key, reemplazo de referencias y auditoria previa, cobertura, evento de lote, checkpoint y commit. Reintento compatible no escribe; revision o payload incompatible fallan. ActualizarFilaAsync exige exactamente una fila. Unicidades resuelven altas concurrentes; el llamador puede recibir duplicado/diagnostico del motor y debe reintentar leyendo el estado, sin sobrescribir a ciegas.

Scope se impone en contextos/eventos/checkpoints. Documentos/fragmentos se leen desde el contexto propietario bloqueado. ConsultarContextoAsync no concede autorizacion HTTP ni revalida ACL; el consumidor debe hacerlo. Referencias ready/partial deben compartir extractionRef, y la pagina desconocida sigue null. Inventario parcial conserva omitidos; completo los desvincula, borra referencias activas y conserva auditoria. Metadata indexada no implica ready.

ReadCommitted mantiene la secuencia mediante el bloqueo del contexto comun a lectores/escritores de este modulo. Los comandos parametrizados reutilizan DapperCrudEngine; ningun repositorio crea SQL ad hoc. UTC en aplicacion y normalizacion de lecturas; LONGTEXT para JSON sin funciones JSON/CHECK/SKIP LOCKED. Revision de contexto, documento y checkpoint no equivale a sourceVersion.

No hay nuevo registro de DI en API: no existe consumidor runtime de fase 03 en esta entrega. El consumidor registrara las interfaces desde la extension de su modulo. No se modifica Program.cs ni se crea un servicio intermedio ficticio. [Obligaciones de traspaso](Traspaso-Models-Repository.md).
