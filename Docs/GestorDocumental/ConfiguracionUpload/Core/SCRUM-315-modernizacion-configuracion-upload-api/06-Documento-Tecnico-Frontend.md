# Documento Tecnico Frontend

## Objetivo Frontend

Consumir la configuracion de upload por proceso sin cambiar el request existente.

## Request

```ts
clienteApi.get("/api/gestor-documental/configuracion-upload", {
  params: {
    nameProceso: "CORRESPO",
  },
  signal,
});
```

## Seguridad

Enviar `Authorization: Bearer <token>`. El JWT debe contener `defaulalias`.

## Tabla De Flujo Frontend

| Paso | Accion UI | Backend | Resultado Esperado |
|---|---|---|---|
| 1 | Cargar pantalla/configuracion | `GET configuracion-upload` | `success=true` |
| 2 | Leer `data[0]` | DTO publico | Campos no null |
| 3 | Configurar validaciones de upload | `ExtensionUpload`, `LengUpload` | UI permite extensiones/tamano segun BD |

## Tabla General De Campos

| Campo | Tipo | Uso UI |
|---|---|---|
| `IdConfigUploadGestion` | number | Identificador tecnico |
| `ExtensionUpload` | string | Lista de extensiones permitidas |
| `LengUpload` | number | Tamano maximo permitido |
| `NameProceso` | string | Proceso consultado |
| `EstadoProceso` | number | Estado activo/inactivo |

## Checklist

- HTTP `200`.
- `success === true`.
- `data.length > 0`.
- `data[0].NameProceso === "CORRESPO"`.
- Ningun campo requerido viene `null`.
