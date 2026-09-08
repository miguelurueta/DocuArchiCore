# Documento Tecnico Frontend

## Proposito

Este documento es una guia de consumo frontend para cargar el dropdown de tipologias documentales.

No describe implementacion interna backend. Para ese detalle usar:

- `02-Cambios-Tecnicos.md`
- `04-Flujo-Oficial.md`
- `05-Contratos-Api.md`
- `09-E2E.md`

## Endpoint A Consumir

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

El endpoint retorna siempre el mismo contrato publico:

```ts
type TipologiaOption = {
  id: number;
  descripcion: string;
};

type AppError = {
  code?: string;
  field?: string;
  message?: string;
  userMessage?: string;
};

type TipologiasResponse = {
  success: boolean;
  data: TipologiaOption[];
  message?: string;
  meta?: {
    status?: string;
    requestId?: string;
    total?: number;
  };
  errors?: AppError[];
};
```

El dropdown debe usar:

| Campo response | Uso UI |
|---|---|
| `data[].id` | Valor interno seleccionado |
| `data[].descripcion` | Texto visible |

No usar ni mostrar campos legacy de lista de chequeo.

## Contextos Permitidos

```ts
type ContextoTipologia =
  | "PRODUCCION"
  | "RADICACION"
  | "WORKFLOW"
  | "TRD_SERIE"
  | "TRD_SUBSERIE"
  | "MIGRACION";
```

No enviar valores legacy como:

- `produccion-expediente`
- `radicacion-tramite`
- `workflow-tramite`
- `trd-serie`
- `trd-subserie`

## Parametros De Consulta

| Parametro | Tipo | Cuando enviarlo | Regla frontend |
|---|---|---|---|
| `contexto` | string | Siempre | Debe ser canonico |
| `idTipoTramite` | number | Cuando el tramite ya es conocido | Enviar solo si es mayor a cero |
| `tipoPlantillaTramite` | string | Radicacion/workflow directo | Mantener valor del flujo actual |
| `idTareaWf` | number | Workflow sin `idTipoTramite` | Enviar como dato minimo del workflow |
| `idRutaWf` | number | Workflow sin `idTipoTramite` | Opcional. No es fuente de verdad; si llega `null` o `0`, backend lo resuelve desde `idTareaWf` |
| `radicadoExterno` | string | Radicado externo/integracion | No enviar vacio |
| `matricula` | string | Consulta SII/cache | Enviar con `nombreGabinete` |
| `nombreGabinete` | string | Consulta SII/cache | Enviar con `matricula` |
| `idExpediente` | number | Expediente conocido | Enviar solo si es mayor a cero |
| `idSerie` | number | Consulta por serie TRD | Enviar solo si es mayor a cero |
| `idSubSerie` | number | Consulta por subserie TRD | Enviar solo si es mayor a cero |

El frontend no envia `nombreRutaWorkflow`. Backend obtiene ese valor con la ruta efectiva resuelta desde `idTareaWf`.

## Decision De Consumo Por Pantalla

| Caso UI | Query minima |
|---|---|
| Radicacion con tramite conocido | `contexto=RADICACION&idTipoTramite={id}&tipoPlantillaTramite={tipo}` |
| Workflow con tramite conocido | `contexto=WORKFLOW&idTipoTramite={id}&tipoPlantillaTramite={tipo}` |
| Workflow sin tramite conocido | `contexto=WORKFLOW&idTareaWf={idTarea}` |
| Radicado externo | `contexto=RADICACION&radicadoExterno={radicado}` |
| SII/cache | `contexto=RADICACION&matricula={matricula}&nombreGabinete={gabinete}` |
| Expediente conocido | `contexto=PRODUCCION&idExpediente={id}` |
| Serie TRD | `contexto=TRD_SERIE&idSerie={id}` |
| Subserie TRD | `contexto=TRD_SUBSERIE&idSubSerie={id}` |
| Migracion por subserie | `contexto=MIGRACION&idSubSerie={id}` |
| Migracion por serie | `contexto=MIGRACION&idSerie={id}` |

Regla practica:

- Si existe `idTipoTramite > 0`, usar consumo directo.
- Si no existe `idTipoTramite` en workflow, usar `idTareaWf`. No depender de `idRutaWf` en frontend.
- Si el origen es una integracion externa, preferir `radicadoExterno`.
- Si el origen es SII, usar `matricula` y `nombreGabinete`.
- Si el origen es migracion y existen `idSerie` e `idSubSerie`, enviar `idSubSerie`.
- No enviar `idTipoTramite=0`.

## Ejemplos De Consumo

### RADICACION directa

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=1&tipoPlantillaTramite=RADICACION+ENTRANTE
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 101,
      "descripcion": "Solicitud"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Habilitar dropdown.
- Usar `data` como opciones.

### WORKFLOW sin `idTipoTramite`

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156
Authorization: Bearer <token>
```

Respuesta E2E real:

```json
{
  "success": true,
  "rows": 2
}
```

Uso UI:

- La pantalla no necesita calcular ni conocer `idTipoTramite`.
- Debe enviar `idTareaWf`.
- No debe calcular ni depender de `idRutaWf`.
- Si retorna `success=true`, poblar dropdown con `data`.

### WORKFLOW con `idRutaWf=0`

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=0
Authorization: Bearer <token>
```

Uso UI:

- Este consumo es equivalente a omitir `idRutaWf`.
- Backend resuelve la ruta desde la tarea.

### WORKFLOW con `idRutaWf` disponible

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=9
Authorization: Bearer <token>
```

Uso UI:

- Solo enviarlo si la pantalla ya lo tiene.
- Backend lo valida contra la ruta real de la tarea.
- Si no coincide, retorna error funcional.

### WORKFLOW con ruta inconsistente

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW&idTareaWf=156&idRutaWf=999999
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": false,
  "errors": [
    {
      "code": "TIPDOC-WF-ROUTE-MISMATCH",
      "field": "idRutaWf",
      "userMessage": "La ruta workflow enviada no corresponde a la tarea workflow"
    }
  ]
}
```

### Radicado externo

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&radicadoExterno=S001541210
Authorization: Bearer <token>
```

Respuesta E2E real:

```json
{
  "success": true,
  "rows": 26
}
```

Uso UI:

- Usar `data` como opciones.
- No mostrar al usuario ningun detalle de resolucion interna.

### SII/cache

```http
GET /api/gestor-documental/tipologias-documentales?contexto=RADICACION&matricula=213876&nombreGabinete=MERCANTIL
Authorization: Bearer <token>
```

Respuesta E2E real:

```json
{
  "success": true,
  "rows": 26
}
```

Uso UI:

- Llamar solo cuando existan `matricula` y `nombreGabinete`.
- Si falta uno de los dos, mantener el dropdown deshabilitado o pedir completar datos.

### PRODUCCION por expediente

```http
GET /api/gestor-documental/tipologias-documentales?contexto=PRODUCCION&idExpediente=521
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 201,
      "descripcion": "Documento expediente"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Usar cuando la pantalla ya conoce el expediente.
- No enviar `idTipoTramite` para este caso.
- Poblar el dropdown con `data`.

### TRD_SERIE

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SERIE&idSerie=10
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 301,
      "descripcion": "Documento de serie"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Usar cuando solo se requiere consultar tipologias asociadas a una serie TRD.
- Enviar `idSerie` solo si es mayor a cero.
- No enviar `idSubSerie` en este caso.

### TRD_SUBSERIE

```http
GET /api/gestor-documental/tipologias-documentales?contexto=TRD_SUBSERIE&idSubSerie=25
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 302,
      "descripcion": "Documento de subserie"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Usar cuando la pantalla ya conoce la subserie TRD.
- Enviar `idSubSerie` solo si es mayor a cero.
- No enviar `idSerie` como sustituto si ya existe subserie.

### MIGRACION por subserie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSubSerie=25
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 302,
      "descripcion": "Documento de subserie"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Usar en carga/migracion cuando se conoce la subserie.
- Si existen `idSerie` e `idSubSerie`, enviar `idSubSerie`; la subserie tiene prioridad funcional.
- No enviar ids en cero.

### MIGRACION por serie

```http
GET /api/gestor-documental/tipologias-documentales?contexto=MIGRACION&idSerie=10
Authorization: Bearer <token>
```

Respuesta esperada:

```json
{
  "success": true,
  "data": [
    {
      "id": 301,
      "descripcion": "Documento de serie"
    }
  ],
  "message": "YES",
  "meta": {
    "status": "success"
  },
  "errors": []
}
```

Uso UI:

- Usar solo cuando no exista `idSubSerie` y si exista `idSerie`.
- Enviar `idSerie` solo si es mayor a cero.
- Si luego se selecciona subserie, reconstruir la query con `idSubSerie`.

### Error controlado

```http
GET /api/gestor-documental/tipologias-documentales?contexto=WORKFLOW
Authorization: Bearer <token>
```

Respuesta E2E real:

```json
{
  "success": false,
  "code": "TIPDOC-CTX-NOT-RESOLVED"
}
```

Uso UI:

- No tratarlo como lista vacia.
- Mostrar mensaje funcional.
- Mantener dropdown deshabilitado.

## Estados UI

| Estado | Condicion | Comportamiento |
|---|---|---|
| `idle` | No hay datos suficientes para consultar | Dropdown deshabilitado |
| `loading` | Request en curso | Mostrar indicador de carga |
| `success` | `success=true` y `data.length > 0` | Dropdown habilitado |
| `empty` | `success=true` y `data.length === 0` | Mostrar "Sin tipologias disponibles" |
| `functionalError` | `success=false` con codigo funcional | Mostrar mensaje de negocio |
| `networkError` | Fallo de red o HTTP no parseable | Mostrar mensaje tecnico controlado y permitir reintento |
| `unauthorized` | HTTP 401/403 | Redirigir a login o mostrar falta de permisos |

## Manejo De Errores

| Codigo/condicion | Mensaje UI sugerido | Accion |
|---|---|---|
| `TIPDOC-CTX-NOT-RESOLVED` | No fue posible resolver el contexto documental para consultar tipologias. | Pedir completar datos del tramite, workflow o expediente |
| `TIPDOC-WF-ROUTE-NOT-RESOLVED` | No fue posible resolver la ruta workflow desde la tarea. | Validar que la tarea exista y tenga ruta asociada |
| `TIPDOC-WF-ROUTE-MISMATCH` | La ruta workflow enviada no corresponde a la tarea workflow. | No enviar `idRutaWf` desde frontend o corregir el origen del dato |
| Contexto invalido | El contexto de tipologias no es valido. | Revisar la pantalla que construye la consulta |
| `idTipoTramite=0` | El tipo de tramite no es valido. | No enviar cero; esperar un id real o usar datos de resolucion |
| Sesion sin alias | No fue posible validar la sesion para consultar tipologias. | Renovar sesion |
| Fallo de red | No fue posible consultar tipologias documentales. | Permitir reintento |

Helper sugerido:

```ts
function getTipologiasErrorMessage(response: TipologiasResponse): string {
  const firstError = response.errors?.[0];
  return (
    firstError?.userMessage ||
    firstError?.message ||
    response.message ||
    "No fue posible consultar tipologias documentales."
  );
}
```

## Helpers Sugeridos

```ts
export type TipologiasQuery = {
  contexto: ContextoTipologia;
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
};

export function buildTipologiasQuery(input: TipologiasQuery): URLSearchParams {
  const params = new URLSearchParams();

  Object.entries(input).forEach(([key, value]) => {
    if (value === undefined || value === null || value === "") return;
    if (typeof value === "number" && value <= 0) return;
    params.set(key, String(value));
  });

  return params;
}

export function toDropdownOptions(response: TipologiasResponse): TipologiaOption[] {
  if (!response.success) return [];
  return (response.data || []).filter((item) => item.id > 0);
}
```

## Checklist Frontend

- Usar solo contextos canonicos.
- Enviar `Authorization: Bearer <token>`.
- No enviar ids en cero o negativos.
- En workflow sin tramite, enviar `idTareaWf`; `idRutaWf` es opcional y no debe ser requisito de UI.
- En SII/cache, enviar ambos campos: `matricula`, `nombreGabinete`.
- En produccion, enviar `contexto=PRODUCCION` con `idExpediente`.
- En TRD serie, enviar `contexto=TRD_SERIE` con `idSerie`.
- En TRD subserie, enviar `contexto=TRD_SUBSERIE` con `idSubSerie`.
- En migracion, preferir `idSubSerie`; usar `idSerie` solo si no hay subserie.
- Mapear `success=true` a dropdown.
- Mapear `success=false` a error.
- No mapear `TIPDOC-CTX-NOT-RESOLVED` como lista vacia.
- No mostrar detalles tecnicos ni tokens en consola.
