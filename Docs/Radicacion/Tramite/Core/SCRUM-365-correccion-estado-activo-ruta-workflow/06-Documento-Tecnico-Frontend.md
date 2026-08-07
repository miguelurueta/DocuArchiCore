# Documento técnico de frontend

## Objetivo

Permitir que el frontend diferencie la ruta realmente ejecutada de la configuración
documental, sin cambiar la llamada existente.

## Seguridad

La request usa el Bearer vigente. El frontend no envía ni persiste aliases, usuario,
identificador de tarea ni ruta; esos valores se resuelven en el servidor.

## Request

`GET /api/radicacion/pendientes/estado-activo`, sin body ni query.

## Response

No cambia la URL ni los parámetros del endpoint existente. El cliente puede leer de forma
opcional:

```ts
const rutaEfectiva = response.data.IdRutaWorkflow ?? null;
const rutaConfigurada = response.data.ContextoDocumental?.IdRutaWorkflowConfigurada ?? null;
```

`response.data.ContextoDocumental?.IdRutaWorkflow` permanece solo como alias legado
durante la transición compatible y no debe usarse en integraciones nuevas.

## Tabla De Flujo

| Condición de respuesta | Acción UI |
|---|---|
| `ContextoDocumental = null` | Conservar navegación a resumen. |
| Ruta efectiva positiva | Usar la ruta efectiva para informar el contexto activo. |
| Ruta efectiva `null`, configurada positiva | Mostrar solo metadato si aplica; no navegar por la configurada. |
| `meta.status` no es `ok` | Conservar datos seguros y trazar `requestId`. |

## Regla de UI

- Usar `data.IdRutaWorkflow` para representar la ruta realmente ejecutada.
- Usar `IdRutaWorkflowConfigurada` únicamente como información de configuración.
- No inferir ni reemplazar la ruta efectiva con la configurada cuando la primera sea `null`.
- Si `ContextoDocumental` es `null`, conservar el flujo actual hacia resumen.

El frontend no debe enviar ni persistir aliases o identificadores de tarea para esta consulta.

## Estados UI

`resumen` cuando no hay contexto; `documentos` cuando existe trámite activo. Los nuevos
campos no introducen un estado de UI adicional.

## Manejo De Errores

Mostrar el `UserMessage` seguro devuelto por `AppResponses`, registrar el `requestId` para
soporte y no mostrar `message` técnico como detalle de infraestructura.

## Valores Que Frontend Debe Conservar

`ContextoDocumental` existente, `IdTareaWorkflow`, `data.IdRutaWorkflow`,
`DestinoPostRegistro`, `meta.requestId` e `IdRutaWorkflowConfigurada` como valores
opcionales. El alias anidado se conserva únicamente para consumidores aún no migrados.

## Checklist

- [ ] No enviar aliases ni rutas en la request.
- [ ] No usar la ruta configurada como fallback de navegación.
- [ ] Tratar ambas rutas como opcionales.
- [ ] Conservar el comportamiento anterior si los campos no están presentes.
