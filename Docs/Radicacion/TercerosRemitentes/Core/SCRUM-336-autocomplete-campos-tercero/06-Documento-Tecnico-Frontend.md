# Documento Tecnico Frontend

## Objetivo

Consumir opciones de autocomplete para campos dinamicos de tercero cuando el formulario (`POST /api/PlantillaRadicado/terceros/formulario`) indique `control = "autocomplete"` o `autocomplete = true`.

## Seguridad

La API requiere sesion autenticada y claim backend `defaulalias`. Frontend no debe enviar alias, tabla ni nombre de plantilla.

## Tabla De Flujo

| Paso | Accion | Endpoint | Entrada | Salida |
|---|---|---|---|---|
| 1 | Cargar formulario | `/api/PlantillaRadicado/terceros/formulario` | `idScript`, `modo` | metadata de campos |
| 2 | Usuario escribe | `/api/PlantillaRadicado/terceros/campos/autocomplete` | `idScript`, `nombreCampo`, `textoBuscado` | opciones |
| 3 | Usuario selecciona | local | `idValue`, `texValue` | valor del campo |

## Response

`data` es una lista de opciones. Lista vacia significa que no hay coincidencias o no hay valores para el prefijo consultado.

```json
{
  "success": true,
  "message": "OK",
  "data": [{ "idValue": "ACME", "texValue": "ACME" }],
  "meta": { "status": "OK", "requestId": "trace-id" },
  "errors": []
}
```

## Tipo TypeScript Sugerido

```ts
type TerceroCampoAutocompleteRequest = {
  idScript: number;
  nombreCampo: string;
  textoBuscado: string;
};

type TerceroCampoAutocompleteOption = {
  idValue: string | number | null;
  texValue: string;
};
```

## Reglas UI

- No enviar tabla ni nombre de plantilla.
- Usar `nombreCampo` tecnico recibido en metadata, no label visible.
- Mostrar lista vacia cuando `data` sea `[]`.
- Tratar errores funcionales como validacion del campo o configuracion.
- No guardar respuestas de autocomplete en almacenamiento persistente del navegador.

## Estados UI

| Estado | Comportamiento |
|---|---|
| Loading | Mostrar indicador en el control actual. |
| Success | Mostrar opciones retornadas. |
| Vacio | Mostrar sin resultados sin bloquear el formulario. |
| Validacion | Mostrar mensaje funcional y conservar texto escrito. |
| Error tecnico | Permitir reintento y registrar `requestId` para soporte. |

## Manejo De Errores

| Codigo | Accion UI |
|---|---|
| `TERCEROS_AUTOCOMPLETE_FIELD_NOT_ALLOWED` | Ocultar autocomplete para ese campo y reportar configuracion. |
| `TERCEROS_AUTOCOMPLETE_NOT_APPLICABLE` | Tratar el campo como texto libre o select segun metadata. |
| `TERCEROS_AUTOCOMPLETE_REPOSITORY_ERROR` | Mostrar mensaje de reintento. |

## Valores Que Frontend Debe Conservar

- `idScript` del formulario.
- `nombreCampo` tecnico de la metadata.
- `idValue` seleccionado si el campo requiere valor tecnico.
- `texValue` para texto visible.

## Checklist

- Confirmar que el campo viene con `autocomplete = true`.
- Enviar `nombreCampo`, no `aliasCampo`.
- No enviar tabla ni plantilla.
- Manejar `data = []`.
- Registrar `meta.requestId` en errores de soporte.
