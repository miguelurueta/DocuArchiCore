# StorageProcessingAdministrativeReadRepository

Repo: **MiApp.Repository**. Ruta: `Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs`.

Lecturas administrativas acotadas de intención/perfil/motor; no conceden permiso al texto.

[Índice](README.md) · [Inventario completo](../04-Funciones.md) · [Contrato HTTP](../05-Contratos-Api.md)

## IStorageProcessingAdministrativeReadRepository.ConsultarIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>
```

**Responsabilidad:** Busca intención por ID dentro de la base autenticada.

**Validaciones y comportamiento:** Valida ID y consulta dentro del scope sin conceder acceso al contenido; ausencia devuelve null conforme al retorno XML.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado. |
| intentId | Identificador positivo de intención. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>`. Registro del ámbito o null; no autoriza contenido ni devuelve DTO HTTP.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository.ConsultarIntencionAsync`0(:StorageProcessingScope,:long,:CancellationToken)``; hash miembro `3df531a6ea8ebab8f06fb65d5311d2b0361d626c4f9be9f79e8beb610cc825db` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeReadRepository.ConsultarIntencionesAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionesAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, status: string?, page: int, pageSize: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPage>
```

**Responsabilidad:** Consulta una página de intenciones del gabinete y ámbito indicados por el servidor.

**Validaciones y comportamiento:** Aplica filtros parametrizados de scope/gabinete/documento/estado y offset acotado; incluye scope explícito también en COUNT. Devuelve modelos internos que aún requieren proyección segura.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, status: string?, page: int, pageSize: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado de base. |
| cabinet | Gabinete canónico previamente autorizado para administración. |
| documentId | Identificador documental opcional. |
| status | Estado de intención opcional del catálogo vigente. |
| page | Página desde uno. |
| pageSize | Tamaño de página entre uno y cien. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPage>`. Página interna y total acotados al mismo filtro de ámbito; el servicio elimina campos privados.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository.ConsultarIntencionesAsync`0(:StorageProcessingScope,:string,:long?,:string?,:int,:int,:CancellationToken)``; hash miembro `aa279a8641705f4a90b9be7829510bf21430f8bc5b26c34c09083b225a3b75bc` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeReadRepository.ConsultarMotorConfiguradoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarMotorConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>
```

**Responsabilidad:** Consulta el motor interno asociado al perfil sin publicar configuración ejecutable.

**Validaciones y comportamiento:** Lee por ID el motor configurado del mismo ámbito para comprobar perfil/motor; no expone su configuración privada a HTTP.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado. |
| engineId | Identificador derivado del perfil interno. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>`. Motor interno o null, preservando la causa de los fallos de datos.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository.ConsultarMotorConfiguradoAsync`0(:StorageProcessingScope,:long,:CancellationToken)``; hash miembro `029bbd29263114a9dcacd97d327710581f93670f130d92d18223a9632d06aa21` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## IStorageProcessingAdministrativeReadRepository.ConsultarPerfilConfiguradoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarPerfilConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>
```

**Responsabilidad:** Consulta por clave exacta un perfil de la base sin aplicar selección por extensión de archivo.

**Validaciones y comportamiento:** Lee perfil de la base por clave, sin filtrar extensiones/origen de una petición de procesamiento; conserva fallos del store y permite validar política sin iniciar extracción.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado. |
| profileKey | Clave configurada por el administrador. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>`. Perfil interno o null; no se serializan sus opciones técnicas a HTTP.

**Errores/excepciones:** Contrato de la implementación: ausencia/null o bool se conserva según retorno; códigos controlados y propagación de causa según05/08 y persistencia.

**Dependencias:** Tipos/colaboradores indicados en parámetros y03; sin dependencias de constructor adicionales declaradas para este propietario. Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.IStorageProcessingAdministrativeReadRepository.ConsultarPerfilConfiguradoAsync`0(:StorageProcessingScope,:string,:CancellationToken)``; hash miembro `7fe008e6c8bd4237e245cdc9ed0b86999c0aa3a8146f8eca5f2e3b0b6788d7c6` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeReadRepository..ctor

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
.ctor(store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore): No aplica
```

**Responsabilidad:** Usa consultas parametrizadas del store existente para lecturas administrativas.

**Validaciones y comportamiento:** Inyecta el store existente para consultas acotadas de intención/perfil/motor; no resuelve permisos ni inicia IO en el constructor.

**Parámetros:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore.

| Parámetro | Significado real |
|---|---|
| store | Persistencia transaccional Dapper con propagación de causa. |

**Retorno:** `No aplica`. No retorna un valor; compone dependencias o el registro con los parámetros declarados.

**Errores/excepciones:** La construcción compone dependencias; no promete acceso a datos ni aceptación HTTP. Fallos de uso se describen en los métodos.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository.primary(:StorageProcessingStore)``; hash miembro `4fa6582c9a14a74bfb350c9842089f8bc3b2fe1fe56e24d6579c85de8af1a9d7` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeReadRepository.ConsultarIntencionAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>
```

**Responsabilidad:** Busca intención por ID dentro de la base autenticada.

**Validaciones y comportamiento:** Valida ID y consulta dentro del scope sin conceder acceso al contenido; ausencia devuelve null conforme al retorno XML.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, intentId: long, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito acreditados. |
| intentId | ID positivo de intención. |
| cancellationToken | Cancelación de la consulta. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntent?>`. Registro visible por ámbito o null.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_PAGE_INVALID, STORAGE_PROCESSING_INTENT_INVALID, STORAGE_PROCESSING_PROFILE_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository.ConsultarIntencionAsync`0(:StorageProcessingScope,:long,:CancellationToken)``; hash miembro `1d5456fd736152951ee43a1459a4b21d7cf1124e6cfc559f1128ecd87a6775a8` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeReadRepository.ConsultarIntencionesAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarIntencionesAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, status: string?, page: int, pageSize: int, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPage>
```

**Responsabilidad:** Consulta una página de intenciones del gabinete y ámbito indicados por el servidor.

**Validaciones y comportamiento:** Aplica filtros parametrizados de scope/gabinete/documento/estado y offset acotado; incluye scope explícito también en COUNT. Devuelve modelos internos que aún requieren proyección segura.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, cabinet: string, documentId: long?, status: string?, page: int, pageSize: int, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Base y ámbito resueltos por el servidor. |
| cabinet | Gabinete canónico administrativo. |
| documentId | Documento opcional dentro del gabinete. |
| status | Estado permitido opcional. |
| page | Número positivo de página. |
| pageSize | Tamaño entre uno y cien. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingIntentPage>`. Registros internos y total del filtro; causas de DB se preservan mediante el store.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_PAGE_INVALID, STORAGE_PROCESSING_INTENT_INVALID, STORAGE_PROCESSING_PROFILE_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationHttpTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationHttpTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository.ConsultarIntencionesAsync`0(:StorageProcessingScope,:string,:long?,:string?,:int,:int,:CancellationToken)``; hash miembro `fb7363be9b7709d6393c943d86d769260b5733759fd208c0f37dee38d7c91af5` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeReadRepository.ConsultarMotorConfiguradoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarMotorConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>
```

**Responsabilidad:** Consulta el motor interno asociado al perfil sin publicar configuración ejecutable.

**Validaciones y comportamiento:** Lee por ID el motor configurado del mismo ámbito para comprobar perfil/motor; no expone su configuración privada a HTTP.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, engineId: long, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado. |
| engineId | Identificador derivado del perfil interno. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrEngineConfig?>`. Motor interno o null, preservando la causa de los fallos de datos.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_PAGE_INVALID, STORAGE_PROCESSING_INTENT_INVALID, STORAGE_PROCESSING_PROFILE_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs), [ StorageProcessingAdministrativeReadTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrativeReadTests.cs) cubren la pieza a través de sus entradas; no se afirma cobertura individual de cada helper. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository.ConsultarMotorConfiguradoAsync`0(:StorageProcessingScope,:long,:CancellationToken)``; hash miembro `5cd4f779e6571d3d1b629de86de4298b05b824ca4971fd2f885b0d0dc961f445` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.

## StorageProcessingAdministrativeReadRepository.ConsultarPerfilConfiguradoAsync

**Alcance:** Nuevo o modificado en453; revisión semántica histórica enlazada.

**Namespace:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud`. **Clase/interfaz propietaria:** `MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository`. Acceso Public.

**Firma exacta:**

```text
ConsultarPerfilConfiguradoAsync(scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default): System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>
```

**Responsabilidad:** Consulta por clave exacta un perfil de la base sin aplicar selección por extensión de archivo.

**Validaciones y comportamiento:** Lee perfil de la base por clave, sin filtrar extensiones/origen de una petición de procesamiento; conserva fallos del store y permite validar política sin iniciar extracción.

**Parámetros:** scope: MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingScope, profileKey: string, cancellationToken: System.Threading.CancellationToken = default.

| Parámetro | Significado real |
|---|---|
| scope | Ámbito acreditado. |
| profileKey | Clave configurada por el administrador. |
| cancellationToken | Cancelación de la lectura. |

**Retorno:** `System.Threading.Tasks.Task<MiApp.Models.Models.DocumentProcessing.Ocr.OcrProfileConfig?>`. Perfil interno o null; no se serializan sus opciones técnicas a HTTP.

**Errores/excepciones:** Los fallos de capas llamadas se propagan hacia la frontera correspondiente, con causa interna preservada. No serializar Exception.Message. Códigos posibles de la clase: STORAGE_PROCESSING_PAGE_INVALID, STORAGE_PROCESSING_INTENT_INVALID, STORAGE_PROCESSING_PROFILE_INVALID. Esta lista es por clase y no afirma que cada rama se emita desde este método.

**Dependencias:** store: MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingStore Las relaciones de constructor y tipos están en el inventario04.

**Observabilidad:** La correlación HTTP y el diagnóstico seguro se producen en frontera/factory (08); este método no debe publicar SQL/cuerpos/rutas. El comando durable conserva requestId cuando lo recibe.

**Pruebas que lo cubren:** [ StorageProcessingAdministrationServiceTests.cs ](../../../../../../tests/TramiteDiasVencimiento.Tests/StorageProcessingAdministrationServiceTests.cs) contienen invocación del método; eso no acredita por sí solo cobertura de todas sus ramas. Resultados runtime históricos en07; no se reejecutan por esta corrección documental.

**Compatibilidad:** Contratos nuevos son aditivos. En miembros históricos se conserva firma/semántica previa salvo la adaptación explícita de03; ver09.

**Trazabilidad semántica histórica:** ``MiApp.Repository:Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingAdministrativeReadRepository.cs:MiApp.Repository.Repositorio.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud.StorageProcessingAdministrativeReadRepository.ConsultarPerfilConfiguradoAsync`0(:StorageProcessingScope,:string,:CancellationToken)``; hash miembro `e4cf311cefc5887907d9f45c174972f44a123ef4944cf52d9415345b95d379ad` en [legibilidad-backend](../Evidencias/legibilidad-backend.json). Este hash identifica revisión histórica; no sustituye sourceDigest actual de DOC.
