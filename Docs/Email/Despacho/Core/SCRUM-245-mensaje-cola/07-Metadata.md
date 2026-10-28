# Metadata
Ticket: SCRUM-245. Nombre lógico: `email-dispatch`. Cola física: `EmailDispatch:Broker:QueueName`. DLQ: subcola estándar de esa cola. `correo.enviar.v1` es una etiqueta de Activity de ServicioColaCorreo; `DeadLetterQueueName` no se usa para crear una cola separada.

Revisión documental actual: 2026-10-28, sobre árboles de trabajo locales. Incluye seis repositorios, el inventario compilado, ocho diagramas Mermaid y un esquema textual requerido. Ver [alcance](09-Alcance-y-Casos-De-Uso.md) y [validación documental](11-Validacion-Documental.md). No equivale a aprobación de commits finales ni ejecución remota de CI.


## Revisión histórica FROM_EMAIL — 2026-09-17

Repositorios afectados: MiApp.Models, MiApp.DTOs, MiApp.Repository, MiApp.Services, DocuArchi.Api y DocuArchiCore. Documentación dependiente actualizada: SCRUM-242 y SCRUM-244. El DDL sigue centralizado en tests/EmailRepository.Tests/Database/schema.sql; no existe el antiguo SQL suelto.

Estado: implementación local validada, sin publicación ni despliegue. Detalle de pruebas y limitaciones en 05-Pruebas.md; compatibilidad y claves históricas en 04-Implementacion.md. Broker durable, worker de envío y autenticación HTTP viva no se certifican en esta revisión.
