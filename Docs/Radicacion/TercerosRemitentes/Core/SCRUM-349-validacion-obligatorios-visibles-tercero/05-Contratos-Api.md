# Contratos Api

## Endpoints Impactados

```http
POST /api/PlantillaRadicado/terceros
PUT /api/PlantillaRadicado/terceros/{idRegistro}
```

## Autenticacion

Los endpoints conservan `[Authorize]` y los claims actuales:

- Crear: permiso backend de adicionar tercero.
- Actualizar: permiso backend de editar tercero.
- `defaultAlias` se resuelve desde claims existentes.
- `requestId` se toma de `HttpContext.TraceIdentifier`.

## Request De Creacion

```ts
type TerceroGuardarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};
```

## Request De Actualizacion

```ts
type TerceroActualizarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};
```

## Response

```ts
type TerceroOperacionResponseDto = {
  idScript: number;
  idRegistro: number;
  rowTom: {
    idValue: number | string;
    texValue: string;
  };
};
```

La respuesta se mantiene envuelta en:

```ts
AppResponses<TerceroOperacionResponseDto>
```

## Codigos HTTP

| Operacion | Caso | HTTP | `meta.Status` |
|---|---|---|---|
| Crear | Exito | 200 | estado exitoso existente |
| Crear | Campo visible obligatorio ausente | 400 | `TERCEROS_CREAR_REQUIRED_FIELD` |
| Crear | Campo obligatorio oculto ausente | 200 | estado exitoso existente |
| Actualizar | Exito | 200 | estado exitoso existente |
| Actualizar | Campo visible obligatorio ausente | 400 | `TERCEROS_EDITAR_REQUIRED_FIELD` |
| Actualizar | Campo obligatorio oculto ausente | 200 | estado exitoso existente |
| Ambos | Error inesperado controlado | 500 | codigo sanitizado existente |

## Sanitizacion

Los errores conservan `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`.

No se exponen:

- SQL.
- stack traces.
- tokens.
- passwords.
- connection strings.
- contenido documental sensible.

## Compatibilidad

No cambia:

- Rutas HTTP.
- Metodo HTTP.
- DTOs.
- JSON publico.
- Claims/permisos.
- Codigos funcionales de error.
- Swagger/OpenAPI.

El cambio solo modifica la decision interna de obligatoriedad efectiva.
