# Funciones afectadas

Firmas exactas, sobrecargas, parametros y retornos: [inventario](07-Inventario-Tecnico.md). La evidencia de revision semantica contiene id/sourceHash por miembro. Los errores y el orden de validaciones se detallan en [alcance](00-Alcance.md) y [esquema](Esquema-Flujo-Tecnico.txt).

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.AzureCommunicationServicesEmailProvider.ctor(:IOptions<EmailAcsOptions>,:ILogger<AzureCommunicationServicesEmailProvider>,:EmailClient?)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Constructores conservan sobrecarga publicada y permiten mapper opcional; validan opciones/logger y usan mapper por defecto sin capturar contexto HTTP.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.AzureCommunicationServicesEmailProvider.ctor(:IOptions<EmailAcsOptions>,:ILogger<AzureCommunicationServicesEmailProvider>,:EmailClient?,:IAzureCommunicationEmailMapper?)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Constructores conservan sobrecarga publicada y permiten mapper opcional; validan opciones/logger y usan mapper por defecto sin capturar contexto HTTP.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.SendAsync`0(:RaEmailOutbox,:CancellationToken)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Conserva IEmailProvider; valida cancelacion y manifiesto antes de delegar, evitando descartar adjuntos. XML describe rechazo local y propagacion remota.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.SendWithAttachmentsAsync`0(:RaEmailOutbox,:IReadOnlyList<EmailAttachmentContent>,:CancellationToken)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Conserva IEmailAttachmentProvider; exige conteo positivo coincidente y nombre seguro antes de delegar. No obtiene rutas ni omite bytes.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.EnviarCorreoPreparadoAsync`0(:RaEmailOutbox,:IReadOnlyList<EmailAttachmentContent>,:CancellationToken)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Valida opciones y mensaje antes del SDK; vincula cancelacion/timeout, invoca una vez, valida operation.Id y relanza con throw para preservar tipo/HTTP. Finally registra solo metadatos controlados.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.AzureCommunicationServicesEmailProvider.CrearClienteSinReintentos`0(:EmailAcsOptions)

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Selecciona cadena de conexion o endpoint/clave y fija MaxRetries=0; no registra credenciales ni altera politicas del Worker.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.EmailAcsOptions.IsValid`0()

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Conserva contrato publico: solo presencia de credenciales, sin prometer sintaxis valida o conectividad. XML y nombre historico justificados.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/AzureCommunicationServicesEmailProvider.cs:MiApp.Services.Service.Email.EmailAcsOptions.ValidarLimitesLocales`0()

Repositorio: MiApp.Services; ruta: Service/Email/AzureCommunicationServicesEmailProvider.cs.

Comprueba timeout 1..300, cuerpo positivo y asunto 1..500 sin combinar longitudes HTML/texto.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs:MiApp.Services.Service.Email.Providers.Azure.IAzureCommunicationEmailMapper.IntentarPrepararMensaje`0(:RaEmailOutbox,:IReadOnlyList<EmailAttachmentContent>,:EmailAcsOptions,out:EmailMessage?,out:string?)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs.

Interfaz e implementacion conservan firma bool con salidas message/errorCode; rechaza certificado/proveedor, traza, remitente, destinatarios completos y contenido antes de mapear bytes autorizados.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationEmailMapper.IntentarPrepararMensaje`0(:RaEmailOutbox,:IReadOnlyList<EmailAttachmentContent>,:EmailAcsOptions,out:EmailMessage?,out:string?)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs.

Interfaz e implementacion conservan firma bool con salidas message/errorCode; rechaza certificado/proveedor, traza, remitente, destinatarios completos y contenido antes de mapear bytes autorizados.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationEmailMapper.ValidarIdentificador`0(:string?,:int)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs.

Nombre y XML describen identificador presente, acotado y sin caracteres de control; no afirma autorizacion de negocio.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationEmailMapper.ValidarDireccion`0(:string?,:int)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs.

Comprueba longitud, controles y coincidencia de direccion simple mediante MailAddress; no valida existencia remota del buzon.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationEmailMapper.IntentarLeerDestinatarios`0(:string?,out:List<EmailAddress>)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs.

Lee arreglos historicos de cadenas/Email/email; no acepta parcialmente JSON ni direcciones invalidas; la lista solo se utiliza si retorna true.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationHealthCheck.primary(:IOptions<EmailAcsOptions>,:IOptions<EmailQueueOptions>)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs.

Constructor primario expresa opciones locales y broker, sin clientes SDK ni repositorio; XML documenta ambos parametros.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## MiApp.Services:Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs:MiApp.Services.Service.Email.Providers.Azure.AzureCommunicationHealthCheck.CheckHealthAsync`0(:HealthCheckContext,:CancellationToken)

Repositorio: MiApp.Services; ruta: Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs.

Contrato IHealthCheck: cancelacion propagada, Healthy deshabilitado, Unhealthy opciones invalidas, Degraded con opciones presentes; sin red ni entrega ficticia.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.

## DocuArchi.Api:Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs:DocuArchi.Api.Infrastructure.DependencyInjection.EmailServiceCollectionExtensions.AddEmailDispatchEngine`0(this:IServiceCollection,:IConfiguration)

Repositorio: DocuArchi.Api; ruta: Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs.

Conserva extension publica y registros previos, agrega mapper TryAddSingleton y health scoped con guarda idempotente; no mueve composicion a Program.cs.

Parametros y retorno: firma literal del miembro en 07-Inventario-Tecnico.md. Pruebas: Scrum247AzureProviderTests; los rechazos locales no llaman al SDK y las excepciones posteriores conservan su tipo.
