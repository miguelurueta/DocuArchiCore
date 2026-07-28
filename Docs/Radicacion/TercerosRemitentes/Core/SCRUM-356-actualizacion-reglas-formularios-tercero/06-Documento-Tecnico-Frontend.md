# Documento Tecnico Frontend

## Objetivo Frontend

Renderizar y validar el formulario dinamico de terceros/remitentes usando metadata normalizada entregada por backend.

## Alcance Funcional Para UI

El frontend debe usar `MaxLength` para limitar longitud de entrada y `ValidaCapitalText` para aplicar regla visual o validacion de capitalizacion cuando corresponda.

## Seguridad Y Permisos

La API requiere autenticacion Bearer y conserva validacion por permisos del flujo existente. El frontend debe manejar respuestas 401/403 como restricciones de sesion o permisos.

## Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Request | Response usada |
|---|---|---|---|---|
| 1 | Abrir formulario | `POST /api/PlantillaRadicado/terceros/formulario` | `IdScript`, `Modo` | `data.Campos[]` |
| 2 | Pintar controles | mismo response | no aplica | `Control`, `Autocomplete`, `Obligatorio`, `MaxLength` |
| 3 | Validar texto | mismo response | no aplica | `MaxLength`, `ValidaCapitalText` |
| 4 | Editar registro | mismo endpoint con modo editar | `IdRegistro` cuando aplique | `Valor` mas reglas de metadata |

## Contrato Por Endpoint

Request:

```json
{
  "IdScript": 794,
  "Modo": "crear"
}
```

Response relevante:

```json
{
  "NombreCampo": "Nombre_Remitente",
  "TipoCampo": "VARCHAR(100)",
  "MaxLength": 100,
  "Obligatorio": true,
  "ValidaCapitalText": true,
  "Valor": null
}
```

## Tabla General De Campos

| Campo response | Tipo | Uso UI | Fuente backend |
|---|---|---|---|
| `NombreCampo` | `string` | Identificador tecnico del control | metadata |
| `AliasCampo` | `string?` | Etiqueta visible | metadata |
| `TipoCampo` | `string?` | Informativo/debug | metadata |
| `MaxLength` | `number?` | `maxlength` del input | `Tipo_Campo` normalizado |
| `Obligatorio` | `boolean` | required | `Obligatorio_Campo` |
| `ValidaCapitalText` | `boolean` | regla capitalizacion | `valida_capital_text` |
| `Control` | `string` | tipo de componente | service |
| `Autocomplete` | `boolean` | habilitar busqueda | service |
| `Valor` | `any` | valor inicial | registro o null |

## Valores Que Frontend Debe Conservar

- `NombreCampo` para enviar valores dinamicos.
- `Valor` en modo editar hasta que el usuario lo cambie.
- `CampoPrimaryKey` como metadata del formulario, aunque no venga dentro de `Campos[]`.

## Reglas De Validacion Y Negocio

- No parsear `TipoCampo` para calcular longitud.
- Si `MaxLength` es `null`, no aplicar limite artificial.
- Si `ValidaCapitalText` es `true`, aplicar la regla de capitalizacion definida por UI.
- No mostrar campos que no lleguen en `Campos[]`.

## Estados UI Recomendados

- `loading`: mientras espera el formulario.
- `ready`: cuando `data.Campos[]` contiene campos visibles.
- `empty`: si no llegan campos visibles.
- `validation`: cuando un campo supera `MaxLength` o incumple regla UI.
- `error`: para errores HTTP o `success=false`.

## Manejo De Errores

| HTTP | Escenario | Accion UI |
|---|---|---|
| 400 | request invalido | mostrar validacion funcional |
| 401 | sesion invalida | redirigir a autenticacion |
| 403 | permiso insuficiente | mostrar restriccion de permisos |
| 500 | error inesperado sanitizado | mostrar mensaje generico con `requestId` |

## Ejemplo End To End

Con `IdScript = 794`, la E2E real valido 8 campos visibles de `destinatario_externo`; `Nombre_Remitente` retorno `MaxLength = 100` y `ValidaCapitalText = true`.

## Tipos Frontend

```ts
type TerceroCampoFormulario = {
  NombreCampo: string;
  AliasCampo?: string | null;
  TipoCampo?: string | null;
  MaxLength?: number | null;
  Obligatorio: boolean;
  ValidaCapitalText: boolean;
  Control: string;
  Autocomplete: boolean;
  Valor?: unknown;
};
```

## Checklist De Integracion Y Debug

- Confirmar que se consume `MaxLength`, no `TipoCampo`.
- Confirmar que `ValidaCapitalText` llega como boolean.
- Confirmar que solo se pintan campos de `Campos[]`.
- Confirmar que errores muestran `requestId` cuando backend lo entregue.

## Compatibilidad Y Restricciones

El cambio es aditivo. Consumidores existentes pueden ignorar los campos nuevos sin romperse.
