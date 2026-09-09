# PROMPT ARQUITECTÓNICO - Corrección del campo de relación documental por radicado

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actúa como arquitecto full stack senior y ejecutor multirrepositorio especializado en:

- APIs ASP.NET Core por capas `Controller -> Service/UseCase -> Repository`;
- React/TypeScript y contratos HTTP tipados;
- autenticación JWT y autorización por recurso;
- MySQL legacy, `DapperCrudEngine` y `QueryOptions`;
- Radicación, Workflow y Gestor Documental;
- gabinetes documentales, metadatos configurables y tablas físicas dinámicas;
- contratos `AppResponses<T>`, errores sanitizados y observabilidad;
- pruebas unitarias, contractuales, de integración, regresión y E2E real;
- mantenimiento de OpenSpec y documentación técnica sin reescribir la historia archivada.

Debes implementar, verificar y documentar integralmente la corrección descrita en este prompt. No entregues solamente análisis, pseudocódigo, un parche parcial ni una solución exclusiva de frontend.

El ticket definitivo debe reemplazar el marcador:

```text
SCRUM-XXX
```

en todos los artefactos nuevos antes de publicar o archivar el cambio.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## FUENTE DE VERDAD DE ESTA CORRECCIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Antes de modificar código, leer completamente:

```text
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
  exploracion-contexto-documental-global-consulta.md

Docs/Architecture/ListaDcoumentosRadicado/Prompt/
  PROMPT-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md

Docs/Architecture/ListaDcoumentosRadicado/Prompt/
  PROMPT-JIRA-BE-CONTEXTO-DOCUMENTAL-GLOBAL-CONSULTA.md

Docs/ListaDocumentosRadicado/ContextoDocumental/Core/
  SCRUM-392-lista-contexto-global-radicado/

openspec/specs/jira-scrum-392/spec.md

openspec/changes/archive/
  2026-09-07-scrum-392-lista-contexto-global-radicado/
```

Inspeccionar además las implementaciones vigentes equivalentes a:

```text
DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/
  ContextoDocumentalRadicadoController.cs

MiApp.DTOs/DTOs/GestorDocumental/ContextoDocumental/
  ContextoDocumentalRadicadoDtos.cs

MiApp.DTOs/DTOs/GestorDocumental/Documentos/ListaDocumentosRadicados/
  ListaDocumentosRadicadosDtos.cs

MiApp.Models/Models/GestorDocumental/ContextoDocumental/
  ContextoDocumentalModels.cs

MiApp.Services/Service/GestorDocumental/ContextoDocumental/
  ContextoDocumentalService.cs

MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/
  IContextoDocumentalRepository.cs

MiApp.Repository/Repositorio/GestorDocumental/Documentos/ListaDocumentosRadicados/
  IListaDocumentosRadicadosRepository.cs

MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
  CabinetIndexProviders/Radicacion/IRadicacionLegacySourceRepository.cs

MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/
  GabineteMetadata/IStorageGabineteMetadataRepository.cs
```

Localizar el repositorio frontend vigente y revisar completamente el equivalente a:

```text
src/modules/radicacion/consulta/components/
  ConsultaPreviaRadicadoDocumentosPanel.tsx
```

Si alguna ruta cambió, localizar el equivalente real mediante búsqueda antes de crear archivos. Documentar la diferencia; no duplicar implementaciones por no haber encontrado primero la existente.

El cambio archivado de SCRUM-392 es evidencia histórica y no debe reescribirse. La corrección debe vivir en un ticket nuevo, un nuevo cambio OpenSpec y la documentación técnica vigente. Sólo agregar una nota de errata al histórico si la política documental del repositorio lo exige, sin alterar sus resultados ni evidencia original.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## EVIDENCIA REAL QUE ORIGINA LA CORRECCIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La E2E live de SCRUM-392 ejecutada contra API local y MySQL real produjo:

```text
tests: 1
pass:  0
fail:  1

20 candidatos reales evaluados
20 respuestas HTTP 500
Código: GD_DOCUMENT_CONTEXT_UNEXPECTED

Campos configurados en detalle_gabienete con CAMPO_RADICADO=1:
NUMERORADICA: 3
RECIBOCAJA:   3
```

La excepción real fue:

```text
System.InvalidOperationException:
Document field configuration is ambiguous or invalid.
```

Para el radicado real:

```text
2500496700021
```

se verificó:

```text
tipo:             entrante
nombreGabinete:   CONTABIL
CampoRadicado:    ENLASE
HTTP listado:     200
Rows:             1
Pagination.Total: 1
Documento:        15381
Tipo documental:  Factura
```

El consumo exitoso probado fue:

```json
{
  "NombreGabinete": "CONTABIL",
  "CampoRadicado": "ENLASE",
  "Radicado": "2500496700021",
  "DocumentRelationScope": "documentsOnly",
  "SourceModule": "CONSULTA"
}
```

La implementación existente de almacenamiento también asigna el radicado tanto al campo índice configurado como a `ENLASE`:

```csharp
fields[radicadoField] = radicado.Trim();
fields["ENLASE"] = radicado.Trim();
```

El DTO del listado ya declara:

```csharp
public string CampoRadicado { get; set; } = "ENLASE";
```

Estas evidencias demuestran que el código nuevo confundió dos conceptos diferentes:

```text
detalle_gabienete.CAMPO con CAMPO_RADICADO=1
  = campo índice funcional configurable del gabinete

ENLASE
  = campo canónico de relación entre documento y radicado
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Corregir de forma definitiva el flujo:

```text
GET /api/gestor-documental/radicados/{radicado}/contexto-documental
  -> POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
```

para que:

1. Radicación o Workflow resuelvan exclusivamente la identidad del contexto y el gabinete correspondiente.
2. El backend determine el campo canónico de relación documental sin confiar en el frontend.
3. `ENLASE` sea la política explícita de relación documental por radicado.
4. La existencia física de `ENLASE` se valide en el gabinete resuelto antes de devolver un contexto listo.
5. `sourceModule` y `resolutionSource` permanezcan separados semántica y técnicamente.
6. El frontend use el contrato devuelto sin reinterpretar ni inventar gabinete, campo o alcance.
7. CONSULTA permanezca estrictamente en modo lectura.
8. Los contratos, OpenSpec, documentación y pruebas vigentes reflejen una sola decisión coherente.

No crear un provider `CONSULTA`. `CONSULTA` no es una fuente de resolución; es el módulo consumidor y su política funcional.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DECISIONES ARQUITECTÓNICAS CERRADAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Separación semántica obligatoria

```text
resolutionSource = RADICACION | WORKFLOW
  Decide qué resolver obtiene el contexto y el gabinete.

sourceModule = CONSULTA
  Decide el consumidor funcional y las restricciones de sólo lectura.

campoRadicado = ENLASE
  Decide la columna canónica para relacionar documentos con el radicado.
```

Ninguno de estos valores puede derivarse de otro.

### Campo índice frente a campo de relación

`CAMPO_RADICADO=1` conserva su significado legacy como campo índice funcional del gabinete. Puede devolver `RADICADO`, `NUMERORADICA`, `RECIBOCAJA` u otro valor válido para almacenamiento/indexación.

No debe utilizarse para seleccionar la columna del filtro de `ListaDocumentosRadicados/query`.

La relación documental por radicado usa:

```text
ENLASE
```

### Validación física fail-closed

Resolver `ENLASE` por política no significa asumir silenciosamente que toda tabla histórica está bien formada. El backend debe verificar que el gabinete resuelto contiene físicamente la columna `ENLASE`.

Reutilizar o extraer limpiamente la capacidad existente equivalente a:

```csharp
IStorageGabineteMetadataRepository.GetPhysicalColumnsAsync(
    nombreGabinete,
    defaultAlias)
```

Si `ENLASE` no existe físicamente:

```text
HTTP 500
GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID
```

No intentar secuencialmente otros nombres de campo. No consultar datos con columnas candidatas hasta encontrar coincidencias. No ocultar una configuración inválida mediante fallback.

### Contrato explícito

`resolutionSource` sigue siendo obligatorio. No inferirlo desde:

- `sourceModule`;
- `tipo`;
- formato del radicado;
- existencia en tablas;
- provider configurado en almacenamiento;
- estado del frontend.

`sourceModule`, cuando se informe, sólo acepta `CONSULTA` en este contrato.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ALCANCE MULTIRREPOSITORIO OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Inspeccionar y modificar únicamente donde corresponda:

```text
DocuArchi.Api
  Contrato HTTP, Controller, composición y DI.

MiApp.DTOs
  Request/response y contratos serializables.

MiApp.Models
  Política canónica de relación documental y modelos internos.

MiApp.Services
  Orquestador, resolvers, errores, autorización y validación.

MiApp.Repository
  Resolución del contexto, metadatos físicos y listado documental.

DocuArchiCore
  Pruebas, runner E2E, OpenSpec y documentación técnica.

Frontend React vigente
  Cliente HTTP tipado, hooks/componentes y pruebas de contrato.
```

No introducir referencias circulares entre Repository, Services y Models. Si la validación de columna física requiere compartir una abstracción, ubicarla en la capa dueña de metadatos y consumirla mediante interfaz registrada por DI.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATO HTTP OBLIGATORIO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Request Radicación

```http
GET /api/gestor-documental/radicados/2500496700021/contexto-documental
    ?tipo=entrante
    &sourceModule=CONSULTA
    &resolutionSource=RADICACION
Authorization: Bearer <token>
Accept: application/json
```

### Response esperada

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "radicado": "2500496700021",
    "tipo": "entrante",
    "nombreGabinete": "CONTABIL",
    "sourceModule": "CONSULTA",
    "codigoImpl": "consulta",
    "nombreModulo": "consulta",
    "campoRadicado": "ENLASE",
    "documentRelationScope": "documentsOnly",
    "idTareaWorkflow": null,
    "businessKey": "2500496700021"
  },
  "meta": {
    "status": "ok",
    "requestId": "<trace-id-real>",
    "responseVersion": "1.0",
    "total": 1
  },
  "errors": []
}
```

La adición de `resolutionSource` a la respuesta sólo se realizará si un análisis contractual demuestra que aporta valor y puede hacerse de forma aditiva. No es requisito para corregir la falla si el request ya conserva la fuente explícita y el contexto interno la registra.

### POST encadenado

El frontend debe construirlo con los valores confiables devueltos por el GET:

```http
POST /api/GestorDocumental/Documentos/ListaDocumentosRadicados/query
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "ColumnMode": 2,
  "SearchType": 1,
  "SortField": "ID",
  "SortDir": "ASC",
  "Page": 1,
  "PageSize": 25,
  "StructuredFilters": [],
  "IncludeConfig": false,
  "EnablePagination": true,
  "ViewMode": "flatDocuments",
  "TableId": "InboxListaDocumentosRadicado",
  "NombreGabinete": "CONTABIL",
  "CampoRadicado": "ENLASE",
  "Radicado": "2500496700021",
  "DocumentRelationScope": "documentsOnly",
  "SourceModule": "CONSULTA"
}
```

Aunque el GET entregue contexto, el POST no debe confiar ciegamente en `NombreGabinete`, `CampoRadicado`, `Radicado`, `DocumentRelationScope` ni `SourceModule` enviados por el cliente. Debe revalidar identidad, contexto, pertenencia y permisos conforme a la especificación vigente de SCRUM-392.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CAMBIOS BACKEND OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Política central

Crear o ajustar un catálogo central con un nombre semántico inequívoco, equivalente a:

```csharp
public static class DocumentRelationPolicy
{
    public const string RadicadoField = "ENLASE";
    public const string DocumentsOnlyScope = "documentsOnly";
}
```

No reutilizar una allowlist denominada genéricamente `AllowedRadicadoFields` para mezclar campos índice y campos de relación.

### Resolver de Radicación

Debe:

1. validar request, usuario y alias;
2. resolver radicado, tipo, gabinete y tarea conforme al contrato existente;
3. preservar reglas de unicidad y ambigüedad;
4. asignar el campo de relación canónico `ENLASE`;
5. verificar que la tabla física del gabinete contiene `ENLASE`;
6. devolver un único candidato listo o un error catalogado.

Debe dejar de llamar a `ResolveCampoRadicadoAsync` basado en `CAMPO_RADICADO=1` para construir el filtro del listado.

### Resolver de Workflow

Aplicar la misma política de relación documental `ENLASE` después de resolver de forma segura:

- ruta;
- tabla dinámica confiable;
- tarea;
- radicado/business key;
- gabinete.

Mantener las validaciones de mismatch, identificador seguro, unicidad y alias Workflow. Verificar físicamente `ENLASE` en el gabinete resultante.

### Repository

Separar las operaciones según su significado:

```text
ResolveConfiguredIndexFieldAsync
  Campo índice funcional de almacenamiento, si algún flujo todavía lo necesita.

ValidateDocumentRelationFieldAsync
  Confirma que ENLASE existe físicamente en el gabinete.
```

No conservar `ResolveCampoRadicadoAsync` con un nombre ambiguo si su implementación consulta `CAMPO_RADICADO=1`. Renombrar, reubicar o eliminar según consumidores reales y actualizar todas las referencias de forma atómica.

### Errores

Una columna física ausente, metadata inconsistente o configuración de gabinete inválida debe mapearse a:

```text
GD_DOCUMENT_CONTEXT_CONFIGURATION_INVALID
HTTP 500
meta.status = configuration_invalid
```

`GD_DOCUMENT_CONTEXT_UNEXPECTED` queda reservado para fallos realmente no anticipados. No devolver SQL, nombres de conexión, tokens, contraseñas ni stack traces al cliente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CAMBIOS FRONTEND OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Definir tipos diferentes para evitar confundir conceptos:

```ts
type ContextResolutionSource = "RADICACION" | "WORKFLOW";
type DocumentConsumerModule = "CONSULTA";

interface DocumentContextRequest {
  radicado: string;
  tipo?: "entrante" | "saliente";
  resolutionSource: ContextResolutionSource;
  sourceModule: DocumentConsumerModule;
}
```

La invocación de Radicación debe ser equivalente a:

```ts
fetchConsultaPreviaDocumentosContexto({
  radicado,
  tipo: row?.tipo ?? "entrante",
  resolutionSource: "RADICACION",
  sourceModule: "CONSULTA"
});
```

Eliminar nombres ambiguos como:

```text
CONTEXT_RESOLUTION_SOURCE_MODULE
```

Preferir:

```text
CONTEXT_RESOLUTION_SOURCE
DOCUMENT_CONSUMER_MODULE
```

El frontend no debe:

- convertir `sourceModule=CONSULTA` en `RADICACION`;
- omitir `resolutionSource`;
- fijar un gabinete por conocimiento de pantalla;
- recalcular el campo de relación;
- continuar al POST si el GET falla;
- habilitar mutaciones por parámetros locales.

Agregar prueba sobre la URL/request exacta y una prueba del encadenamiento GET -> POST.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## SEGURIDAD Y AUTORIZACIÓN POR RECURSO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La corrección no debe reducir las obligaciones de seguridad de SCRUM-392.

- `[Authorize]` continúa siendo obligatorio.
- Validar `usuarioid`, `defaulalias` y `defaulaliaswf` cuando aplique.
- El backend debe verificar que el usuario tiene acceso al radicado/contexto solicitado.
- El POST debe recomputar o revalidar gabinete y relación; no confiar únicamente en el GET anterior.
- `CONSULTA` mantiene `CanDelete=false` y no habilita almacenar, editar, reemplazar, firmar ni eliminar.
- Cambiar `CampoRadicado`, `NombreGabinete`, `Radicado` o `SourceModule` desde el cliente no puede permitir acceso cruzado.
- La verificación física de `ENLASE` debe usar identificadores provenientes de catálogos confiables y validación estricta; no concatenar entrada arbitraria del usuario.

No usar la corrección funcional como excusa para aplazar una autorización por recurso declarada como obligatoria en la especificación vigente.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ACCESO A DATOS Y COMPATIBILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Mantener compatibilidad con MySQL legacy soportado por el sistema.
- Usar `DapperCrudEngine` y `QueryOptions`; no introducir acceso ADO.NET paralelo.
- Parametrizar valores.
- Validar cualquier nombre dinámico de tabla o columna contra metadata confiable y patrón estricto.
- Evitar consultas N+1: deduplicar candidatos equivalentes antes de validar el esquema físico del gabinete.
- La validación de `ENLASE` puede usar cache de metadata existente respetando su invalidación/configuración.
- No crear tablas ni migraciones de datos para resolver esta corrección.
- No actualizar masivamente `detalle_gabienete.CAMPO_RADICADO`.
- No convertir `NUMERORADICA` o `RECIBOCAJA` en aliases artificiales de `ENLASE`.
- Conservar el uso de esos campos donde sean índices funcionales válidos de almacenamiento.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBSERVABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Registrar logs estructurados y sanitizados con:

- `requestId`;
- `usuarioId`;
- `resolutionSource`;
- hash corto del radicado, nunca el radicado completo si la política exige minimización;
- gabinete resuelto cuando sea admisible;
- campo de relación seleccionado (`ENLASE`);
- etapa: `resolve`, `validate_physical_schema`, `list`, `complete`;
- duración;
- código funcional;
- cantidad de candidatos;
- cantidad y total de documentos.

No registrar token, contraseña, cadena de conexión, SQL completo con datos sensibles ni excepciones en la respuesta HTTP.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

### Unitarias y contractuales

- `resolutionSource=RADICACION` selecciona sólo el resolver de Radicación.
- `sourceModule=CONSULTA` se mantiene separado de la fuente.
- ausencia de `resolutionSource` retorna `400`.
- `sourceModule=RADICACION` retorna `400` en este contrato.
- contexto válido devuelve `campoRadicado=ENLASE`.
- `CAMPO_RADICADO=1` con `NUMERORADICA` no cambia la relación documental.
- `CAMPO_RADICADO=1` con `RECIBOCAJA` no cambia la relación documental.
- columna física `ENLASE` ausente retorna configuración inválida.
- candidatos duplicados equivalentes no producen consultas N+1.
- respuesta mantiene envelope, camelCase, requestId y versión.

### Repositories e integración

- resolver Radicación obtiene correctamente tipo y gabinete.
- resolver Workflow valida ruta, tarea, mismatch y gabinete.
- metadata física confirma `ENLASE` con comparación case-insensitive.
- listado filtra por `ENLASE = radicado`.
- manipular gabinete/campo/radicado es rechazado por reautorización server-side.

### Frontend

- el GET envía simultáneamente `sourceModule=CONSULTA` y `resolutionSource=RADICACION`.
- el POST sólo ocurre después de un GET exitoso.
- el POST usa los valores retornados por el contexto.
- un GET `400`, `403`, `404`, `409` o `500` muestra estado controlado y no dispara el POST.
- recarga/hidratación no reutiliza contexto de otro radicado.

### E2E real mínima

Ejecutar contra API y MySQL reales:

```text
2500496700021
```

Debe demostrar:

```text
GET contexto:       HTTP 200
tipo:               entrante
nombreGabinete:     CONTABIL
campoRadicado:      ENLASE
POST listado:       HTTP 200
Rows:               >= 1
Pagination.Total:   >= 1
documento conocido: 15381, mientras el dato real permanezca disponible
CanDelete:           false
```

Ejecutar además con:

```text
2600496700085
```

y documentar el resultado real sin inventar datos esperados. Si el radicado no existe, demostrar `404`; si existe, el GET y POST deben completar según su contexto persistido.

Cubrir negativos:

- tipo contrario;
- sin token;
- sin `resolutionSource`;
- `sourceModule` inválido;
- Workflow mismatch;
- gabinete sin `ENLASE` mediante fixture controlado;
- manipulación del POST.

La E2E no aprueba si sólo valida el GET. Debe completar el POST con colección no vacía para al menos un fixture real.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OPENSPEC Y TRAZABILIDAD

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear un nuevo cambio OpenSpec asociado al ticket de corrección, por ejemplo:

```text
openspec/changes/scrum-xxx-correccion-campo-relacion-documental-enlase/
```

Debe contener como mínimo:

- `proposal.md` con causa, alcance e impacto multirrepositorio;
- `design.md` con la separación campo índice/campo de relación;
- delta spec que modifique la capacidad vigente `jira-scrum-392` o la capacidad funcional correspondiente;
- `tasks.md` atómico con trazabilidad requisito -> diseño -> prueba;
- evidencia de validación y revisión arquitectónica exigida por el repositorio.

No editar retroactivamente:

```text
openspec/changes/archive/2026-09-07-scrum-392-lista-contexto-global-radicado/
```

Al archivar la corrección, la especificación vigente debe quedar actualizada y la historia debe mostrar claramente:

```text
SCRUM-392      capacidad original
SCRUM-XXX      corrección del significado de campoRadicado
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACIÓN OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Buscar y actualizar la documentación técnica vigente afectada, incluyendo:

```text
Docs/ListaDocumentosRadicado/ContextoDocumental/Core/
Docs/Architecture/ListaDcoumentosRadicado/Exploracion/
Docs/Architecture/ListaDcoumentosRadicado/Prompt/
openspec/specs/jira-scrum-392/spec.md
```

Actualizar afirmaciones que presenten `RADICADO`, `ENLASE`, `NUMERORADICA` y `RECIBOCAJA` como una sola allowlist de relación documental.

Documentar explícitamente:

```text
Campo índice funcional configurable:
  detalle_gabienete.CAMPO donde CAMPO_RADICADO=1

Campo canónico de relación documental por radicado:
  ENLASE
```

Mantener una sola fuente vigente para esta decisión y enlazarla desde los documentos del ticket. No borrar evidencia E2E histórica; marcarla como evidencia previa superada por la corrección cuando corresponda.

Crear documentación de cierre con:

- resumen;
- análisis de causa raíz;
- contrato final;
- inventario de funciones modificadas;
- pruebas unitarias, integración y E2E;
- evidencia real de ambos radicados;
- riesgos y compatibilidad;
- decisión de no migración de datos;
- rollback de código/configuración si aplica.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## RESTRICCIONES CRÍTICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- No crear provider `CONSULTA` para resolver Radicación.
- No enviar `SourceModule=RADICACION` como sustituto de `resolutionSource`.
- No hacer opcional `resolutionSource` mediante inferencias silenciosas.
- No pedir al frontend que determine `CampoRadicado`.
- No usar `CAMPO_RADICADO=1` como campo de relación del listado.
- No ampliar la allowlist a `NUMERORADICA` y `RECIBOCAJA` para ocultar la causa raíz.
- No agregar fallback entre columnas.
- No confiar en parámetros del POST para autorización.
- No introducir SQL concatenado con entrada del usuario.
- No modificar masivamente datos legacy.
- No crear rutas duplicadas ni servicios paralelos.
- No reescribir el OpenSpec archivado de SCRUM-392.
- No dejar cambios frontend y backend descoordinados.
- No declarar éxito sin E2E real GET -> POST.
- No incluir secretos, tokens ni cadenas de conexión en logs, documentación o commits.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACIÓN

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

- Existe un ticket de corrección diferente de SCRUM-392 y un nuevo cambio OpenSpec trazable.
- El backend separa `resolutionSource`, `sourceModule` y campo de relación.
- Radicación y Workflow resuelven el gabinete sin cascada entre fuentes.
- El contexto canónico devuelve `campoRadicado=ENLASE`.
- El backend valida físicamente `ENLASE` en el gabinete y falla cerrado si falta.
- `CAMPO_RADICADO=1` conserva su uso de índice funcional y deja de gobernar el listado.
- El frontend envía `resolutionSource=RADICACION` y `sourceModule=CONSULTA`.
- El POST consume el contexto y revalida seguridad en servidor.
- CONSULTA permanece de sólo lectura y `CanDelete=false`.
- `2500496700021` completa GET y POST con evidencia real.
- `2600496700085` queda probado y documentado con su resultado real.
- Los errores esperados no se presentan como `GD_DOCUMENT_CONTEXT_UNEXPECTED`.
- Las pruebas unitarias, contractuales, DI, repository, integración, frontend, regresión y E2E pasan.
- OpenAPI y documentación vigente reflejan el contrato final.
- No quedan allowlists ambiguas, providers artificiales, fallbacks, secretos ni archivos temporales.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DEFINICIÓN DE TERMINADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

La corrección sólo está terminada cuando:

- todos los repositorios afectados compilan desde reconstrucción limpia;
- los contratos frontend/backend están sincronizados;
- el GET devuelve contexto canónico válido;
- el POST devuelve documentos reales usando `ENLASE`;
- la autorización por recurso está probada en cada borde sensible;
- los códigos HTTP y funcionales cumplen la especificación;
- la metadata física se valida sin N+1 ni SQL inseguro;
- no se alteraron datos legacy para hacer pasar la prueba;
- la suite focal y la regresión completa pasan o cada fallo preexistente queda demostrado;
- la E2E real conserva reporte reproducible y sanitizado;
- documentación y OpenSpec vigente fueron actualizados;
- `git diff --check` no reporta errores;
- no existen cambios ajenos, binarios, logs, credenciales ni artefactos temporales en el diff;
- el cambio nuevo queda listo para revisión y sólo se archiva después de integrar todos los repositorios compatibles.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ENTREGABLE FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Reportar de forma verificable:

1. ticket y ruta del nuevo cambio OpenSpec;
2. causa raíz demostrada;
3. decisión arquitectónica campo índice frente a campo de relación;
4. archivos creados/modificados por repositorio;
5. funciones agregadas, modificadas, renombradas o eliminadas;
6. contrato HTTP final GET y POST;
7. autorización y política de sólo lectura;
8. validación física de `ENLASE`;
9. pruebas ejecutadas y resultados;
10. evidencia real de `2500496700021` y `2600496700085`;
11. documentación y especificaciones actualizadas;
12. compatibilidad, riesgos residuales y rollback;
13. confirmación de que no se reescribió el cambio archivado de SCRUM-392.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCIÓN FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar integralmente la corrección del contexto documental sin ampliar allowlists para ocultar el defecto. Mantener separados `resolutionSource=RADICACION|WORKFLOW`, `sourceModule=CONSULTA` y `campoRadicado=ENLASE`; resolver dinámicamente sólo el contexto y el gabinete, validar físicamente la columna de relación, reautorizar cada operación sensible y sincronizar frontend, backend, OpenSpec, OpenAPI, pruebas y documentación. Preservar la historia archivada de SCRUM-392 y entregar evidencia E2E real del flujo completo GET contexto -> POST listado.
