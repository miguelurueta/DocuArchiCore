# StorageProcessingApiErrors

Repo: **MiApp.Services**. Ruta: `Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingApiErrors.cs`.

Catálogo controlado de códigos/mensajes/HTTP y proyección segura mediante factories previas.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## StorageProcessingApiErrors.CrearError

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors`. Acceso Public.

**Firma exacta:**

```text
CrearError<T>(code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null): MiApp.DTOs.DTOs.Utilidades.AppResponses<T>
```

**Responsabilidad:** Reutiliza la proyección segura existente y agrega etapa/operación conocidas de la ruta nueva.

**Validaciones y comportamiento:** Reutiliza factory y añade Stage/Operation conocidos; preserva causa y secundarios, elimina metadata de job irrelevante y solo agrega detalles controlados cuando conoce una causa específica.

**Parámetros:** code: string, requestId: string, stage: string, operation: string, error: System.Exception? = null.

| Parámetro | Significado real |
|---|---|
| code | Código público controlado. |
| requestId | Correlación de la petición. |
| stage | Etapa conocida del caso de uso. |
| operation | Operación conocida del controlador. |
| error | Causa principal interna, nunca serializada directamente. |

**Retorno:** `MiApp.DTOs.DTOs.Utilidades.AppResponses<T>`. Envelope seguro de error también en Production, conservando causa reconocida y fallo secundario.

**Errores/excepciones:** No expone Exception; usa descriptor/factory y agrega causas fijas conocidas cuando la factory no pudo acreditar una. Elimina JobStatus de esta superficie; conserva SecondaryFailure.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** No hay prueba directa identificada por nombre de método/tipo; las pruebas de consumidores se registran en07. Riesgo residual: no se afirma cobertura de rama ni porcentaje individual. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingApiErrors.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors.CrearError`1(:string,:string,:string,:string,:Exception?)``; hash miembro `9d82ef847b47e4e1d27516f34e4f4de3661ed9de7a00071618da1b335ef8f142` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingApiErrors.ResolverCodigoPublico

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors`. Acceso Public.

**Firma exacta:**

```text
ResolverCodigoPublico(error: System.Exception): string
```

**Responsabilidad:** Proyecta solo códigos conocidos; una excepción desconocida no se convierte en causa precisa inventada.

**Validaciones y comportamiento:** Busca código StorageProcessing conocido en la cadena; mantiene desconocido como fallback funcional y trata falta de claims sin leer mensajes crudos.

**Parámetros:** error: System.Exception.

| Parámetro | Significado real |
|---|---|
| error | Cadena interna del fallo principal. |

**Retorno:** `string`. Código público del catálogo; nunca deriva mensajes del texto crudo de una excepción.

**Errores/excepciones:** Sin excepción propia por código desconocido: recorre cadena conocida, usa CLAIMS_REQUIRED para SecurityException y REQUEST_FAILED en otro caso. No copia mensaje crudo.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** No hay prueba directa identificada por nombre de método/tipo; las pruebas de consumidores se registran en07. Riesgo residual: no se afirma cobertura de rama ni porcentaje individual. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingApiErrors.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors.ResolverCodigoPublico`0(:Exception)``; hash miembro `c94bfcc1d2e03b018e0cdd089da5e056c88842d6781a7e2d3d22c8346560eb9b` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingApiErrors.ResolverDescriptor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors`. Acceso Public.

**Firma exacta:**

```text
ResolverDescriptor(code: string): MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor
```

**Responsabilidad:** Devuelve descriptor del módulo sin cambiar el catálogo histórico de jobs.

**Validaciones y comportamiento:** Resuelve mensaje/status solo desde catálogo controlado; un código desconocido adopta fallback y no se imprime en texto libre.

**Parámetros:** code: string.

| Parámetro | Significado real |
|---|---|
| code | Código público conocido o fallback controlado. |

**Retorno:** `MiApp.Services.Service.DocumentProcessing.Core.DocumentProcessingErrorDescriptor`. Mensaje funcional seguro y HTTP status de esta superficie.

**Errores/excepciones:** Código fuera del catálogo adopta REQUEST_FAILED controlado; no deriva mensaje/status del texto de una excepción.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** No hay prueba directa identificada por nombre de método/tipo; las pruebas de consumidores se registran en07. Riesgo residual: no se afirma cobertura de rama ni porcentaje individual. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Services:Service/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingApiErrors.cs:MiApp.Services.Service.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingApiErrors.ResolverDescriptor`0(:string)``; hash miembro `6993b814e373c369b960a350f6f2e6f8f467c9f17422dcd465001c9ddc28fa25` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
