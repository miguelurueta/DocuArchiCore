# Vista general SCRUM-505

Resumen basado en el recorrido de R08; las ocho rutas tienen sus cuatro vistas propias en carpetas por nombre de API.

# R08 — Estados del procesamiento HTTP

```mermaid
stateDiagram-v2
  state "Solicitud recibida [concept]" as concept_recibida
  state "Actor y ámbito autorizados [concept]" as concept_autorizada
  state "Intención o filtros válidos [concept]" as concept_validada
  state "Estado acreditado en unidad [concept]" as concept_leyendo
  state "Error controlado [concept]" as concept_rechazada
  state "Resultado aceptado [concept]" as concept_resultado
  state "Resultado histórico autorizado [concept]" as concept_replay
  state "Expectativas coincidentes [concept]" as concept_nueva
  state "Sin cambio de recurso [concept]" as concept_noop
  state "Cambio aplicado en transacción [concept]" as concept_cambio
  state "Evento y cambio confirmados [concept]" as concept_confirmado
  state "Confirmación incierta [concept]" as concept_incierto
  [*] --> concept_recibida
  concept_recibida --> concept_autorizada: JWT y capacidad
  concept_recibida --> concept_rechazada: 401 o 403
  concept_autorizada --> concept_validada: Binding y validación
  concept_autorizada --> concept_rechazada: 400 o dependencia
  concept_validada --> concept_leyendo: Reautorizar en fuente
  concept_leyendo --> concept_rechazada: 403 404 409 o dependencia
  concept_leyendo --> concept_replay: Clave y huella coinciden
  concept_replay --> concept_resultado: HTTP original sin nuevo evento
  concept_leyendo --> concept_nueva: Clave nueva y expectativas válidas
  concept_nueva --> concept_cambio: Procede transición
  concept_nueva --> concept_noop: Operación permite no-op y estado coincide
  concept_cambio --> concept_confirmado: Registrar evento y commit
  concept_noop --> concept_confirmado: Registrar evento sin tocar recurso
  concept_cambio --> concept_rechazada: Fallo previo al commit con rollback
  concept_confirmado --> concept_resultado: Proyectar resultado
  concept_cambio --> concept_incierto: Commit sin confirmación
  concept_noop --> concept_incierto: Commit sin confirmación
  concept_incierto --> concept_recibida: Reintentar misma clave y cuerpo
  concept_resultado --> [*]
  concept_rechazada --> [*]
```

Persona y perfil activos; autoconcesión y perfil reservado prohibidos. Revisar todo contenido delegable. Reactivar limpia revocado_por/en y registra asignado_por/en del actor/UTC actuales; un no-op no reescribe la fila.

Los nodos describen el procesamiento, no clases ni borrado de entidades.  Un error de GET posterior no revierte un comando confirmado. Un replay conserva los estados originales, no el estado vigente del recurso.

`AsignarPerfilAUsuarioGestionRbacAsync(perfilCodigo: string, usuarioId: uint, solicitud: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacCambioEstadoDto, clave: string?, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
