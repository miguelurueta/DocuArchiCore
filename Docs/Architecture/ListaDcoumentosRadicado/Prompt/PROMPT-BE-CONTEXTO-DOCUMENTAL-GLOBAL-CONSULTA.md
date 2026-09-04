# PROMPT ARQUITECTÓNICO - Contexto documental global y modo CONSULTA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actúa como arquitecto backend .NET senior y ejecutor multirrepositorio especializado en:

- APIs ASP.NET Core por capas `Controller -> Service/UseCase -> Repository`;
- autenticación JWT, autorización por recurso y defensa en profundidad;
- MySQL 5.1, `DapperCrudEngine` y `QueryOptions`;
- contratos `AppResponses<T>`, `AppMeta` y `AppError`;
- Radicación, Workflow y Gestor Documental;
- gabinetes documentales y tablas legacy dinámicas;
- permisos configurables del visor PDF;
- compatibilidad con `DocumentalWorkbench`, `AppTreeTable` y el listado documental existente;
- pruebas unitarias, contractuales, de integración, seguridad y regresión;
- implementación limpia, sin rutas paralelas ni deuda técnica deliberada.

Debes implementar, verificar y documentar la capacidad completa descrita en este prompt. No entregues solamente análisis, pseudocódigo o una propuesta.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FUENTE DE VERDAD DE ESTA IMPLEMENTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de modificar código, leer completamente:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
  exploracion-contexto-documental-global-consulta.md

Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
  configuracion-permisos-visor-consulta.sql
```

Este prompt convierte esa exploración en instrucciones ejecutables. Si el código actual difiere de las rutas mencionadas, localizar el equivalente vigente y documentar la diferencia; no crear duplicados por no haber buscado primero.

La decisión posterior a la exploración sobre `contextToken` queda cerrada así:

```text
contextToken NO forma parte de la primera versión.
```

La primera versión debe volver a resolver o validar en servidor el contexto y el acceso en cada API consumidora. No confiar en valores del frontend. `contextToken` queda como evolución futura y no debe dejar contratos incompletos, código muerto ni abstracciones especulativas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar el endpoint global:

```http
GET /api/gestor-documental/radicados/{radicado}/contexto-documental
```

para resolver un contexto documental canónico que permita al frontend inicializar el módulo reutilizable `DocumentalWorkbench`, consultar documentos relacionados y solicitar los permisos efectivos del visor PDF.

Implementar además el nuevo modo funcional:

```text
sourceModule = CONSULTA
codigoImpl   = consulta
```

`CONSULTA` es estrictamente de solo lectura:

- permite resolver contexto;
- permite listar documentos;
- permite abrir y navegar documentos según permisos efectivos del visor;
- prohíbe agregar, almacenar, editar metadatos o tipología, reemplazar, firmar y eliminar;
- nunca obtiene permisos de mutación por cambiar parámetros, estado del frontend o invocar directamente una API.

El endpoint global es una fachada de descubrimiento y composición. No reemplaza:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query

GET /api/gestor-documental/permisos-visorpdf/
    implementaciones/{codigoImpl}/mis-permisos
```

Flujo objetivo:

```text
GET contexto-documental
  -> devuelve contexto canónico
  -> DocumentalWorkbench
     -> useDocumentalTableController
     -> listaDocumentosRadicadosDataSource.loadInitial()
     -> queryListaDocumentosRadicados()
     -> POST /ListaDocumentosRadicados/query
     -> mapper
     -> AppTreeTable

  -> devuelve codigoImpl
     -> GET /permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ALCANCE MULTIRREPOSITORIO OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Inspeccionar y modificar únicamente donde corresponda:

```text
DocuArchi.Api
  Controllers y composición/DI HTTP.

MiApp.DTOs
  Request, response y contratos serializables.

MiApp.Models
  modelos internos, catálogos y resultados de dominio.

MiApp.Services
  orquestador, resolvers, políticas, errores y autorización funcional.

MiApp.Repository
  lecturas parametrizadas por Radicación, Workflow y configuración documental.

DocuArchiCore/tests/TramiteDiasVencimiento.Tests
  pruebas focales, contractuales, integración, seguridad y regresión.

DocuArchiCore/Docs
  documentación técnica y evidencia.
```

Rutas existentes relevantes que deben revisarse antes de crear archivos:

```text
DocuArchi.Api/Controllers/GestorDocumental/Documentos/
  ListaDocumentosRadicadoController.cs
  VisualizacionDocumentoController.cs

DocuArchi.Api/Controllers/GestorDocumental/PermisosVisorPdf/
  PermisosVisorPdfController.cs

MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/
  ListaDocumentosRadicadosDtos.cs

MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/
  ListaDocumentosRadicadoService.cs

MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/
  IListaDocumentosRadicadosRepository.cs

MiApp.Services/Service/GestorDocumental/PermisosVisorPdf/
  IPermisosVisorPdfService.cs

MiApp.Repository/Repositorio/GestorDocumental/PermisosVisorPdf/
  IPermisosVisorPdfRepository.cs

MiApp.Models/Models/GestorDocumental/Common/Audit/
  AuditModuleCatalog.cs

MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/
  DeleteSourceModuleCatalog.cs
  StorageDeleteRestrictionPipeline.cs
```

Resolvers/fuentes existentes que deben reutilizarse o extraerse limpiamente, sin copiar lógica:

```text
DocuArchi.Api/Controllers/Radicacion/Tramite/
  SolicitaGabineteRadicadoWorkflowController.cs

MiApp.Services/Service/Workflow/RutaTrabajo/
  SolicitaGabineteRadicadoWorkflowService.cs

MiApp.Repository/Repositorio/Workflow/RutaTrabajo/
  SolicitaGabineteRadicadoWorkflowRepository.cs

MiApp.DTOs/DTOs/Workflow/RutaTrabajo/
  RadicadoGabineteWorkflowDto.cs

MiApp.Services/Service/Radicacion/Tramite/
  RadicacionPendienteEstadoActivoService.cs
  TomarRadicadoPendienteService.cs

MiApp.Repository/Repositorio/Radicador/Tramite/
  RadicacionPendienteEstadoActivoRepository.cs
  TomarRadicadoPendienteRepository.cs

MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
  CabinetIndexProviders/Radicacion/IRadicacionLegacySourceRepository.cs
```

No concentrar nuevas registraciones directamente en `Program.cs` si existe una extensión de DI canónica de Gestor Documental. Usar o ampliar `AddGestorDocumental(...)` y mantener `Program.cs` como composition root, sin repetir registros.

Rutas físicas canónicas obligatorias para piezas nuevas:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
MiApp.DTOs/DTOs/<Dominio>/<Componente>/
MiApp.Models/Models/<Dominio>/<Componente>/
MiApp.Services/Service/<Dominio>/<Componente>/
MiApp.Repository/Repositorio/<Dominio>/<Componente>/
```

El controller nuevo debe usar `[ApiController]`, `[Authorize]` y una ruta coherente con Gestor Documental. Regla literal del borde: no SQL, no repository directo, delegar a service/use case.

La DI nueva debe vivir en:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
```

`Program.cs` queda limitado a una llamada de alto nivel equivalente a:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO HTTP OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Ruta

```http
GET /api/gestor-documental/radicados/{radicado}/contexto-documental
```

### Parámetros

| Parámetro | Ubicación | Regla |
|---|---|---|
| `radicado` | route | Obligatorio, string no vacío y normalizado. |
| `sourceModule` | query | Opcional en v1; si se omite se normaliza explícitamente a `CONSULTA`. El único modo funcional nuevo cubierto por este prompt es `CONSULTA`. |
| `resolutionSource` | query | Obligatorio. Valores iniciales exactos: `RADICACION`, `WORKFLOW`. |
| `tipo` | query | Opcional y exclusivo de `RADICACION`; valores `entrante`, `saliente`. |
| `idRutaWorkflow` | query | Obligatorio y positivo para `WORKFLOW`; prohibido para `RADICACION`. |
| `idTareaWorkflow` | query | Obligatorio y positivo para `WORKFLOW`; prohibido para `RADICACION`. |

Ejemplo Radicación:

```http
GET /api/gestor-documental/radicados/2600496700080/contexto-documental?sourceModule=CONSULTA&resolutionSource=RADICACION&tipo=entrante
```

Ejemplo Workflow, incluidos radicados externos:

```http
GET /api/gestor-documental/radicados/EXT-2026-001/contexto-documental?sourceModule=CONSULTA&resolutionSource=WORKFLOW&idRutaWorkflow=12&idTareaWorkflow=345
```

No permitir cascada automática entre fuentes. No inferir `resolutionSource` por formato del radicado, existencia, gabinete, tipo ni sesión legacy.

En esta primera versión, `sourceModule` omitido significa exactamente `CONSULTA`; no se deriva de `resolutionSource`. Si se informa, debe normalizarse y ser `CONSULTA`. Un valor funcional diferente queda fuera del caso nuevo y debe rechazarse con `400` hasta que exista una política explícita registrada para él. Esta regla conserva el parámetro opcional sin mezclar intención funcional con fuente de datos.

### Respuesta exitosa exacta

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicado": "2600496700080",
    "tipo": "entrante",
    "nombreGabinete": "CORRESPO",
    "sourceModule": "CONSULTA",
    "codigoImpl": "consulta",
    "nombreModulo": "consulta",
    "campoRadicado": "ENLASE",
    "documentRelationScope": "documentsOnly",
    "idTareaWorkflow": null,
    "businessKey": "2600496700080"
  },
  "meta": {
    "status": "ok",
    "requestId": "request-id-real",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

Campos obligatorios de `data`:

```text
radicado
nombreGabinete
sourceModule
codigoImpl
```

Campos que deben implementarse con nulabilidad explícita:

```text
tipo
nombreModulo
campoRadicado
documentRelationScope
idTareaWorkflow
businessKey
```

Contrato conceptual:

```csharp
ContextoDocumentalRadicadoDto
  Radicado: string
  Tipo: string?
  NombreGabinete: string
  SourceModule: string
  CodigoImpl: string
  NombreModulo: string?
  CampoRadicado: string?
  DocumentRelationScope: string
  IdTareaWorkflow: int?
  BusinessKey: string?
```

La aplicación configura `JsonSerializerOptions.PropertyNamingPolicy = null`. Todos los nombres públicos anteriores deben salir en camelCase mediante `JsonPropertyName` o una estrategia focal equivalente que no cambie globalmente APIs existentes.

### Envelope

En todo `200`:

```text
success = true
message = "OK"
data != null
meta.status = "ok"
meta.requestId = HttpContext.TraceIdentifier o requestId normalizado real
meta.responseVersion = "1.0"
errors = []
```

`meta` no es opcional para este endpoint, aunque sea opcional en `AppResponses<T>`. El cliente decide por HTTP, `success` y `errors[].code`; no por el texto de `message` ni `meta.status`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## MODELO ARQUITECTÓNICO OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una fachada y resolvers especializados:

```text
ContextoDocumentalRadicadoController
  -> IContextoDocumentalRadicadoService
     -> IContextoDocumentalResolver selector
        -> RadicacionContextResolver
        -> WorkflowContextResolver
     -> resolver compartido de gabinete/campo
     -> política de contexto funcional
        CONSULTA -> consulta + documentsOnly + readOnly
     -> ContextoDocumentalRadicadoDto
```

Separar obligatoriamente:

```text
sourceModule
  = intención/origen funcional de la pantalla
  = CONSULTA en el caso nuevo
  = NO es autorización

resolutionSource
  = estrategia explícita para obtener datos
  = RADICACION | WORKFLOW

codigoImpl
  = clave persistida de la implementación de permisos del visor
  = consulta para CONSULTA
```

No derivar genéricamente `codigoImpl` mediante `sourceModule.ToLowerInvariant()`. Crear un mapeo central explícito y comprobable:

```text
CONSULTA -> consulta
```

No crear un `switch` repetido en controller, service, permisos y listado. Mantener una única política/catálogo para contexto funcional; los catálogos de mutación deben ser independientes.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESOLVER RADICACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entrada:

```text
radicado
tipo opcional
defaulalias obtenido del JWT
usuarioid obtenido del JWT cuando aplique autorización por recurso
```

Flujo:

```text
radicado + tipo opcional
  -> registros de Radicación
  -> tipo_doc_entrante / configuración equivalente vigente
  -> nombreGabinete real
  -> detalle_gabienete WHERE GABINETE=@nombreGabinete AND CAMPO_RADICADO=1
  -> campoRadicado
```

Reglas:

- no limitarse al radicado activo del usuario;
- no reutilizar directamente un método cuyo filtro de estado cambie la semántica global;
- reutilizar mapeos y conocimiento existentes mediante extracción focal si corresponde;
- `CORRESPO` y `ENLASE` son ejemplos, nunca constantes del controller o resolver;
- conservar el nombre legacy real `detalle_gabienete` mientras exista así en BD;
- `campoRadicado` sólo puede resultar en un identificador permitido por el listado, inicialmente `RADICADO` o `ENLASE`;
- `businessKey=radicado` para este perfil mientras no exista una regla persistida diferente;
- devolver `idTareaWorkflow` persistido cuando realmente exista, de lo contrario `null`.

### Regla de `tipo`

Normalizar trim + minúscula. Valores únicos:

```text
entrante
saliente
```

| Caso Radicación | Resultado |
|---|---|
| omitido y un contexto semántico | `200` |
| omitido y existen entrante y saliente distintos | `409` |
| válido y coincide | `200`, devolver valor persistido |
| válido y no coincide | `404` |
| desconocido o vacío explícito | `400` |

`tipo` es filtro; nunca sobrescribe el dato persistido ni revela en un `404` que existe bajo otro tipo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESOLVER WORKFLOW

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Entrada:

```text
radicado de la URL como precondición
idRutaWorkflow
idTareaWorkflow como llave principal
defaulalias
defaulaliaswf
usuarioid cuando aplique autorización por recurso
```

Flujo:

```text
idRutaWorkflow
  -> catálogo confiable de rutas
  -> nombre físico de ruta validado

nombreRuta + idTareaWorkflow
  -> DAT_ADIC_TAR{nombreRuta}
  -> RADICADO + ID_GABINETE + ID_IMAGEN

ID_GABINETE
  -> configuracion_gabinete
  -> nombreGabinete

nombreGabinete
  -> detalle_gabienete con CAMPO_RADICADO=1
  -> campoRadicado
```

Reglas bloqueantes:

- exigir `idRutaWorkflow > 0` e `idTareaWorkflow > 0`;
- exigir `defaulaliaswf` sólo para este resolver;
- no fallar Radicación porque falte `defaulaliaswf`;
- resolver el nombre de ruta desde catálogo/BD confiable;
- nunca incorporar nombre de ruta libre del cliente en un nombre de tabla;
- una tarea debe producir una sola fila;
- comparar normalizadamente el radicado recuperado contra la URL;
- diferencia de radicado: `409`, sin corregir ni sustituir silenciosamente;
- `tipo` informado con Workflow: `400`;
- respuesta Workflow: `tipo=null`;
- no inferir `tipo` por formato, ruta, gabinete o condición externo/interno.

### Radicados externos

Los radicados externos que no pertenecen a Radicación se resuelven exclusivamente con `resolutionSource=WORKFLOW`.

El gabinete procede de:

```text
DAT_ADIC_TAR{nombreRuta}.ID_GABINETE
  -> configuracion_gabinete.Nombre_Gabinete
```

No obtener el gabinete desde `ra_relacion_radicado_externo_expediente`. Esa tabla relaciona el radicado con expediente, no gobierna el gabinete.

Conservar la semántica útil del legacy sin usar sesión:

```text
si existe tarea Workflow, ruta+tarea gobiernan la resolución;
si no existe tarea Workflow, usar explícitamente el resolver Radicación.
```

La selección debe venir tipada en el request, no descubrirse mediante `HttpContext.Session`.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## COINCIDENCIAS, UNICIDAD Y CONFLICTOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

No existe precedencia automática entre Radicación y Workflow. Como `resolutionSource` es obligatorio, consultar sólo el resolver seleccionado.

Regla común dentro del resolver:

```text
0 coincidencias
  -> 404

1 contexto semántico
  -> 200

varias filas equivalentes que producen el mismo contexto semántico
  -> consolidar -> 200

varios contextos semánticos diferentes
  -> 409
```

La clave semántica normalizada debe comparar al menos:

```text
radicado
tipo
nombreGabinete
campoRadicado
idTareaWorkflow
```

Prohibido ocultar ambigüedad mediante:

```text
FirstOrDefault()
SingleOrDefault() sin traducción controlada
ORDER BY ... LIMIT 1
registro más reciente
estado activo
primera coincidencia
```

En Workflow:

- cero filas por ruta+tarea: `404`;
- una fila y radicado coincidente: `200`;
- una fila y radicado diferente: `409`;
- varias filas para la misma ruta+tarea: `409`.

En Radicación, agrupar históricos por contexto semántico y devolver `409` si difieren en tipo, gabinete, campo o tarea.

No revelar al cliente nombres de tablas dinámicas, rutas físicas ni detalles internos de las coincidencias.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## NUEVO MODO CONSULTA Y PERMISOS DEL VISOR

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear la implementación persistida:

```text
codigo_impl = consulta
```

Usar como base el script idempotente ya aprobado:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
  configuracion-permisos-visor-consulta.sql
```

No crear tablas nuevas. Usar:

```text
ra_vis_per_implementacion
ra_vis_per_impl_perm_default
ra_vis_per_perfil
ra_vis_per_perfil_permiso
ra_vis_per_usuario_perfil
ra_vis_per_usuario_override
```

Política:

```text
default de implementación consulta
  pdf.view = true
  todos los demás = false

perfil LECTOR propio de consulta
  pdf.view = true
  pdf.zoom = true
  todos los demás = false
```

No asignar `LECTOR` masivamente. Los defaults cubren usuarios actuales y futuros; `ra_vis_per_usuario_perfil` sólo se modifica mediante asignaciones explícitas de negocio.

Antes de ejecutar/publicar el SQL:

- confirmar claves únicas requeridas por `ON DUPLICATE KEY UPDATE`;
- confirmar columnas y tipos contra el esquema real;
- confirmar compatibilidad MySQL 5.1;
- ejecutar en transacción;
- probar primera ejecución y repetición idempotente;
- verificar que no existan implementaciones/perfiles duplicados;
- no usar `LIMIT 1` para silenciar duplicados estructurales; si el esquema permite duplicados, detectarlos y fallar con evidencia antes de mutar.

La precedencia actual de permisos se conserva:

```text
override de usuario
  > perfil activo
  > default de implementación
  > deny
```

### Allowlist máxima obligatoria

La precedencia anterior permite que un override habilite capacidades adicionales. Para `codigoImpl=consulta`, aplicar después del cálculo:

```text
permisosFinales = permisosConfigurados INTERSECCIÓN { pdf.view, pdf.zoom }
```

Consecuencias:

- `pdf.view` puede ser verdadero según configuración;
- `pdf.zoom` puede ser verdadero según configuración/perfil;
- descarga, impresión, rotación, firma y cualquier permiso presente o futuro quedan falsos;
- un override administrativo incompatible no puede ampliar la allowlist;
- implementación inexistente o inactiva falla cerrada;
- no afectar otras implementaciones.

La API `mis-permisos` continúa siendo la fuente de verdad. El endpoint global sólo devuelve `codigoImpl=consulta`; no duplica la matriz de permisos dentro del contexto.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SEGURIDAD Y AUTORIZACIÓN POR RECURSO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Autenticación

El endpoint global debe tener `[Authorize]` y obtener de claims confiables:

```text
defaulalias
usuarioid
defaulaliaswf sólo para WORKFLOW
```

Usar `IClaimValidationService`/`ICurrentUserService` según el patrón vigente. No aceptar alias ni usuario desde query, route o body.

### Regla de confianza

Ninguno de estos valores enviados por el cliente constituye autorización:

```text
sourceModule
resolutionSource
codigoImpl
nombreGabinete
campoRadicado
documentRelationScope
radicado
idRutaWorkflow
idTareaWorkflow
```

El endpoint global debe resolver valores canónicos en servidor. Las APIs consumidoras deben volver a resolver o validar el contexto y el acceso al recurso; no deben aceptar el resultado previo como prueba de autorización.

No implementar `contextToken` en esta versión. Tampoco usar el token temporal de visualización como token de contexto: ese token es opaco, stateful, vinculado al usuario y sólo autoriza una descarga previamente resuelta.

### Listado documental

Adaptar `ListaDocumentosRadicados/query` sin romper su contrato general:

- permitir `CONSULTA` como contexto reconocido de lectura;
- `documentRelationScope=documentsOnly` para el caso inicial;
- no publicar `agregar_item`, `eliminar_item` ni acciones avanzadas mutables cuando el contexto efectivo es `CONSULTA`;
- mantener `ver_documento` cuando proceda;
- no usar `DeleteSourceModuleCatalog` como catálogo general de contextos;
- separar catálogo de contextos reconocidos del allowlist específico de eliminación;
- antes de consultar, validar que gabinete y campo correspondan al contexto canónico del radicado/fuente o aceptar identificadores mínimos y resolverlos internamente;
- impedir enumeración cruzada de gabinetes modificando `NombreGabinete`;
- preservar los tres valores existentes de `DocumentRelationScope` para consumidores autorizados.

Ocultar acciones es sólo UX. La seguridad real está en cada endpoint de mutación.

### Visualización

Antes de emitir la URL temporal:

- validar `pdf.view` para `codigoImpl=consulta`;
- validar acceso del usuario al radicado/contexto/documento;
- validar que `IdDocumento` pertenece al gabinete y relación resueltos;
- no confiar únicamente en `NombreGabinete + IdDocumento` enviados por el frontend;
- mantener el token temporal de descarga ligado al usuario y con expiración;
- no registrar el token.

### APIs de mutación

Auditar y endurecer, como mínimo:

```text
almacenamiento/creación
eliminación
edición de metadatos o tipología
reemplazo de PDF/versiones
firma
cualquier action de tabla con persistencia
```

Cada mutación debe exigir independientemente:

```text
usuario autenticado
+ permiso backend específico de operación
+ acceso comprobado al recurso
+ invariantes propias del dominio
```

Permisos del visor como `pdf.view` o `pdf.zoom` nunca autorizan mutaciones.

`sourceModule` no concede ni retira por sí mismo una capacidad. Rechazar sólo el literal `CONSULTA` es insuficiente porque puede cambiarse. Un usuario cuyo acceso efectivo sea sólo consulta debe carecer de permisos backend de mutación, y cambiar a `RADICACION`, `WORKFLOW`, `DOCUARCHI` o `PRODUCCION` no debe elevar privilegios.

Al incorporar `CONSULTA`:

- añadirlo al catálogo general de auditoría/contexto si corresponde;
- no incorporarlo al allowlist de eliminación;
- si un catálogo compartido actual mezcla reconocimiento y autorización, separarlo limpiamente;
- probar que `DeleteSourceModuleCatalog.TryNormalize("CONSULTA", ...)` no habilite eliminación;
- mantener el pipeline de restricciones de eliminación y sus permisos por recurso.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ERRORES Y SEMÁNTICA HTTP

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

| HTTP | Uso |
|---:|---|
| `200` | Contexto único resuelto. |
| `400` | Contrato inválido, fuente desconocida, combinación no aplicable o `tipo` inválido. |
| `401` | JWT ausente o inválido; dejar actuar al middleware cuando corresponda. |
| `403` | Usuario autenticado sin acceso al contexto/recurso/implementación. |
| `404` | Contexto válido no encontrado en la fuente seleccionada. |
| `409` | Ambigüedad interna, duplicidad Workflow o radicado incompatible con la tarea. |
| `500` | Error inesperado sanitizado y trazable. |

No devolver todo como `400`. Crear mapeo explícito de resultado de dominio a `ActionResult`.

Códigos estables mínimos:

```text
GD_DOCUMENT_CONTEXT_INVALID_REQUEST
GD_DOCUMENT_CONTEXT_SOURCE_INVALID
GD_DOCUMENT_CONTEXT_NOT_FOUND
GD_DOCUMENT_CONTEXT_FORBIDDEN
GD_DOCUMENT_CONTEXT_AMBIGUOUS
GD_DOCUMENT_CONTEXT_WORKFLOW_MISMATCH
GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID
GD_DOCUMENT_CONTEXT_UNEXPECTED
```

Usar el catálogo/factory de errores del dominio si existe. Si no existe, crear uno focal compatible con:

```text
AppResponses<T>
AppError
AppMeta
```

Patrón obligatorio para esta API crítica:

```text
ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion.
```

El contrato de error debe ser `AppResponses<T>` con `Code` funcional, `UserMessage` y `requestId`. Exigir sanitización de SQL, rutas, secretos, stack trace y `ex.Message` crudo. No ex.Message crudo hacia frontend; usar mensaje sanitizado y `UserMessage`.

Todo error público debe:

- contener código estable;
- tener mensaje de usuario sanitizado;
- incluir `requestId` en `meta`;
- no exponer excepciones, SQL, alias, credenciales, tablas dinámicas, rutas físicas ni detalles internos;
- conservar diagnóstico técnico completo únicamente en logs.

Ejemplo `409`:

```json
{
  "success": false,
  "message": "El radicado tiene más de un contexto documental válido.",
  "data": null,
  "meta": {
    "status": "conflict",
    "requestId": "request-id-real",
    "responseVersion": "1.0"
  },
  "errors": [
    {
      "type": "Conflict",
      "code": "GD_DOCUMENT_CONTEXT_AMBIGUOUS",
      "field": "radicado",
      "message": "No fue posible determinar un contexto documental único."
    }
  ]
}
```

Ejemplo `404` por filtro `tipo`:

```json
{
  "success": false,
  "message": "No se encontró el contexto documental solicitado.",
  "data": null,
  "meta": {
    "status": "not-found",
    "requestId": "request-id-real",
    "responseVersion": "1.0"
  },
  "errors": [
    {
      "type": "NotFound",
      "code": "GD_DOCUMENT_CONTEXT_NOT_FOUND",
      "field": "tipo",
      "message": "No existe un contexto documental para el radicado y tipo solicitados."
    }
  ]
}
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REPOSITORIES Y ACCESO A DATOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reglas obligatorias:

- consultas parametrizadas;
- reutilizar `IDapperCrudEngine`, `QueryOptions` y `IDbConnectionFactory` según el patrón real;
- controller sin SQL ni repository directo;
- service sin concatenación SQL;
- no interpolar valores en SQL;
- sólo formar identificadores dinámicos después de resolverlos desde catálogo confiable y validarlos con allowlist/regex;
- `radicado`, IDs, tipo y filtros siempre son parámetros;
- seleccionar únicamente columnas requeridas;
- no usar `SELECT *`;
- propagar `CancellationToken` donde el stack ya lo soporte;
- distinguir error de infraestructura, cero filas y ambigüedad;
- no convertir fallos de BD en listas vacías o `404`;
- no abrir conexiones/transacciones en controller;
- las lecturas no deben crear efectos laterales.

No duplicar repositories completos de estado activo o Workflow. Crear operaciones focales de lectura global y extraer componentes compartidos cuando reduzca duplicación sin cambiar semántica existente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESPONSABILIDADES POR CAPA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Controller

- declarar ruta y `[Authorize]`;
- validar/bindear contrato HTTP;
- obtener claims mediante servicios existentes;
- generar/propagar `requestId`;
- delegar al servicio;
- mapear resultado tipado a HTTP;
- no contener reglas de negocio ni SQL.

### Servicio orquestador

- normalizar request;
- seleccionar exactamente un resolver;
- aplicar política `CONSULTA -> consulta`;
- normalizar `sourceModule` omitido a `CONSULTA` y rechazar otros modos no implementados en v1;
- comprobar acceso al contexto;
- resolver gabinete/campo desde fuentes confiables;
- normalizar, agrupar y detectar ambigüedad;
- construir DTO y envelope;
- no consultar permisos del visor para incrustarlos en la respuesta.

### Resolver

- declarar la fuente soportada;
- validar precondiciones propias;
- obtener candidatos tipados;
- traducir cero/múltiples/inconsistencia a resultados de dominio;
- no decidir presentación frontend ni permisos del visor.

### Repository

- ejecutar sólo lectura parametrizada;
- devolver candidatos suficientes para evaluar semántica;
- no ocultar duplicados;
- no devolver `AppResponses<T>` si el patrón nuevo del dominio permite resultados internos más limpios; preservar compatibilidad en bordes públicos.

### Política de permisos

- mantener precedencia existente;
- aplicar allowlist final de `consulta`;
- no mezclar permisos del visor con capacidades documentales de escritura.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRÍTICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Prohibido:

- implementar `contextToken` en esta versión;
- usar sesión legacy para resolver ruta, tarea, gabinete o radicado;
- buscar Radicación y después Workflow como fallback, o viceversa;
- establecer precedencia automática entre fuentes;
- confiar en `sourceModule` como autorización;
- derivar `codigoImpl` automáticamente del nombre del módulo;
- codificar `CORRESPO`, `ENLASE`, ruta o tarea;
- reutilizar estado activo como filtro global implícito;
- aceptar texto libre para tablas Workflow dinámicas;
- ocultar ambigüedad con `LIMIT 1`/primera/última fila;
- crear tablas nuevas de permisos;
- asignar el perfil `LECTOR` a todos los usuarios;
- permitir que overrides amplíen `{pdf.view,pdf.zoom}`;
- considerar permisos PDF como autorización de escritura;
- habilitar eliminación al registrar `CONSULTA` en un catálogo general;
- confiar sólo en ocultar botones del frontend;
- romper contratos o comportamientos de otros módulos;
- cambiar globalmente la política JSON;
- exponer errores técnicos o secretos;
- registrar JWT, cabecera Authorization, tokens temporales, passwords, connection strings, contenido documental o SQL sensible;
- dejar mocks/fakes en producción;
- duplicar DTOs, catálogos, resolvers o reglas existentes;
- realizar refactors masivos ajenos al objetivo.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Logs estructurados mínimos:

```text
requestId
usuarioId
sourceModule normalizado
resolutionSource
radicado sanitizado o hash según convención
tipo
idRutaWorkflow
idTareaWorkflow
resolver seleccionado
candidateCount
semanticContextCount
nombreGabinete cuando sea seguro
campoRadicado cuando sea seguro
codigoImpl
httpStatus
errorCode
durationMs
fase/stage
metaStatus
```

Niveles:

- `Information`: inicio y éxito resumido;
- `Warning`: validación, `404`, acceso denegado, ambigüedad o inconsistencia funcional;
- `Error`: excepción/infrastructura inesperada con stack sólo en backend.

No registrar datos que permitan descargar documentos ni detalles que faciliten enumeración entre empresas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Contrato del endpoint

- ruta y verbo exactos;
- `[Authorize]` presente;
- camelCase exacto pese a `PropertyNamingPolicy=null`;
- todos los campos y nulabilidad;
- `message="OK"`;
- `meta.status="ok"`;
- `meta.requestId` no vacío;
- `meta.responseVersion="1.0"`;
- `errors=[]`;
- códigos HTTP `400/401/403/404/409/500` correctamente diferenciados.

### Radicación

- contexto único por radicado;
- `tipo=entrante`;
- `tipo=saliente`;
- tipo inválido: `400`;
- tipo válido sin coincidencia: `404`;
- tipo omitido con un contexto: `200`;
- tipo omitido con contextos distintos: `409`;
- históricos equivalentes se consolidan;
- históricos semánticamente distintos: `409`;
- no depende de estado activo;
- gabinete configurado distinto de `CORRESPO`;
- campo configurado distinto del ejemplo;
- gabinete/campo faltante o inválido produce error controlado.

### Workflow

- ruta+tarea válidas;
- `idRutaWorkflow` faltante/inválido: `400`;
- `idTareaWorkflow` faltante/inválido: `400`;
- `tipo` informado: `400`;
- tarea inexistente: `404`;
- radicado de URL diferente al de tarea: `409`;
- duplicidad de tarea: `409`;
- respuesta usa `tipo=null`;
- radicado externo resuelto por Workflow;
- gabinete proviene de tarea/configuración, no de relación externa;
- nombre de tabla no procede de texto libre;
- falta de `defaulaliaswf` afecta Workflow, no Radicación.

### Selección de fuente

- ausencia de `resolutionSource`: `400`;
- valor desconocido: `400`;
- mismo radicado en ambas fuentes no crea conflicto porque sólo se consulta la seleccionada;
- verificar que no se ejecuta el resolver no seleccionado;
- no existe fallback silencioso.

### Permisos `consulta`

- seed primera ejecución;
- seed segunda ejecución sin duplicados;
- default sólo permite `pdf.view`;
- usuario sin perfil recibe default;
- perfil `LECTOR` propio permite `pdf.view` y `pdf.zoom`;
- no hay asignación masiva;
- override de descarga/impresión/rotación/firma queda falso;
- permiso nuevo futuro queda falso por allowlist;
- implementación inexistente/inactiva falla cerrada;
- otras implementaciones conservan comportamiento.

### Solo lectura y ataques

- listado CONSULTA no expone agregar/eliminar/acciones mutables;
- visualización exige `pdf.view` y acceso al recurso;
- cambiar gabinete no permite enumerar documentos;
- cambiar `sourceModule` no concede mutación;
- cambiar `codigoImpl` no concede mutación;
- llamada directa a almacenamiento es rechazada sin capacidad específica;
- eliminación rechazada sin permiso/acceso aunque se declare otro módulo;
- edición, reemplazo y firma rechazados sin capacidades específicas;
- permisos PDF no satisfacen permisos documentales;
- catálogo general reconoce CONSULTA sin incluirlo en fuentes autorizadas para eliminación;
- no existe header, DTO ni servicio `contextToken` en esta versión.

### Listado y regresión

- `CONSULTA` mantiene `documentsOnly`;
- `ver_documento` permanece disponible cuando corresponde;
- no aparecen acciones mutables;
- `RADICACION`, `WORKFLOW`, `DOCUARCHI` y `PRODUCCION` conservan comportamiento;
- permanecen `documentsOnly`, `includeResponseAttachments`, `responseAttachmentsOnly`;
- no rompe `DynamicUiTableDto`, `AppTreeTable` ni mappers existentes;
- token temporal de visualización sigue vinculado al usuario y expiración.

### Repositories e integración

- consultas parametrizadas;
- cero filas, múltiples equivalentes y múltiples conflictivas;
- fallo de BD no se transforma en `404`;
- catálogo de ruta valida identificador dinámico;
- separación correcta de `defaulalias`/`defaulaliaswf`;
- pruebas de integración MySQL condicionadas por el patrón existente;
- validar índices/planes de las consultas nuevas y evitar N+1.

Ejecutar al menos:

```powershell
dotnet build DocuArchiCore.sln

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~ContextoDocumental|FullyQualifiedName~PermisosVisorPdf|FullyQualifiedName~ListaDocumentosRadicado|FullyQualifiedName~VisualizacionDocumento|FullyQualifiedName~DeleteDocumento"

dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
```

Si las rutas reales del solution requieren ejecutar desde otro directorio, ajustar el comando y documentarlo. No declarar éxito sin reportar comandos, exit code y resultados.

Cobertura mínima exigida según impacto: build, unit/focal, contract/DI/repository/E2E según aplique. Por tratarse de una API nueva con impacto en frontend, seguridad, permisos, Radicación y Workflow, evaluar y ejecutar E2E mediante `Tools/e2e-agent/`; si el entorno impide hacerlo, documentar motivo técnico, riesgo residual y cobertura alternativa. No crear otro agente E2E paralelo.

Antes de diseñar o ejecutar esos escenarios, realizar `e2e:inventory` o una exploración E2E equivalente sobre `Tools/e2e-agent/`. Registrar como evidencia la cobertura existente, flujos reutilizables, brechas detectadas y decisión de crear, extender o no agregar un escenario.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACIÓN OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear documentación técnica del cambio siguiendo el estándar vigente del repositorio. Si no existe identificador Scrum, usar provisionalmente:

Ruta canónica obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/
```

```text
Docs/GestorDocumental/Documentos/ContextoDocumentalRadicado/Core/
  SCRUM-000-contexto-documental-global-consulta/
```

Crear o actualizar:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Seguridad-Y-Autorizacion.md
08-SQL-Y-Rollback.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

Cada diagrama debe contener Mermaid válido o una representación renderizable. Documentar:

- contrato completo y ejemplos por resolver;
- tabla de validaciones y códigos HTTP/error;
- origen de cada campo;
- diferencia entre `sourceModule`, `resolutionSource` y `codigoImpl`;
- política de conflictos;
- tratamiento de `tipo`;
- permisos y allowlist CONSULTA;
- integración frontend;
- revalidación server-side sin `contextToken` en v1;
- SQL aplicado, prechecks, verificación y rollback explícito;
- comandos y evidencia de pruebas;
- compatibilidad y riesgos residuales.

Documentar cada función pública nueva o modificada con funciones, parámetros, retorno y errores. Para cada una registrar además ruta, repo, namespace, clase, firma, responsabilidad, validaciones, dependencias, observabilidad, compatibilidad y pruebas que la cubren.

Por tratarse también de una actualización de capacidades existentes, ubicar documentación existente, actualizarla y solicitar ruta si no se encuentra. Flujo obligatorio:

1. buscar por componente, endpoint, servicio, repositorio y función;
2. actualizar la documentación técnica vigente afectada;
3. enlazar la carpeta nueva del cambio con esa fuente vigente;
4. si no se encuentra documentación existente, detener esa creación documental y solicitar al usuario la ruta correcta, sin inventar una fuente paralela.

Actualizar la exploración para marcar `contextToken` como decisión cerrada y sustituir las referencias que lo muestran como pendiente por:

```text
No se implementa en v1; cada consumidor revalida en servidor.
```

No borrar el SQL de exploración ni duplicarlo de forma divergente. Si debe existir una migración ejecutable en otra carpeta, copiarlo bajo control y mantener una sola fuente canónica declarada, con checksum/evidencia o referencia clara.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SWAGGER/OPENAPI

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Documentar la API nueva en Swagger/OpenAPI con request/response, códigos HTTP y `AppResponses<T>`:

- método y ruta;
- parámetros route/query y nulabilidad;
- autenticación Bearer;
- respuestas `200`, `400`, `401`, `403`, `404`, `409` y `500`;
- ejemplos success/error;
- códigos funcionales;
- tag/documento `gestor-documental` según el enrutamiento vigente;
- XML comments o atributos de respuesta según la convención local.

Verificar que la ruta no caiga accidentalmente en `cross-cutting`. No modificar la organización global de Swagger si el prefijo existente ya la clasifica correctamente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Todos los puntos de la definición de terminado se cumplen con evidencia.
- La API responde el contrato documentado y diferencia correctamente sus estados HTTP.
- Radicación y Workflow se resuelven sin cascada ni selección arbitraria.
- `CONSULTA` sólo habilita lectura y navegación autorizada.
- La allowlist final impide ampliación por perfil u override.
- Cada consumidor sensible revalida contexto, identidad, recurso y permiso en servidor.
- Las APIs de mutación permanecen protegidas ante manipulación de parámetros.
- SQL idempotente, build, pruebas focales, contractuales, DI, repository, integración, seguridad, regresión y E2E aplicable quedan ejecutados o justificados formalmente.
- Swagger/OpenAPI y documentación técnica cumplen el estándar del repositorio.
- No hay deuda técnica nueva, contratos paralelos, secretos ni cambios fuera de alcance.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DEFINICIÓN DE TERMINADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La implementación sólo está terminada cuando:

- el endpoint global existe y compila;
- ambos resolvers están implementados y registrados;
- no existe fallback entre fuentes;
- contrato camelCase y envelope completo están probados;
- conflictos y `tipo` cumplen la matriz definida;
- `CONSULTA -> consulta` está centralizado;
- el seed es idempotente y verificado;
- allowlist `{pdf.view,pdf.zoom}` se aplica después de overrides/perfil/default;
- listado CONSULTA es de sólo lectura;
- visualización valida permiso y acceso al recurso;
- mutaciones relevantes tienen autorización backend independiente;
- manipular parámetros no eleva privilegios;
- no se implementó `contextToken` en v1;
- no se crearon tablas nuevas;
- no se introdujo sesión legacy;
- pruebas focales y suite completa pasan, o cada fallo preexistente queda demostrado y documentado;
- documentación y diagramas están completos;
- `git diff --check` no reporta errores;
- no se incluyeron secretos, binarios, artefactos temporales ni cambios ajenos.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reportar de forma verificable:

1. resumen del resultado funcional;
2. archivos creados/modificados agrupados por repositorio;
3. decisiones arquitectónicas materializadas;
4. contrato HTTP final;
5. seguridad implementada en listado, visualización y mutaciones;
6. SQL/prechecks/rollback y resultado de idempotencia;
7. pruebas ejecutadas con resultado;
8. documentación creada;
9. riesgos o pendientes reales, sin presentar trabajo faltante como completado.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar integralmente el contexto documental global y el nuevo modo `CONSULTA`, reutilizando la arquitectura existente, separando intención funcional, fuente de resolución y permisos del visor. Mantener `ListaDocumentosRadicados/query` y `mis-permisos` como capacidades especializadas, resolver Radicación o Workflow exclusivamente según `resolutionSource`, aplicar permisos fail-closed y la allowlist máxima de consulta, y garantizar en backend que ningún parámetro controlado por el frontend pueda convertir un acceso de lectura en una mutación. No implementar `contextToken` en la primera versión; revalidar contexto, identidad, acceso al recurso y permiso específico en cada borde sensible.
