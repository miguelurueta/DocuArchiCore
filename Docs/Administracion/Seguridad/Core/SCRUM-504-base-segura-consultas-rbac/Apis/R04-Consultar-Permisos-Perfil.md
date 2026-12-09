# R04 — Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo.

## Objetivo y consumidor

Ver qué permisos están vinculados al perfil y distinguir el estado del permiso, del perfil y del vínculo.

Consumidor React previsto: Pestaña Permisos del perfil; mostrar tres estados independientes.

## Contrato de entrada

| Elemento | Valor implementado |
|---|---|
| Verbo / ruta | `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}/permisos` |
| Método C# | `ConsultarPermisosAsignadosAlPerfilRbacAsync` |
| JWT / política | Bearer de Gestión y `perm=ADM_RBAC_CONSULTAR`; además autoridad vigente en base de datos |
| Filtros reconocidos aplicables | Page, PageSize, Buscar, Activo, RelacionActiva, Modulo |
| Significado de estado | Activo filtra Permiso.Activo; RelacionActiva filtra el vínculo. PerfilActivo se muestra por separado. |
| Búsqueda | Código o nombre del permiso. |
| Orden fijo del servidor | Codigo ASC, Id ASC del permiso |
| Body | No aplica |

Los parámetros de ruta son recursos destinatarios, no la identidad del operador. `perfilCodigo` debe cumplir `[A-Z][A-Z0-9_]{0,79}`; `usuarioId` debe ser uint positivo. `Page>=1`, `PageSize` entre 1 y 100 (25 por defecto), `Buscar<=120` y `Modulo<=80` donde aplique. Se rechazan campos reconocidos del DTO que sean incompatibles con la ruta. No se implementan orden libre, `searchType` ni filtros estructurados del control de tablas; el adaptador React debe omitirlos.

Firma exacta contrastada con el inventario:

```text
ConsultarPermisosAsignadosAlPerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

Ejemplo de request con valores ilustrativos:

```http
GET /api/administracion/seguridad/rbac/perfiles/OPERADOR/permisos?Page=1&PageSize=25&RelacionActiva=true
Authorization: Bearer <token-de-sesion>
```

## Resultado y reglas específicas

`data`: **RbacPerfilPermisoDto[]**. Clave de fila/detalle para la UI: **PerfilCodigo + Permiso.Id**.

No confundir una relación existente con un permiso efectivo del usuario. No asigna ni revoca vínculos.

Los filtros omitidos no imponen estado activo por defecto, salvo los requisitos de acceso efectivo de R07. Un listado sin coincidencias devuelve `[]` con su total filtrado; una falla de dependencia no se transforma en un vacío. `R02` devuelve un objeto único. `meta.Total` es el total real del filtro y no la longitud de la página.

Ejemplo del envelope y de campos reales del DTO; datos ficticios, no respuesta capturada de un usuario:

```json
{
  "success": true,
  "message": "OK",
  "data": [
    {
      "PerfilCodigo": "OPERADOR",
      "PerfilActivo": true,
      "Permiso": {
        "Id": 1,
        "Codigo": "ADM_MENU_VER",
        "Nombre": "Ver Administrador",
        "Descripcion": null,
        "Modulo": "ADMINISTRADOR",
        "Activo": true
      },
      "RelacionActiva": true,
      "AsignadoEn": "2026-12-08T10:00:00",
      "AsignadoPor": 141
    }
  ],
  "meta": {
    "Total": 1,
    "Page": 1,
    "PageSize": 25,
    "Status": "success",
    "RequestId": "consulta-ejemplo-R04"
  },
  "errors": null
}
```

## Persistencia y funciones colaboradoras

Origen: `adm_perfil_permiso + adm_perfil + adm_permiso`. Controller delega a `ResponderConsultaAdministrativaRbacAsync`; el servicio resuelve contexto, valida filtros y llama a `ConsultarProyeccionAdministrativaRbacAsync` del repositorio. `EjecutarTrabajoRbacConAutorizacionVigenteAsync` abre RepeatableRead, reautoriza y presta una sesión a `ConsultarPaginaAdministrativaRbacConTotalAsync`. Las lecturas se ejecutan por `RbacSesionRepositorio.ConsultarFilasRbacEnTransaccionAsync` y el `GetAllBeginTransAsync` existente; no se usa SQL desde Controller/React. Conteo, página y procedencias comparten conexión y snapshot.

## Errores observables

401 por token ausente/inválido; 403 por capacidad, identidad o autoridad vigente insuficiente; 400 por filtros inválidos; 503 por dependencia o ámbito no disponible; 500 por fallo no clasificado. Las consultas de un recurso inexistente (R02/R04/R05/R06/R07) producen 404 después de autorizar. No atribuir 404 a un catálogo vacío. La frontera RBAC conserva `success/message/data/meta/errors`, con código público en `message`, `errors[].Code/UserMessage` y `meta.RequestId`. El soporte de comandos incluye 409 y resultado incierto, pero no se publica aquí una acción de escritura.

## Cuatro diagramas y trazabilidad


- [Casos de uso](../Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/02-Secuencia.md)
- [Estados](../Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/03-Estados.md)
- [Clases](../Diagramas/ConsultarPermisosAsignadosAlPerfilRbac/04-Clases.md)

[Objetivos de las funciones compartidas](../03-Resumen-Funcional-Apis-Y-Funciones.md). [Campos y adaptación React](../06-Documento-Tecnico-Frontend.md).

La matriz E2E de 71 pasos incluye las ocho rutas, 401/403/404/400 esperados, menú y orígenes: [ejecución real](../11-Ejecucion-E2E-Real.md). No acredita la pantalla React, que pertenece a SCRUM-507.
