# Contrato API propuesto

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: documentación. Se consolida el diseño de dos APIs nuevas; no se modifican endpoints ni errores existentes. Al construirlas será aplicable el alcance `new_api` de [ERR-01 a ERR-08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Esta exploración no declara esos requisitos aprobados en runtime.

## Operaciones

| Método | Ruta propuesta | Autorización y efecto |
|---|---|---|
| GET | `/api/account/me/preferencias/sidebar` | Usuario autenticado con acceso vigente; consultar su configuración |
| PUT | `/api/account/me/preferencias/sidebar` | Mismo propietario; reemplazar color y patrón con revisión esperada |

Grupo Swagger: `Cuenta.Preferencias`. Integrar en los documentos v1 y transversal que correspondan según la configuración existente, preservando rutas y operaciones actuales. No crear un sistema de versionado adicional para esta capacidad.

La URL final combina origen/prefijo de despliegue y ruta del API una sola vez. Si VITE_API_URL termina en `/api`, la llamada del cliente usa el sufijo `/account/me/preferencias/sidebar`. El contrato original usaba `/usuarios/me/preferencias/sidebar`; comunicar la ruta de este anexo a frontend antes de integrar.

Ambas respuestas incluyen `Cache-Control: no-store`. No aceptar query ni body para seleccionar usuario, organización, empresa o conexión. GET no lleva body. El identificador propietario se obtiene exclusivamente del contexto validado en backend.

## DTO de entrada PUT

Exactamente tres campos, todos obligatorios:

~~~json
{
  "sidebarColor": "sky",
  "sidebarPattern": "technology",
  "expectedRevision": 3
}
~~~

| Campo | Contrato |
|---|---|
| `sidebarColor` | String exacto del catálogo; máximo 16 caracteres |
| `sidebarPattern` | String exacto del catálogo; máximo 16 caracteres |
| `expectedRevision` | Número entero entre 0 y 2147483647, sin coerción desde string |

Rechazar campo omitido, null, tipo incorrecto, entero negativo/fuera de rango, catálogo desconocido y propiedades adicionales, incluidos identificadores de propietario, fechas y revisión de salida. La implementación debe decidir y verificar el binding estricto para reconocer omisiones y tipos JSON; una propiedad C# int inicializada en cero no prueba que el cliente haya enviado expectedRevision.

El par se valida completo antes de escribir. Catálogos y 36 combinaciones: [01](01-Alcance-Y-Decisiones.md). No normalizar silenciosamente valores de contrato.

## Respuesta exitosa

HTTP 200 en consulta, creación y actualización. Reutilizar el sobre AppResponses existente:

~~~json
{
  "success": true,
  "message": "Preferencias del menú lateral consultadas.",
  "data": {
    "sidebarColor": "sky",
    "sidebarPattern": "technology",
    "revision": 3,
    "updatedAt": "2026-12-12T13:00:00Z"
  },
  "errors": []
}
~~~

Es un ejemplo propuesto, no una respuesta capturada. En PUT el mensaje funcional será «Preferencias del menú lateral guardadas.». No responder éxito antes del commit confirmado.

Sin fila, GET devuelve el mismo sobre con:

~~~json
{
  "sidebarColor": "blue",
  "sidebarPattern": "none",
  "revision": 0,
  "updatedAt": null
}
~~~

`created_at` es interno; no se agrega como obligación al DTO frontend. El `updatedAt` persistido se serializa ISO 8601 UTC. No inventar una fecha para defaults ni marcar un fallo técnico como lectura exitosa.

## Revisión, reset y reintentos

Una fila nueva empieza en 1. Un cambio con revisión vigente incrementa revisión y fecha; el mismo par con revisión vigente conserva ambas. Comparar revisión primero: contenido idéntico con revisión obsoleta sigue siendo 409.

Restablecer envía blue/none y expectedRevision mediante el mismo PUT. No se proponen DELETE ni endpoint de reset. Para revisión máxima con cambio real, exigir fallo controlado sin overflow; código y HTTP definitivos siguen pendientes de acuerdo.

Ante 409, frontend conserva borrador, consulta el estado y pide una decisión antes de reemplazarlo. No actualizar expectedRevision y repetir automáticamente. Ante respuesta perdida o commit incierto, GET permite reconciliar el resultado; no se garantiza éxito repetido para una petición antigua.

## Serialización y consumidor

`DocuArchi.Api/Program.cs` establece `PropertyNamingPolicy = null`. Definir explícitamente los nombres JSON del nuevo DTO, por ejemplo con JsonPropertyName, para entregar sidebarColor/sidebarPattern/expectedRevision/updatedAt con la forma acordada. No cambiar la política global como parte de esta capacidad.

El frontend usa `src/api/ApiResponse.ts`, el cliente compartido con VITE_API_URL, Bearer y credenciales, y `src/shared/api/appResponseError.ts`. El helper acepta variantes Code/code y UserMessage/message; esa tolerancia no sustituye pruebas del consumidor real ni garantiza toda la interacción.

## Errores propuestos

| HTTP | Código público | Situación |
|---|---|---|
| 400 | `SIDEBAR_PREFERENCE_INVALID` | Body, campos extra o valores inválidos |
| 401 | Convención de autenticación existente | Token ausente, inválido o expirado; acceso denegado a tokens de propósito incompatible |
| 403 | Convención de autorización existente | Cuenta/ámbito sin acceso vigente o propietario no autorizado/resoluble |
| 409 | `SIDEBAR_PREFERENCE_CONFLICT` | Revisión obsoleta o carrera de primera creación |
| 500 | `SIDEBAR_PREFERENCE_ERROR` | Fallo inesperado |
| 503 | `SIDEBAR_PREFERENCE_UNAVAILABLE` | Dependencia temporalmente no disponible cuando la causa permite clasificarla |

Los códigos 401/403 y el tratamiento exacto del propósito del token deben acordarse con los mecanismos existentes. Una falla técnica durante resolución de identidad no debe presentarse como ausencia de propietario o falta de permisos.

Reutilizar AppResponses y AppError. Mantener `message` funcional; usar `errors[].Code`, `errors[].UserMessage` y `meta.RequestId` conforme a la norma. Publicar, cuando existan, `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` con valores útiles y sanitizados. No duplicar otro sobre de diagnóstico.

Conservar la causa entre repositorio, servicio y HTTP, incluso cuando un QueryResult falla sin lanzar excepción. Un error secundario de rollback no debe reemplazar el fallo principal. Sanitizar antes de truncar; excluir SQL, stack traces, rutas, tokens, conexiones y datos personales de respuestas y logs. No devolver ex.Message o ex.ToString crudos.

Correlacionar respuesta y logs mediante requestId con etapa, operación, código, estado y duración; usuario cuando esté resuelto y sea pertinente. El diagnóstico público seguro debe mantenerse visible en Network con configuración Production, sin depender de stdout o páginas de Development.

Exigir pruebas HTTP serializadas de esos comportamientos, integradas con el serializador, autenticación y resolución de status efectivos. Un ejemplo JSON, un build o un PASS de prompt-review no acredita cumplimiento de ERR-01 a ERR-08.

## Organización por capas propuesta

| Repositorio | Carpeta funcional |
|---|---|
| DocuArchi.Api | `Controllers/Account/Preferencias/Sidebar/` |
| MiApp.DTOs | `DTOs/Account/Preferencias/Sidebar/` |
| MiApp.Models | `Models/Account/Preferencias/Sidebar/` |
| MiApp.Services | `Service/Account/Preferencias/Sidebar/` |
| MiApp.Repository | `Repositorio/Account/Preferencias/Sidebar/` |

Son ubicaciones propuestas para responsabilidades reales del cambio; no exigir archivos vacíos ni clases redundantes. Reutilizar inyección, contexto autenticado, fábrica de conexión, unidad de trabajo, AppResponses y diagnóstico actuales. No trasladar código histórico ni renombrar APIs existentes para cumplir esta organización.
