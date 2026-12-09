# R07 — Casos de uso

Objetivo: Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar acceso administrativo efectivo [concept]"])
  concept_caso_1(["Unir permisos de vias activas [concept]"])
  concept_caso_2(["Explicar todos los perfiles de origen [concept]"])
  concept_caso_3(["Conservar otras vias del mismo permiso [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/permisos-efectivos`, acreditar contexto/capacidad y recibir `RbacPermisoEfectivoDto[]` con la correlacion de la consulta. Cuenta permisos distintos, pagina primero esos permisos y carga después todos los orígenes de la página. Filtra códigos ADM_. No genera JWT ni cambia permisos del actor.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarPermisosAdministrativosEfectivosUsuarioAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R07](../../Apis/R07-Consultar-Permisos-Efectivos-Usuario.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
