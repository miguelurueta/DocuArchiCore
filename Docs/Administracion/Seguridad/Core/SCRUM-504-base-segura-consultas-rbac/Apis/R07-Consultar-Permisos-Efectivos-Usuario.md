# R07 — Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión.

## Objetivo y consumidor

Explicar el acceso administrativo efectivo de una persona mediante la unión de todos sus perfiles activos y sus vías de concesión.

Consumidor React previsto: Pestaña Acceso efectivo: un permiso por fila y todos sus perfiles de origen.

## Contrato de entrada

| Elemento | Valor implementado |
|---|---|
| Verbo / ruta | `GET /api/administracion/seguridad/rbac/usuarios/{usuarioId}/permisos-efectivos` |
| Método C# | `ConsultarPermisosAdministrativosEfectivosUsuarioAsync` |
| JWT / política | Bearer de Gestión y `perm=ADM_RBAC_CONSULTAR`; además autoridad vigente en base de datos |
| Filtros reconocidos aplicables | Page, PageSize, Buscar, Activo, Modulo; no admite RelacionActiva |
| Significado de estado | La consulta exige persona, perfiles, permisos y vínculos activos. Activo=false produce un conjunto vacío. |
| Búsqueda | Código o nombre del permiso, aunque el resultado público solo proyecta Codigo y PerfilesOrigen. |
| Orden fijo del servidor | Codigo ASC, Id ASC interno; orígenes ordenados y sin duplicados |
| Body | No aplica |

Los parámetros de ruta son recursos destinatarios, no la identidad del operador. `perfilCodigo` debe cumplir `[A-Z][A-Z0-9_]{0,79}`; `usuarioId` debe ser uint positivo. `Page>=1`, `PageSize` entre 1 y 100 (25 por defecto), `Buscar<=120` y `Modulo<=80` donde aplique. Se rechazan campos reconocidos del DTO que sean incompatibles con la ruta. No se implementan orden libre, `searchType` ni filtros estructurados del control de tablas; el adaptador React debe omitirlos.

Firma exacta contrastada con el inventario:

```text
ConsultarPermisosAdministrativosEfectivosUsuarioAsync(usuarioId: uint, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

Ejemplo de request con valores ilustrativos:

```http
GET /api/administracion/seguridad/rbac/usuarios/142/permisos-efectivos?Page=1&PageSize=25
Authorization: Bearer <token-de-sesion>
```

## Resultado y reglas específicas

`data`: **RbacPermisoEfectivoDto[]**. Clave de fila/detalle para la UI: **Codigo dentro del usuario seleccionado**.

Cuenta permisos distintos, pagina primero esos permisos y carga después todos los orígenes de la página. Filtra códigos ADM_. No genera JWT ni cambia permisos del actor.

Los filtros omitidos no imponen estado activo por defecto, salvo los requisitos de acceso efectivo de R07. Un listado sin coincidencias devuelve `[]` con su total filtrado; una falla de dependencia no se transforma en un vacío. `R02` devuelve un objeto único. `meta.Total` es el total real del filtro y no la longitud de la página.

Ejemplo del envelope y de campos reales del DTO; datos ficticios, no respuesta capturada de un usuario:

```json
{
  "success": true,
  "message": "OK",
  "data": [
    {
      "Codigo": "ADM_MENU_VER",
      "PerfilesOrigen": [
        "OPERADOR",
        "SEGUNDO"
      ]
    }
  ],
  "meta": {
    "Total": 1,
    "Page": 1,
    "PageSize": 25,
    "Status": "success",
    "RequestId": "consulta-ejemplo-R07"
  },
  "errors": null
}
```

## Persistencia y funciones colaboradoras

Origen: `adm_perfil_permiso + adm_perfil + adm_permiso + adm_usuario_perfil + remit_dest_interno`. Controller delega a `ResponderConsultaAdministrativaRbacAsync`; el servicio resuelve contexto, valida filtros y llama a `ConsultarProyeccionAdministrativaRbacAsync` del repositorio. `EjecutarTrabajoRbacConAutorizacionVigenteAsync` abre RepeatableRead, reautoriza y presta una sesión a `ConsultarPaginaAdministrativaRbacConTotalAsync`. Las lecturas se ejecutan por `RbacSesionRepositorio.ConsultarFilasRbacEnTransaccionAsync` y el `GetAllBeginTransAsync` existente; no se usa SQL desde Controller/React. Conteo, página y procedencias comparten conexión y snapshot.

## Errores observables

401 por token ausente/inválido; 403 por capacidad, identidad o autoridad vigente insuficiente; 400 por filtros inválidos; 503 por dependencia o ámbito no disponible; 500 por fallo no clasificado. Las consultas de un recurso inexistente (R02/R04/R05/R06/R07) producen 404 después de autorizar. No atribuir 404 a un catálogo vacío. La frontera RBAC conserva `success/message/data/meta/errors`, con código público en `message`, `errors[].Code/UserMessage` y `meta.RequestId`. El soporte de comandos incluye 409 y resultado incierto, pero no se publica aquí una acción de escritura.

## Cuatro diagramas y trazabilidad


- [Casos de uso](../Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/02-Secuencia.md)
- [Estados](../Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/03-Estados.md)
- [Clases](../Diagramas/ConsultarPermisosAdministrativosEfectivosUsuario/04-Clases.md)

[Objetivos de las funciones compartidas](../03-Resumen-Funcional-Apis-Y-Funciones.md). [Campos y adaptación React](../06-Documento-Tecnico-Frontend.md).

La matriz E2E de 71 pasos incluye las ocho rutas, 401/403/404/400 esperados, menú y orígenes: [ejecución real](../11-Ejecucion-E2E-Real.md). No acredita la pantalla React, que pertenece a SCRUM-507.
