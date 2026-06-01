# SCRUM-234 Integracion Frontend Errores Almacenamiento

## Lectura recomendada

El frontend debe priorizar:

1. `errors[0].message`
2. `errors[0].userMessage`
3. fallback a mensaje generico por `meta.status`

No debe parsear `message`, porque ese campo es tecnico.

## Ejemplo

```ts
const appError = response?.errors?.[0];
const userMessage =
  appError?.message ||
  appError?.userMessage ||
  "No fue posible almacenar el documento";

const code = appError?.code;
const status = response?.meta?.status;
```

## Toasts

| HTTP | meta.status | Toast |
|---:|---|---|
| 400 | validation | warning |
| 400 | feature_disabled | warning/error segun ambiente |
| 401 | auth/forbidden | warning o redirect |
| 403 | forbidden | error |
| 404 | not_found | warning |
| 409 | business | warning |
| 500 | error | error |

## Codigos utiles para UX

| Codigo | Mensaje sugerido |
|---|---|
| `STO-VAL-GABINETE-REQUIRED` | Solicitar seleccion de gabinete |
| `STO-VAL-DOCUMENTOS-REQUIRED` | Solicitar adjuntar documento |
| `STO-TMP-FILE-NOT-FOUND` | Solicitar repetir carga temporal |
| `STO-VAL-CAMPO-OBLIGATORIO` | Resaltar campos obligatorios |
| `STO-META-CAMPO-TIPO-INVALIDO` | Resaltar campo con formato invalido |
| `STO-BIZ-TRD-REQUIRED` | Abrir/señalar selector TRD |
| `STO-BIZ-EXPEDIENTE-REQUIRED` | Abrir/señalar selector expediente |

## Compatibilidad legacy

El shape no cambia:

- `success`
- `message`
- `data`
- `meta`
- `errors`

La mejora es aditiva: `errors[].code`, `errors[].userMessage`, `meta.requestId` y mensajes normalizados.
