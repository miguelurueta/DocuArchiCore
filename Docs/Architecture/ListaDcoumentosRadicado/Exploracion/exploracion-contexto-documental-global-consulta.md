# Exploración consolidada: contexto documental global y origen CONSULTA

## 1. Propósito

Esta exploración define el objetivo y la factibilidad de un endpoint global que entregue al frontend el contexto necesario para inicializar el módulo reutilizable `DocumentalWorkbench`, consultar los documentos relacionados con un radicado y obtener los permisos efectivos del visor PDF.

El nuevo caso funcional `CONSULTA` representa un acceso estrictamente de solo lectura. El usuario puede listar y visualizar documentos, pero no puede agregar, editar, reemplazar, firmar ni eliminar documentos.

La revisión encontró recursos suficientes para construir la capacidad sin agregar tablas nuevas. Sin embargo, todavía no existe un servicio único que componga todas las fuentes y entregue el contrato global completo.

## 2. Endpoint global recomendado

```http
GET /api/gestor-documental/radicados/{radicado}/contexto-documental
```

Parámetros opcionales:

```http
GET /api/gestor-documental/radicados/2600496700080/contexto-documental?sourceModule=CONSULTA&tipo=entrante
```

### Parámetros

| Parámetro | Ubicación | Obligatorio | Propósito |
|---|---|---:|---|
| `radicado` | Ruta | Sí | Identificador funcional cuyo contexto documental se desea resolver. |
| `sourceModule` | Query | No, pero recomendado | Indica el origen funcional desde el cual se abre el workbench. Para el caso nuevo será `CONSULTA`. |
| `tipo` | Query | No | Permite desambiguar entre radicación `entrante` y `saliente`; no sustituye el valor persistido. |
| `resolutionSource` | Query | Sí | Selecciona explícitamente el resolver de datos: `RADICACION` o `WORKFLOW`. |
| `idRutaWorkflow` | Query | Condicional | Obligatorio cuando `resolutionSource=WORKFLOW`. |
| `idTareaWorkflow` | Query | Condicional | Obligatorio cuando `resolutionSource=WORKFLOW`; es la llave principal de la tarea. |

Ejemplo para Radicación:

```http
GET /api/gestor-documental/radicados/2600496700080/contexto-documental?sourceModule=CONSULTA&resolutionSource=RADICACION&tipo=entrante
```

Ejemplo para Workflow, incluidos radicados externos:

```http
GET /api/gestor-documental/radicados/EXT-2026-001/contexto-documental?sourceModule=CONSULTA&resolutionSource=WORKFLOW&idRutaWorkflow=12&idTareaWorkflow=345
```

## 3. Contrato esperado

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
    "requestId": "0HNMRKVQQF8AO:00000002",
    "responseVersion": "1.0"
  },
  "errors": []
}
```

Contrato TypeScript sugerido:

```ts
type ContextoDocumentalRadicadoResponse = {
  radicado: string;
  tipo?: "entrante" | "saliente" | string | null;
  nombreGabinete: string;
  sourceModule:
    | "CONSULTA"
    | "RADICACION"
    | "WORKFLOW"
    | "DOCUARCHI"
    | "PRODUCCION"
    | string;
  codigoImpl: string;
  nombreModulo?: string | null;
  campoRadicado?: string | null;
  documentRelationScope?:
    | "documentsOnly"
    | "includeResponseAttachments"
    | "responseAttachmentsOnly";
  idTareaWorkflow?: number | null;
  businessKey?: string | null;
};
```

Campos obligatorios:

- `radicado`.
- `nombreGabinete`.
- `sourceModule`.
- `codigoImpl`.

Campos recomendados:

- `nombreModulo`.
- `campoRadicado`.
- `documentRelationScope`.
- `businessKey`.
- `idTareaWorkflow`.
- `tipo`.

## 4. Papel del endpoint global

El endpoint no reemplaza la API que lista documentos ni la API de permisos. Actúa como fachada de descubrimiento y composición: entrega al frontend los parámetros correctos para llamar ambas capacidades.

```text
GET contexto-documental
          │
          ├── contexto documental
          │     ├── radicado
          │     ├── nombreGabinete
          │     ├── campoRadicado
          │     ├── documentRelationScope
          │     └── sourceModule
          │              │
          │              ▼
          │   POST /GestorDocumental/Documentos/
          │        ListaDocumentosRadicados/query
          │
          └── codigoImpl
                    │
                    ▼
              GET /gestor-documental/permisos-visorpdf/
                  implementaciones/{codigoImpl}/mis-permisos
```

## 5. Integración con DocumentalWorkbench

El flujo frontend conocido es:

```text
DocumentalWorkbench
  -> useDocumentalTableController
  -> listaDocumentosRadicadosDataSource.loadInitial()
  -> queryListaDocumentosRadicados()
  -> POST /ListaDocumentosRadicados/query
  -> mapper convierte la respuesta
  -> AppTreeTable recibe rows y columnas
```

El contexto global debe inicializar ese flujo, no duplicarlo. El frontend utiliza:

- `radicado`, `nombreGabinete`, `campoRadicado` y `documentRelationScope` para construir el request de listado.
- `sourceModule` para indicar el contexto funcional y aplicar la presentación de solo lectura.
- `codigoImpl` para consultar los permisos efectivos del visor PDF.
- `idTareaWorkflow` y `businessKey` cuando el contexto de origen los requiera.

## 6. Diferencia entre sourceModule y codigoImpl

Estos campos están relacionados, pero no son equivalentes.

### sourceModule

Describe el origen funcional desde el que se utiliza el módulo documental:

```text
RADICACION
WORKFLOW
DOCUARCHI
PRODUCCION
CONSULTA
```

Actualmente el backend ya cuenta con `AuditModuleCatalog`, que reconoce `RADICACION`, `WORKFLOW`, `DOCUARCHI` y `PRODUCCION`. `CONSULTA` todavía debe incorporarse.

`sourceModule` llega normalmente como query param enviado por el frontend. No se encontró una columna única de base de datos que lo resuelva directamente. Para este caso representa el modo funcional `CONSULTA`; no debe utilizarse para inferir si los datos proceden de Radicación o Workflow. Esa elección corresponde exclusivamente a `resolutionSource`.

### codigoImpl

Identifica la implementación de permisos del visor PDF:

```http
GET /api/gestor-documental/permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos
```

Para el origen funcional de solo consulta:

```text
codigoImpl = consulta
```

Es válido que el contexto sea:

```json
{
  "sourceModule": "CONSULTA",
  "codigoImpl": "consulta"
}
```

La decisión consolidada es mantener la correspondencia explícita `CONSULTA -> consulta`. No se debe aplicar genéricamente `sourceModule.ToLowerInvariant()` a todos los módulos: la equivalencia de este caso debe declararse en un catálogo o configuración central, porque otros orígenes pueden tener distintas implementaciones y sus nombres no necesariamente coinciden.

## 7. Nuevo sourceModule CONSULTA

### Semántica

`CONSULTA` significa que el workbench está abierto para inspección documental y que no existe autorización para mutaciones.

Capacidades permitidas:

- Consultar el contexto documental.
- Listar documentos relacionados.
- Abrir o visualizar un documento cuando los permisos efectivos del visor lo permitan.
- Navegar por filas, columnas y relaciones permitidas.

Capacidades prohibidas:

- Agregar o almacenar documentos.
- Editar metadatos o contenido.
- Reemplazar documentos o versiones.
- Firmar documentos.
- Eliminar documentos.
- Ejecutar cualquier acción con efecto persistente.

### Defensa en profundidad

`sourceModule=CONSULTA` no constituye por sí solo una autorización. Es información declarada por el consumidor y puede ser manipulada. Rechazar únicamente el texto `CONSULTA` tampoco es suficiente: un cliente podría sustituirlo por `RADICACION` o `WORKFLOW`.

La seguridad debe separar tres fronteras:

```text
Visor PDF
  -> permisos efectivos intersectados con allowlist CONSULTA

APIs documentales de mutación
  -> permiso backend específico + acceso al recurso + contexto no readOnly

Frontend
  -> oculta acciones para UX, pero no decide la autorización
```

Cambiar manualmente un query param, alterar el estado del frontend o invocar directamente una API no debe conceder permisos.

### Permisos básicos del visor

Para `codigoImpl=consulta`, el endpoint `mis-permisos` debe devolver exclusivamente los permisos básicos configurados para visualización. No se deben copiar permisos de otro módulo ni otorgar permisos de modificación por el solo hecho de poder abrir un documento.

La implementación `consulta` debe configurarse en las tablas existentes de permisos:

```text
ra_vis_per_implementacion
  codigo_impl = consulta

ra_vis_per_perfil
  codigo_perfil = LECTOR

ra_vis_per_perfil_permiso
  pdf.view = 1
  pdf.zoom = 1
  restantes = 0
```

Los defaults de `ra_vis_per_impl_perm_default` deben ser fail-closed:

```text
pdf.view = 1
restantes = 0
```

De esta manera, un usuario sin perfil activo sólo hereda la apertura básica del visor. Un usuario asignado al perfil `LECTOR` obtiene `pdf.view` y `pdf.zoom`. Los overrides conservan la precedencia del modelo existente durante el cálculo, pero la allowlist máxima de `consulta` se aplica al final y neutraliza cualquier permiso incompatible, incluso si fue configurado administrativamente.

### Allowlist máxima de la implementación consulta

La precedencia existente es:

```text
override de usuario
  > perfil activo
  > default de implementación
  > fallback deny
```

Por esta razón, defaults y perfil `LECTOR` no garantizan solos el límite de seguridad: un override administrativo podría habilitar impresión, descarga, rotación o firma.

Después de calcular los permisos efectivos, la implementación `consulta` debe aplicar una intersección obligatoria:

```text
permisosEfectivosFinales
  = permisosConfigurados
    INTERSECCIÓN
    { pdf.view, pdf.zoom }
```

Por ejemplo, aunque un override registre `pdf.download=true`, el resultado público para `codigoImpl=consulta` debe devolver `pdf.download=false`. La allowlist es un límite máximo de código/política, no una configuración ampliable mediante perfil u override.

### Protección de APIs documentales

Los permisos `pdf.view` y `pdf.zoom` controlan el visor, pero no autorizan operaciones documentales. Cada endpoint de escritura debe verificar independientemente:

```text
usuario autenticado
+ permiso específico de la operación
+ acceso al documento y gabinete
+ contexto confiable que no sea readOnly
```

Capacidades de mutación que deben permanecer separadas incluyen, como mínimo:

```text
documento.crear
documento.eliminar
documento.editar_tipologia
documento.reemplazar
documento.firmar
```

Un usuario de `CONSULTA` no debe poseer estas capacidades. Los endpoints de almacenamiento, eliminación, cambio de tipología, reemplazo y firma deben denegar la operación aunque el request declare otro `sourceModule`.

### Contexto confiable

Como endurecimiento recomendado, el endpoint global puede emitir un `contextToken` protegido, asociado a:

```text
userId
radicado
sourceModule = CONSULTA
resolutionSource
idRutaWorkflow
idTareaWorkflow
nombreGabinete
codigoImpl = consulta
readOnly = true
fecha de expiración corta
```

El token debe ser íntegro, estar ligado al usuario autenticado y tener vencimiento corto. Puede utilizar ASP.NET Core Data Protection; no requiere necesariamente JWT.

Los consumidores posteriores validarían el token contra el documento/gabinete solicitado. Esto impide convertir un contexto de consulta en uno operativo modificando parámetros. El token complementa, pero no reemplaza, los permisos específicos de cada mutación.

No se deben crear asignaciones masivas en `ra_vis_per_usuario_perfil`. Los defaults de implementación se aplican automáticamente a usuarios actuales y futuros que consulten `mis-permisos`; insertar una relación por cada usuario duplicaría estado, exigiría sincronizar usuarios nuevos y dificultaría la administración.

El perfil `LECTOR` existente en otras implementaciones no es reutilizable directamente porque `ra_vis_per_perfil` pertenece a un `id_impl`. Por consistencia administrativa se crea un perfil `LECTOR` propio de `consulta`, pero sólo se asigna de forma explícita cuando un usuario deba recibir también `pdf.zoom`.

El seed idempotente acordado quedó definido en:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
configuracion-permisos-visor-consulta.sql
```

La API de permisos sigue siendo la fuente de verdad para las capacidades del visor. El endpoint global únicamente entrega el `codigoImpl` que permite consultarlas.

## 8. Recursos encontrados en el backend

### 8.1 Envelope estándar

Existe `AppResponses<T>` con:

```text
success
message
data
meta
errors
```

Por tanto, el envelope solicitado es compatible. Para este endpoint la implementación debe devolver siempre el envelope completo. En respuestas exitosas:

- `success=true`.
- `message="OK"`; no se usa una cadena vacía ni se coloca información funcional en este campo.
- `data` contiene el contexto documental resuelto.
- `meta.status="ok"`.
- `meta.requestId` contiene el identificador real de correlación de la solicitud.
- `meta.responseVersion="1.0"` versiona la forma de la respuesta, no la ruta HTTP.
- `errors=[]`.

Aunque `meta` sea opcional en el tipo compartido `AppResponses<T>`, no es opcional en el contrato público de este endpoint. Esto evita respuestas variables y proporciona trazabilidad desde la primera versión. El frontend debe decidir por el estado HTTP, `success` y, en errores, por `errors[].code`; no debe ramificar lógica usando el texto de `message` ni `meta.status`.

Archivo:

```text
MiApp.DTOs/DTOs/Utilidades/AppResponses.cs
```

### 8.2 Resolución Workflow por radicado o tarea

Existe el endpoint:

```http
GET /api/workflow/ruta-trabajo/radicados/{consecutivoRadicado}/gabinete
```

También existe la consulta por tarea:

```http
GET /api/workflow/ruta-trabajo/tareas/{idTareaWorkflow}/gabinete
```

El servicio y repositorio resuelven:

- Radicado.
- `idTareaWorkflow`.
- `idGabinete`.
- `nombreGabinete`.
- Existencia del radicado en Workflow.

La consulta utiliza la tabla dinámica:

```text
dat_adic_tar{NombreRuta}
```

y recupera:

```text
RADICADO
INICIO_TAREAS_WORKFLOW_ID_TAREA
ID_GABINETE
```

Luego traduce `ID_GABINETE` consultando `configuracion_gabinete.Nombre_Gabinete`.

Archivos relevantes:

```text
DocuArchi.Api/Controllers/Radicacion/Tramite/SolicitaGabineteRadicadoWorkflowController.cs
MiApp.Services/Service/Workflow/RutaTrabajo/SolicitaGabineteRadicadoWorkflowService.cs
MiApp.Repository/Repositorio/Workflow/RutaTrabajo/SolicitaGabineteRadicadoWorkflowRepository.cs
MiApp.DTOs/DTOs/Workflow/RutaTrabajo/RadicadoGabineteWorkflowDto.cs
```

Limitaciones para reutilizarlo como solución global:

- Está orientado específicamente a Workflow.
- Requiere `defaulaliaswf`.
- Necesita resolver `Nombre_Ruta`.
- No entrega `codigoImpl`, `campoRadicado`, `documentRelationScope` ni el modo `CONSULTA`.

Por ello es un resolver reutilizable, pero no debe convertirse directamente en el endpoint global.

### 8.3 Contexto documental de Radicación

La consulta del estado activo y la operación de tomar un radicado pendiente ya construyen un contexto documental con:

- `ConsecutivoRadicado`.
- `IdTareaWorkflow`.
- `IdGabinete`.
- `NombreGabinete`.
- Identificador y nombre del trámite.
- Ruta Workflow efectiva y configurada.

Las fuentes son:

```text
ra_rad_estados_modulo_radicacion
LEFT JOIN tipo_doc_entrante
LEFT JOIN system_plantilla_radicado
```

Los campos relevantes incluyen:

```text
consecutivo_radicado
id_tarea_workflow
tipo_plantilla_radicado
tipo_doc_entrante.id_gabinete
tipo_doc_entrante.nombre_gabinete_workflow
```

Archivos relevantes:

```text
MiApp.DTOs/DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs
MiApp.Services/Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs
MiApp.Services/Service/Radicacion/Tramite/TomarRadicadoPendienteService.cs
MiApp.Repository/Repositorio/Radicador/Tramite/TomarRadicadoPendienteRepository.cs
```

Limitación: los métodos existentes están orientados al radicado activo de un usuario o a un `idEstadoRadicado`. No ofrecen todavía una búsqueda general de cualquier contexto por consecutivo de radicado. Se puede reutilizar su conocimiento y mapeo, pero se necesita una operación de lectura específica.

### 8.4 Resolución de campoRadicado

Existe una fuente dinámica para determinar el campo que identifica el radicado dentro del gabinete:

```text
detalle_gabienete
WHERE GABINETE = @nombreGabinete
  AND CAMPO_RADICADO = 1
```

Valores aceptados por la capacidad actual de listado:

```text
RADICADO
ENLASE
```

Archivo relevante:

```text
MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
CabinetIndexProviders/Radicacion/IRadicacionLegacySourceRepository.cs
```

`ENLASE` puede ser el resultado para `CORRESPO`, pero no debe quedar codificado en el controller. Debe provenir de configuración. Cualquier fallback requiere una regla funcional expresa.

Debe conservarse el nombre legacy `detalle_gabienete`, incluido su error ortográfico, mientras esa sea la tabla real.

### 8.5 Contrato de listado documental

El request de `ListaDocumentosRadicados/query` ya contiene:

```text
NombreGabinete
CampoRadicado
Radicado
DocumentRelationScope
SourceModule
```

El servicio valida:

```text
campoRadicado:
  - RADICADO
  - ENLASE

documentRelationScope:
  - documentsOnly
  - includeResponseAttachments
  - responseAttachmentsOnly
```

Archivos relevantes:

```text
DocuArchi.Api/Controllers/GestorDocumental/Documentos/ListaDocumentosRadicadoController.cs
MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadosDtos.cs
MiApp.Services/Service/GestorDocumental/Documentos/ListaDocumentosRadicados/ListaDocumentosRadicadoService.cs
MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/IListaDocumentosRadicadosRepository.cs
```

El valor inicial recomendado para `CONSULTA` es:

```text
documentRelationScope = documentsOnly
```

Este alcance controla qué relaciones se consultan; no constituye una autorización de mutación.

### 8.6 Catálogo de sourceModule

El catálogo central existente está en:

```text
MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs
```

Actualmente contiene:

```text
DOCUARCHI
WORKFLOW
PRODUCCION
RADICACION
```

`DeleteSourceModuleCatalog` reutiliza ese catálogo para normalizar orígenes aceptados en eliminación. Agregar `CONSULTA` al catálogo central sin revisar las políticas de mutación sería riesgoso: podría convertirlo accidentalmente en un origen aceptado por rutas que modifican información.

La incorporación debe diferenciar:

- Origen reconocido por auditoría/contexto.
- Origen autorizado para una operación específica.

`CONSULTA` debe pertenecer al primer grupo y quedar excluido explícitamente del segundo para toda mutación.

### 8.7 Infraestructura de permisos del visor PDF

Existe la API:

```http
GET /api/gestor-documental/permisos-visorpdf/implementaciones/{codigoImpl}/mis-permisos
```

El repositorio resuelve la implementación en:

```text
ra_vis_per_implementacion
```

usando:

```text
codigo_impl
estado
```

El script de base de datos revisado también confirma las tablas de perfiles, matrices y asignaciones:

```text
ra_vis_per_impl_perm_default
ra_vis_per_perfil
ra_vis_per_perfil_permiso
ra_vis_per_usuario_perfil
ra_vis_per_usuario_override
```

Actualmente el seed crea las implementaciones `workflow`, `gestion_correspondencia` y `radicacion`. También crea el perfil `LECTOR` para algunas implementaciones, con `pdf.view` y `pdf.zoom`. No crea todavía la implementación `consulta`; ésta debe agregarse utilizando el mismo esquema existente.

Existe, por tanto, infraestructura para validar `codigoImpl`, configurar defaults, crear el perfil `LECTOR`, asignarlo al usuario y obtener permisos efectivos. La correspondencia decidida para el endpoint global es `sourceModule=CONSULTA` con `codigoImpl=consulta`.

## 9. Disponibilidad de cada campo

| Campo | Disponibilidad | Fuente o regla |
|---|---|---|
| `radicado` | Disponible | Ruta HTTP y registros de Radicación/Workflow. |
| `tipo` | Disponible con consulta | `Tipo_radicado_plantilla` o `TipoRadicado`; `1 = entrante`, `2 = saliente` en flujos existentes. |
| `nombreGabinete` | Disponible | `tipo_doc_entrante.nombre_gabinete_workflow` o `configuracion_gabinete.Nombre_Gabinete`. |
| `sourceModule` | Parcial | Proviene del request o de inferencia; catálogo existente sin `CONSULTA`. |
| `codigoImpl` | Decidido; requiere seed | La correspondencia es `CONSULTA -> consulta`; falta crear esa implementación y sus permisos en las tablas existentes. |
| `nombreModulo` | Parcial | No existe resolver específico para este contrato. |
| `campoRadicado` | Disponible | `detalle_gabienete`, fila con `CAMPO_RADICADO = 1`. |
| `documentRelationScope` | Disponible como catálogo | Servicio de listado; para `CONSULTA`, `documentsOnly`. |
| `idTareaWorkflow` | Disponible | Estado de Radicación o tabla dinámica Workflow. |
| `businessKey` | Derivable | Para Radicación/Consulta puede ser el radicado, sujeto a confirmación por módulo. |

## 10. Arquitectura recomendada

Se requiere una fachada global y resolvers especializados:

```text
ContextoDocumentalRadicadoController
                 │
                 ▼
ContextoDocumentalRadicadoService
                 │
       ┌─────────┼─────────┬───────────┐
       ▼         ▼         ▼           ▼
 Radicación   Workflow  Docuarchi  Producción
       │         │         │           │
       └─────────┴─────────┴───────────┘
                 │
                 ▼
     resolver gabinete/campo/configuración
                 │
                 ▼
     aplicar perfil funcional CONSULTA
                 │
                 ▼
 ContextoDocumentalRadicadoDto + AppResponses
```

Para `sourceModule=CONSULTA`, `CONSULTA` describe el modo de consumo, pero todavía se necesita resolver cuál fuente documental contiene el radicado. Por eso conviene separar dos conceptos internos:

```text
sourceModule = CONSULTA                 // intención funcional y modo de acceso
resolutionSource = RADICACION|WORKFLOW  // estrategia explícita de resolución
```

La decisión consolidada es exponer `resolutionSource` en el request. No se ejecutarán búsquedas automáticas en cascada ni se intentará inferir silenciosamente la fuente. Esto evita resultados no deterministas cuando un mismo radicado aparece en varias rutas o dominios.

La implementación debe aplicar resolvers separados:

```text
IContextoDocumentalResolver
  ├── RadicacionContextResolver
  └── WorkflowContextResolver
```

El controller sólo valida el contrato HTTP y delega. El servicio global selecciona el resolver, aplica la configuración de `CONSULTA` y construye el DTO común.

### Resolución RADICACION

Entrada requerida:

```text
radicado
tipo, cuando sea necesario para desambiguar
```

Flujo:

```text
radicado + tipo
  -> registro/estado de Radicación
  -> tipo_doc_entrante
  -> nombreGabinete
  -> detalle_gabienete con CAMPO_RADICADO = 1
  -> campoRadicado
```

Esta estrategia aplica a radicados pertenecientes funcionalmente a Radicación. No requiere `idRutaWorkflow` ni `idTareaWorkflow`.

### Resolución WORKFLOW

Entrada requerida:

```text
idRutaWorkflow
idTareaWorkflow
radicado de la URL como dato de consistencia
```

Flujo:

```text
idRutaWorkflow
  -> nombre físico de ruta
  -> campo radicado configurado para la ruta

nombreRuta + idTareaWorkflow
  -> DAT_ADIC_TAR{nombreRuta}
  -> radicado efectivo + ID_GABINETE + ID_IMAGEN

ID_GABINETE
  -> configuracion_gabinete
  -> nombreGabinete

nombreGabinete
  -> detalle_gabienete con CAMPO_RADICADO = 1
  -> campoRadicado documental
```

En esta estrategia, `idTareaWorkflow` es la llave principal. El radicado recibido en la URL debe coincidir con el valor recuperado de la tarea; una diferencia se trata como inconsistencia y no debe continuar hacia el listado documental.

Los nombres dinámicos de tabla sólo pueden construirse después de resolver y validar la ruta mediante el catálogo de Workflow. Nunca deben utilizar directamente texto libre proporcionado por el cliente.

### Radicados externos

Los radicados externos que no pertenecen a Radicación utilizan `resolutionSource=WORKFLOW`. El gabinete se obtiene de `DAT_ADIC_TAR{nombreRuta}.ID_GABINETE`, no de la tabla de relación del radicado externo.

El legado resuelve posteriormente el expediente externo en este orden:

```text
1. Caché SII por matrícula y gabinete.
2. ra_relacion_radicado_externo_expediente por RadicadoExterno.
3. Última relación Workflow -> Producción por tarea y ruta.
```

`ra_relacion_radicado_externo_expediente` relaciona el radicado con un expediente, pero no determina por sí sola el gabinete documental. Por eso ruta y tarea Workflow son obligatorias para resolver de forma inequívoca este contexto.

### Regla heredada del legacy

La decisión arquitectónica reproduce la semántica útil del legacy sin reproducir su dependencia de sesión:

> Cuando existe una tarea Workflow, la ruta y la tarea gobiernan la resolución. Cuando no existe una tarea Workflow, el contexto se resuelve mediante el radicado de Radicación.

El sistema nuevo recibirá esos datos de forma explícita y tipada; no dependerá de `HttpContext.Session` para descubrir ruta, tarea, gabinete o campo radicado.

## 11. Resolución propuesta para CONSULTA

Para el caso de consulta de contratos:

1. Validar y normalizar `radicado`, `sourceModule` y `tipo`.
2. Confirmar que `sourceModule` sea `CONSULTA`.
3. Resolver el radicado en la fuente funcional configurada para el origen `CONSULTA`.
4. Obtener el gabinete real; no asumir `CORRESPO` como constante.
5. Obtener `campoRadicado` desde `detalle_gabienete`.
6. Obtener el tipo persistido y comparar con el filtro opcional.
7. Resolver `idTareaWorkflow` si existe; devolver `null` si no aplica.
8. Establecer `documentRelationScope=documentsOnly`.
9. Establecer `codigoImpl=consulta` mediante el mapeo central explícito `CONSULTA -> consulta`.
10. Construir la respuesta global.

No se define una precedencia automática entre Radicación y Workflow. `resolutionSource` es obligatorio y determina un único resolver.

## 11.1 Política de coincidencias múltiples y conflictos

La existencia del mismo radicado en Radicación y Workflow no constituye por sí sola un conflicto. Como `resolutionSource` es obligatorio, el backend consulta únicamente la fuente seleccionada y no aplica precedencia entre dominios.

La ambigüedad relevante ocurre cuando el resolver seleccionado produce varias coincidencias o datos incompatibles.

### Regla común

```text
0 coincidencias
  -> 404 Not Found

1 contexto documental distinto
  -> 200 OK

varias filas con el mismo contexto semántico
  -> consolidar y devolver 200 OK

varias filas con contextos semánticos diferentes
  -> 409 Conflict
```

Para determinar igualdad semántica se comparan, después de normalizar, al menos:

```text
radicado
tipo
nombreGabinete
campoRadicado
idTareaWorkflow
```

Dos filas históricas que producen exactamente esos mismos valores pueden consolidarse. Si difieren en gabinete, campo radicado, tipo o tarea, el servicio no debe seleccionar arbitrariamente la primera, la última ni la más reciente.

### Regla específica para Workflow

La combinación `idRutaWorkflow + idTareaWorkflow` debe identificar una única fila en `DAT_ADIC_TAR{nombreRuta}`:

- Sin filas: `404`.
- Una fila y radicado coincidente: `200`.
- Una fila cuyo radicado no coincide con el de la URL: `409`.
- Varias filas para la misma tarea dentro de la ruta: `409` por violación de la unicidad esperada.

El radicado de la URL funciona como precondición de consistencia cuando gobierna la tarea Workflow. No se corrige ni sustituye silenciosamente por el valor encontrado.

### Regla específica para Radicación

La búsqueda utiliza `radicado` y, cuando corresponda, `tipo`. Puede encontrar filas de diferentes plantillas, tipos o estados históricos. Primero debe normalizar y agrupar los resultados por contexto semántico:

- Si todas las filas conducen al mismo contexto, se devuelve ese contexto una sola vez.
- Si conducen a gabinetes, tipos, campos radicado o tareas diferentes, se devuelve `409`.

No se adopta como regla general `ORDER BY ... LIMIT 1`, `FirstOrDefault()`, “último registro” o “estado activo”. Una selección de ese tipo sólo sería válida si posteriormente se documenta una regla funcional verificable que establezca cuál registro gobierna.

### Contrato de conflicto

Respuesta recomendada:

```json
{
  "success": false,
  "message": "El radicado tiene más de un contexto documental válido.",
  "data": null,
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

La respuesta pública no debe revelar tablas dinámicas, rutas físicas ni detalles internos de las coincidencias. El diagnóstico completo debe registrarse en logs estructurados junto con `requestId`, `resolutionSource`, identificadores de ruta/tarea y cantidad de contextos distintos.

## 12. Tratamiento del parámetro tipo

`tipo` es un filtro opcional exclusivo de `resolutionSource=RADICACION`. No es una propiedad impuesta por el cliente ni debe sobrescribir el valor persistido.

### Valores admitidos

```text
entrante
saliente
```

El valor se normaliza eliminando espacios laterales y convirtiéndolo a minúsculas. Cualquier valor distinto es una entrada inválida y produce `400 Bad Request`.

### Reglas para RADICACION

| Situación | Resultado |
|---|---|
| `tipo` omitido y existe un solo contexto semántico | `200 OK`. |
| `tipo` omitido y existen contextos entrante y saliente | `409 Conflict`. |
| `tipo=entrante` y sólo existe contexto saliente | `404 Not Found`. |
| `tipo=saliente` y sólo existe contexto entrante | `404 Not Found`. |
| `tipo` válido y coincide con el registro | `200 OK`, devolviendo el valor persistido. |
| `tipo` desconocido o vacío explícito | `400 Bad Request`. |

Una combinación válida de `radicado + tipo` que no encuentra contexto se trata como recurso no encontrado. No se informa que el mismo radicado existe bajo otro tipo, lo que mantiene semántica de filtro y evita revelar información adicional.

Respuesta recomendada para una combinación no encontrada:

```json
{
  "success": false,
  "message": "No se encontró el contexto documental solicitado.",
  "data": null,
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

### Reglas para WORKFLOW

`entrante` y `saliente` pertenecen al dominio de Radicación y no describen necesariamente tareas Workflow ni radicados externos.

- `tipo` omitido: request válido.
- `tipo` informado junto con `resolutionSource=WORKFLOW`: `400 Bad Request` porque la combinación no aplica.
- Respuesta Workflow: `tipo=null`, salvo que en el futuro una ruta declare una fuente explícita y confiable para esa clasificación.

No se debe inferir `tipo` a partir del formato del radicado, nombre de ruta, gabinete o condición de flujo interno/externo.

## 13. Serialización JSON

La API configura:

```csharp
JsonSerializerOptions.PropertyNamingPolicy = null
```

Esto conserva el nombre C# exactamente. Para garantizar el contrato camelCase, el DTO debe declarar explícitamente los nombres JSON mediante `JsonPropertyName`, o seguir conscientemente el estilo camelCase de `AppResponses<T>`.

Sin ese cuidado, una propiedad C# `NombreGabinete` se serializaría como `NombreGabinete`, incumpliendo `nombreGabinete`.

## 14. Autenticación y claims

Los endpoints relacionados utilizan autorización y claims de conexión:

- `defaulalias` para la base principal/gestión.
- `defaulaliaswf` cuando se consulta Workflow.
- `usuarioid` cuando la operación depende de identidad o permisos del usuario.

El endpoint global debe usar `[Authorize]`. Sólo debe exigir el alias Workflow cuando realmente active ese resolver. No debería fallar una consulta puramente de Radicación porque el usuario no tenga `defaulaliaswf`, salvo que el negocio determine que Workflow es obligatorio.

Los permisos del visor se siguen resolviendo para el usuario autenticado mediante `mis-permisos`; no deben incluirse como afirmaciones calculadas por el endpoint global.

## 15. Semántica HTTP recomendada

| Estado | Uso |
|---:|---|
| `200` | Contexto resuelto correctamente. |
| `400` | Radicado vacío/inválido, `sourceModule` desconocido o `tipo` inválido. |
| `401` | Usuario no autenticado. |
| `403` | Usuario sin acceso al contexto o implementación solicitada. |
| `404` | Radicado válido no encontrado en la fuente aplicable. |
| `409` | Contextos diferentes dentro del resolver seleccionado, unicidad Workflow violada o radicado de tarea incompatible con la URL. |
| `500` | Error inesperado sanitizado y trazable mediante `requestId`. |

La política de `tipo` queda cerrada: valor sintácticamente inválido o no aplicable produce `400`; combinación válida de Radicación sin coincidencia produce `404`; omisión que deja más de un contexto semántico produce `409`.

## 16. Elementos que deben construirse

- `ContextoDocumentalRadicadoDto` con nombres JSON estables.
- Interface y servicio `IContextoDocumentalRadicadoService`.
- Resolver o repositorio de lectura por fuente.
- Resolver de gabinete y `campoRadicado` reutilizable.
- Configuración explícita de contexto/implementación, incluyendo `CONSULTA -> consulta`.
- Seed idempotente de la implementación `consulta`, sus defaults fail-closed y el perfil `LECTOR`.
- No crear asignaciones masivas de usuarios: el default de implementación cubre usuarios actuales y futuros.
- Controller del endpoint global.
- Registro de dependencias.
- Construcción uniforme del envelope exitoso con `message="OK"`, `meta.status="ok"`, `meta.requestId`, `meta.responseVersion="1.0"` y `errors=[]`.
- Incorporación segura de `CONSULTA` al catálogo de módulos/orígenes.
- Política backend de solo lectura para `CONSULTA`.
- Allowlist máxima `{pdf.view, pdf.zoom}` aplicada después de resolver defaults, perfil y overrides.
- Permisos backend independientes para crear, eliminar, editar tipología, reemplazar y firmar.
- Evaluar e incorporar `contextToken` protegido, ligado al usuario y con `readOnly=true`, para transportar el contexto resuelto sin confiar en parámetros manipulables.
- Adaptación del listado para aceptar el contexto y no publicar acciones mutables.
- Validaciones en cada endpoint de escritura para impedir escalamiento de privilegios.
- Observabilidad con `requestId`, fuente efectiva y resultado, sin registrar datos sensibles.
- Pruebas unitarias, contractuales, de repositorio, integración y seguridad.

## 17. Pruebas mínimas necesarias

### Contrato global

- Devuelve todos los campos obligatorios.
- Conserva nombres JSON camelCase.
- Devuelve `sourceModule=CONSULTA` y `codigoImpl=consulta` para el caso configurado.
- Devuelve `businessKey` y `idTareaWorkflow` con nulabilidad correcta.
- No codifica `CORRESPO` ni `ENLASE` cuando la configuración indica otros valores.
- Toda respuesta `200` devuelve `message="OK"` y `errors=[]`.
- Toda respuesta `200` incluye `meta.status="ok"`, un `meta.requestId` no vacío y `meta.responseVersion="1.0"`.
- El cliente no utiliza `message` ni `meta.status` como discriminadores funcionales.

### Resolución

- Radicado encontrado en Radicación.
- Radicado encontrado en Workflow.
- Workflow exige `idRutaWorkflow` e `idTareaWorkflow` válidos.
- El radicado de la URL coincide con el radicado recuperado de la tarea.
- La diferencia entre ambos radicados produce error de consistencia.
- Un radicado externo se resuelve por ruta y tarea Workflow.
- Un nombre de ruta libre o inseguro no puede formar el nombre de una tabla dinámica.
- Radicado inexistente.
- Ausencia de `resolutionSource` rechazada sin consultar múltiples fuentes.
- El mismo radicado en Radicación y Workflow no produce conflicto cuando `resolutionSource` selecciona una sola fuente.
- Varias filas equivalentes dentro de la fuente se consolidan en un solo contexto.
- Varias filas con contextos diferentes dentro de la fuente producen `409`.
- Tipo entrante y saliente.
- Tipo solicitado diferente del persistido.
- Gabinete no configurado.
- Campo radicado ausente o inválido.

### Permisos

- `codigoImpl=consulta` sin perfil activo concede por default únicamente `pdf.view`.
- `codigoImpl=consulta` con perfil `LECTOR` concede `pdf.view` y `pdf.zoom`.
- Los restantes permisos permanecen denegados.
- Implementación inexistente o inactiva no concede permisos.
- Un usuario no hereda permisos de escritura de otro módulo.
- Un override que habilita `pdf.download`, impresión, rotación o firma permanece denegado por la allowlist de `consulta`.
- La respuesta efectiva de `consulta` nunca habilita permisos fuera de `pdf.view` y `pdf.zoom`.

### Solo lectura

- `CONSULTA` puede ejecutar el query de documentos.
- El listado no expone acciones de agregar o eliminar.
- El endpoint de almacenamiento rechaza el contexto de consulta.
- El endpoint de eliminación rechaza el contexto de consulta.
- Edición, reemplazo y firma rechazan el contexto de consulta.
- Manipular `sourceModule` o el estado del frontend no permite una mutación.
- Sustituir `sourceModule=CONSULTA` por `RADICACION` o `WORKFLOW` no concede capacidades de escritura.
- Un `contextToken` alterado, vencido o perteneciente a otro usuario es rechazado, si se adopta el endurecimiento recomendado.
- La invocación directa de APIs mutables también es bloqueada.

### Regresión

- `RADICACION`, `WORKFLOW`, `DOCUARCHI` y `PRODUCCION` conservan su comportamiento.
- El listado documental mantiene sus tres valores de `documentRelationScope`.
- Los permisos existentes por `codigoImpl` no cambian.

## 18. Riesgos identificados

1. Agregar `CONSULTA` al catálogo utilizado por eliminación podría hacerlo pasar como origen válido sin una prohibición explícita de mutación.
2. Confiar en `sourceModule` enviado por el frontend produciría una autorización manipulable.
3. Derivar `codigoImpl` desde el nombre del módulo mezclaría dos conceptos diferentes.
4. Codificar `CORRESPO` o `ENLASE` impediría reutilizar el endpoint en otros gabinetes.
5. Reutilizar directamente la consulta de estado activo excluiría radicados que no estén activos para el usuario actual.
6. Reutilizar directamente el resolver Workflow obligaría a tener ruta y alias Workflow incluso cuando no aplica.
7. Permitir que `resolutionSource` se omita produciría búsquedas ambiguas y resultados no deterministas para radicados presentes en varias fuentes.
8. Ocultar acciones sólo en frontend dejaría abiertas las APIs de mutación.
9. No controlar la serialización produciría un contrato PascalCase incompatible con el frontend esperado.
10. Confiar únicamente en defaults/perfiles permitiría que un override administrativo excediera el máximo de solo lectura.
11. Rechazar sólo el literal `sourceModule=CONSULTA` permitiría intentar eludir la política cambiando el valor del request.

## 19. Decisiones consolidadas

- El endpoint global inicializa y contextualiza `DocumentalWorkbench`; no reemplaza las APIs existentes.
- `ListaDocumentosRadicados/query` continúa siendo la fuente para filas y columnas documentales.
- `mis-permisos` continúa siendo la fuente de verdad para permisos efectivos del visor PDF.
- `codigoImpl` conecta el contexto global con la implementación de permisos.
- `sourceModule` expresa el contexto funcional, pero no es una autorización.
- `resolutionSource` expresa la estrategia de datos y admite inicialmente `RADICACION` y `WORKFLOW`.
- `resolutionSource` es obligatorio; no existen cascadas silenciosas entre fuentes.
- No existe precedencia automática entre Radicación y Workflow.
- `409` se reserva para ambigüedad dentro del resolver seleccionado, violación de unicidad Workflow o diferencia entre el radicado solicitado y el recuperado de la tarea.
- Las filas duplicadas sólo se consolidan cuando producen el mismo contexto semántico normalizado.
- Nunca se utiliza `FirstOrDefault()`, `LIMIT 1`, el registro más reciente o el estado activo para ocultar una ambigüedad sin una regla funcional documentada.
- `RADICACION` resuelve mediante `radicado + tipo`.
- `WORKFLOW` exige `idRutaWorkflow + idTareaWorkflow` y valida el radicado de la URL.
- Los radicados externos ajenos a Radicación se resuelven mediante `WORKFLOW`.
- En Workflow, el gabinete procede de la fila de la tarea y `configuracion_gabinete`; la relación de radicado externo se utiliza para expediente, no para descubrir gabinete.
- `tipo` es un filtro opcional exclusivo de `RADICACION`; una combinación válida sin coincidencia devuelve `404`.
- Omitir `tipo` en Radicación devuelve `409` únicamente cuando quedan contextos semánticos entrante y saliente.
- En `WORKFLOW`, informar `tipo` devuelve `400` y la respuesta utiliza `tipo=null` mientras no exista una fuente explícita para clasificarlo.
- Se necesita el nuevo valor `CONSULTA`.
- `CONSULTA` es estrictamente de solo lectura.
- Para el origen de solo consulta, el valor decidido es `codigoImpl=consulta`.
- La implementación `consulta` usa defaults fail-closed: sólo `pdf.view` permitido.
- El perfil `LECTOR` de la implementación `consulta` permite únicamente `pdf.view` y `pdf.zoom`.
- El perfil `LECTOR` es propio de `consulta`, porque los perfiles están vinculados a `id_impl`.
- No se asigna `LECTOR` a todos los usuarios; se utiliza el default universal y las asignaciones se reservan para casos explícitos.
- La configuración se almacena en el esquema existente `ra_vis_per_*`; no requiere crear nuevas tablas.
- El perfil inicial usa `documentRelationScope=documentsOnly`.
- `CORRESPO`, `ENLASE` e `idTareaWorkflow` deben resolverse desde datos/configuración; no codificarse.
- Las restricciones de solo lectura deben aplicarse en backend además de reflejarse en frontend.
- Los permisos efectivos de `codigoImpl=consulta` se intersectan siempre con la allowlist máxima `{pdf.view, pdf.zoom}`.
- Los permisos del visor no autorizan mutaciones documentales; cada escritura requiere una capacidad backend independiente y acceso al recurso.
- `sourceModule` nunca es evidencia suficiente de autorización y cambiarlo no puede elevar privilegios.
- El éxito utiliza exactamente `message="OK"`; una cadena vacía no forma parte del contrato de este endpoint.
- El endpoint devuelve siempre `meta` con `status="ok"`, el `requestId` real y `responseVersion="1.0"` en respuestas exitosas.
- Toda respuesta exitosa devuelve `errors=[]`; el frontend decide por HTTP/`success`, no por el texto de `message`.

## 20. Decisiones pendientes

- Confirmar si `contextToken` protegido será obligatorio desde la primera versión o quedará como endurecimiento posterior; su ausencia no elimina la obligación de validar permisos backend específicos.

## 21. Conclusión

La capacidad es viable y existe aproximadamente entre un 75 % y un 80 % de la infraestructura necesaria. No se requieren tablas nuevas para obtener el radicado, gabinete, campo radicado, tipo, tarea Workflow o permisos del visor. La brecha principal es el servicio orquestador que unifique las fuentes y el seed idempotente que registre la implementación `consulta` con su política de solo lectura en el esquema `ra_vis_per_*`.

La condición de aceptación más importante es de seguridad: un usuario en contexto `CONSULTA` puede listar y visualizar únicamente según los permisos efectivos de la implementación `consulta`; ningún cambio del frontend, query param, override incompatible o llamada directa debe permitirle mutar documentos.
