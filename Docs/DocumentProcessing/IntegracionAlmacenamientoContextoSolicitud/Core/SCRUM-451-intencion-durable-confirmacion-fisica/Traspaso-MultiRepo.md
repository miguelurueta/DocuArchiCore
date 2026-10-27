# Traspaso SCRUM-451

Implementación en curso sobre el plan aplicado; no autoriza ejecutar cambios productivos ni afirma implementación terminada. Respetar AGENTS de cada repo. Las reglas del coordinador no se heredan automáticamente. Los commits de la tabla identifican el baseline inspeccionado; los cambios de esta fase siguen sin commit final y se registran por hash en Evidencias.

Norma obligatoria para la API de almacenamiento afectada: [ERR-01..ERR-08](../../../../../Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). Preservar contrato y causa principal, sanitizar antes de truncar, separar fallos secundarios de compensación, correlacionar respuesta/logs y probar HTTP serializado en Production. No exponer mensajes crudos, SQL, rutas, secretos o contenido/personal. No migrar APIs ajenas ni presentar prompt-review/build como aceptación.

Rutas desde el coordinador:

| Repo | Commit inspeccionado | Responsabilidad/ruta prevista |
|---|---|---|
| MiApp.Models | 970d3a2edeb5946c0136e9443199af6928461723 | Models/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud; contratos internos de recuperación, sin DTOs HTTP |
| MiApp.Repository | 474760db66dad750a098ba4b4a33506c8f70f7d1 | Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud; transacción externa, paginación, confirmación/cancelación con DapperCrudEngine + QueryOptions |
| MiApp.Services | 16beeeac8e07177d7a13926d6591c05bd8aaeb98 | Service/GestorDocumental/AlmacenamientoDocumental y Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud; lifecycle, recuperación, errores y mutaciones cubiertas |
| DocuArchi.Api | 09a85c36e17d092633fca30c45d27803629e5adc | Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs y HostedServices/OcrWorkerHostedService.cs; composición modular con scopes |
| MiApp.DTOs | 373868c8d92629c67238296a0bacb7cfc364f2a6 | Solo trazabilidad prevista; conservar contrato externo, sin PR vacío |

DocuArchi.Api tiene un cambio local preexistente en DocuArchi.Api.csproj.user: preservarlo y excluirlo del SCRUM. Confirmar HEAD/ramas antes de editar; los SHA anteriores identifican la inspección inicial, no los commits finales de implementación.

No crear controller nuevo ni endpoint de consulta/administración en fase 2. Núcleo sin idSolicitud ni dependencia del contexto histórico. No usar Task.Run ni cola en memoria. Reutilizar worker/motor existentes y no activar OCR productivo.

Entregar evidencia propia bajo `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-451-intencion-durable-confirmacion-fisica/Evidencias/`. Registrar commits finales revisados y `openspec/changes/scrum-451-02-ocr-almacenamiento-intencion-durable/architecture-review.json.apiErrorReview` con scope existing_api_errors y exactamente ERR-01..08, explicación, código/prueba/resultado con SHA256, comando ejecutado y resultado observado. No registrar passed si no se ejecutó la prueba. Ejercitar causa conocida/desconocida, resultado fallido sin excepción, compensación secundaria, sanitización, correlación, compatibilidad y Production.

DB y archivos reales aislados son obligatorios para atomicidad/copia/recuperación; inventario de Tools/e2e-agent antes de E2E. No modificar esquema/datos de la aplicación para suplir pruebas sin autorización explícita. No sustituir con mocks exclusivamente. Declarar infraestructura ausente como bloqueo.
