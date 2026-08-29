# Cambios técnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/Radicacion/ConsultaPrevia` | `ConsultaPreviaRadicadoCampoCopiableDto` | DTO aditivo con `referencia` opcional. | Resultado del preview. | JSON sin `null` innecesario. | Contrato. |
| MiApp.Models | `Models/Radicacion/ConsultaPrevia` | Modelos de referencias especiales | Tipos internos de origen. | IDs técnicos leídos. | Modelo tipado. | Aplicación. |
| MiApp.Repository | `Repositorio/Radicador/ConsultaPrevia` | `ConsultaPreviaRadicadoActionRepository` | Lecturas parametrizadas y existencia de tercero. | Radicado, plantilla, tipo, alias. | Referencias del origen. | Persistencia. |
| MiApp.Services | `Service/Radicacion/ConsultaPrevia/Acciones` | `ConsultaPreviaRadicadoActionService` | Lista blanca, validación y composición. | Preview y `CancellationToken`. | Campo con referencia opcional. | Negocio. |
| DocuArchi.Api | Controller y DI existentes | endpoint existente | Autorización, claims, OpenAPI y respuesta. | Request autenticado. | `200`, `400`, `401`, `404`. | HTTP. |
| DocuArchiCore | `tests` y `Tools/e2e-agent` | calidad | Pruebas y trazabilidad. | Escenarios reales. | Evidencia. | Calidad. |

El Controller se mantiene como frontera HTTP. El Service concentra la regla
funcional, el Repository conserva la lectura de datos, el DTO publica el
contrato y DI reutiliza los registros existentes.
