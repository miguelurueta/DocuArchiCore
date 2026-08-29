# Componentes existentes reutilizados

| Componente | Responsabilidad reutilizada |
|---|---|
| Controller de Consulta Previa | Autenticación, claims, `requestId`, `CancellationToken`, respuestas y OpenAPI. |
| Servicio de copiar datos SCRUM-353 | Orquestación del preview, detalle visible y estructura del destino. |
| `DapperCrudEngine` y `QueryOptions` | Lecturas parametrizadas mediante el alias autenticado. |
| `IRemitDestInternoR` | Consulta del usuario interno y su estado activo. |

SCRUM-391 no agrega un endpoint ni una ruta paralela; completa el resultado del
preview existente.
