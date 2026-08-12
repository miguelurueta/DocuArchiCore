# Contratos API y compatibilidad

## Menú

| Elemento | Contrato validado |
|---|---|
| Método y ruta | `POST /api/Menu/inicioMenu` |
| Autenticación | JWT requerido por `[Authorize]` |
| Fuente de permisos | Claims `perm` emitidos por el servidor |
| Respuesta | `AppResponses<List<RaMenuPrincipalDto>>` compatible |
| Cambio en SCRUM-364 | Ninguno |

La validación live debe comparar el árbol de menú de usuarios autorizados y no
autorizados, incluyendo la conservación de ancestros. No se permiten permisos
provenientes de payload, query, headers personalizados ni local storage.

## Errores y sanitización

Las respuestas de error deben mantener `success=false`, `errors`, código
funcional y `requestId` cuando aplique. No pueden contener SQL, rutas físicas,
JWT, contraseñas, tokens, connection strings ni trazas.

La invocación directa de cada API administrativa debe devolver `403` para un
usuario sin el claim requerido, independientemente de que el cliente altere su
menú o la URL.

## Codigos HTTP

| Codigo HTTP | Escenario |
|---|---|
| `200` | Menú obtenido y filtrado correctamente. |
| `400` | El servicio de menú retorna un resultado funcional no exitoso. |
| `403` | Usuario autenticado sin permiso para una API administrativa protegida. |
| `500` | Error inesperado, siempre con contenido sanitizado. |

## Codigos Funcionales

El menú conserva los códigos funcionales existentes en `errors[]` cuando
aplique. La prueba live debe confirmar que un `403` administrativo incluye un
código funcional de autorización y un mensaje apto para usuario.

## Sanitizacion

Los contratos no exponen `ex.Message`, SQL, rutas físicas, stack trace, JWT,
contraseñas, headers de autorización, tokens ni connection strings. La
evidencia se correlaciona mediante `requestId`.
