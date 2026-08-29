# Funciones relevantes

| Ruta | Firma | Responsabilidad | Parametros | Retorno | Errores | Dependencias | Observabilidad | Pruebas |
|---|---|---|---|---|---|---|---|---|
| `MiApp.Services/.../ConsultaPreviaRadicadoActionService` | resolución interna de referencias | Aplica la lista blanca y agrega `referencia`. | Preview, tipo y `CancellationToken`. | Campo copiable con referencia opcional. | Omite la referencia si no es válida. | Repositorio e `IRemitDestInternoR`. | Conteo, tipo, resultado y `requestId`; sin IDs. | Unitarias focales y E2E. |
| `MiApp.Repository/.../ConsultaPreviaRadicadoActionRepository` | `GetReferenciasEspecialesOrigenAsync` | Lee los IDs técnicos del origen. | Radicado, plantilla, tipo, alias y `CancellationToken`. | Modelo interno de referencias. | Sin coincidencia devuelve ausencia segura. | `DapperCrudEngine`, `QueryOptions`. | Sin texto visible ni IDs en log. | Unitarias del servicio e integración. |

La Ruta HTTP sigue siendo `POST /api/radicacion/consulta-previa/copiar-datos`;
no se incorpora una función pública nueva.
