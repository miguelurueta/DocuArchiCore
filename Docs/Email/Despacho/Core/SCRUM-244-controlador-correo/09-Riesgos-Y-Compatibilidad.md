# Riesgos y límites de la entrega

Esta revisión se publica contra main fijado en build-manifest.json; el borrador anterior describía checkouts locales de SCRUM-245 y queda sustituido. No se modifican controladores, servicios, DTOs ni persistencia.

| Hallazgo | Límite o seguimiento |
|---|---|
| La extensión DI no registra cola/bus y registra despacho solo bajo flag | No se acredita host de despacho completo; composición e infraestructura pertenecen a SCRUM-242/245 |
| Existe MessageBus en memoria; no AzureServiceBusMessageBus en estos SHA | No se documenta durabilidad ni entrega Azure como implementadas |
| MapStatus devuelve 500 para SENDER_NOT_FOUND, SENDER_AMBIGUOUS y PROCESS_NOT_FOUND | Se refleja fielmente; cualquier cambio funcional requiere otro alcance |
| Error helper privado y LogError(Exception) | La revisión documental no cambia ni certifica catálogo/factory ni sinks productivos |
| Clave de entrada no se prefija por empresa en main | No se atribuye el aislamiento del borrador local a la implementación integrada |
| No se actualiza ENVIANDO tras publicar | EN_COLA no demuestra ausencia de publicación ni entrega final |
| Parcial permitido según EnablePartialSuccess | No se documenta rechazo incondicional de toda dirección inválida |
| Validación del host fuera de EnviarAsync | Formato de 400/401/413 no garantizado por esta acción |

Pendientes fuera del alcance: composición y ejecución productiva de cola, Worker, proveedores, recuperación, Webhooks, DLQ y adjuntos. La revisión funcional de las restantes consultas del repositorio no es completa. Una prueba estructural no demuestra fidelidad conductual completa ni cobertura de todos los casos de uso. El E2E histórico corresponde a su snapshot; no se presenta como E2E nuevo de esta entrega documental.
