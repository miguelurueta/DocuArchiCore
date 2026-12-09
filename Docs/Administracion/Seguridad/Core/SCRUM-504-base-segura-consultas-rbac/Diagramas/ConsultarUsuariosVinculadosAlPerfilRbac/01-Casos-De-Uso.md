# R05 — Casos de uso

Objetivo: Identificar las personas vinculadas al perfil, su estado de acceso y la historia de asignación o revocación.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Consultar usuarios de un perfil [concept]"])
  concept_caso_1(["Identificar miembros por login [concept]"])
  concept_caso_2(["Distinguir persona y membresia [concept]"])
  concept_caso_3(["Revisar asignacion y revocacion [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/usuarios`, acreditar contexto/capacidad y recibir `RbacMiembroDto[]` con la correlacion de la consulta. La persona inactiva y la membresía revocada pueden mostrarse como estados diferentes. No representa un directorio global de usuarios.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarUsuariosVinculadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R05](../../Apis/R05-Consultar-Usuarios-Perfil.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).
