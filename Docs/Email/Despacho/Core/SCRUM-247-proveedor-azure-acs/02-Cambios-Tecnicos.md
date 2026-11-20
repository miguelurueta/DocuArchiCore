# Cambios tecnicos y composicion

| Repositorio | Ruta relativa | Cambio |
|---|---|---|
| MiApp.Services | Service/Email/AzureCommunicationServicesEmailProvider.cs | Valida mediante mapper, conserva sobrecarga publicada, incorpora presupuesto de SDK y telemetria controlada; EmailAcsOptions agrega limites. |
| MiApp.Services | Service/Email/Providers/Azure/AzureCommunicationEmailMapper.cs | Interfaz y mapeo desde Outbox y bytes verificados, sin red. |
| MiApp.Services | Service/Email/Providers/Azure/AzureCommunicationHealthCheck.cs | IHealthCheck pasivo de opciones y habilitacion de broker. |
| DocuArchi.Api | Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs | Mapper TryAddSingleton; health scoped azure-email con guarda para no duplicarlo. |
| DocuArchiCore | tests/EmailRepository.Tests/Scrum247AzureProviderTests.cs | Pruebas del adaptador con SDK simulado, limites, cancelacion, concurrencia, DI y salud. |
| DocuArchiCore | Tools/documentation-tests/validate-local.mjs | Resuelve dependencia de constructor nullable contra su tipo real; acepta esquema text con referencias explicitas verificadas. |

La nueva subcarpeta Providers/Azure y nombres del mapper/health siguen la ruta y nombres del prompt validado explicitamente para este cambio. No se mueven clases historicas ni se introduce una segunda familia de proveedores. Los metodos privados nuevos/modificados tienen nombres espanoles; las interfaces publicadas y IHealthCheck conservan nombres por compatibilidad, documentados por miembro/hash.

Las dependencias Azure.Communication.Email 1.1.0 y las del proyecto se reutilizan. No hay retry con Polly, nueva transaccion, migracion, persistencia paralela ni nueva integracion Certimail. Los adaptadores de negocio DA/WF no cambian. El almacenamiento y retencion de adjuntos mantienen su comportamiento anterior.

Un cliente SDK inyectado conserva su propia configuracion; MaxRetries=0 se garantiza al crear el cliente del adaptador. La prueba de llamada unica no demuestra los intentos internos de un cliente externo arbitrario.
