# Documento Tecnico Frontend

## Objetivo Frontend

Renderizar filtros dinamicos de Consulta Previa sin hardcodear campos y sin depender de WebForms.

## Seguridad

- Usar Bearer JWT vigente.
- El backend requiere claims `defaulalias` y `usuarioid`.
- Frontend no debe enviar alias, usuario ni nombres de tabla.
- No persistir JWT, payload completo ni datos sensibles en storage local.

## Tabla De Flujo

| Paso | Accion UI | Endpoint | Entrada | Salida | Alimenta A | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Cargar plantilla/tipo | `GET /api/radicacion/consulta-previa/plantillas/{idPlantilla}/estructura?tipo={tipo}` | `idPlantilla`, `tipo` | estructura de campos | formulario de filtros | loading/success/error |
| 2 | Renderizar filtros | n/a | `data.campos` | controles React | busqueda posterior | formulario listo |

## Request

```ts
type ConsultaPreviaEstructuraRequest = {
  idPlantilla: number;
  tipo: 'entrante' | 'saliente';
};
```

## Response

```ts
type ConsultaPreviaRadicadoEstructuraDto = {
  idPlantilla: number;
  nombrePlantilla: string;
  tipo: 'entrante' | 'saliente';
  campos: ConsultaPreviaRadicadoCampoDto[];
  limits: { maxCampos: number; truncated: boolean };
};

type ConsultaPreviaRadicadoCampoDto = {
  nombreCampo: string;
  nombreCanonico: string;
  etiqueta: string;
  tipoDato: 'text' | 'date' | 'number' | 'select';
  operador: 'contains' | 'equals' | 'range';
  orden: number;
  visible: boolean;
  requerido: boolean;
  permiteRango: boolean;
  esFijo: boolean;
  origen: 'constante' | 'plantilla';
  longitudMaxima?: number | null;
  opciones: Array<{ value: string; label: string }>;
};
```

## Campos

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| `nombreCanonico` | string | si | backend | nombre moderno estable | key de filtro | no mostrar como label |
| `etiqueta` | string | si | metadata | texto visible | label | mostrar al usuario |
| `tipoDato` | text/date/number/select | si | backend | define control | input/select/date | render dinamico |
| `operador` | contains/equals/range | si | backend | define semantica | query posterior | ajustar control |
| `esFijo` | boolean | si | backend | true para campos constantes | agrupacion/orden | distinguir fijos de plantilla |
| `origen` | constante/plantilla | si | backend | fuente del campo | agrupacion/telemetria | separar bloques si aplica |
| `opciones` | array | no | backend | vacio si no aplica | select | no asumir null |

## Restricciones

- No persistir JWT ni datos sensibles en storage local.
- No depender de `nombreCampo` como label.
- No mostrar ni reenviar ids WebForms.
- Si `campos` llega vacio, mostrar estado sin filtros configurados.

## Estados UI

| Estado | Condicion | Comportamiento |
|---|---|---|
| Loading | solicitud en curso | deshabilitar filtros |
| Success | `success=true` y campos > 0 | renderizar controles por `tipoDato` |
| Sin configuracion | error `NO_CONFIGURADA` o campos vacios | mostrar mensaje recuperable |
| Validacion | `400` por request invalido | corregir plantilla/tipo |
| Sin sesion | `401` | redirigir a login |
| Error tecnico | `500` | permitir reintento y registrar `requestId` |

## Manejo De Errores

| Codigo HTTP | Codigo Funcional | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_ID_PLANTILLA_INVALIDO` | Selecciona una plantilla valida. | bloquear carga |
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_TIPO_INVALIDO` | Selecciona tipo entrante o saliente. | corregir selector |
| 400 | `CONSULTA_PREVIA_ESTRUCTURA_CLAIM_REQUIRED` | La sesion no tiene informacion suficiente. | renovar sesion |
| 500 | `CONSULTA_PREVIA_ESTRUCTURA_REPOSITORY_ERROR` | No fue posible cargar los filtros. | reintentar |
| 500 | `CONSULTA_PREVIA_ESTRUCTURA_UNEXPECTED` | Error inesperado. | reintentar/reportar requestId |

## Valores Que Frontend Debe Conservar

- `nombreCanonico`: key estable del filtro.
- `nombreCampo`: metadata tecnica para futura consulta backend, no label.
- `esFijo` y `origen`: indican si el filtro es constante o viene de la plantilla.
- `tipoDato`, `operador`, `permiteRango`: definen control y payload posterior.
- `requestId`: util para soporte ante errores.

## Checklist

- Consumir endpoint con JWT.
- Validar que `campos` sea array.
- Usar `etiqueta` para texto visible.
- No renderizar controles WebForms ni ids legacy.
- Manejar `400`, `401` y `500`.
- No loguear tokens ni payloads sensibles.
