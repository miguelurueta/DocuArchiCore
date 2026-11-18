# Arquitectura Email contrastada con implementación

Fecha de revisión: 2026-11-18. Objeto: código de trabajo actual de Email asociado a SCRUM-242/244/245/246. No certifica los SHAs remotos ni sustituye revisiones de publicación. No se modificó lógica de aplicación.

## Alcance y fuentes

| Repositorio | Alcance revisado | Responsabilidad |
|---|---|---|
| DocuArchi.Api | `Controllers/Email/**/*.cs`; `Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs`, `EmailConfigurationExtensions.cs`, `HttpEmailAttachmentContextAccessor.cs` | Endpoint, registro de servicios, perfil privado y contexto de adjuntos |
| MiApp.Services | `Service/Email/**/*.cs` | Despacho, idempotencia, broker, Worker, recuperación, salud, proveedores, almacenamiento y antivirus |
| MiApp.Repository | `Repositorio/Email/**/*.cs`; `Repositorio/DataAccess/DapperCrudEngine.cs`, `.Transactions.cs`, `.Despacho.cs`, `.Dispatch.cs` | Consultas y escrituras Email, contratos QueryOptions y motor transaccional reutilizado |
| MiApp.DTOs | `DTOs/Email/**/*.cs`; `DTOs/Utilidades/AppResponses.cs`; `DTOs/Errors/AppError.cs` | Solicitudes, resultados, errores y sobre de cola; incluye DTOs existentes sin endpoint conectado |
| MiApp.Models | `Models/Email/**/*.cs` | Modelos persistentes, anotaciones de tablas y columnas |
| DocuArchiCore | Esta carpeta, `Tools/documentation-tests`, pruebas de documentación en `tests/EmailRepository.Tests` y workflows multirepo existentes | Coordinación, documentación y comprobación automática; no es otro Worker desplegado |

Lista exhaustiva de archivos y declaraciones del alcance: [07-Inventario-Email-Completo.md](07-Inventario-Email-Completo.md). `email-source-inventory.json` contiene los símbolos y huellas de fuentes normalizadas UTF-8/LF. Los tipos parciales conservan los archivos donde se declaran. Las funciones locales incluyen el método contenedor en su identidad. Los DTOs con el mismo nombre en espacios de nombres distintos se distinguen por su nombre cualificado.

Los métodos genéricos del motor Dapper se inventarían estructuralmente; la revisión funcional se concentra en sus rutas utilizadas por Email. No se afirma revisión funcional exhaustiva de todos los consumidores de ese motor.

Se comprobaron además los enganches en `DocuArchi.Api/Program.cs`: AddPrivateEmailConfiguration, AddEmailDispatchEngine, AddAuthentication/AddJwtBearer, UseAuthentication, UseAuthorization y MapControllers. Esta comprobación puntual no amplía el inventario a todos los módulos registrados por Program.

## Convención explícita de diagramas

- `[CODE]`, identificador `code_…`: clase o interfaz real con nombre totalmente cualificado, repositorio, archivo y símbolo Roslyn. Se resuelve contra fuente. Los métodos llamados deben pertenecer al receptor y coincidir en sobrecarga, parámetros, tipos y retorno.
- `[EXTERNAL]`, identificador `external_…`: usuario, host, SDK/callback o sistema fuera del código de negocio revisado. Se describe su papel; no se inventa una implementación local. Única exclusión de resolución junto con los conceptos.
- `[CONCEPT]`, identificador `concept_…`: regla, estado, decisión o almacenamiento conceptual. No representa un método. Las condiciones `alt`, `opt`, `loop` y las notas explican comportamiento revisado manualmente.

Las flechas continuas hacia CODE en secuencias son llamadas con firma exacta; las discontinuas son resultados, no nuevas funciones. Los nombres totalmente cualificados evitan ambigüedad. Un tipo referenciado no puede convertirse en externo solo para eludir la resolución: las etiquetas, identificadores, bindings y símbolos deben coincidir. Los estados inicial/final de Mermaid son pseudoelementos, no componentes de código.

`email-diagrams.json` vincula nodos, llamadas y referencias; el validador tiene además una lista independiente de nueve archivos requeridos. Eliminar un diagrama y su entrada del manifiesto también falla. La trazabilidad legible aparece debajo de cada diagrama.

## Flujo implementado

`ControladorCorreo.EnviarAsync` recibe JSON autenticado en `POST /api/correo/enviar`, valida el contexto y llama a `IServiceDespachoCorreo.SolicitarEnvioAsync`. `ServicioDespachoCorreo` valida solicitud, catálogos, remitente de empresa, referencias de adjuntos e idempotencia; persiste antes de publicar mediante `IServicioColaCorreo` y `IMessageBus`.

`AzureServiceBusMessageBus` crea `ServiceBusClient` con `EmailQueueOptions.ConnectionString` y usa `QueueName`. No usa actualmente `FullyQualifiedNamespace` para autenticación administrada. `LogicalQueueName=email-dispatch` es una identificación lógica; el nombre físico viene de configuración. El literal `correo.enviar.v1` de telemetría no debe confundirse con una cola fija obligatoria.

Con `UseAzureServiceBus=true`, `EmailServiceCollectionExtensions` registra `AzureServiceBusMessageBus`, `AzureServiceBusEmailConsumer`, `EmailDispatchWorkerHostedService` y `EmailOutboxRecoveryWorker`. Los hosted services se ejecutan dentro del proceso que los hospeda (actualmente API); no hay un proyecto Worker independiente que se conecte a otra API por HTTP. Con false, usa `MessageBus` en memoria y `NoOpConsumidorMensajes`; no existe consumo durable en esa rama. `TryAdd` permite implementaciones previas del host: el registro por defecto no prueba que no haya reemplazos.

El consumidor deserializa V1, coteja IDs, crea un scope y llama a `ProcesadorMensajeCorreo.ProcesarAsync`. El procesador lee el Outbox, coteja el sobre, adquiere CAS con estado/intento esperados, verifica el manifiesto completo y llama al proveedor. El consumidor es quien conserva el lock y decide Complete, Abandon o DeadLetter. `AzureServiceBusMessageBus.AckAsync/NackAsync` lanzan NotSupportedException; no son la ruta de settlement del Worker.

La persistencia usa `RepositorioCorreo` → `IDapperCrudEngine` / `IDapperCrudDispatchTransactionEngine` → `DapperCrudEngine` / `QueryOptions`. Los INSERT de despacho usan una conexión y transacción con rollback, validación de tablas InnoDB e índice UNIQUE completo de idempotencia. Las escrituras de estado usan filtros de CAS. El motor y los modelos conservan nombres de tablas reales; la tabla de columnas completa está en el inventario.

## DA, WF, remitentes e idempotencia

`EmailDispatchOptions.DefaultDbAlias` es el destino. `AcceptedSourceDbAliases`, vacío por defecto, admite explícitamente orígenes adicionales; el perfil de prueba configura WF y destino DA. El alias no viene del JSON, sino del claim `defaulalias`. La empresa procede de `emp`; el contexto de adjuntos añade `usuarioid`/`uid` y conserva el alias de origen. Configurar DA/WF no significa que todo host tenga esa configuración.

El servicio consulta remitentes activos de `ra_email_configuracion_empresa` por `id_empresa`, `estado=1` y, si se suministra, `from_email`; recupera hasta dos para detectar ambigüedad. `FromEmail` es selector, no permiso para suplantar remitente. `FromName` legado no reemplaza `nombre_remitente` de la empresa. `EmailAcsOptions.SenderAddress` es compatibilidad: ACS usa el remitente persistido.

La clave persistida incluye empresa y hash de la clave de solicitud; el origen enrutado se añade al contenido del hash. La comparación de idempotencia incorpora contenido de entrega y manifiesto de adjuntos, y en modo estricto también presentación/nombres. La sobrecarga antigua sin empresa delega con empresa cero y falla; no debe presentarse como camino funcional alternativo de despacho autenticado.

## Adjuntos y almacenamiento

`PrepareAsync` es una operación interna. Una fuente confiable debe autorizar y abrir el documento antes de copiar. La DI por defecto conserva `DeniedEmailAttachmentSource`: no se implementó aquí el autorizador del gabinete o de cada trámite. Las pruebas pueden suministrar otra fuente explícita; no convierte esa fuente de prueba en autorización documental de producción.

`FileEmailAttachmentStore` genera una referencia de 32 hex, escribe `<referencia>.bin` y `<referencia>.json` en `StorageRoot`, comprueba límite/nombre/MIME/contexto, calcula SHA-256 y consulta el antivirus. El JSON conserva contexto y metadatos preparados. No escribe en el gabinete original ni acepta rutas/URLs del request como referencias. Rechaza enlaces/reparse points en su resolución.

La solicitud pública lleva `Adjuntos: IReadOnlyList<string>`. Al despachar se compara el contexto, se verifican los archivos y se registran filas de `ra_email_outbox_adjunto`; Outbox guarda `cantidad_adjuntos` y `hash_manifiesto_adjuntos`. La cola V1 transporta IDs/referencias funcionales, no binarios. El Worker verifica número, pertenencia al Outbox, orden, manifiesto, tamaño y SHA-256; no omite silenciosamente un archivo defectuoso.

`ClamAvEmailAttachmentScanner` admite PDF con firma `%PDF-`, stream seekable y tamaño permitido; habla INSTREAM con ClamD en dirección loopback y timeout. No instala antivirus y no hace una nueva consulta ClamD al leer el archivo ya preparado: `ReadVerifiedAsync` comprueba tamaño/hash. No se implementó borrado automático de adjuntos persistidos. El cleanup del catch de preparación solo intenta retirar archivos nuevos de una preparación fallida; no es una política de retención.

## Proveedores, estados y errores

ACS usa `EmailClient.SendAsync(WaitUntil.Started, …)`, sin reintentos de transporte del cliente. Su resultado de éxito contiene el ID de operación inicial. `ENVIADO` significa aceptación registrada, no confirmación final de entrega, apertura ni certificación. No hay webhook activo en el alcance para completar esos estados.

`CertimailEmailProvider` implementa el contrato y devuelve fallo permanente con `CERTIMAIL_INTEGRATION_BLOCKED`: no llama a Certimail. En el procesador, el rechazo genérico del proveedor se proyecta como `EMAIL_PROVIDER_REJECTED`; no se supone que ese código original se persista sin transformación. Los DTOs Webhook/Evidencia/DLQ definidos y los métodos de repositorio correspondientes no prueban un flujo de integración certificado.

Los estados realmente usados se muestran en `Diagramas/03-Estados.md`. Rechazo confirmado puede producir REINTENTO/FALLIDO; excepción tras invocar proveedor o envío sin persistencia confirmada produce ENVIO_INCIERTO. Recuperación no reenvía automáticamente un ENVIANDO vencido, sino que lo marca incierto. El contador Intento es también versión durable de CAS/recuperación, no el número exacto de llamadas al proveedor.

La respuesta HTTP tras publicar conserva ENVIANDO por compatibilidad, mientras el CAS de publicación intenta persistir PUBLICADO; un fallo de ese CAS puede dejar otro estado persistido. Los diagramas separan ambos conceptos. La cancelación de OTP antiguos se representó con FALLIDO y código auditado, no con un estado CANCELADO inexistente.

## Pendientes o límites de verificación

1. La prueba estructural no demuestra por sí sola fidelidad conductual ni cobertura exhaustiva de casos de uso. Las ramas se contrastaron manualmente con fuente; sus pruebas funcionales previas son evidencia separada.
2. No se reenvían correos, no se consulta Azure ni se cambia DB en esta revisión. No certifica disponibilidad actual de Azure, credenciales, antivirus o volumen de otro servidor.
3. No se inspeccionó funcionalmente todo el sistema: frontend, autenticación completa, otros controladores de documentos/Workflow, implementación completa de DBconexion, resolvedores globales de gabinete y todos los consumidores de Dapper quedan fuera. Sus fronteras se señalan; no se declara cobertura total de esos módulos.
4. Certimail externo, callbacks webhook, evidencia certificada y reproceso público de DLQ no están conectados en este módulo; no se dibujan como implementados.
5. Los cambios locales no son la composición remota publicada. La revisión y CI de entrega sobre SHAs definitivos siguen pendientes; el bloqueo de facturación de GitHub no queda resuelto por estas pruebas locales.

Comandos y resultados actuales: [44-Prueba-Automatica-Documentacion.md](44-Prueba-Automatica-Documentacion.md).
