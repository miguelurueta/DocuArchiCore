# R18 — Casos de uso

Objetivo: Buscar personas del ámbito administrativo con identidad mínima, incluidas personas sin perfiles. No consulta un perfil concreto ni comprueba existencia de un recurso de ruta.

Actor: JWT de Gestion con `ADM_RBAC_CONSULTAR` y autoridad vigente. Precondiciones: ambito acreditado, filtros validos y recurso de ruta existente cuando corresponde. Solo lectura. Las elipses son objetivos observables y subcasos, no nuevas APIs.

```mermaid
flowchart LR
  external_operador["Operador con consulta RBAC [external]"]
  concept_principal(["Buscar usuarios para selección administrativa [concept]"])
  concept_caso_1(["Buscar personas por ID o login [concept]"])
  concept_caso_2(["Filtrar estado de persona [concept]"])
  concept_caso_3(["Seleccionar personas sin membresía previa [concept]"])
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

Flujo principal: solicitar `GET /api/administracion/seguridad/rbac/usuarios`, acreditar contexto/capacidad y recibir `RbacUsuarioSeleccionDto[]` con la correlacion de la consulta. La persona inactiva y la membresía revocada pueden mostrarse como estados diferentes. No representa un directorio global de usuarios.

Alternativas: parametros invalidos (400), autenticacion (401), autoridad insuficiente (403), recurso ausente donde aplica (404), dependencia (503) y fallo controlado (500). El caso no asigna ni revoca relaciones.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: BuscarUsuariosParaSeleccionAdministrativaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R18](../../Apis/R18-BuscarUsuariosParaSeleccionAdministrativaRbac.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).


Alcance específico: Buscar literal por ID/login; orden Login, UsuarioId. Activo filtra Estado_Usuario=1. Incluye personas sin perfiles y no expone nombre personal, área, correo ni datos documentales.
