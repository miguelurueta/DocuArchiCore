# SCRUM-244 — Controlador de despacho de correo

Revisión contra los checkouts locales del 21 de octubre de 2026. Se documenta la implementación existente, incluyendo ajustes posteriores de remitente por empresa. No es una certificación del contenido de main, del PR #239 ni de producción. No se modifica lógica de aplicación.

## Alcance y repositorios

| Repositorio | Módulos revisados | Límite |
|---|---|---|
| DocuArchi.Api | ControladorCorreo y EmailServiceCollectionExtensions | Endpoint y registro DI; no se revisa todo el pipeline de autenticación |
| MiApp.Services | ServicioDespachoCorreo, idempotencia, opciones, validación opcional de buzón, claims, ServicioColaCorreo, MessageBus y AzureServiceBusMessageBus | Flujo hasta publicar; lectura de transporte; no se ejecuta entrega final |
| MiApp.Repository | IRepositorioCorreo y RepositorioCorreo (incluyendo parciales Despacho y Remitentes) | Comportamiento de las llamadas del despacho; firmas restantes inventariadas sin revisión funcional completa |
| MiApp.DTOs | Solicitud, destinatarios, respuesta, envelope de cola, AppResponses, AppMeta y AppError | Todos sus miembros declarados y atributos |
| MiApp.Models | Outbox, idempotencia, estado, remitente y catálogos de proceso/proveedor/tipo | Estructura usada por despacho; no todos sus consumidores |
| DocuArchiCore | Documentación, pruebas EmailRepository.Tests y workflow multi-repo | Coordinador; no contiene la implementación productiva del controlador |

Lista verificable de tipos y rutas: `review-scope.json`. Inventario de miembros y funciones: [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md). El test compila el controlador y su extensión DI mediante los enlaces existentes del proyecto de pruebas, y consume las bibliotecas reales con ProjectReference.

## Comportamiento observado

Único endpoint en alcance: `POST /api/correo/enviar`, `[Authorize]`, cuerpo SolicitudEnvioCorreoDto y CancellationToken. El controlador valida null, CRLF en campos de encabezado y claims `defaulalias` y `emp` (entero positivo). Delega al servicio con alias recortado e idEmpresa. El servicio valida contenido y catálogos, resuelve el remitente institucional, aplica idempotencia aislada por empresa, persiste tres entidades atómicamente y publica un envelope sin cuerpos. El éxito HTTP significa despacho aceptado/publicado o replay, no entrega del correo.

## Convención obligatoria de diagramas

Cada nodo se declara explícitamente y se clasifica en `diagram-contract.json`:

- `code_*`, etiqueta `[code]`: clase o interfaz real, vinculada por nombre completo y repositorio al inventario compilado. Las llamadas son firmas exactas (nombre, parámetros tipados y retorno); las sobrecargas tienen identificadores distintos.
- `external_*`, etiqueta `[external]`: consumidor HTTP, framework o servicio externo. No se resuelve como clase del proyecto.
- `concept_*`, etiqueta `[concept]`: decisión, resultado o estado del flujo, no símbolo C#. Tampoco se resuelve como clase.

Los mensajes de secuencia que no son invocaciones se marcan `[concept]` o `[external]`. Las únicas exclusiones de resolución son esas categorías explícitas. La sintaxis soportada se limita a nodos declarados con etiqueta, participantes con alias, clases con etiqueta y mensajes inventariados; no se permite introducir símbolos de código como nodos implícitos. Las firmas incluyen nullabilidad y Task; `ValidateClaim<T>` se invoca con T=string. Las llamadas muestran la firma de declaración; notas y casos de uso explican los argumentos efectivos.

## Inventario requerido de vistas

| Archivo en Diagramas/ | Propósito |
|---|---|
| 01-Casos-De-Uso.md | Cinco variantes del único endpoint |
| 02-Secuencia.md | Firmas exactas, participantes y alternativas |
| 03-Estados.md | Estados observables conceptuales, no enum |
| 04-Clases.md | Interfaces, implementaciones y relaciones |
| 05-Flujo-Tecnico-Completo.md | Recorrido hasta publicación |
| 06-Flujo-Series-Instrumento.md | Selección del transporte; nombre histórico conservado |
| 07-Flujo-Tecnico-ASCII.txt | Vista textual complementaria; no tiene sintaxis Mermaid |

El contenido anterior de series de instrumento archivístico era ajeno al despacho y no estaba contrastado con código. Se sustituye por componentes de correo dentro del mismo archivo para mantener enlaces. Los documentos antiguos duplicados remiten a los documentos canónicos de esta revisión.

## Elementos no verificables y fuera de alcance

No se certifican entrega ACS/Certimail, Webhooks, DLQ, recuperación en ejecución, consumidores distribuidos, configuración desplegada, acceso real a MySQL/Azure ni almacenamiento de adjuntos (el DTO no los representa). La DI contiene registros de IEmailProvider, AzureCommunicationServicesEmailProvider, CertimailEmailProvider, IEmailProviderResolver, EmailProviderResolver, IServicioCorreo, ServicioCorreo, IConsumidorMensajes, AzureServiceBusEmailConsumer, NoOpConsumidorMensajes, EmailDispatchWorkerHostedService, EmailOutboxRecoveryService y EmailOutboxRecoveryWorker: sus comportamientos quedan pendientes de revisión en sus tickets; no se presentan como flujos completados por SCRUM-244. El motor DapperCrudEngine es frontera de persistencia; no se reaudita su implementación completa.

La revisión local no resuelve por sí sola el PR #239 abierto ni la discrepancia de publicación/archivado de OpenSpec.
