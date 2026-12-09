# R06 — Casos de uso

Objetivo: Consultar todos los perfiles asociados a la persona seleccionada, conservando los estados de cada asignación.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar perfiles de una persona [concept]"])
  concept_caso_1(["Consultar multiples perfiles [concept]"])
  concept_caso_2(["Distinguir persona, perfil y relacion [concept]"])
  concept_caso_3(["Revisar membresias activas e inactivas [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/perfiles`, acreditar contexto/capacidad y recibir `RbacUsuarioPerfilDto[]` con la correlacion de la consulta. Admite varias asignaciones por usuario y conserva las demás al consultar una. Un usuario existente sin membresías devuelve [].

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarPerfilesAsignadosAlUsuarioRbacAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R06](../../Apis/R06-Consultar-Perfiles-Usuario.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
