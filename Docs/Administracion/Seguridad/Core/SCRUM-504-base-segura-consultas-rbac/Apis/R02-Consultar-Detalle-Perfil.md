# R02 — Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios.

## Objetivo y consumidor

Consultar un perfil concreto para mostrar su ficha y contextualizar sus pestañas de permisos y usuarios.

Consumidor React previsto: Cabecera del detalle; R04/R05 se cargan como consultas separadas.

## Contrato de entrada

| Elemento | Valor implementado |
|---|---|
| Verbo / ruta | `GET /api/administracion/seguridad/rbac/perfiles/{perfilCodigo}` |
| Método C# | `ConsultarDetallePerfilRbacAsync` |
| JWT / política | Bearer de Gestión y `perm=ADM_RBAC_CONSULTAR`; además autoridad vigente en base de datos |
| Filtros reconocidos aplicables | Page=1; PageSize puede conservar su valor predeterminado. No enviar Buscar, Activo ni filtros de otra ruta. |
| Significado de estado | No aplica: un perfil inactivo sigue existiendo y puede consultarse. |
| Búsqueda | No admite Buscar. |
| Orden fijo del servidor | Recurso único por código canónico |
| Body | No aplica |

Los parámetros de ruta son recursos destinatarios, no la identidad del operador. `perfilCodigo` debe cumplir `[A-Z][A-Z0-9_]{0,79}`; `usuarioId` debe ser uint positivo. `Page>=1`, `PageSize` entre 1 y 100 (25 por defecto), `Buscar<=120` y `Modulo<=80` donde aplique. Se rechazan campos reconocidos del DTO que sean incompatibles con la ruta. No se implementan orden libre, `searchType` ni filtros estructurados del control de tablas; el adaptador React debe omitirlos.

Firma exacta contrastada con el inventario:

```text
ConsultarDetallePerfilRbacAsync(perfilCodigo: string, filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

Ejemplo de request con valores ilustrativos:

```http
GET /api/administracion/seguridad/rbac/perfiles/OPERADOR
Authorization: Bearer <token-de-sesion>
```

## Resultado y reglas específicas

`data`: **RbacPerfilDto**. Clave de fila/detalle para la UI: **Id**.

Comprueba existencia después de autorizar. data es un objeto, no un arreglo. Un perfil ausente produce 404.

Los filtros omitidos no imponen estado activo por defecto, salvo los requisitos de acceso efectivo de R07. Un listado sin coincidencias devuelve `[]` con su total filtrado; una falla de dependencia no se transforma en un vacío. `R02` devuelve un objeto único. `meta.Total` es el total real del filtro y no la longitud de la página.

Ejemplo del envelope y de campos reales del DTO; datos ficticios, no respuesta capturada de un usuario:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "Id": 2,
    "Codigo": "OPERADOR",
    "Nombre": "Operador",
    "Descripcion": "Ejemplo ilustrativo",
    "Activo": true,
    "CreadoEn": "2026-12-08T10:00:00",
    "CreadoPor": 141,
    "ActualizadoEn": null,
    "ActualizadoPor": null
  },
  "meta": {
    "Total": 1,
    "Page": 1,
    "PageSize": 25,
    "Status": "success",
    "RequestId": "consulta-ejemplo-R02"
  },
  "errors": null
}
```

## Persistencia y funciones colaboradoras

Origen: `adm_perfil`. Controller delega a `ResponderConsultaAdministrativaRbacAsync`; el servicio resuelve contexto, valida filtros y llama a `ConsultarProyeccionAdministrativaRbacAsync` del repositorio. `EjecutarTrabajoRbacConAutorizacionVigenteAsync` abre RepeatableRead, reautoriza y presta una sesión a `ConsultarPaginaAdministrativaRbacConTotalAsync`. Las lecturas se ejecutan por `RbacSesionRepositorio.ConsultarFilasRbacEnTransaccionAsync` y el `GetAllBeginTransAsync` existente; no se usa SQL desde Controller/React. Conteo, página y procedencias comparten conexión y snapshot.

## Errores observables

401 por token ausente/inválido; 403 por capacidad, identidad o autoridad vigente insuficiente; 400 por filtros inválidos; 503 por dependencia o ámbito no disponible; 500 por fallo no clasificado. Las consultas de un recurso inexistente (R02/R04/R05/R06/R07) producen 404 después de autorizar. No atribuir 404 a un catálogo vacío. La frontera RBAC conserva `success/message/data/meta/errors`, con código público en `message`, `errors[].Code/UserMessage` y `meta.RequestId`. El soporte de comandos incluye 409 y resultado incierto, pero no se publica aquí una acción de escritura.

## Cuatro diagramas y trazabilidad


- [Casos de uso](../Diagramas/ConsultarDetallePerfilRbac/01-Casos-De-Uso.md)
- [Secuencia](../Diagramas/ConsultarDetallePerfilRbac/02-Secuencia.md)
- [Estados](../Diagramas/ConsultarDetallePerfilRbac/03-Estados.md)
- [Clases](../Diagramas/ConsultarDetallePerfilRbac/04-Clases.md)

[Objetivos de las funciones compartidas](../03-Resumen-Funcional-Apis-Y-Funciones.md). [Campos y adaptación React](../06-Documento-Tecnico-Frontend.md).

La matriz E2E de 71 pasos incluye las ocho rutas, 401/403/404/400 esperados, menú y orígenes: [ejecución real](../11-Ejecucion-E2E-Real.md). No acredita la pantalla React, que pertenece a SCRUM-507.

## Ampliación backend vigente

Ver [contrato de ampliación](../13-Ampliacion-Consultas-Backend.md) para agregados, descripciones de efectivos e identidad exacta. Las muestras anteriores son parciales; los campos existentes conservan su contrato.
