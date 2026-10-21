# SCRUM-244 — Controlador de despacho de correo

Revisión publicable del 2026-10-21 contra copias limpias y SHA inmutables de main. Sustituye el borrador que describía cambios locales pendientes de SCRUM-245. No modifica lógica productiva.

## Alcance

| Repositorio | Módulo revisado | Límite |
|---|---|---|
| DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs; Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | Acción HTTP y registros existentes |
| MiApp.Services | Service/Email; Service/Email/Queue; Service/Seguridad/Autorizacion/CurrentClaim | Despacho, idempotencia, cola local y contexto; no entrega real |
| MiApp.Repository | Repositorio/Email/IRepositorioCorreo.cs y RepositorioCorreo con sus parciales | Llamadas del despacho; restantes firmas inventariadas sin revisión funcional completa |
| MiApp.DTOs | DTOs/Email/Core, DTOs/Email/Queue, AppResponses, AppMeta y AppError | Contratos reutilizados |
| MiApp.Models | Models/Email | Modelos usados por el despacho |
| DocuArchiCore | Documentación, OpenSpec, pruebas y workflows | Coordinación de esta entrega |

Inventario explícito: 32 tipos y 410 entradas en review-scope.json, diagram-contract.json y [07-Inventario-Tecnico](07-Inventario-Tecnico.md). SHA y hashes de fuentes en Evidencias/revision-local-2026-10-21.json y versiones fijadas en el build-manifest del cambio.

## Flujo real

POST /api/correo/enviar exige autenticación, valida request null/CRLF y claims defaulalias/emp. Invoca IServiceDespachoCorreo con alias recortado, empresa positiva y CancellationToken. El servicio valida contenido, resuelve remitente activo de empresa, comprueba idempotencia, persiste outbox/reserva/estado EN_COLA y publica a través de IServicioColaCorreo. No actualiza ENVIANDO. Éxito de despacho no demuestra entrega.

## Convención de diagramas

- code_* con etiqueta [code]: tipo real y vínculo a repositorio/archivo; llamadas con propietario y firma exacta. Se incluyen sobrecargas, nulabilidad, parámetros y retornos compilados.
- external_* con etiqueta [external]: actor o infraestructura externa, excluido de resolución C#.
- concept_* con etiqueta [concept]: decisión, estado o resultado conceptual, excluido de resolución C#.

Solo esas dos categorías explícitas se excluyen. No se admiten nodos implícitos. Cada Markdown tiene un bloque Mermaid; los mensajes no invocables se marcan [concept]/[external]. La vista ASCII incluye firmas inventariadas sin atribuirle sintaxis Mermaid.

## Vistas requeridas

01-Casos-De-Uso.md, 02-Secuencia.md, 03-Estados.md, 04-Clases.md, 05-Flujo-Tecnico-Completo.md, 06-Flujo-Series-Instrumento.md y 07-Flujo-Tecnico-ASCII.txt. El nombre histórico de 06 se conserva, pero representa composición de correo; el flujo de instrumentos era ajeno a SCRUM-244.

## Fronteras verificadas

La extensión registra repositorio y opciones; solo registra IServiceDespachoCorreo/IdempotencyKeyFactory si EnableDispatchService=true. No registra IServicioColaCorreo ni IMessageBus: una composición adicional es necesaria para ejecutar el despacho. MessageBus existe como bus provisional en memoria; no hay AzureServiceBusMessageBus en los SHA revisados. No se afirma un flujo desplegado completo.

Fuera de alcance: Worker, proveedores, recuperación automática, Webhooks, DLQ, almacenamiento de adjuntos y configuración productiva. El DTO de solicitud no admite adjuntos. El test documental comprueba correspondencia estructural, no fidelidad funcional completa ni todos los casos de uso de la plataforma.
