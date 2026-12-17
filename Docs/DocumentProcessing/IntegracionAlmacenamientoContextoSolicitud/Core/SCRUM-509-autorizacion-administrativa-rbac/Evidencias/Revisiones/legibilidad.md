# Revisión semántica LEG — SCRUM-509

Se inspeccionaron los diffs y los métodos completos afectados de Services/API; la evidencia de comportamiento vinculada son las 439 pruebas y fuentes de Evidencias/Regresion. Esta revisión por miembro no aprueba E2E, documentación ni publicación.

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarPoliticaAsync`0(:StorageProcessingPolicyQueryDto,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. CONSULTAR; acredita antes de ResolverAmbito/lectura de políticas. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 552b2a861f72394d1dc68371c88fe20233164d668aa982abb7fe778a71b54422

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ActualizarPoliticaAsync`0(:UpdateStorageProcessingPolicyRequestDto,:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. CONFIGURAR; conserva validación, perfil, revisión optimista, SaveAsync y proyección de política. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: b21c39be3127a5d518c4baa62d4f91d86be75501ae897edec509b837c029f7bc

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ActualizarPausaAsync`0(:UpdateStorageProcessingPauseRequestDto,:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. OPERAR; conserva actualización de pausa, revisión y herencia efectiva. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: d4f781fc1ffb7bf90d07495f2bddb87bb5c0bcec916ac008a266db96a2a87656

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarIntencionesAsync`0(:StorageProcessingIntentQueryDto,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. CONSULTAR; valida y acota lectura por gabinete/paginación. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 6bd791fa7012cbf9d37419b7f8f8fefd01a47512cc4831c1a6124ee18008f72b

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarIntencionAsync`0(:long,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. CONSULTAR; conserva ámbito, invisibilidad y proyección segura. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: a23a7936f9771e90d8763e79057262a15221d4f41781ec849e7caaf23a3406a0

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.SolicitarReintentoIntencionAsync`0(:long,:RetryStorageProcessingIntentRequestDto,:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. OPERAR; conserva replay previo a verificación de versión y registro durable. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 89dd106fc663acb92775683b9c5aa6deeea71e2a6d9d08f0210fbc65546df8e4

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.IniciarBackfillAsync`0(:StartStorageProcessingBackfillRequestDto,:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. OPERAR; registra operación durable por repositorio, sin ejecutar extracción HTTP. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 64ee68172ad075ebb34eb39cc98e0fcd0cd2e0f5cb42d35f5c106b886e354362

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ConsultarOperacionAsync`0(:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. CONSULTAR; proyecta backfill/retry y checkpoint del recurso original. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 34ac9cbe69b69b2fd01f2d432050e5615717c2c453e908d76749d6b1a122d5b9

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.ReanudarOperacionAsync`0(:string,:ResumeStorageProcessingOperationRequestDto,:string,:CancellationToken)

Nombre español con Async; XML identifica parámetros y resultado reales del caso de uso. OPERAR; conserva identidad pública, replay, versión y transición durable. La diferencia funcional se limita a la capacidad exigida, comprobada por la matriz y regresión actual.

SHA256 del miembro: 2831ea2418c2dba5c9d366458594430d9525923fbd1b369651607f4c57af8157

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrationService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrationService.AcreditarAdministrador`0(:string)

Nombre español describe la comprobación y actor. Recibe la capacidad concreta y no la deriva del cliente; HasPermission precede a ResolveUsuarioIdOrThrow y a datos. XML documenta parámetro, entero devuelto y StorageProcessingException real.

SHA256 del miembro: cd50c3b669066c78d0361349f8b9eb52279634563d28e667b43ad6ad5eb4a0ab

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillService.StartAsync`0(:string,:string,:int,:string,:CancellationToken)

XML útil identifica todos los parámetros, correlación, actor, resultado durable y función de admisión. La implementación usa AcreditarOperador, no altera RunPageAsync y conserva llamadas del repositorio e interfaz existente.

Excepción de nombre (compatibility): MiApp.Services IStorageProcessingBackfillService.StartAsync/ResumeAsync es un contrato público existente, consumido por DI y coordinadores; se conserva su firma en interfaz e implementación y no se ordena renombrado histórico fuera de SCRUM-509.

SHA256 del miembro: b518e775e43d03b0221594c71a6a2cb2735a703badd2a7bb0891457fb9ee7893

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingBackfillService.ResumeAsync`0(:string,:long,:long,:string,:CancellationToken)

XML útil identifica todos los parámetros, correlación, actor, resultado durable y función de admisión. La implementación usa AcreditarOperador, no altera RunPageAsync y conserva llamadas del repositorio e interfaz existente.

Excepción de nombre (compatibility): MiApp.Services IStorageProcessingBackfillService.StartAsync/ResumeAsync es un contrato público existente, consumido por DI y coordinadores; se conserva su firma en interfaz e implementación y no se ordena renombrado histórico fuera de SCRUM-509.

SHA256 del miembro: fc5c03028605a8ea881793daf62eabeeff0612cb24ed503147db39b9e2069f50

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillService.primary(:ICurrentUserService,:IStorageProcessingIdentityResolver,:IOptions<StorageProcessingOptions>,:IOptions<StorageProcessingDispatchOptions>,:IStorageProcessingPolicyRepository,:IStorageProcessingBackfillRepository,:IStorageProcessingBackfillPreparation,:ILogger<StorageProcessingBackfillService>)

Constructor primario de StorageProcessingBackfillService: XML identifica sus ocho dependencias reales y su finalidad. Se conserva composición existente; no hay trabajo ejecutado al construirlo.

Excepción de nombre (compatibility): El constructor usa necesariamente el nombre público StorageProcessingBackfillService, ya registrado mediante IStorageProcessingBackfillService en DocumentProcessingServiceCollectionExtensions y consumido por workers existentes; cambiar el tipo excede esta migración de permisos.

SHA256 del miembro: 19218c602a0b690fd42875fcdb0c63242ae9acc1c18d738118ba3fcb2b8b2c50

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillService.AcreditarOperador`0(:string)

Nombre español indica acreditación OPERAR. XML describe requestId, actor y las dos excepciones reales; preserva SecurityException por falta de capacidad y valida correlación antes de resolver actor/base.

SHA256 del miembro: bb63341165ad113ac9ab4b7938afdf11207974fb20fa38b6f1bd0030438d364d

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillService.StartAsync`0(:string,:string,:int,:string,:CancellationToken)

XML útil identifica todos los parámetros, correlación, actor, resultado durable y función de admisión. La implementación usa AcreditarOperador, no altera RunPageAsync y conserva llamadas del repositorio e interfaz existente.

Excepción de nombre (compatibility): MiApp.Services IStorageProcessingBackfillService.StartAsync/ResumeAsync es un contrato público existente, consumido por DI y coordinadores; se conserva su firma en interfaz e implementación y no se ordena renombrado histórico fuera de SCRUM-509.

SHA256 del miembro: 7e4b4e848110f4f7c85112f2436099a1d3c95cff4ca4245d91629c93a3e6fef6

## MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingBackfillService.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingBackfillService.ResumeAsync`0(:string,:long,:long,:string,:CancellationToken)

XML útil identifica todos los parámetros, correlación, actor, resultado durable y función de admisión. La implementación usa AcreditarOperador, no altera RunPageAsync y conserva llamadas del repositorio e interfaz existente.

Excepción de nombre (compatibility): MiApp.Services IStorageProcessingBackfillService.StartAsync/ResumeAsync es un contrato público existente, consumido por DI y coordinadores; se conserva su firma en interfaz e implementación y no se ordena renombrado histórico fuera de SCRUM-509.

SHA256 del miembro: 092d40f079c1b19d11bc117a427357da6a8d64a956827ccaa48239c9797490f3

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarPoliticaAsync`0(:StorageProcessingPolicyQueryDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: CONSULTAR; acredita antes de ResolverAmbito/lectura de políticas. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 15f5d19d326c30cc588f50dddfa7a4d6a88cea95b5543d37834bfb806490092d

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ActualizarPoliticaAsync`0(:UpdateStorageProcessingPolicyRequestDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: CONFIGURAR; conserva validación, perfil, revisión optimista, SaveAsync y proyección de política. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 4603f039c8c2aa311961710b81a2e122b17bf63176b7146b925fa773753fda4a

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ActualizarPausaAsync`0(:UpdateStorageProcessingPauseRequestDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: OPERAR; conserva actualización de pausa, revisión y herencia efectiva. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: ceaf4fe2b6873acffa3b21d2361d4f0bb7dc051f391e4a42ce68be99e6bf7fda

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarIntencionesAsync`0(:StorageProcessingIntentQueryDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: CONSULTAR; valida y acota lectura por gabinete/paginación. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: c31e82951d2de71da7c3584ef402881d2562edb8ebc629dc658a8d27c0a516b6

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarIntencionAsync`0(:long,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: CONSULTAR; conserva ámbito, invisibilidad y proyección segura. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 7c546cd5c766271b4aaf139ee9914890c7630becf6d72b8ece5fed611a9aca7e

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.SolicitarReintentoIntencionAsync`0(:long,:RetryStorageProcessingIntentRequestDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: OPERAR; conserva replay previo a verificación de versión y registro durable. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 8c8e87683647b854d32f79edca4a08d5746e428bd378120a65cad858a9a4557a

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.IniciarBackfillAsync`0(:StartStorageProcessingBackfillRequestDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: OPERAR; registra operación durable por repositorio, sin ejecutar extracción HTTP. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 73b8adb9b3f6ae2532ff666643fca198ead726f03c873816b8cbfb8ee2914856

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ConsultarOperacionAsync`0(:string,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: CONSULTAR; proyecta backfill/retry y checkpoint del recurso original. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: 7ebf0784499e9dbd0f1a1d8e1e1c3f5f6b17512b19cbdcd72729b14281f9518b

## DocuArchi.Api:Controllers/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingController.cs:DocuArchi.Api.Controllers.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingController.ReanudarOperacionAsync`0(:string,:ResumeStorageProcessingOperationRequestDto,:CancellationToken)

Nombre público español con Async y XML sobre parámetros/retorno reales. El cambio añade remarks del permiso exacto: OPERAR; conserva identidad pública, replay, versión y transición durable. La acción mantiene firma, servicio y envelope; no introduce otro mecanismo de autorización.

SHA256 del miembro: f1cbcb4142dcd7ff474f9cc6ff869ea8e03b4bc9027a066ddae086f988896da8

## DocuArchi.Api:Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs:DocuArchi.Api.Infrastructure.DependencyInjection.DocumentProcessingServiceCollectionExtensions.AddDocumentProcessing`0(this:IServiceCollection,:IConfiguration)

La extensión mantiene su registro modular y parámetros reales services/config; el XML describe composición. La única nueva configuración registra el OperationFilter Swagger y no políticas de autorización ni lifetimes diferentes.

Excepción de nombre (compatibility): Contrato público de extensión DocumentProcessingServiceCollectionExtensions.AddDocumentProcessing(IServiceCollection,IConfiguration), invocado desde DocuArchi.Api/Program.cs; se conserva el nombre del módulo para mantener compatibilidad de arranque y consumidores.

SHA256 del miembro: 2f7baa0e7aef3ac0328922e42a9165c10b099480c9f31ead26cf70f012238acb

## DocuArchi.Api:Infrastructure/Swagger/StorageProcessingPermissionsOperationFilter.cs:DocuArchi.Api.Infrastructure.Swagger.StorageProcessingPermissionsOperationFilter.Apply`0(:OpenApiOperation,:OperationFilterContext)

XML describe operación y contexto reales. Verifica DeclaringType, obtiene la capacidad y agrega descripción sin modificar autorización o DTOs; las dos lecturas documentales retornan sin cambios.

Excepción de nombre (framework): Nombre impuesto por Swashbuckle.AspNetCore.SwaggerGen.IOperationFilter.Apply(OpenApiOperation,OperationFilterContext); la integración Swagger requiere implementar exactamente ese miembro.

SHA256 del miembro: 0cbc312c0189d330db298c084887fea74dfd5f13426eb9e27e564f0c15a51d59

## DocuArchi.Api:Infrastructure/Swagger/StorageProcessingPermissionsOperationFilter.cs:DocuArchi.Api.Infrastructure.Swagger.StorageProcessingPermissionsOperationFilter.ResolverPermisoAdministrativo`0(:string)

Nombre español y XML precisos sobre entrada y retorno nullable. El switch usa nameof de nueve acciones y constantes compartidas; devuelve null para cualquier otra, conservando independencia de las capacidades.

SHA256 del miembro: defbc5e840ff1d51d39d5c4744a02f36ff32d5321392e9a1f916eede29e5fc74
