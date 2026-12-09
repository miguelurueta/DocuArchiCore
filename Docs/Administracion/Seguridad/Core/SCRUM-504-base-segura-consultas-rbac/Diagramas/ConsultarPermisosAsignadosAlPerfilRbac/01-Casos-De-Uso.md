# R04 — Casos de uso

Objetivo: Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar permisos de un perfil [concept]"])
  concept_caso_1(["Consultar vinculos permiso-perfil [concept]"])
  concept_caso_2(["Distinguir perfil, permiso y relacion [concept]"])
  concept_caso_3(["Filtrar estado de permiso y vinculo [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos`, acreditar contexto/capacidad y recibir `RbacPerfilPermisoDto[]` con la correlacion de la consulta. No confundir una relación existente con un permiso efectivo del usuario. No asigna ni revoca vínculos.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarPermisosAsignadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R04](../../Apis/R04-Consultar-Permisos-Perfil.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
