# SCRUM-411 — Integración frontend

## Objetivo

Convertir el binario autenticado en un ObjectURL temporal para Tiptap sin persistirlo.

## Seguridad

Usar el cliente Axios que adjunta Bearer. No poner directamente la ruta protegida en `<img src>` ni incluir token en URL.

## Tabla De Flujo

| Paso | Entrada | Acción | Valor conservado |
|---|---|---|---|
| Upload | File | POST guardar-imagen | imageUid |
| Guardado | HTML/metadata | full-save | imageUid |
| Apertura | contexto | resolve | HTML + imageUid |
| Imagen | imageUid | GET content blob | ObjectURL temporal |

## Request

```ts
const response = await clienteApi.get<Blob>(
  `/api/gestor-documental/editor/images/${encodeURIComponent(imageUid)}/content`,
  { responseType: "blob" }
);

const objectUrl = URL.createObjectURL(response.data);
// asignar objectUrl al nodo Tiptap sólo en memoria
// al reemplazar/desmontar:
URL.revokeObjectURL(objectUrl);
```

## Estados UI

- 200: mostrar imagen.
- 304: conservar el Blob/ObjectURL de sesión.
- 400: dato/contexto inválido.
- 401/403: renovar sesión o informar permiso.
- 404: placeholder de imagen no disponible.
- 409/500: estado no recuperable, mostrar acción segura de reintento/soporte.

## Manejo De Errores

Leer `errors[].Code`, `errors[].UserMessage` y `meta.requestId`; no mostrar detalle técnico.

## Valores Que Frontend Debe Conservar

Persistente: `imageUid`. Sólo memoria: Blob y ObjectURL. No conservar Base64, token, PublicUrl artificial ni ruta backend.

## Checklist

- [ ] `responseType: "blob"`.
- [ ] `encodeURIComponent(imageUid)`.
- [ ] Bearer mediante cliente autenticado.
- [ ] ObjectURL no persistido.
- [ ] `URL.revokeObjectURL` al reemplazar/desmontar.

## Reglas

- Persistir `imageUid` como metadata, nunca el ObjectURL.
- No usar `imageUid` como `src` ni tratarlo como URL.
- No persistir Base64.
- `publicUrl` continúa `null` para storage DB protegido.
- Usar el cliente Axios que adjunta Bearer; `<img src="ruta-protegida">` no ejecuta automáticamente ese interceptor.
- Un 304 permite conservar el Blob/ObjectURL vigente de la sesión.
- Revocar cada ObjectURL cuando deje de usarse para liberar memoria.
