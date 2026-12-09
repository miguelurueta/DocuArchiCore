# R17 — Estados de la consulta

Modelo de estados HTTP de `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/catalogo-permisos`. Los estados describen una **lectura**; no activan/desactivan perfiles ni asignan/revocan relaciones. `ADM_RBAC_CONSULTAR` se comprueba en JWT y en la base actual.

```mermaid
stateDiagram-v2
  state "Peticion recibida [concept]" as concept_recibida
  state "Validando JWT y politica [concept]" as concept_autenticando
  state "Acreditando contexto de Gestion [concept]" as concept_contexto
  state "Validando filtros [concept]" as concept_filtros
  state "Comprobando autoridad vigente [concept]" as concept_autoridad
  state "Consultando snapshot [concept]" as concept_leyendo
  state "Confirmando lectura [concept]" as concept_commit
  state "Mapeando DTO y envelope [concept]" as concept_mapeando
  state "200 listado con resultados [concept]" as concept_ok
  state "400 parametros invalidos [concept]" as concept_error400
  state "401 no autenticado [concept]" as concept_error401
  state "403 no autorizado [concept]" as concept_error403
  state "503 dependencia o confirmacion no disponible [concept]" as concept_error503
  state "500 fallo controlado [concept]" as concept_error500
  state "Comprobando perfil [concept]" as concept_existencia
  state "404 recurso inexistente [concept]" as concept_error404
  state "200 listado sin coincidencias [concept]" as concept_vacia
  [*] --> concept_recibida
  concept_recibida --> concept_autenticando
  concept_autenticando --> concept_error401: Token ausente o invalido
  concept_autenticando --> concept_error403: Capacidad JWT insuficiente
  concept_autenticando --> concept_error400: Error de binding MVC
  concept_autenticando --> concept_contexto: JWT y politica validos
  concept_contexto --> concept_error403: Claims o ambito incompatibles
  concept_contexto --> concept_error503: Ambito no acreditado
  concept_contexto --> concept_filtros: Contexto acreditado
  concept_filtros --> concept_error400: Filtro invalido o incompatible
  concept_filtros --> concept_autoridad: Criterios validos
  concept_autoridad --> concept_error403: Concesion vigente ausente
  concept_autoridad --> concept_error503: Dependencia no disponible
  concept_autoridad --> concept_existencia: Actor autorizado
  concept_existencia --> concept_error404: Recurso no existe
  concept_existencia --> concept_error503: Resultado ambiguo o fallo de lectura
  concept_existencia --> concept_leyendo: Recurso existente
  concept_leyendo --> concept_error503: Falla de dependencia
  concept_leyendo --> concept_error500: Fallo no clasificado
  concept_leyendo --> concept_commit: Conteo y pagina coherentes
  concept_commit --> concept_error503: Commit no confirmado
  concept_commit --> concept_mapeando: Lectura confirmada
  concept_mapeando --> concept_error500: Fallo de proyeccion
  concept_mapeando --> concept_ok: Datos disponibles
  concept_mapeando --> concept_vacia: Conjunto sin coincidencias
  concept_ok --> [*]
  concept_error400 --> [*]
  concept_error401 --> [*]
  concept_error403 --> [*]
  concept_error503 --> [*]
  concept_error500 --> [*]
  concept_error404 --> [*]
  concept_vacia --> [*]
```

No confundir una relación existente con un permiso efectivo del usuario. No asigna ni revoca vínculos.

El 503 conserva diagnostico/correlacion. Un error nunca se convierte en 200 vacio. Los errores detienen el flujo desde el estado alcanzado; la persistencia de lectura se confirma antes del mapeo de salida.

<details>
<summary>Firmas verificadas contra las fuentes de esta API</summary>

```text
DocuArchi.Api.Controllers.Administracion.Seguridad.Rbac.RbacAdministracionConsultasController :: ConsultarCatalogoPermisosContextualizadoAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

</details>

[Ficha de R17](../../Apis/R17-ConsultarCatalogoPermisosContextualizadoAlPerfilRbac.md). [Resumen de objetivos](../../03-Resumen-Funcional-Apis-Y-Funciones.md).


Alcance específico: EstadoAsignacion: activo/inactivo/ausente/sin_asignar. sin_asignar incluye ausente e inactivo; Activo filtra el permiso. RelacionActiva no se acepta como filtro. Perfil inactivo conserva su catálogo; ausencia de vínculo devuelve RelacionActiva/AsignadoEn/AsignadoPor null.
