# Documento técnico para integración frontend

## 1. Objetivo, alcance y fuentes

Este documento define el contrato que debe consumir el frontend para preparar el formulario de creación de expedientes de SCRUM-400. Describe exclusivamente los nueve endpoints implementados, su seguridad, parámetros, respuestas, estados UI y evidencia E2E obtenida contra la API y la base MySQL de pruebas.

La implementación revisada reside en `DocuArchi.Api`, `MiApp.Services`, `MiApp.Repository` y `MiApp.DTOs`. SCRUM-400 no modifica el repositorio frontend ni define componentes React. Quedan fuera del alcance la persistencia del expediente y la carga de series/subseries: `create-model` prepara el formulario, no guarda información.

Fuentes principales: `ExpedienteCreateDtos.cs`, `ExpedienteCreateModelService.cs`, `ExpedienteCreateCatalogRepositories.cs` y los cuatro controllers relacionados en `DocuArchi.Api`.

## 2. Seguridad y límites arquitectónicos

- Todos los endpoints tienen `[Authorize]`; enviar `Authorization: Bearer {JWT}`.
- El backend obtiene el tenant del claim `defaulalias` y el usuario mediante `ICurrentUserService`.
- El frontend nunca envía alias, usuario autenticado, conexión, tabla ni columna.
- `GET /api/gestion-expedientes/create-model` exige `gd.exp.registrar`.
- `GA_MANAGER_GESTION` determina si los instrumentos tienen alcance global.
- `organigramaId` es un filtro solicitado, no autoridad. El backend calcula y valida el alcance.
- `capabilities` gobierna la presentación, pero no reemplaza la autorización del servidor.

## 3. Flujo frontend

| Momento | Solicitud | Decisión frontend | Resultado |
|---|---|---|---|
| Apertura | `GET /api/gestion-expedientes/create-model` | No duplicar los catálogos incluidos | Modelo, capacidades y defaults |
| Cambio de organigrama | `GET /api/estructura-organica/areas?organigramaId={id}` | Limpiar primero el área | Áreas autorizadas |
| Búsqueda de responsable | `GET /api/usuarios/responsables/search?texto={texto}&limit=20` | Trim, mínimo 3 caracteres y debounce | Máximo 20 responsables |
| 401 | No tratar como catálogo vacío | Ejecutar flujo de sesión | Reautenticación |
| 403 | No ampliar alcance localmente | Bloquear acción | Autoridad backend |
| 400 | Conservar formulario | Corregir entrada | Nueva solicitud |
| 500 | Conservar datos digitados | Mostrar reintento y `requestId` | Recuperación controlada |

```text
[EXTERNAL] Usuario abre formulario
        |
        v
[CODE] Frontend -> GET /api/gestion-expedientes/create-model + JWT
        |
        +-- 200/success=true --> catálogos + defaults + capabilities
        +-- 401 --> sesión ausente/vencida
        +-- 403 --> permiso o alcance insuficiente
        `-- 500 --> formulario no preparado; reintento

Cambio de organigrama
        |
        v
limpiar área -> GET /api/estructura-organica/areas?organigramaId={id}
        +-- 200 --> reemplazar opciones
        +-- 400 --> id inválido
        +-- 403 --> fuera de alcance
        `-- 500 --> catálogo no disponible

Búsqueda de responsable
        +-- texto.trim().length < 3 --> no llamar API
        `-- >= 3 --> debounce -> search?texto=...&limit=20
```

## 4. Envoltorio común `AppResponses<T>`

| Propiedad | Tipo | Uso frontend |
|---|---|---|
| `success` | `boolean` | Éxito lógico; evaluar también el HTTP status |
| `message` | `string` | `OK` o código estable de error |
| `data` | `T \| null` | Contrato específico; en error puede ser `null` |
| `errors` | `object[] \| null` | `Code`, `UserMessage`, `RequestId`; hoy conservan PascalCase |
| `meta.status` | `string \| null` | `success` o `error` |
| `meta.requestId` | `string \| null` | Correlación para soporte |
| `meta.total/page/pageSize` | `number` | Permanecen en cero en estos contratos no paginados |
| `meta.responseVersion/retryAfterMs/metadata` | anulables | Sin valor específico en esta implementación |

Ejemplo real de error observado (el `requestId` cambia por solicitud):

```json
{
  "success": false,
  "message": "ORGANIGRAMA_ID_INVALID",
  "data": null,
  "meta": {
    "total": 0,
    "page": 0,
    "pageSize": 0,
    "status": "error",
    "requestId": "0HNOKNHGL6TPO:0000000B",
    "responseVersion": null,
    "retryAfterMs": null,
    "metadata": null
  },
  "errors": [{
    "Code": "ORGANIGRAMA_ID_INVALID",
    "UserMessage": "El organigrama es requerido.",
    "RequestId": "0HNOKNHGL6TPO:0000000B"
  }]
}
```

## 5. Contrato agregado `create-model`

### 5.1 Solicitud

`GET /api/gestion-expedientes/create-model`. No recibe body ni query string. Requiere JWT y `gd.exp.registrar`.

### 5.2 Respuesta `ExpedienteCreateModelDto`

| Propiedad | Tipo | Semántica |
|---|---|---|
| `capabilities` | `ExpedienteCapabilitiesDto` | Acciones y alcance efectivos |
| `tiposExpediente` | `TipoExpedienteDto[]` | Tipos activos |
| `tiposUnidadDocumental` | `TipoUnidadDocumentalDto[]` | Tipos disponibles |
| `unidadesConservacion` | `UnidadConservacionDto[]` | Unidades activas para expediente |
| `fondos` | `FondoDto[]` | Fondos activos |
| `ciclos` | `CicloArchivoDto[]` | Ciclos activos |
| `organigramas` | `OrganigramaDto[]` | Organigramas visibles por alcance |
| `areasIniciales` | `AreaOrganicaDto[]` | Áreas del organigrama efectivo o `[]` |
| `instrumentosIniciales` | `InstrumentoArchivisticoDto[]` | Instrumentos activos dentro del alcance |
| `defaults` | `ExpedienteCreateDefaultsDto` | Selecciones sugeridas y fecha UTC |

No incluye `responsables`, `series` ni `subseries`. Responsables se consultan bajo demanda; SCRUM-400 no provee aquí series/subseries.

### 5.3 Capacidades y defaults

| Campo | Tipo | Regla implementada |
|---|---|---|
| `puedeConsultar` | `boolean` | `true` en modelo exitoso |
| `puedeRelacionar` | `boolean` | `true` en modelo exitoso |
| `puedeCrear` | `boolean` | `true`; la solicitud ya superó `gd.exp.registrar` |
| `puedeEditar` | `boolean` | Permiso `GA_EDITA_EXPEDIENTES` |
| `puedeVerInstrumentosGlobales` | `boolean` | Permiso `GA_MANAGER_GESTION` |
| `scopeInstrumentos` | `string` | `GLOBAL` para manager o alcance efectivo backend |
| `defaults.idOrganigrama` | `number \| null` | Organigrama efectivo |
| `defaults.idArea` | `number \| null` | Primera área autorizada, si existe |
| `defaults.idResponsable` | `number \| null` | Usuario autenticado |
| `defaults.fechaExtremaInicial` | ISO-8601 `string` | `DateTime.UtcNow.Date`; fecha de calendario |

No convertir defaults `null` en `0` ni seleccionar automáticamente el primer elemento.

### 5.4 Ejemplo real sanitizado

La E2E del 17-09-2026 obtuvo HTTP 200, 5 tipos de expediente, 2 tipos documentales, 1 unidad de conservación, 1 fondo, 1 ciclo, 1 organigrama, 5 instrumentos y 0 áreas iniciales para el manager.

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "capabilities": {
      "puedeConsultar": true,
      "puedeRelacionar": true,
      "puedeCrear": true,
      "puedeEditar": true,
      "puedeVerInstrumentosGlobales": true,
      "scopeInstrumentos": "GLOBAL"
    },
    "tiposExpediente": [
      { "idTipoExpediente": 7, "nombre": "ELECTRONICO", "requiereUnidadConservacion": false, "activo": true },
      { "idTipoExpediente": 8, "nombre": "FISICO", "requiereUnidadConservacion": true, "activo": true },
      { "idTipoExpediente": 6, "nombre": "FISICO(DIGITALIZADO)", "requiereUnidadConservacion": true, "activo": true },
      { "idTipoExpediente": 9, "nombre": "HIBRIDO", "requiereUnidadConservacion": true, "activo": true },
      { "idTipoExpediente": 10, "nombre": "MIXTO", "requiereUnidadConservacion": false, "activo": true }
    ],
    "tiposUnidadDocumental": [
      { "idTipoUnidadDocumental": 1, "nombre": "COMPUESTA(EXPEDIENTE)" },
      { "idTipoUnidadDocumental": 2, "nombre": "SIMPLE" }
    ],
    "unidadesConservacion": [{
      "idTipoUnidadConservacion": 3,
      "nombre": "CARPETA CUATRO ALETAS",
      "descripcion": "<valor real del ambiente>",
      "activoParaExpediente": true
    }],
    "fondos": [{ "idFondo": 1, "nombre": "Camara de comercio de villavicencio", "activo": true }],
    "ciclos": [{ "idCiclo": 4, "nombreCiclo": "Archivo Gestión", "idInstrumento": 3, "idTipoInstrumento": 1, "tipoInstrumento": "TRD" }],
    "organigramas": [{ "idOrganigrama": 1, "nombre": "VILLAVIVIENDA", "activo": true }],
    "areasIniciales": [],
    "instrumentosIniciales": [{
      "idInstrumento": 3,
      "nombreInstrumento": "<valor real del ambiente>",
      "idTipoInstrumento": 1,
      "tipoInstrumento": "TRD",
      "idOrganigrama": 1,
      "activo": true,
      "scopeEfectivo": "GLOBAL"
    }],
    "defaults": {
      "idOrganigrama": null,
      "idArea": null,
      "idResponsable": 141,
      "fechaExtremaInicial": "2026-09-17T00:00:00Z"
    }
  },
  "meta": { "status": "success", "requestId": "0HNOKNHGL6TPO:00000003" },
  "errors": []
}
```

`instrumentosIniciales` se abrevia a un elemento. Los textos marcados como valor del ambiente no deben codificarse en el frontend.

## 6. Catálogos individuales y DTOs

| Endpoint | Parámetros | Salida `data` | Filtro/regla |
|---|---|---|---|
| `GET /api/gestion-expedientes/tipos-expediente` | Ninguno | `TipoExpedienteDto[]` | Activos |
| `GET /api/archivo/fondos` | Ninguno | `FondoDto[]` | Activos |
| `GET /api/archivo/ciclos` | Ninguno | `CicloArchivoDto[]` | Activos |
| `GET /api/archivo/unidades-conservacion` | Ninguno | `UnidadConservacionDto[]` | Activas para expediente |
| `GET /api/archivo/tipos-unidad-documental` | Ninguno | `TipoUnidadDocumentalDto[]` | Orden por nombre |
| `GET /api/estructura-organica/organigramas` | Ninguno | `OrganigramaDto[]` | Manager: activos; restringido: organigrama efectivo |
| `GET /api/estructura-organica/areas` | `organigramaId: int > 0` | `AreaOrganicaDto[]` | Activas, públicas y autorizadas |
| `GET /api/usuarios/responsables/search` | `texto` trim mínimo 3; `limit=20` | `ResponsableGestionDto[]` | Activos; nombre, identificación o login; límite servidor 1..20 |

| DTO | Propiedades JSON exactas |
|---|---|
| `TipoExpedienteDto` | `idTipoExpediente: number`, `nombre: string`, `requiereUnidadConservacion: boolean`, `activo: boolean` |
| `TipoUnidadDocumentalDto` | `idTipoUnidadDocumental: number`, `nombre: string` |
| `UnidadConservacionDto` | `idTipoUnidadConservacion: number`, `nombre: string`, `descripcion: string \| null`, `activoParaExpediente: boolean` |
| `FondoDto` | `idFondo: number`, `nombre: string`, `activo: boolean` |
| `CicloArchivoDto` | `idCiclo: number`, `nombreCiclo: string`, `idInstrumento: number`, `idTipoInstrumento: number`, `tipoInstrumento: string` |
| `OrganigramaDto` | `idOrganigrama: number`, `nombre: string`, `activo: boolean` |
| `AreaOrganicaDto` | `idArea: number`, `idOrganigrama: number`, `codigo: string \| null`, `nombre: string`, `activo: boolean` |
| `ResponsableGestionDto` | `idResponsable: number`, `nombreCompleto: string`, `identificacion: string \| null`, `cargo: string \| null`, `area: string \| null` |
| `InstrumentoArchivisticoDto` | `idInstrumento: number`, `nombreInstrumento: string`, `idTipoInstrumento: number`, `tipoInstrumento: string`, `idOrganigrama: number \| null`, `activo: boolean`, `scopeEfectivo: string` |

En los modelos agregados `create-model` y `edit-model`, `CicloArchivoDto` siempre incluye contexto real: `idInstrumento` e `idTipoInstrumento` son positivos y `tipoInstrumento` no está vacío. El frontend debe filtrar y relacionar ciclos mediante la pareja `(idInstrumento, idCiclo)`; `idCiclo` no se sustituye por `idTipoInstrumento`. El catálogo independiente `GET /api/archivo/ciclos` conserva su semántica global y no es la fuente para construir esa relación contextual.

Ejemplo real de responsables:

```http
GET /api/usuarios/responsables/search?texto=mar&limit=999
Authorization: Bearer {JWT}
```

El servidor normalizó `999` a `20` y retornó HTTP 200 con 15 registros reales. Forma de cada elemento:

```json
{
  "idResponsable": 141,
  "nombreCompleto": "<dato real no versionado>",
  "identificacion": "<dato o null>",
  "cargo": "<dato o null>",
  "area": "<dato o null>"
}
```

La E2E compara cada fila contra MySQL, pero no versiona datos personales.

## 7. Reglas de presentación

- Si `requiereUnidadConservacion` es `true`, habilitar la selección correspondiente; si es `false`, no inferir ni enviar un ID ficticio.
- Al cambiar organigrama, borrar el área vigente antes de cargar opciones.
- Usar IDs como valor y nombres como etiqueta; nunca el índice del arreglo.
- HTTP 200 con `[]` es válido, no un error.
- No codificar IDs, nombres ni cantidades observadas en pruebas.
- No solicitar en paralelo los catálogos ya contenidos en `create-model` salvo recarga explícita.

## 8. Tipos TypeScript recomendados

```ts
interface AppResponse<T> {
  success: boolean; message: string; data: T | null;
  meta: { total: number; page: number; pageSize: number; status: string | null;
    requestId: string | null; responseVersion: string | null;
    retryAfterMs: number | null; metadata: Record<string, unknown> | null } | null;
  errors: Array<{ Code?: string; UserMessage?: string; RequestId?: string }> | null;
}
interface ExpedienteCreateModel {
  capabilities: ExpedienteCapabilities; tiposExpediente: TipoExpediente[];
  tiposUnidadDocumental: TipoUnidadDocumental[]; unidadesConservacion: UnidadConservacion[];
  fondos: Fondo[]; ciclos: CicloArchivo[]; organigramas: Organigrama[];
  areasIniciales: AreaOrganica[]; instrumentosIniciales: InstrumentoArchivistico[];
  defaults: { idOrganigrama: number | null; idArea: number | null;
    idResponsable: number | null; fechaExtremaInicial: string };
}
interface ExpedienteCapabilities { puedeConsultar: boolean; puedeRelacionar: boolean; puedeCrear: boolean; puedeEditar: boolean; puedeVerInstrumentosGlobales: boolean; scopeInstrumentos: string; }
interface TipoExpediente { idTipoExpediente: number; nombre: string; requiereUnidadConservacion: boolean; activo: boolean; }
interface TipoUnidadDocumental { idTipoUnidadDocumental: number; nombre: string; }
interface UnidadConservacion { idTipoUnidadConservacion: number; nombre: string; descripcion: string | null; activoParaExpediente: boolean; }
interface Fondo { idFondo: number; nombre: string; activo: boolean; }
interface CicloArchivo { idCiclo: number; nombreCiclo: string; idInstrumento: number; idTipoInstrumento: number; tipoInstrumento: string; }
interface Organigrama { idOrganigrama: number; nombre: string; activo: boolean; }
interface AreaOrganica { idArea: number; idOrganigrama: number; codigo: string | null; nombre: string; activo: boolean; }
interface ResponsableGestion { idResponsable: number; nombreCompleto: string; identificacion: string | null; cargo: string | null; area: string | null; }
interface InstrumentoArchivistico { idInstrumento: number; nombreInstrumento: string; idTipoInstrumento: number; tipoInstrumento: string; idOrganigrama: number | null; activo: boolean; scopeEfectivo: string; }
```

Son tipos del wire contract; no obligan a duplicarlos si el frontend ya centraliza contratos.

## 9. Errores implementados

| HTTP | `message` | Tratamiento |
|---:|---|---|
| 400 | `ORGANIGRAMA_ID_INVALID` | Solicitar ID válido |
| 400 | `RESPONSABLE_SEARCH_TEXT_INVALID` | Esperar mínimo 3 caracteres |
| 401 | Middleware | Reautenticar |
| 403 | `EXPEDIENTE_CREATE_FORBIDDEN` | Bloquear creación |
| 403 | `EXPEDIENTE_SCOPE_FORBIDDEN` | Restaurar alcance autorizado |
| 500 | `EXPEDIENTE_CREATE_MODEL_FAILED` | No pintar modelo parcial |
| 500 | `EXPEDIENTE_TYPE_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `DOCUMENT_UNIT_TYPE_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `CONSERVATION_UNIT_TYPE_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `FONDO_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `ARCHIVE_CYCLE_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `ORGANIGRAMA_CATALOG_FAILED` | Reintento de catálogo |
| 500 | `AREA_CATALOG_FAILED` | Conservar organigrama y reintentar |
| 500 | `RESPONSABLE_CATALOG_FAILED` | Conservar texto y reintentar |

Mostrar `errors[0].UserMessage` cuando exista y registrar `meta.requestId`; no exponer excepciones.

## 10. Pruebas frontend mínimas

- El adaptador agrega JWT, pero no alias/usuario/tabla/columna.
- Deserializa éxito, error con `data: null` y éxito con `[]`.
- Una sola carga inicial de `create-model`.
- Defaults anulables sin conversión a cero.
- Capacidades aplicadas a acciones UI.
- Cambio de organigrama limpia y recarga áreas.
- Búsqueda responsable con debounce, cancelación, mínimo 3 y máximo 20.
- No espera responsables, series ni subseries en `create-model`.
- Cubre loading, empty, success, 400, 401, 403 y retry de 500.

## 11. Evidencia E2E real

Comando usado por el lanzador aislado con credenciales ingresadas por TTY:

```powershell
powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum400-real.ps1
```

Resultado: compilación correcta; `1` prueba, `1` aprobada, `0` fallidas; duración `100568.8701 ms`. La API aislada se detuvo y las credenciales se retiraron al terminar.

`Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js` autentica manager y usuario restringido, consume los contratos y compara fila por fila contra MySQL. Verifica claves del modelo, ausencia de responsables/series/subseries, límite 20 y caminos 400/401/403.

Evidencia sanitizada:

- `Tools/e2e-agent/reports/scrum-400-expediente-create-model-live/summary.json`
- `Tools/e2e-agent/reports/scrum-400-expediente-create-model-live/report.html`

Se registraron 13 escenarios. La prueba usa datos reales, pero no persiste credenciales ni datos personales.

## 12. Trazabilidad

| Responsabilidad | Símbolo real |
|---|---|
| Modelo agregado | `GestionExpedientesCreateModelController.GetCreateModel()` → `IExpedienteCreateModelService.GetAsync(string, string)` |
| Tipos | `GetTypes()` → `ListExpedienteTypesAsync(string, string)` |
| Archivo | `ArchivoCatalogosController` → `ListFondosAsync`, `ListCyclesAsync`, `ListConservationUnitTypesAsync`, `ListDocumentUnitTypesAsync` |
| Estructura | `EstructuraOrganicaController` → `ListOrganigramasAsync` / `ListAreasAsync` |
| Responsables | `ResponsablesGestionController.Search(string, int)` → `SearchResponsablesAsync(string, int, string, string)` |
| DTOs | `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs` |
| Servicio | `MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteCreateModelService.cs` |
| Repositorios | `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteCreateCatalogRepositories.cs` |

## 13. Checklist y límites

- [ ] Consumir `create-model` una vez al abrir.
- [ ] Enviar JWT y ningún dato de infraestructura.
- [ ] Respetar propiedades y nulabilidad del contrato.
- [ ] Recargar áreas al cambiar organigrama.
- [ ] Buscar responsables bajo demanda.
- [ ] Manejar 400/401/403/500 y conservar `requestId`.
- [ ] No codificar datos del ambiente.

Contrato y símbolos fueron contrastados con SCRUM-400. No se verificó una implementación React concreta porque el cambio no incorpora código frontend. La prueba documental valida correspondencia estructural y la E2E valida API/datos reales; ninguna demuestra por sí sola el comportamiento visual de un consumidor futuro.
# Actualización SCRUM-412

El valor idTipoUnidadConservacion del catálogo GET /api/archivo/unidades-conservacion se envía como idUnidadConservacion en create/edit. Ambos nombres apuntan hoy a tipo_unidad_conservacion.ID_TIPO_UNIDAD; no es un ID físico de unidad_conservacion. Las subseries se consultan mediante el endpoint jerárquico de instrumentos.
