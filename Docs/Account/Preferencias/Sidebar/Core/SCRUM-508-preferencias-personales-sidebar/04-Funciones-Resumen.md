# Resumen de funciones — SCRUM-508

Lectura abreviada de [04-Funciones.md](04-Funciones.md). El inventario original conserva las firmas completas, parámetros, tipos, dependencias y referencias de evidencia.

El componente permite consultar y guardar el color y el patrón del sidebar del usuario autenticado. Resuelve su propietario de Gestión, valida la solicitud, controla la revisión y devuelve una respuesta con errores y correlación propios del componente.

## Distribución por repositorio

| Repositorio | Responsabilidad | Elementos inventariados |
|---|---|---:|
| `DocuArchi.Api` | Endpoints, filtros HTTP, autorización, registro de dependencias y Swagger. | 27 |
| `MiApp.DTOs` | Solicitud, respuesta y conversión JSON estricta. | 13 |
| `MiApp.Models` | Preferencia persistida, identidad, módulos y estados internos. | 31 |
| `MiApp.Repository` | Lectura de identidad y persistencia transaccional. | 31 |
| `MiApp.Services` | Casos de uso, acreditación del propietario, errores y AutoMapper. | 55 |
| **Total** | **Cinco repositorios.** | **157** |

Los 157 elementos comprenden **45 declaraciones de métodos, 12 constructores, 25 clases, 4 interfaces, 3 enumeraciones, 35 propiedades y 33 campos**. Los métodos declarados en interfaces también cuentan; el total no representa 157 funciones.

## Funciones principales

Las rutas se indican respecto de cada repositorio. Los enlaces abren los archivos del workspace.

| Repositorio | Componente | Métodos destacados | Ruta del archivo | Responsabilidad |
|---|---|---|---|---|
| `DocuArchi.Api` | `PreferenciaSidebarController` | `ConsultarPreferenciaSidebarAsync`, `GuardarPreferenciaSidebarAsync` | [Controllers/Account/Preferencias/Sidebar/PreferenciaSidebarController.cs](../../../../../../../DocuArchi.Api/Controllers/Account/Preferencias/Sidebar/PreferenciaSidebarController.cs) | Recibir GET/PUT autenticados y delegar en el servicio. |
| `DocuArchi.Api` | `FronteraHttpPreferenciaSidebar` | `OnResourceExecutionAsync`, `OnActionExecutionAsync`, `OnExceptionAsync` | [Infrastructure/Account/Preferencias/Sidebar/FronteraHttpPreferenciaSidebar.cs](../../../../../../../DocuArchi.Api/Infrastructure/Account/Preferencias/Sidebar/FronteraHttpPreferenciaSidebar.cs) | Rechazar selectores y cuerpos no permitidos, normalizar errores de binding y excepciones MVC. |
| `DocuArchi.Api` | `FronteraHttpPreferenciaSidebar` | `PrepararRespuestaHttpSidebar`, `CrearResultadoJsonSidebar` | [Infrastructure/Account/Preferencias/Sidebar/FronteraHttpPreferenciaSidebar.cs](../../../../../../../DocuArchi.Api/Infrastructure/Account/Preferencias/Sidebar/FronteraHttpPreferenciaSidebar.cs) | Aplicar `no-store`, correlación y serialización local del sobre HTTP. |
| `DocuArchi.Api` | `ResultadoAutorizacionPreferenciaSidebar` | `HandleAsync` | [Infrastructure/Account/Preferencias/Sidebar/ResultadoAutorizacionPreferenciaSidebar.cs](../../../../../../../DocuArchi.Api/Infrastructure/Account/Preferencias/Sidebar/ResultadoAutorizacionPreferenciaSidebar.cs) | Producir los errores de autenticación/autorización del sidebar y delegar las otras rutas al handler anterior. |
| `MiApp.DTOs` | `GuardarPreferenciaSidebarSolicitudConvertidor` | `Read`, `Write` | [DTOs/Account/Preferencias/Sidebar/GuardarPreferenciaSidebarSolicitud.cs](../../../../../../../MiApp.DTOs/DTOs/Account/Preferencias/Sidebar/GuardarPreferenciaSidebarSolicitud.cs) | Exigir los tres campos del PUT con tipos exactos y rechazar campos repetidos o adicionales. |
| `MiApp.Services` | `PropietarioSidebarService` | `ResolverPropietarioSidebarAsync`, `ObtenerClaimUnicoSidebar` | [Service/Account/Preferencias/Sidebar/PropietarioSidebarService.cs](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PropietarioSidebarService.cs) | Contrastar claims, empresa, módulo, alias, vínculo directo y vigencia del propietario. |
| `MiApp.Services` | `PreferenciaSidebarService` | `ConsultarPreferenciaSidebarAsync`, `GuardarPreferenciaSidebarAsync` | [Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs) | Coordinar consulta/guardado y validar los catálogos de color y patrón. |
| `MiApp.Services` | `PreferenciaSidebarService` | `EjecutarOperacionSidebarAsync`, `GuardarParSidebarAcreditadoAsync` | [Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs) | Ejecutar la operación acreditada y traducir los resultados internos a respuestas funcionales. |
| `MiApp.Repository` | `IdentidadSidebarRepository` | `ConsultarModulosSidebarAsync`, `ConsultarIdentidadSidebarAsync` | [Repositorio/Account/Preferencias/Sidebar/IdentidadSidebarRepository.cs](../../../../../../../MiApp.Repository/Repositorio/Account/Preferencias/Sidebar/IdentidadSidebarRepository.cs) | Leer el catálogo y las relaciones directas de identidad con proyecciones mínimas. |
| `MiApp.Repository` | `PreferenciaSidebarRepository` | `ConsultarPreferenciaSidebarAsync` | [Repositorio/Account/Preferencias/Sidebar/PreferenciaSidebarRepository.cs](../../../../../../../MiApp.Repository/Repositorio/Account/Preferencias/Sidebar/PreferenciaSidebarRepository.cs) | Consultar la preferencia del propietario acreditado. |
| `MiApp.Repository` | `PreferenciaSidebarRepository` | `GuardarPreferenciaSidebarAsync`, `GuardarParProtegidoAsync` | [Repositorio/Account/Preferencias/Sidebar/PreferenciaSidebarRepository.cs](../../../../../../../MiApp.Repository/Repositorio/Account/Preferencias/Sidebar/PreferenciaSidebarRepository.cs) | Bloquear al propietario, comprobar revisión, insertar/actualizar y confirmar la transacción. |
| `MiApp.Services` | `PreferenciaSidebarErrorCatalog` | `ResolverErrorSidebar` | [Service/Account/Preferencias/Sidebar/PreferenciaSidebarErrorResponseFactory.cs](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarErrorResponseFactory.cs) | Centralizar los códigos funcionales, mensajes y estados HTTP. |
| `MiApp.Services` | `PreferenciaSidebarErrorResponseFactory` | `CrearRespuestaErrorSidebar`, `ObtenerEstadoHttpSidebar` | [Service/Account/Preferencias/Sidebar/PreferenciaSidebarErrorResponseFactory.cs](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarErrorResponseFactory.cs) | Construir el error seguro, clasificar la causa y determinar el estado HTTP. |
| `MiApp.Services` | `PreferenciaSidebarMapping` | `RegistrarMapeoPreferenciaSidebar` | [Service/Mapping/Account/PreferenciaSidebarMapping.cs](../../../../../../../MiApp.Services/Service/Mapping/Account/PreferenciaSidebarMapping.cs) | Proyectar los cuatro campos públicos e interpretar la fecha persistida como UTC. |
| `DocuArchi.Api` | `PreferenciasUsuarioSidebarServiceCollectionExtensions` | `AgregarPreferenciasUsuarioSidebar` | [Infrastructure/DependencyInjection/PreferenciasUsuarioSidebarServiceCollectionExtensions.cs](../../../../../../../DocuArchi.Api/Infrastructure/DependencyInjection/PreferenciasUsuarioSidebarServiceCollectionExtensions.cs) | Registrar servicios, repositorios, filtros y Swagger, conservando el handler anterior. |
| `DocuArchi.Api` | `PreferenciaSidebarOperationFilter` | `Apply` | [Infrastructure/Swagger/PreferenciaSidebarOperationFilter.cs](../../../../../../../DocuArchi.Api/Infrastructure/Swagger/PreferenciaSidebarOperationFilter.cs) | Agrupar las operaciones en Cuenta.Preferencias. |
| `DocuArchi.Api` | `PreferenciaSidebarSchemaFilter` | `Apply` | [Infrastructure/Swagger/PreferenciaSidebarSchemaFilter.cs](../../../../../../../DocuArchi.Api/Infrastructure/Swagger/PreferenciaSidebarSchemaFilter.cs) | Describir el contrato OpenAPI de los DTOs. |

Las interfaces [IPreferenciaSidebarService](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PreferenciaSidebarService.cs), [IPropietarioSidebarService](../../../../../../../MiApp.Services/Service/Account/Preferencias/Sidebar/PropietarioSidebarService.cs), [IIdentidadSidebarRepository](../../../../../../../MiApp.Repository/Repositorio/Account/Preferencias/Sidebar/IdentidadSidebarRepository.cs) e [IPreferenciaSidebarRepository](../../../../../../../MiApp.Repository/Repositorio/Account/Preferencias/Sidebar/PreferenciaSidebarRepository.cs) definen los contratos entre estas responsabilidades.

## Recorrido de una petición

1. La API comprueba autenticación, transporte y formato JSON.
2. El servicio acredita al propietario mediante claims y datos del servidor.
3. En GET, el repositorio consulta la fila. Solo su ausencia real produce los valores iniciales `blue`, `none`, revisión `0` y fecha `null`; la consulta no crea filas.
4. En PUT, se valida el par completo y se compara `expectedRevision` bajo el protocolo transaccional. Una revisión obsoleta genera conflicto; el éxito requiere confirmación del commit.
5. AutoMapper produce la respuesta pública. Los errores conservan diagnóstico seguro, código funcional y correlación con `X-Request-Id`.

## Contrato y persistencia

| Aspecto | Resumen |
|---|---|
| Ruta | `/api/account/me/preferencias/sidebar`. |
| GET | Sin cuerpo; consulta la preferencia propia. |
| PUT | Recibe únicamente `sidebarColor`, `sidebarPattern` y `expectedRevision`. |
| Datos de respuesta | `sidebarColor`, `sidebarPattern`, `revision` y `updatedAt`. |
| Propietario | Se resuelve desde la identidad autenticada; no es un selector del cliente. |
| Tabla | `ra_usuario_preferencia_sidebar`, vinculada al usuario de Gestión. |
| Concurrencia | Revisión optimista y transacción con bloqueo del propietario. |
| Errores | 400 solicitud inválida; 401 autenticación; 403 acceso no acreditado; 409 conflicto; 500 fallo interno; 503 dependencia no disponible. |

Detalle en [05-Contratos-Api.md](05-Contratos-Api.md), [07-Pruebas.md](07-Pruebas.md) y [matriz de mensajes de error](Evidencias/Errores/matriz-mensajes.md).

## Alcance del inventario

La cobertura corresponde a las fuentes incluidas por `documentation-local.json`. El código histórico ajeno al alcance y las dependencias compiladas son contexto. `Program.cs` se revisó como composición de alto nivel y no se cuenta en el inventario de miembros por utilizar sentencias de nivel superior. Este resumen agrupa las responsabilidades; las firmas y el detalle exhaustivo permanecen en [04-Funciones.md](04-Funciones.md).
