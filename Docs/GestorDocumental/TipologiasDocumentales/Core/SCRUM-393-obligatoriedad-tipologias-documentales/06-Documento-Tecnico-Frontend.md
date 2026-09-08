# SCRUM-393 - Documento técnico de integración frontend

## 1. Objetivo frontend

Esta guía describe cómo consultar las tipologías documentales y determinar, antes de cargar un archivo, si el usuario debe seleccionar alguna tipología.

El frontend no debe reconstruir reglas legacy ni deducirlas por la cantidad de elementos. La decisión procede exclusivamente de:

```text
data.requiereTipologia
```

Es indispensable distinguir:

| Campo | Pregunta que responde | Uso inmediato |
|---|---|---|
| `requiereTipologia` | ¿El archivo debe tener seleccionada alguna tipología? | Hacer obligatorio el selector. |
| `tipologias[].obligatorio` | ¿Esta tipología específica es requerida para completar el trámite? | Informar o controlar completitud cuando el flujo lo implemente. |
| `tipologias[].unico` | ¿Esta tipología puede aparecer una sola vez? | Impedir una selección repetida dentro del alcance funcional. |

`obligatorio` no sustituye a `requiereTipologia`. Una lista puede contener tipologías obligatorias y, aun así, la política que controla la selección de cada archivo se consulta separadamente.

## 2. Alcance funcional para UI

Incluye:

- Consulta autenticada del GET existente.
- Adopción explícita del contrato V2.
- RADICACION, WORKFLOW, PRODUCCION, TRD_SERIE, TRD_SUBSERIE y MIGRACION.
- Renderizado del selector y sus indicadores.
- Validación de selección requerida.
- Tratamiento de lista vacía, errores y reintentos.
- Compatibilidad con consumidores V1.

No incluye:

- Modificar `POST /api/gestor-documental/almacenamiento`.
- Enviar `requiereTipologia`, `obligatorio` o `unico` como autoridad al backend.
- Implementar en UI la validación de completitud al terminar Workflow.
- Consultar servicios ASMX legacy.

## 3. Endpoint y versionamiento

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer {jwt}
Accept: application/json
```

La ruta no cambia. El contrato se selecciona mediante query string:

| Solicitud | Forma de `data` | Consumidor |
|---|---|---|
| Sin `versionContrato=2` | Arreglo V1 `[{ Id, Descripcion }]` | Integraciones existentes. |
| Con `versionContrato=2` | Objeto V2 con política, contexto y `tipologias[]` | Toda implementación frontend nueva. |

Regla: las pantallas nuevas deben enviar siempre `versionContrato=2`. No deben intentar detectar dinámicamente V1/V2 como comportamiento normal.

## 4. Seguridad y permisos

El endpoint tiene `[Authorize]`. El frontend únicamente envía el JWT; los aliases se obtienen de claims del token.

| Claim backend | Uso | ¿Lo envía frontend como parámetro? |
|---|---|---:|
| `defaulalias` | Selecciona la base funcional. Es obligatorio. | No. |
| `defaulaliaswf` | Base de Workflow cuando aplica. | No. |
| `usuarioid` | Trazabilidad en logs. | No. |

No registrar ni persistir en logs, analytics o storage del navegador:

- JWT o header Authorization.
- Aliases y connection strings.
- SQL, stack trace o rutas físicas.
- `ID_TIPO_DOCUMENTAL_CHEQUEO`.

Ante `401`, renovar sesión si existe ese mecanismo. Ante `403`, ocultar o deshabilitar la capacidad según la política de permisos de la aplicación.

## 5. Tabla de flujo frontend

| Paso | Acción UI | Endpoint/función | Entrada | Salida | Alimenta a | Estado UI |
|---:|---|---|---|---|---|---|
| 1 | Determinar módulo y entidad activa | Estado del formulario | contexto e identificadores | `TipologiasQueryV2` | Paso 2 | preparando |
| 2 | Consultar reglas | GET tipologías | query + JWT | `AppResponses<TipologiasDocumentalesData>` | Pasos 3 y 4 | loading |
| 3 | Configurar selector | mapper local | `data.tipologias` | opciones visuales | selección | ready/empty |
| 4 | Configurar obligatoriedad | validador local | `data.requiereTipologia` | regla required | submit/carga | ready |
| 5 | Seleccionar tipología | control UI | `tipologia.id` | ID canónico | flujo documental | dirty/valid |
| 6 | Validar continuación | `validateTipologiaSelection` | política + selección | válido/mensaje | siguiente acción | valid/invalid |

## 6. Parámetros por contexto

Parámetros comunes:

| Parámetro | Tipo | Requerido | Valores/regla |
|---|---|---:|---|
| `contexto` | string | Sí | Valor canónico en mayúsculas. |
| `versionContrato` | number | Sí para UI nueva | Valor exacto `2`. |

Matriz por contexto:

| Contexto | Parámetros | Resolución | Política esperada |
|---|---|---|---|
| `RADICACION` | `idTipoTramite`, `tipoPlantillaTramite` | Trámite y dirección directos. También existen resoluciones externas documentadas en SCRUM-304. | Configuración real por trámite/dirección. |
| `WORKFLOW` | `idTareaWf`; `idRutaWf` opcional | El backend resuelve ruta, campo y trámite. | Configuración real del trámite resuelto. |
| `PRODUCCION` | `idExpediente` | Serie/subserie del expediente. | `false`; no inferir regla. |
| `TRD_SERIE` | `idSerie` | Tipos documentales de serie. | `false`. |
| `TRD_SUBSERIE` | `idSubSerie` | Tipos documentales de subserie. | `false`. |
| `MIGRACION` | `idSubSerie` o `idSerie` | Preferencia por subserie cuando se suministra. | `false`. |

`tipoPlantillaTramite` debe expresar la dirección real, por ejemplo `RADICACION ENTRANTE` o `RADICACION SALIENTE`. No asumir siempre entrada desde UI.

### 6.1 Contextos funcionales donde puede consumirse la API

La API admite exclusivamente los siguientes seis valores canónicos. El contexto representa el origen funcional desde el cual se va a clasificar o cargar el documento; no es un valor visual ni un texto libre.

| Contexto | ¿Dónde se consume? | ¿Cuándo debe consultarse? | Identificador principal | ¿Informa selección requerida? |
|---|---|---|---|---:|
| `RADICACION` | Formularios de radicación entrante o saliente y cargas asociadas al trámite | Cuando el usuario selecciona o cambia el tipo de trámite o su dirección | `idTipoTramite` | Sí, según configuración real |
| `WORKFLOW` | Bandejas, tareas y formularios de Workflow que permiten adjuntar o clasificar documentos | Después de cargar la tarea y antes de habilitar la carga documental | `idTareaWf` | Sí, según el trámite resuelto |
| `PRODUCCION` | Producción documental sobre un expediente ya existente | Cuando se conoce el expediente destino del documento | `idExpediente` | No; devuelve `false` |
| `TRD_SERIE` | Pantallas que clasifican documentos directamente por una serie documental | Después de seleccionar una serie sin subserie aplicable | `idSerie` | No; devuelve `false` |
| `TRD_SUBSERIE` | Pantallas que clasifican documentos por una subserie documental | Después de seleccionar una subserie | `idSubSerie` | No; devuelve `false` |
| `MIGRACION` | Herramientas controladas de migración o importación documental | Al preparar la clasificación TRD de un documento migrado | `idSubSerie` o `idSerie` | No; devuelve `false` |

### 6.2 RADICACION

Usar este contexto cuando el documento pertenece a un proceso de radicación y la UI conoce directamente el tipo de trámite.

Casos habituales:

- Carga de anexos durante una radicación entrante.
- Carga de documentos durante una radicación saliente.
- Reclasificación preventiva antes de enviar el archivo al flujo documental.
- Consulta desde un radicado externo o integración SII cuando se emplean los parámetros de resolución documentados en SCRUM-304.

Consulta directa recomendada:

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=RADICACION
    &idTipoTramite=1
    &tipoPlantillaTramite=RADICACION%20ENTRANTE
    &versionContrato=2
```

Entradas alternativas soportadas por el resolver existente:

| Alternativa | Parámetros | Uso |
|---|---|---|
| Trámite directo | `idTipoTramite`, `tipoPlantillaTramite` | Opción preferida cuando la pantalla ya conoce el trámite. |
| Radicado externo | `radicadoExterno` | Resolución desde la relación entre radicado externo y expediente. |
| Integración SII | `matricula`, `nombreGabinete` | Resolución desde el caché de expediente SII. |

Para entrada y salida se consultan columnas de relación diferentes. Por ello frontend debe enviar la dirección real y no reutilizar una dirección anterior al cambiar de formulario.

Respuesta funcional:

- `requiereTipologia` procede de `RA_DIG_CONFIG_DIGITALIZACION`.
- `obligatorio` y `unico` proceden de la lista de chequeo del trámite.
- `fuenteConfiguracion` debe ser `RA_DIG_CONFIG_DIGITALIZACION`.

No usar `RADICACION` si únicamente se conoce una serie/subserie y no existe un trámite de radicación.

### 6.3 WORKFLOW

Usar este contexto cuando la carga ocurre dentro de una tarea Workflow. La UI no necesita conocer el tipo de trámite: el backend lo resuelve desde la tarea.

Consulta recomendada:

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=WORKFLOW
    &idTareaWf=156
    &versionContrato=2
```

| Parámetro | Regla |
|---|---|
| `idTareaWf` | Obligatorio y positivo. Identifica la tarea activa. |
| `idRutaWf` | Opcional. Si se envía, es un hint que backend valida contra la tarea. |
| `nombreRutaWorkflow` | No debe ser calculado ni inventado por frontend. |

Flujo de resolución backend:

```text
idTareaWf
  -> ruta Workflow
  -> configuración del campo de trámite
  -> valor del trámite en la tarea
  -> tipo de trámite canónico
  -> política y tipologías
```

Frontend debe volver a consultar cuando cambie `idTareaWf`. Una respuesta perteneciente a una tarea anterior debe descartarse.

La API informa reglas preventivas para la carga. No debe interpretarse como confirmación de que ya se cumplió la totalidad de documentos obligatorios al terminar la tarea; esa validación está fuera de SCRUM-393.

### 6.4 PRODUCCION

Usar este contexto cuando el documento será producido o incorporado dentro de un expediente existente y la clasificación depende de su estructura TRD.

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=PRODUCCION
    &idExpediente=2
    &versionContrato=2
```

El backend consulta el expediente y utiliza su subserie cuando está definida; en caso contrario utiliza la serie.

Comportamiento obligatorio:

- `requiereTipologia=false`.
- `fuenteConfiguracion=NO_APLICA_AL_CONTEXTO`.
- Todas las tipologías retornan `obligatorio=false` y `unico=false`.

Esto no significa que la aplicación completa nunca pueda exigir clasificación en producción; significa que SCRUM-393 no inventa una relación por trámite cuando solo existe contexto TRD. Cualquier obligatoriedad adicional necesitaría una fuente y requerimiento propios.

No usar este contexto si todavía no existe un `idExpediente` válido.

### 6.5 TRD_SERIE

Usar este contexto cuando la pantalla conoce una serie documental y no seleccionó o no requiere una subserie.

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=TRD_SERIE
    &idSerie=5
    &versionContrato=2
```

Casos habituales:

- Clasificación manual por TRD.
- Configuración o consulta de tipos documentales asociados a una serie.
- Flujos que todavía no tienen expediente, pero ya conocen la serie destino.

La respuesta conserva el listado asociado a la serie y puede incluir tipos transversales. No aplica configuración de trámite: política y banderas son `false`.

No enviar simultáneamente `idSerie` e `idSubSerie` esperando que el backend decida. Si existe una subserie seleccionada, usar `TRD_SUBSERIE`.

### 6.6 TRD_SUBSERIE

Usar este contexto cuando la clasificación está determinada por una subserie documental concreta.

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=TRD_SUBSERIE
    &idSubSerie=1
    &versionContrato=2
```

Casos habituales:

- Selector de tipo documental posterior al selector de subserie.
- Clasificación de un documento dentro de una estructura TRD detallada.
- Formularios donde cambiar la subserie debe refrescar inmediatamente las opciones.

La respuesta no aplica reglas de trámite: `requiereTipologia`, `obligatorio` y `unico` permanecen en `false`.

No reutilizar resultados de otra subserie. La clave de caché debe incluir el `idSubSerie`.

### 6.7 MIGRACION

Usar este contexto únicamente en herramientas de migración o importación controlada, no como reemplazo genérico de PRODUCCION o TRD.

Con subserie:

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=MIGRACION
    &idSubSerie=1
    &versionContrato=2
```

Con serie cuando no existe subserie:

```http
GET /api/gestor-documental/tipologias-documentales
    ?contexto=MIGRACION
    &idSerie=5
    &versionContrato=2
```

Si se proporcionan ambos identificadores válidos, el flujo actual prioriza la subserie. Para evitar ambigüedad y errores de auditoría, frontend debería enviar únicamente el nivel TRD efectivo.

Comportamiento:

- Retorna tipologías de la subserie o serie indicada.
- No aplica política de trámite.
- `requiereTipologia=false`.
- `fuenteConfiguracion=NO_APLICA_AL_CONTEXTO`.
- `obligatorio=false` y `unico=false` en cada elemento.

### 6.8 Selección del contexto en frontend

```ts
function resolveContext(input: {
  workflowTaskId?: number;
  tramiteId?: number;
  expedienteId?: number;
  subserieId?: number;
  serieId?: number;
  migrationMode?: boolean;
}): ContextoTipologia {
  if (input.migrationMode) return 'MIGRACION';
  if (input.workflowTaskId) return 'WORKFLOW';
  if (input.tramiteId) return 'RADICACION';
  if (input.expedienteId) return 'PRODUCCION';
  if (input.subserieId) return 'TRD_SUBSERIE';
  if (input.serieId) return 'TRD_SERIE';
  throw new Error('No existe contexto suficiente para consultar tipologías');
}
```

Este helper es orientativo. La fuente principal debe ser el módulo o caso de uso activo, no solamente la presencia accidental de identificadores en memoria.

### 6.9 Contextos no válidos

No enviar variantes como:

```text
RADICACION_ENTRANTE
RADICACION_SALIENTE
PRODUCCION_DOCUMENTAL
TRD
SERIE
SUBSERIE
WORK_FLOW
```

Esos valores no forman parte del contrato canónico. La dirección de radicación se expresa mediante `tipoPlantillaTramite`, no creando otro contexto.

## 7. Contrato TypeScript recomendado

```ts
export type ContextoTipologia =
  | 'RADICACION'
  | 'WORKFLOW'
  | 'PRODUCCION'
  | 'TRD_SERIE'
  | 'TRD_SUBSERIE'
  | 'MIGRACION';

export interface TipologiasQueryV2 {
  contexto: ContextoTipologia;
  versionContrato: 2;
  idExpediente?: number;
  idTipoTramite?: number;
  tipoPlantillaTramite?: string;
  idSerie?: number;
  idSubSerie?: number;
  idTareaWf?: number;
  idRutaWf?: number;
  radicadoExterno?: string;
  matricula?: string;
  nombreGabinete?: string;
}

export interface TipologiaDocumental {
  id: number;
  descripcion: string;
  obligatorio: boolean;
  unico: boolean;
}

export interface TipologiasDocumentalesData {
  requiereTipologia: boolean;
  contextoSolicitado: ContextoTipologia;
  contextoResuelto: ContextoTipologia;
  fuenteConfiguracion: 'RA_DIG_CONFIG_DIGITALIZACION' | 'NO_APLICA_AL_CONTEXTO' | string;
  tipologias: TipologiaDocumental[];
}

export interface AppError {
  type?: string;
  code: string;
  message?: string;
  userMessage: string;
  field?: string;
}

export interface AppResponse<T> {
  success: boolean;
  message: string;
  data: T;
  meta?: { status?: 'success' | 'empty' | 'error'; requestId?: string; total?: number };
  errors: AppError[];
}
```

## 8. Tabla general de campos de respuesta

| Campo | Tipo/formato | Requerido | Fuente | Regla | Dónde se usa | Comportamiento UI |
|---|---|---:|---|---|---|---|
| `success` | boolean | Sí | AppResponses | `true` en resultado funcional válido | cliente HTTP | No renderizar datos si es false. |
| `message` | string | Sí | backend | Técnico sanitizado | diagnóstico | Preferir `errors[].userMessage` al usuario. |
| `data.requiereTipologia` | boolean | Sí | `OBLIGA_LISTA_CHEQUEO` | true únicamente cuando vale 1 | validador | Marca required y bloquea continuar sin selección. |
| `data.contextoSolicitado` | enum | Sí | query normalizada | contexto pedido | soporte | No usar como permiso. |
| `data.contextoResuelto` | enum | Sí | resolver backend | contexto efectivo | soporte | Permite detectar resolución. |
| `data.fuenteConfiguracion` | string | Sí | backend | procedencia informativa | soporte | No convertir en regla paralela. |
| `data.tipologias` | array | Sí | repository/service | orden alfabético, deduplicado | selector | Empty state si está vacío. |
| `tipologias[].id` | integer positivo | Sí | `Id_Tipo_Doc_Series` | ID canónico público | valor seleccionado | Nunca usar índice del arreglo. |
| `tipologias[].descripcion` | string | Sí | serie documental | no vacía en filas válidas | label | Escapar como texto, no HTML. |
| `tipologias[].obligatorio` | boolean | Sí | lista de chequeo | OR conservador al deduplicar | badge/ayuda | No equivale a required del selector. |
| `tipologias[].unico` | boolean | Sí | lista de chequeo | OR conservador | validación repetidos | Deshabilitar opción ya utilizada. |
| `meta.status` | string | Sí | backend | success/empty/error | estado UI | `empty` es resultado válido. |
| `meta.requestId` | string | Sí | trazabilidad | opaco | soporte | Mostrar/copiar en detalle de error. |
| `meta.total` | integer | Sí | backend | número de tipologías | contador | No usar para inferir obligatoriedad. |

## 9. Ejemplos de solicitudes por contexto

### RADICACION entrante

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=1&tipoPlantillaTramite=RADICACION%20ENTRANTE&versionContrato=2
```

### WORKFLOW resuelto desde la tarea

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&versionContrato=2
```

### PRODUCCION

```http
GET /api/gestor-documental/tipologias-documentales?contexto=PRODUCCION&idExpediente=2&versionContrato=2
```

### TRD y MIGRACION

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=5&versionContrato=2
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SUBSERIE&idSubSerie=1&versionContrato=2
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSubSerie=1&versionContrato=2
```

## 10. Response success real: selección requerida

Ejemplo validado por E2E real en RADICACION, `idTipoTramite=1`:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "requiereTipologia": true,
    "contextoSolicitado": "RADICACION",
    "contextoResuelto": "RADICACION",
    "fuenteConfiguracion": "RA_DIG_CONFIG_DIGITALIZACION",
    "tipologias": [
      {
        "id": 85,
        "descripcion": "Derecho De Petición",
        "obligatorio": true,
        "unico": true
      },
      {
        "id": 86,
        "descripcion": "Respuesta",
        "obligatorio": false,
        "unico": false
      }
    ]
  },
  "meta": {
    "status": "success",
    "requestId": "identificador-opaco",
    "total": 2
  },
  "errors": []
}
```

Interpretación UI:

1. El selector es obligatorio porque `requiereTipologia=true`.
2. El usuario puede seleccionar una opción válida de `tipologias` para el archivo.
3. La opción 85 se marca como tipología obligatoria del trámite y no repetible.
4. La opción 86 es opcional y repetible según estas banderas.

## 11. Response success: selección no requerida

Ejemplo conceptual para PRODUCCION/TRD/MIGRACION:

```json
{
  "success": true,
  "message": "YES",
  "data": {
    "requiereTipologia": false,
    "contextoSolicitado": "TRD_SERIE",
    "contextoResuelto": "TRD_SERIE",
    "fuenteConfiguracion": "NO_APLICA_AL_CONTEXTO",
    "tipologias": [
      {
        "id": 49,
        "descripcion": "Documento Extremo",
        "obligatorio": false,
        "unico": false
      }
    ]
  },
  "meta": { "status": "success", "requestId": "identificador-opaco", "total": 1 },
  "errors": []
}
```

La UI permite continuar sin selección. Si el usuario selecciona una tipología voluntariamente, debe conservarse su ID canónico.

## 12. Response empty

Una consulta resuelta sin tipologías es HTTP 200, no un error:

```json
{
  "success": true,
  "message": "Sin resultados",
  "data": {
    "requiereTipologia": false,
    "contextoSolicitado": "TRD_SUBSERIE",
    "contextoResuelto": "TRD_SUBSERIE",
    "fuenteConfiguracion": "NO_APLICA_AL_CONTEXTO",
    "tipologias": []
  },
  "meta": { "status": "empty", "requestId": "identificador-opaco", "total": 0 },
  "errors": []
}
```

La UI debe mostrar un empty state y no una alerta técnica. Si alguna configuración inconsistente produce `requiereTipologia=true` y lista vacía, debe bloquear la carga con mensaje funcional y escalar el `requestId`; no debe inventar una opción.

## 13. Response error

```json
{
  "success": false,
  "message": "Consulta de tipologias fallida | code=TIPDOC-DB-QUERY-FAILED | requestId=identificador-opaco",
  "data": null,
  "meta": { "status": "error", "requestId": "identificador-opaco", "total": 0 },
  "errors": [
    {
      "type": "Infrastructure",
      "code": "TIPDOC-DB-QUERY-FAILED",
      "message": "No fue posible consultar las tipologias documentales",
      "userMessage": "No fue posible consultar las tipologias documentales",
      "field": "repository"
    }
  ]
}
```

Nunca mostrar `message` si contiene detalle técnico; la API lo sanitiza, pero UI debe preferir `errors[0].userMessage` y conservar `meta.requestId` para soporte.

## 14. Helper HTTP de referencia

```ts
export async function obtenerTipologias(
  query: TipologiasQueryV2,
  token: string,
  signal?: AbortSignal,
): Promise<AppResponse<TipologiasDocumentalesData>> {
  const params = new URLSearchParams();

  Object.entries(query).forEach(([key, value]) => {
    if (value !== undefined && value !== null && value !== '') {
      params.set(key, String(value));
    }
  });

  const response = await fetch(
    `/api/gestor-documental/tipologias-documentales?${params.toString()}`,
    {
      method: 'GET',
      headers: {
        Authorization: `Bearer ${token}`,
        Accept: 'application/json',
      },
      signal,
    },
  );

  const payload = (await response.json()) as AppResponse<TipologiasDocumentalesData>;
  if (!response.ok || !payload.success) {
    const error = new Error(payload.errors?.[0]?.userMessage || 'No fue posible consultar tipologías');
    Object.assign(error, { status: response.status, payload });
    throw error;
  }

  return payload;
}
```

Recomendaciones:

- Cancelar la solicitud anterior con `AbortController` si cambia el contexto.
- No cachear entre trámites diferentes.
- Puede cachearse por clave completa de query durante la sesión si existe invalidación al cambiar trámite/dirección.
- No reintentar automáticamente errores 400; permitir reintento controlado en 500/red.

## 15. Validación del selector

```ts
export function validateTipologiaSelection(
  data: TipologiasDocumentalesData | undefined,
  selectedId: number | null | undefined,
): string | null {
  if (!data) return 'Las tipologías aún no han sido consultadas.';

  if (data.requiereTipologia && (!selectedId || selectedId <= 0)) {
    return 'Debe seleccionar una tipología documental.';
  }

  if (selectedId && !data.tipologias.some(item => item.id === selectedId)) {
    return 'La tipología seleccionada ya no está disponible.';
  }

  return null;
}
```

No considerar `0`, `-1`, descripción vacía o placeholder como selección válida.

## 16. Mapeo response a componentes visuales

| Componente | Mapeo | Comportamiento |
|---|---|---|
| Select/autocomplete | `value=id`, `label=descripcion` | Placeholder no seleccionable. |
| Label requerido | `requiereTipologia` | Mostrar `*` y `aria-required=true`. |
| Badge “Obligatorio” | `tipologia.obligatorio` | Informativo; no preseleccionar automáticamente. |
| Badge “Único” | `tipologia.unico` | Deshabilitar si ya está usada. |
| Botón continuar/cargar | validador | Deshabilitar o rechazar submit si falta selección requerida. |
| Empty state | `meta.status=empty` | Mensaje funcional, sin stack técnico. |
| Alerta de error | `errors[0].userMessage` | Incluir opción de copiar requestId. |

Accesibilidad: relacionar el mensaje de validación mediante `aria-describedby`, anunciar cambios de loading/error y no depender únicamente del color para obligatorio/único.

## 17. Estados UI recomendados

| Estado | Condición | Selector | Acción principal |
|---|---|---|---|
| `idle` | contexto incompleto | oculto/deshabilitado | deshabilitada |
| `loading` | consulta en curso | skeleton/deshabilitado | deshabilitada |
| `success-required` | datos y `requiereTipologia=true` | visible/requerido | depende de selección |
| `success-optional` | datos y `requiereTipologia=false` | visible/opcional | habilitada |
| `empty` | success y cero filas | vacío | habilitar solo si política false |
| `validation-error` | required sin selección | visible con error inline | bloqueada |
| `functional-error` | HTTP 400 | deshabilitado | corregir contexto |
| `unauthorized` | HTTP 401/403 | oculto | autenticar/solicitar permiso |
| `technical-error` | HTTP 500/red | deshabilitado | reintento manual |

## 18. Manejo De Errores

La UI debe clasificar el error por HTTP y `errors[].code`. Los errores de validación no se reintentan automáticamente; los errores técnicos permiten reintento manual y deben conservar `meta.requestId`.

### Matriz de errores

| HTTP | Código funcional | Escenario | Mensaje UI sugerido | Acción UI |
|---:|---|---|---|---|
| 400 | `TIPDOC-AUTH-ALIAS-REQUIRED` | Token sin alias funcional | No fue posible identificar el entorno de trabajo. | Renovar sesión/escalar. |
| 400 | `TIPDOC-VAL-CONTEXT-REQUIRED` | Falta contexto | Seleccione el contexto documental. | Corregir estado local. |
| 400 | `TIPDOC-VAL-CONTEXT-INVALID` | Contexto no soportado | El contexto seleccionado no es válido. | No reintentar igual. |
| 400 | `TIPDOC-VAL-PARAM-REQUIRED` | Falta identificador | Complete los datos requeridos del trámite. | Enfocar campo/paso origen. |
| 400 | `TIPDOC-CTX-NOT-RESOLVED` | No se pudo resolver | No fue posible determinar las tipologías para este trámite. | Refrescar/escalar requestId. |
| 400 | `TIPDOC-WF-ROUTE-NOT-RESOLVED` | Tarea sin ruta | No fue posible resolver la ruta de Workflow. | Recargar tarea. |
| 400 | `TIPDOC-WF-ROUTE-MISMATCH` | Hint de ruta inconsistente | La tarea cambió de ruta; actualice la pantalla. | Refrescar contexto. |
| 500 | `TIPDOC-DB-QUERY-FAILED` | Persistencia | No fue posible consultar las tipologías. | Reintento manual. |
| 500 | `TIPDOC-UNEXPECTED-ERROR` | Error no catalogado | Ocurrió un error inesperado. | Reintento/escalar. |

## 19. Valores que frontend debe conservar

| Dato | Producido en | Debe conservarse | Consumido en | Riesgo si falta |
|---|---|---:|---|---|
| Contexto e identificadores | formulario/módulo | Mientras permanezca la entidad activa | recarga de lista | consulta equivocada |
| `tipologia.id` seleccionada | selector | Hasta completar/cancelar carga | flujo documental existente | archivo sin clasificación |
| `requiereTipologia` | GET | Durante la vigencia de la query | validación local | permitir carga inválida |
| `unico` | GET | Mientras se administran varios archivos | prevención de duplicados | selección repetida |
| `requestId` de error | response | Solo para soporte | diagnóstico | pérdida de trazabilidad |

No persistir las banderas como configuración propia. Deben volver a consultarse al cambiar trámite, dirección, tarea, expediente, serie o subserie.

## 20. Compatibilidad y restricciones

- V2 es aditivo y opt-in; V1 permanece sin el parámetro.
- No mezclar DTOs V1 y V2 en el mismo tipo frontend.
- No inferir `requiereTipologia` desde `tipologias.length`, `obligatorio` o TRD.
- No enviar `ID_TIPO_DOCUMENTAL_CHEQUEO`; el único ID público es `tipologias[].id`.
- No preseleccionar automáticamente la primera tipología.
- No relajar validaciones del backend de almacenamiento.
- `fuenteConfiguracion` es diagnóstica; no es un feature flag frontend.
- Si la respuesta llega tarde después de cambiar contexto, descartarla mediante cancelación o correlación de query.

## 21. Ejemplo end-to-end de estado

```ts
const response = await obtenerTipologias(
  {
    contexto: 'RADICACION',
    idTipoTramite: 1,
    tipoPlantillaTramite: 'RADICACION ENTRANTE',
    versionContrato: 2,
  },
  token,
  abortController.signal,
);

setOptions(response.data.tipologias);
setRequired(response.data.requiereTipologia);

const validationMessage = validateTipologiaSelection(
  response.data,
  selectedTipologiaId,
);

if (validationMessage) {
  setInlineError(validationMessage);
  return;
}

// Continuar con el flujo documental existente usando selectedTipologiaId.
```

## 22. Evidencia E2E real

El contrato fue validado localmente contra autenticación, API y bases reales para los seis contextos:

| Contexto | Fixture real | HTTP | Filas | Requiere selección |
|---|---:|---:|---:|---:|
| RADICACION | `idTipoTramite=1` | 200 | 2 | Sí |
| WORKFLOW | `idTareaWf=156` | 200 | 2 | Sí |
| PRODUCCION | `idExpediente=2` | 200 | 9 | No |
| TRD_SERIE | `idSerie=5` | 200 | 1 | No |
| TRD_SUBSERIE | `idSubSerie=1` | 200 | 1 | No |
| MIGRACION | `idSubSerie=1` | 200 | 1 | No |

Evidencia versionada: `Evidencias/e2e-real.json`.

## 23. Checklist de integración y debug

- [ ] Enviar `versionContrato=2`.
- [ ] Enviar el contexto canónico y sus identificadores requeridos.
- [ ] Cancelar consultas obsoletas cuando cambia el contexto.
- [ ] Usar `data.requiereTipologia` para el required del selector.
- [ ] Usar `tipologias[].obligatorio` únicamente para la regla específica.
- [ ] Usar `tipologias[].unico` para prevenir repetición.
- [ ] Enviar al flujo posterior el ID canónico seleccionado.
- [ ] Cubrir loading, empty, 400, 401/403 y 500.
- [ ] Mostrar `userMessage`, no detalle técnico.
- [ ] Conservar `requestId` ante errores.
- [ ] No registrar JWT, aliases, SQL ni contenido documental.
- [ ] Probar entrada y salida cuando el módulo soporte ambas direcciones.
- [ ] Probar política activa, inactiva y configuración ausente.
- [ ] Probar lista vacía sin convertirla automáticamente en error.

## 24. Referencias

- `05-Contratos-Api.md`: contrato backend y códigos funcionales.
- `07-Pruebas.md`: comandos y resultados.
- `Evidencias/e2e-real.json`: respuestas reales sanitizadas.
- SCRUM-303: contrato original de listado.
- SCRUM-304: resolución de contextos externos.
- SCRUM-309: `idRutaWf` opcional para Workflow.
