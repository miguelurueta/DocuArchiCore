# R17 — Casos de uso

Objetivo: Consultar el catálogo completo en el contexto de un perfil, incluyendo permisos nunca vinculados y conservando estado/fecha nullable de asignación.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar catálogo contextual de permisos [concept]"])
  concept_caso_1(["Consultar permisos nunca vinculados [concept]"])
  concept_caso_2(["Distinguir vínculo activo, revocado y ausente [concept]"])
  concept_caso_3(["Paginar y filtrar permisos sin asignar [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/catalogo-permisos`, acreditar contexto/capacidad y recibir `RbacPermisoContextualDto[]` con la correlacion de la consulta. No confundir una relación existente con un permiso efectivo del usuario. No asigna ni revoca vínculos.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R17](../../Apis/R17-ConsultarCatalogoPermisosContextualizadoAlPerfilRbac.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).


Alcance específico: EstadoAsignacion: activo/inactivo/ausente/sin_asignar. sin_asignar incluye ausente e inactivo; Activo filtra el permiso. RelacionActiva no se acepta como filtro. Perfil inactivo conserva su catálogo; ausencia de vínculo devuelve RelacionActiva/AsignadoEn/AsignadoPor null.
