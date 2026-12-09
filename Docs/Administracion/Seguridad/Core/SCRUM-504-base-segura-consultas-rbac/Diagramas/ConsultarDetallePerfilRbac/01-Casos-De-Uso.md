# R02 — Casos de uso

Objetivo: Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar ficha de un perfil [concept]"])
  concept_caso_1(["Identificar perfil por codigo [concept]"])
  concept_caso_2(["Consultar perfil activo o inactivo [concept]"])
  concept_caso_3(["Distinguir perfil inexistente [concept]"])
  concept_autorizar(["Acreditar contexto y autoridad vigente [concept]"])
  concept_error(["Recibir error y correlacion seguros [concept]"])
  external_operador --> concept_principal
  concept_principal -->|include| concept_autorizar
  concept_principal -->|include| concept_caso_1
  concept_principal -->|include| concept_caso_2
  concept_principal -->|include| concept_caso_3
  concept_error -.->|extend ante fallo| concept_principal
```

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}`, acreditar contexto/capacidad y recibir `RbacPerfilDto` con la correlacion de la consulta. Comprueba existencia después de autorizar. data es un objeto, no un arreglo. Un perfil ausente produce 404.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R02](../../Apis/R02-Consultar-Detalle-Perfil.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
