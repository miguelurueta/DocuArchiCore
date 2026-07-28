# Documento Tecnico Frontend

## Objetivo Frontend

Renderizar formulario dinamico de tercero/remitente a partir de metadata backend, sin depender de ASMX legacy ni HTML generado.

## Tabla De Flujo Frontend

| Paso | Accion UI | API | Datos que conserva |
|---|---|---|---|
| 1 | Usuario abre crear tercero | `POST /api/PlantillaRadicado/terceros/formulario` | `IdScript`, `CampoPrimaryKey`, `Campos` |
| 2 | Usuario abre editar tercero | `POST /api/PlantillaRadicado/terceros/formulario` | `IdRegistro`, valores por campo |
| 3 | UI pinta controles | respuesta `Campos[]` | `NombreCampo`, `Control`, `Visible`, `Obligatorio`, `Valor` |
| 4 | UI decide botones | respuesta `Permisos` | `PuedeAdicionar`, `PuedeEditar`, `PuedeEliminar` |

## Request

Crear:

```json
{
  "IdScript": 794,
  "Modo": "crear"
}
```

Editar:

```json
{
  "IdScript": 794,
  "Modo": "editar",
  "IdRegistro": 2
}
```

## Tabla General De Campos

| Campo response | Uso UI |
|---|---|
| `NombreCampo` | nombre estable para binding |
| `AliasCampo` | label visible |
| `TipoCampo` | formato tecnico informativo |
| `MaxLength` | longitud maxima normalizada para inputs textuales; usar para `maxlength` |
| `Orden` | orden de render |
| `Visible` | mostrar/ocultar |
| `Obligatorio` | validacion de requerido |
| `ValidaCapitalText` | indica si la UI debe aplicar o sugerir capitalizacion de texto |
| `EsPrimaryKey` | no editable por usuario |
| `EsCampoNombre` | campo representativo del tercero |
| `EsCampoIdentificacion` | campo de identificacion |
| `Control` | `input`, `select`, `autocomplete`, `date`, `number` |
| `Autocomplete` | indica integracion con busqueda |
| `Valor` | valor actual en modo editar |

## Visibilidad Y Primary Key

- Backend ya filtra `Campos[]` por `Visible_Campo = 1`; normalmente todos los elementos recibidos deben tener `Visible = true`.
- `Visible = false` queda como compatibilidad defensiva del contrato, no como expectativa normal para este endpoint.
- `CampoPrimaryKey` es metadata tecnica para operaciones posteriores; no debe renderizarse como input editable.
- La primary key puede no existir dentro de `Campos[]` porque puede estar configurada como campo oculto.
- El frontend no debe intentar inferir la plantilla ni enviar `plantilla_validacion_id_plantilla_validacion`.

## Actualizacion SCRUM-356 - Reglas De UI

- El frontend no debe parsear `TipoCampo` para calcular longitud maxima.
- La fuente oficial para longitud de texto es `Campos[].MaxLength`.
- Si `MaxLength` es `null`, la UI no debe inventar un limite.
- `ValidaCapitalText = true` indica que el campo tiene regla backend `valida_capital_text = 1`.
- `ValidaCapitalText` no reemplaza `Obligatorio`; son reglas independientes.

Ejemplo de binding:

```text
input.name = campo.NombreCampo
input.label = campo.AliasCampo
input.maxLength = campo.MaxLength cuando no sea null
input.required = campo.Obligatorio
input.value = campo.Valor en modo editar
```

## Estados UI Recomendados

- Loading: mientras carga el formulario.
- Success crear: campos sin valores actuales.
- Success editar: campos con valores del registro.
- Validation: mostrar mensajes de `errors[].UserMessage`.
- Empty/error: usar `Code` para soporte tecnico.
- Forbidden: ocultar acciones si permisos son falsos.

## Valores Que Frontend Debe Conservar

- `IdScript`: identifica el script de plantilla.
- `Modo`: `crear` o `editar`.
- `IdRegistro`: solo cuando se edita.
- `CampoPrimaryKey`: usar como metadata, no como valor editable.
- `Campos[].NombreCampo`: key estable para binding.
- `Campos[].Valor`: valor inicial en modo editar.
- `Permisos`: control de botones, no autorizacion final.

## Manejo De Errores

| Codigo | Accion UI |
|---|---|
| `TERCEROS_FORMULARIO_VALIDATION` | Mostrar validacion de formulario |
| `TERCEROS_FORMULARIO_CLAIM_REQUIRED` | Forzar reautenticacion o recargar sesion |
| `TERCEROS_FORMULARIO_NOT_FOUND` | Mostrar estado vacio/no disponible |
| `TERCEROS_FORMULARIO_DUPLICATED_PK` | Bloquear edicion y reportar soporte |
| `TERCEROS_FORMULARIO_REPOSITORY_ERROR` | Mostrar error tecnico controlado |
| `TERCEROS_FORMULARIO_UNEXPECTED` | Mostrar error generico y requestId |
 
## Checklist De Integracion Y Debug

- Enviar Bearer token.
- Confirmar que token tenga `defaulalias`.
- Usar `Content-Type: application/json`.
- No enviar nombres de tabla ni columnas.
- Renderizar por `Campos[].Orden`.
- Renderizar solo `Campos[]`; si por compatibilidad llega algun campo con `Visible=false`, ocultarlo.
- Usar `errors[].UserMessage` para usuario.
- Registrar `meta.RequestId` para soporte.

## Restricciones

- Frontend no debe enviar nombres de tabla.
- Frontend no debe confiar en permisos UI como seguridad final.
- Frontend no debe guardar tokens ni payload completo con datos sensibles en storage local.

## Actualizacion SCRUM-337

`Permisos` ya no debe interpretarse como derivado del modo del formulario. Backend lo calcula desde el JWT:

- `PuedeAdicionar`: claim `ra.interna.tercero.adicionar`.
- `PuedeEditar`: claim `ra.interna.tercero.editar`.
- `PuedeEliminar`: claim `ra.interna.tercero.eliminar`.

Frontend debe ocultar/deshabilitar acciones segun estos flags, pero las mutaciones siguen siendo autorizadas por backend. Si una operacion retorna `TERCEROS_PERMISOS_FORBIDDEN`, la UI debe mostrar permiso insuficiente y registrar `meta.RequestId`.
