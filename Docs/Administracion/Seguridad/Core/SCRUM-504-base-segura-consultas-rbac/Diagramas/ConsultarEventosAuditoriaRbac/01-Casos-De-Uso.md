# R16 — Casos de uso

Objetivo: Consultar trazabilidad de cambios RBAC nuevos e históricos con procedencia, actor, destinatario y correlación.

Actor: JWT de Gestion con `ADM_RBAC_AUDITORIA_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con auditoria RBAC [external]"]
  concept_principal(["Consultar auditoria RBAC [concept]"])
  concept_caso_1(["Filtrar procedencia, familia y fechas [concept]"])
  concept_caso_2(["Revisar actor, destino y cambio [concept]"])
  concept_caso_3(["Distinguir correlacion historica y actual [concept]"])
  concept_autorizar(["Acreditar contexto y autoridad vigente [concept]"])
  concept_error(["Recibir error y correlacion seguros [concept]"])
  concept_vacio(["Recibir listado sin coincidencias [concept]"])
  external_operador --> concept_principal
  concept_principal -->|include| concept_autorizar
  concept_principal -->|include| concept_caso_1
  concept_principal -->|include| concept_caso_2
  concept_principal -->|include| concept_caso_3
  concept_error -.->|extend ante fallo| concept_principal
  concept_vacio -.->|extend sin coincidencias| concept_principal
```

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/auditoria`, acreditar contexto/capacidad y recibir `RbacEventoDto[]` con la correlacion de la consulta. Usa (Origen, Id) como identidad. No devuelve motivo privado, clave de idempotencia, huella ni resultado_json. ActorId del filtro no sustituye al actor autenticado.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarEventosAuditoriaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R16](../../Apis/R16-Consultar-Auditoria.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
