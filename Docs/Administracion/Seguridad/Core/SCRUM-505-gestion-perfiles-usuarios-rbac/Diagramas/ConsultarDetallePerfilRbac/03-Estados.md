# R02 — Estados del procesamiento HTTP

```mermaid
stateDiagram-v2
  state "Solicitud recibida [concept]" as concept_recibida
  state "Actor y ámbito autorizados [concept]" as concept_autorizada
  state "Intención o filtros válidos [concept]" as concept_validada
  state "Estado acreditado en unidad [concept]" as concept_leyendo
  state "Error controlado [concept]" as concept_rechazada
  state "Resultado aceptado [concept]" as concept_resultado
  [*] --> concept_recibida
  concept_recibida --> concept_autorizada: JWT y capacidad
  concept_recibida --> concept_rechazada: 401 o 403
  concept_autorizada --> concept_validada: Binding y validación
  concept_autorizada --> concept_rechazada: 400 o dependencia
  concept_validada --> concept_leyendo: Reautorizar en fuente
  concept_leyendo --> concept_rechazada: 403 404 409 o dependencia
  concept_leyendo --> concept_resultado: Snapshot y proyección confirmados
  concept_resultado --> [*]
  concept_rechazada --> [*]
```

OperacionImpacto=asignar|revocar|activar|desactivar; UsuarioImpactoId positivo solo para asignar/revocar. Sin esos parámetros mantiene la consulta previa. meta.Metadata.Impacto añade Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. Detalle/conteos/impacto proceden del mismo snapshot y se acreditan ambas capacidades antes de consultar recursos.

Los nodos describen el procesamiento, no clases ni borrado de entidades.  Un error de GET posterior no revierte un comando confirmado. Un replay conserva los estados originales, no el estado vigente del recurso.

`ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>`
