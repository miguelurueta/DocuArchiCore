# DocumentProcessingServiceCollectionExtensions

Repo: **DocuArchi.Api**. Ruta: `Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs`.

Composición scoped/opciones/hosted services; no activación automática.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## DocumentProcessingServiceCollectionExtensions.AddDocumentProcessing

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `DocuArchi.Api.Infrastructure.DependencyInjection`. **Clase/interfaz propietaria:** `DocuArchi.Api.Infrastructure.DependencyInjection.DocumentProcessingServiceCollectionExtensions`. Acceso Public.

**Firma exacta:**

```text
AddDocumentProcessing(services: Microsoft.Extensions.DependencyInjection.IServiceCollection, configuration: Microsoft.Extensions.Configuration.IConfiguration): Microsoft.Extensions.DependencyInjection.IServiceCollection
```

**Responsabilidad:** Registra servicios, repositorios y workers existentes junto a administración y consulta storage.

**Validaciones y comportamiento:** Mantiene la extensión pública de composición; registra servicios/repositorios scoped, opciones Query y correlación mediante TryAdd, preservando workers y flags existentes.

**Parámetros:** services: Microsoft.Extensions.DependencyInjection.IServiceCollection, configuration: Microsoft.Extensions.Configuration.IConfiguration.

| Parámetro | Significado real |
|---|---|
| services | Contenedor de servicios de la API. |
| configuration | Configuración del servidor, sin activaciones automáticas del procesamiento. |

**Retorno:** `Microsoft.Extensions.DependencyInjection.IServiceCollection`. El mismo contenedor con dependencias scoped y opciones del módulo.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: No hay código funcional nuevo declarado en este archivo. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingDispatchPipelineTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDispatchPipelineTests.cs), [ StorageProcessingDomainTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingDomainTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Firma pública previa usada por jobs, backfill, dispatcher o composición de Program; se preserva el contrato y se añade XML/revisión sin renombrado histórico general.

**Trazabilidad semántica histórica:** ``DocuArchi.Api:Infrastructure/DependencyInjection/DocumentProcessingServiceCollectionExtensions.cs:DocuArchi.Api.Infrastructure.DependencyInjection.DocumentProcessingServiceCollectionExtensions.AddDocumentProcessing`0(this:IServiceCollection,:IConfiguration)``; hash miembro `2eddce9000538f45adb7a5121194b42135789cc7c1f06f8764645a882907d561` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
