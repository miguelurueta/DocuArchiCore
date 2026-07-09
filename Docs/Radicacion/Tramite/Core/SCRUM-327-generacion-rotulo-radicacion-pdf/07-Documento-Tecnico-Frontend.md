# Documento tecnico frontend

## Identificacion

| Campo | Valor |
| --- | --- |
| SCRUM | SCRUM-327 |
| Modulo | Radicacion / Tramite |
| Capacidad | Generacion e impresion de rotulo de radicacion en PDF |
| Backend responsable | `DocuArchi.Api` |
| Frontend consumidor | Pantallas de radicacion, consulta o detalle que requieran imprimir rotulo |
| Tipo de respuesta | Archivo binario PDF |
| Autenticacion | Bearer token vigente |

## Objetivo frontend

Permitir que el usuario imprima o descargue el rotulo de un radicado consumiendo un PDF generado por backend desde datos reales. El frontend no debe construir datos del rotulo, no debe conocer tablas dinamicas y no debe invocar WebForms, `.ashx`, `Session`, `WebClientPrint` ni rutas legacy.

## Decision de consumo

El frontend debe escoger el endpoint segun el dato disponible en la pantalla:

| Dato disponible en UI | Endpoint a usar | Motivo |
| --- | --- | --- |
| `idEstadoRadicado` valido | `GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf` | Es la ruta principal cuando el flujo trabaja sobre estado/modulo de radicacion. |
| Solo `consecutivoRadicado` o numero de radicado | `GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf` | Cubre casos reales donde el radicado existe pero no tiene fila en `ra_rad_estados_modulo_radicacion`. |
| Ninguno de los dos | No llamar API | La UI debe deshabilitar la accion e informar que no hay radicado seleccionado. |

Regla critica: no todos los radicados quedan registrados en `ra_rad_estados_modulo_radicacion`. Por eso el frontend no debe bloquear la impresion si no tiene `idEstadoRadicado`; debe usar el consecutivo cuando lo tenga.

## Contratos HTTP

### PDF por estado

```txt
GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf
Authorization: Bearer <token>
Accept: application/pdf
```

| Campo | Tipo | Ubicacion | Requerido | Regla frontend |
| --- | --- | --- | --- | --- |
| `idEstadoRadicado` | number | path | Si | Debe ser entero mayor que cero. |

### PDF por radicado

```txt
GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf
Authorization: Bearer <token>
Accept: application/pdf
```

| Campo | Tipo | Ubicacion | Requerido | Regla frontend |
| --- | --- | --- | --- | --- |
| `consecutivoRadicado` | string | path | Si | Debe enviarse con `encodeURIComponent`. No transformar ceros, prefijos ni longitud. |

### Respuesta exitosa

```txt
HTTP/1.1 200 OK
Content-Type: application/pdf
Content-Disposition: inline; filename*=UTF-8''rotulo-{consecutivo}.pdf
Cache-Control: no-store
```

El body es binario y debe tratarse como `Blob`. No se debe intentar parsear como JSON cuando el `Content-Type` sea `application/pdf`.

## Flujo UI esperado

| Paso | Accion frontend | Dato usado | Resultado esperado |
| --- | --- | --- | --- |
| 1 | Usuario presiona imprimir o descargar rotulo | Radicado seleccionado | Se inicia estado `loading`. |
| 2 | Resolver identificador disponible | `idEstadoRadicado` o `consecutivoRadicado` | Se selecciona endpoint. |
| 3 | Ejecutar `GET` con `responseType: 'blob'` | Bearer token actual | Backend retorna PDF o error JSON. |
| 4 | Validar `Content-Type` | Header response | Si es PDF, crear `ObjectURL`; si es JSON, leer error funcional. |
| 5 | Imprimir con Print.js o abrir descarga | `Blob` PDF | Usuario ve dialogo de impresion o archivo descargable. |
| 6 | Liberar recurso temporal | `ObjectURL` | Ejecutar `URL.revokeObjectURL` con retardo seguro. |

## Tipos TypeScript recomendados

```ts
export type RotuloRadicacionIdentificador =
  | { idEstadoRadicado: number; consecutivoRadicado?: string | null }
  | { idEstadoRadicado?: null; consecutivoRadicado: string };

export type RotuloRadicacionErrorResponse = {
  success: false;
  message: string;
  data: null;
  meta?: {
    status?: string;
    requestId?: string;
  } | null;
  errors?: Array<{
    field?: string | null;
    code?: string | null;
    message?: string | null;
    userMessage?: string | null;
    type?: string | null;
  }>;
};
```

## Helper HTTP recomendado

```ts
type HttpClient = {
  get<T = unknown>(
    url: string,
    config?: {
      responseType?: 'blob';
      headers?: Record<string, string>;
    }
  ): Promise<{ data: T; headers?: Record<string, string> }>;
};

export function construirUrlRotuloRadicacion(
  identificador: RotuloRadicacionIdentificador
): string {
  if (
    typeof identificador.idEstadoRadicado === 'number' &&
    identificador.idEstadoRadicado > 0
  ) {
    return `/api/radicacion/rotulos/${identificador.idEstadoRadicado}/pdf`;
  }

  const consecutivo = identificador.consecutivoRadicado?.trim();
  if (consecutivo) {
    return `/api/radicacion/rotulos/por-radicado/${encodeURIComponent(consecutivo)}/pdf`;
  }

  throw new Error('No hay radicado valido para imprimir rotulo.');
}

export async function obtenerRotuloRadicacionPdf(
  http: HttpClient,
  identificador: RotuloRadicacionIdentificador
): Promise<Blob> {
  const url = construirUrlRotuloRadicacion(identificador);
  const response = await http.get<Blob>(url, {
    responseType: 'blob',
    headers: {
      Accept: 'application/pdf'
    }
  });

  return response.data;
}
```

## Impresion con Print.js

```ts
import printJS from 'print-js';

export async function imprimirRotuloRadicacion(
  http: HttpClient,
  identificador: RotuloRadicacionIdentificador
): Promise<void> {
  const blob = await obtenerRotuloRadicacionPdf(http, identificador);
  const url = URL.createObjectURL(blob);

  try {
    printJS({
      printable: url,
      type: 'pdf',
      showModal: true
    });
  } finally {
    window.setTimeout(() => URL.revokeObjectURL(url), 30000);
  }
}
```

## Descarga directa

```ts
export async function descargarRotuloRadicacion(
  http: HttpClient,
  identificador: RotuloRadicacionIdentificador
): Promise<void> {
  const blob = await obtenerRotuloRadicacionPdf(http, identificador);
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');

  link.href = url;
  link.download = 'rotulo-radicacion.pdf';
  link.click();

  window.setTimeout(() => URL.revokeObjectURL(url), 30000);
}
```

El nombre final puede venir en `Content-Disposition`. Si la aplicacion ya tiene helper comun para leer filename del header, debe reutilizarlo. Si no existe, `rotulo-radicacion.pdf` es fallback aceptable.

## Manejo de errores

La API retorna PDF en exito y JSON funcional en error. El frontend debe leer `Content-Type` antes de decidir como tratar el body.

```ts
export async function leerErrorRotuloRadicacion(error: unknown): Promise<string> {
  const response = (error as any)?.response;
  const data = response?.data;
  const contentType =
    response?.headers?.['content-type'] ||
    response?.headers?.['Content-Type'] ||
    data?.type ||
    '';

  if (data instanceof Blob && contentType.includes('application/json')) {
    const json = JSON.parse(await data.text()) as RotuloRadicacionErrorResponse;
    return (
      json.errors?.find(item => item.userMessage)?.userMessage ||
      json.message ||
      'No fue posible generar el rotulo.'
    );
  }

  if (typeof data?.message === 'string') {
    return data.message;
  }

  return 'No fue posible generar el rotulo.';
}
```

## Matriz de errores UI

| HTTP | Codigo funcional esperado | Escenario | Mensaje UI sugerido | Accion UI |
| --- | --- | --- | --- | --- |
| 400 | `RADICACION_ROTULO_VALIDATION` | `idEstadoRadicado` invalido, consecutivo vacio o claims invalidos | No hay informacion suficiente para imprimir el rotulo. | Deshabilitar accion hasta seleccionar un radicado valido. |
| 401 | Autenticacion plataforma | Token vencido o no enviado | La sesion expiro. Inicie sesion nuevamente. | Redirigir al flujo de autenticacion existente. |
| 403 | Autorizacion plataforma | Usuario sin permiso | No tiene permisos para imprimir este rotulo. | Ocultar o bloquear accion segun politica del modulo. |
| 404 | `RADICACION_ROTULO_NOT_FOUND` | Radicado o plantilla de impresion no existe | No se encontro informacion para generar el rotulo. | Permitir reintento o validar el numero de radicado. |
| 409 | `RADICACION_ROTULO_CONFLICT` | Datos dinamicos insuficientes o PDF invalido | El radicado no tiene datos suficientes para generar el rotulo. | Mostrar mensaje y no reintentar automaticamente. |
| 500 | `RADICACION_ROTULO_TECHNICAL` | Error tecnico controlado | Ocurrio un error generando el rotulo. | Permitir reintento manual y registrar requestId si existe. |

## Estados visuales requeridos

| Estado | Comportamiento |
| --- | --- |
| Sin radicado | Boton deshabilitado. No llamar backend. |
| Listo por estado | Boton habilitado usando `idEstadoRadicado`. |
| Listo por consecutivo | Boton habilitado usando `consecutivoRadicado`. |
| Cargando | Deshabilitar boton para evitar doble click; mostrar indicador discreto. |
| Exito | Abrir Print.js o descargar PDF. |
| Error funcional | Mostrar mensaje de `userMessage` o `message` sanitizado. |
| Error tecnico/red | Mostrar mensaje generico y permitir reintento manual. |
| Sin permisos | Ocultar o deshabilitar accion segun convencion de seguridad del modulo. |

## Campos que frontend no debe enviar

| Campo o dato | Regla |
| --- | --- |
| Nombre de tabla dinamica | Lo resuelve backend desde `system_plantilla_radicado`. |
| Campos de `plantilla_impresion_radicacion` | Lo consulta backend. |
| Valores del rotulo | Lo consulta backend desde la tabla dinamica del radicado. |
| Codigo de barras | Lo resuelve backend desde los datos reales disponibles. |
| Empresa o alias DB | Se toma del claim `defaulalias`; frontend no debe enviarlo como parametro. |
| Usuario | Se toma del claim `usuarioid`; frontend no debe enviarlo como parametro. |

## Seguridad y privacidad

- No guardar el PDF en `localStorage`, `sessionStorage` ni IndexedDB.
- No registrar token Bearer, cookies, headers de autorizacion ni contenido binario del PDF en consola.
- No imprimir en logs el consecutivo junto con datos personales si la pantalla contiene informacion sensible.
- Revocar siempre el `ObjectURL`.
- Mantener `Cache-Control: no-store` del backend; no cachear manualmente el resultado.

## Compatibilidad

| Tema | Decision |
| --- | --- |
| Legacy WebForms | No se consume desde frontend nuevo. |
| Print.js | Compatible consumiendo `Blob` PDF. |
| AppResponses | Solo aplica a errores; el exito no esta envuelto. |
| Radicados sin estado | Soportados mediante endpoint por consecutivo. |
| Nombre archivo | Backend envia `Content-Disposition`; frontend puede usar fallback. |
| Reintentos | Manuales; no reintentar automaticamente errores 404 o 409. |

## Checklist de implementacion frontend

- [ ] Usar `responseType: 'blob'`.
- [ ] Enviar `Accept: application/pdf`.
- [ ] Preferir `idEstadoRadicado` si existe y es mayor que cero.
- [ ] Usar `consecutivoRadicado` cuando no exista `idEstadoRadicado`.
- [ ] Codificar consecutivo con `encodeURIComponent`.
- [ ] Leer JSON de error desde `Blob` cuando el response no sea PDF.
- [ ] No enviar tabla, plantilla, usuario, alias ni campos dinamicos desde UI.
- [ ] Revocar `ObjectURL`.
- [ ] Manejar estados loading, success, error, sin datos y sin permisos.

## Referencias tecnicas backend

| Tipo | Ruta |
| --- | --- |
| Controller | `DocuArchi.Api/Controllers/Radicacion/Tramite/RotuloRadicacionController.cs` |
| Service | `MiApp.Services/Service/Radicacion/Tramite/RotuloRadicacionService.cs` |
| Generador PDF | `MiApp.Services/Service/Radicacion/Tramite/RotuloRadicacionPdfGenerator.cs` |
| Repository | `MiApp.Repository/Repositorio/Radicador/Tramite/RotuloRadicacionRepository.cs` |
| DTO | `MiApp.DTOs/DTOs/Radicacion/Tramite/RotuloRadicacionDtos.cs` |
| Models | `MiApp.Models/Models/Radicacion/Tramite/RotuloRadicacionModels.cs` |
| Prueba E2E | `Tools/e2e-agent/test/scrum327RotuloRadicacionPdf.live.e2e.test.js` |

## Evidencia E2E para frontend

La prueba real validada consume el endpoint con autenticacion y base real. La evidencia queda en:

```txt
Tools/e2e-agent/reports/scrum-327-rotulo-radicacion-pdf-live/
```

Resultados relevantes:

| Escenario | Resultado |
| --- | --- |
| Generacion secuencial | HTTP 200, `application/pdf`, PDF valido, 1267 bytes. |
| Concurrencia 20 solicitudes | 20/20 HTTP 200, promedio 39.25 ms, p95 54 ms. |
| Radicado preferido `2200466700018` | No existia en la base activa; el E2E resolvio un radicado real compatible. |

