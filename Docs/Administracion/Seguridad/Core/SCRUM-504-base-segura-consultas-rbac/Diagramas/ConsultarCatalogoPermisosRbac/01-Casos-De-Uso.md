# R03 — Casos de uso

Objetivo: Explorar el catálogo existente de permisos por módulo, estado y texto, sin crear códigos nuevos.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar catalogo de permisos [concept]"])
  concept_caso_1(["Filtrar por modulo y estado [concept]"])
  concept_caso_2(["Buscar codigo o nombre del permiso [concept]"])
  concept_caso_3(["Paginar el catalogo existente [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/permisos`, acreditar contexto/capacidad y recibir `RbacPermisoDto[]` con la correlacion de la consulta. Devuelve el catálogo existente. Esta ruta no aplica el filtro obligatorio ADM_ de R07 ni acredita delegabilidad de cada código.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarCatalogoPermisosRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R03](../../Apis/R03-Consultar-Catalogo-Permisos.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
