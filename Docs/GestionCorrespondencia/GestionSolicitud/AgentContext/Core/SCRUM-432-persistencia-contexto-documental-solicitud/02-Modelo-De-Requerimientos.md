# Requerimientos y casos

No hay endpoint nuevo. Autorizacion y resolucion RA/WF quedan en SCRUM-431 y en el indexador dependiente.

## UC-01

**actors**: Indexador autorizado dependiente.

**preconditions**: Scope, contexto y referencias acreditados fuera del repositorio; esquema aplicado por usuario.

**mainFlow**: Validar, bloquear contexto, comprobar revision/evento, proyectar asociaciones y referencias, auditar, calcular cobertura, avanzar checkpoint y confirmar.

**alternatives**: Evento identico devuelve actual sin escritura; inventario parcial conserva omitidos; completo desvincula.

**errors**: Referencia invalida, revision/evento en conflicto, motor fallido, cancelacion; rollback completo.

**results**: Proyeccion confirmada sin texto ni cambios en tablas fuente.

- `GuardarProyeccionAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, proyeccion: MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoProyeccion, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoFila>`

## UC-02

**actors**: Lector interno dependiente con autorizacion propia.

**preconditions**: Scope y contexto canonico acreditados; no usar la existencia de proyeccion como permiso.

**mainFlow**: Leer contexto bloqueado, comparar identidad, filtrar Linked y consultar referencias ready/partial.

**alternatives**: Contexto inexistente retorna null; otros estados sin referencias activas.

**errors**: Colision, referencia inconsistente, exceso de limite o error de motor.

**results**: Filas internas y referencias, nunca texto ni respuesta HTTP.

- `ConsultarContextoAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudContextoPersistido?>`

## UC-03

**actors**: Coordinador de reconciliacion dependiente.

**preconditions**: Particion, proceso y tipo conocidos en un scope acreditado.

**mainFlow**: Consultar checkpoint aislado; al guardar lote, comparar revision y cursor y avanzar atomicamente.

**alternatives**: Alta con revision esperada 0; consulta sin fila retorna null; auditoria por contexto.

**errors**: Revision de checkpoint distinta o cursor menor revierte tambien documentos/eventos.

**results**: Cursor independiente por particion y auditoria conservada.

- `ConsultarCheckpointAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, particion: string, proceso: string, tipo: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudCheckpointFila?>`
- `ConsultarEventosAsync(ambito: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, identidadResuelta: string, cancelacion: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Models.Models.GestionCorrespondencia.GestionSolicitud.AgentContext.SolicitudEventoFila>>`
