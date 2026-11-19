# Documento técnico frontend — SCRUM-495

## 1. Objetivo frontend

Integrar sugerencias de radicados en el formulario de Radicación mediante `POST /api/radicacion/radicados/autocomplete`. Este es el traspaso del backend; no implementa React ni certifica el recorrido visual. El conjunto está entregado localmente y la aceptación real completa/publicación siguen pendientes.

## 2. Alcance funcional para UI

Escribir un fragmento consulta sugerencias de la plantilla vigente; seleccionar conserva la identidad documental en el estado del formulario. Ver detalle es una acción explícita sobre el GET existente. Persistir una relación sigue correspondiendo al alta existente. No duplicar el autocomplete de campos ni disparar `consulta-previa/query` al escribir.

## 3. Seguridad y permisos

Usar el transporte/autenticación Bearer existente. Backend requiere claims `defaulalias` y `usuarioid` positivo; el cliente no los inventa ni envía un alias en el body. No se agrega feature flag ni permiso por propietario. Conservar el manejo central de 401/403, que pueden tener cuerpo vacío. No guardar tokens, búsquedas ni contenido documental en localStorage o logs.

## 4. Tabla de flujo frontend

| Paso | Accion UI | Endpoint/Funcion | Entrada | Salida | Alimenta A | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Elegir plantilla/dirección. | Selección existente del formulario. | Plantilla disponible. | IdPlantillaRadicado y dirección acreditada. | Búsqueda y validación de selección. | Preparado o sin plantilla. |
| 2 | Escribir fragmento con debounce/cancelación. | POST /api/radicacion/radicados/autocomplete | idPlantilla, texto, tipo, limite opcional. | data.items y hasMore. | Lista de sugerencias. | Consultando, resultados, vacío o error. |
| 3 | Seleccionar sugerencia. | Estado local del formulario. | Item completo y selección vigente. | Identidad y contexto seleccionados. | Ver detalle o alta existente. | Seleccionado. |
| 4 | Pulsar ver detalle. | GET /api/radicacion/consulta-previa/{radicado}/detalle | radicado en path; idPlantilla y tipo en query. | Contrato de detalle existente. | Panel/modal ya existente. | Cargando detalle, detalle o error. |
| 5 | Confirmar formulario. | Alta/mapper público existentes. | Selección conservada y datos del formulario. | Persistencia según contrato vigente. | Flujo de radicación actual. | Estado de alta existente. |

Esta API no redefine el contrato de los pasos 1, 4 y 5. El detalle usa `ConsultaPreviaRadicadoController.GetDetalleAsync` y mantiene su DTO/casing; no hay que interpretarlo como `ResultadoSugerenciasRadicadosDto`.

## 5. Contrato del endpoint nuevo

Método POST, ruta `/api/radicacion/radicados/autocomplete`, controller `SugerenciasRadicadosController`, acción `ConsultarSugerenciasRadicadosAsync`. JSON obligatorio con `Content-Type: application/json`. Usa autorización existente, sin path params ni query params. Los headers `X-Request-Id` y `Cache-Control: no-store` se escriben al entrar en la acción; no se garantizan si el binding o autenticación responden antes. Correlación funcional: `meta.RequestId`.

Body completo: `idPlantilla` entero positivo seguro para JavaScript, `texto` string trim 2..60, `tipo` string normalizado a entrante/saliente y `limite` entero opcional 1..20. Omitir limite significa 10; null explícito es inválido. No enviar tabla, alias ni columnas. La plantilla debe ser la seleccionada y coincidir con la única activa/predeterminada de esa dirección.

```json
{"idPlantilla":67,"texto":"2600","tipo":"entrante","limite":10}
```

El ID 67 es únicamente el candidato local observado; el frontend debe leer `plantilla.IdPlantillaRadicado`. `tipo` no corresponde a modalidad interna/externa ni a Nuevo/Anexo/Relacionado. Un ID seguro inexistente se rechaza 404, sin truncarlo a int.

Respuesta: `AppResponses<ResultadoSugerenciasRadicadosDto>`, con `success/message/data/meta/errors`. Los nuevos DTO y `data.items/hasMore` son camelCase; AppMeta/AppError conservan PascalCase. Éxito usa `message="Consulta de radicados realizada."`, `meta.Total` igual a lo devuelto, `Page=1`, `PageSize` efectivo y `Status="ok"`. Fallos llevan `data=null`, contadores 0 y catálogo de [05 — Contratos API](05-Contratos-Api.md).

Detalle, contrato referenciado: `GET /api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla=...&tipo=...`, sin body, con autenticación existente. Enviar el consecutivo completo codificado como segmento de URL y la plantilla/tipo del item seleccionado. El controller conserva los claims existentes y `AppResponses<ConsultaPreviaRadicadoDetalleDto>`; no cambiar su mapper ni asumir que comparte el catálogo nuevo. El puente al GET está documentado por la [evidencia real de detalle](Evidencias/compatibilidad-detalle-real.json). Alta y selección siguen sus contratos actuales fuera de SCRUM-495.

## 6. Tabla general de campos

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Donde Se Usa | Comportamiento UI |
|---|---|---|---|---|---|---|
| idPlantilla request | number entero seguro positivo. | Sí. | plantilla.IdPlantillaRadicado. | No fijar ID de entorno. | Body y contexto de selección. | Deshabilitar búsqueda sin selección válida. |
| texto | string trim 2..60. | Sí. | Entrada del usuario. | Fragmento literal; conservar ceros. | Body de búsqueda. | Validación local/debounce. |
| tipo | entrante o saliente. | Sí. | Dirección acreditada de plantilla. | No inferir de modalidad. | Body y query de detalle. | Invalidar resultado obsoleto si cambia. |
| limite | number entero 1..20. | No; omitido 10. | Configuración de consulta. | No null. | Body. | No interpretarlo como paginación por offset. |
| idRadicado item | number seguro positivo. | Presente. | PK de tabla documental. | No sustituir por ID de índice general. | Selección/relación conforme mapper existente. | Conservar identidad. |
| idPlantilla item | number entero. | Presente. | Plantilla validada. | Debe corresponder a selección. | Detalle y relación. | Conservar con idRadicado. |
| radicado / label | string completo. | Ambos presentes. | Consecutivo_Rad. | label igual a radicado; no convertir a número. | Etiqueta y path de detalle. | Mostrar consecutivo completo. |
| tipo item | entrante o saliente. | Presente. | Dirección validada. | Conservar junto a identidad. | Detalle. | No recalcular desde etiqueta. |
| asunto | string o null. | Campo presente. | Asunto. | No truncado por backend. | Contexto visual. | Texto resumido con completo accesible; null sin contenido. |
| remitente | string o null. | Campo presente. | Remitente_Cor. | Nombre, no ID de persona. | Contexto visual. | No persistir ni loguear como diagnóstico. |
| fechaRadicacion | YYYY-MM-DD o null. | Campo presente. | Fecha_Radicado. | Fecha civil sin conversión UTC. | Contexto visual. | Evitar desplazamiento por zona horaria. |
| hasMore | boolean. | Presente en data de éxito. | Lectura de límite más uno. | No es total global. | Indicador de más coincidencias. | Pedir refinar texto, sin inventar cursor. |
| meta.RequestId | string. | Respuestas funcionales de esta API. | Correlación backend. | No usar para autorización. | Soporte/diagnóstico. | Conservar sólo al informar error. |
| errors[].Code / UserMessage | string. | En fallo funcional. | Catálogo backend. | Decidir por Code/HTTP. | Mensaje/acción UI. | No mostrar diagnóstico técnico como mensaje principal. |

## 7. Relación entre pasos

| Dato | Producido En | Debe Conservarse | Consumido En | Riesgo Si Falta |
|---|---|---|---|---|
| Plantilla y dirección vigentes. | Selección del formulario. | Durante búsqueda y selección. | Body POST y control de respuesta obsoleta. | Mezclar resultados de otra selección. |
| idRadicado, idPlantilla, radicado y tipo del item. | Respuesta autocomplete. | Como una sola selección coherente. | Detalle y mapper de alta vigente. | Consultar o relacionar otra identidad. |
| meta.RequestId de un fallo. | Respuesta backend. | Sólo para diagnóstico autorizado. | Soporte correlacionado. | Perder trazabilidad. |

## 8. Valores que frontend debe conservar

Conservar ambos IDs, consecutivo string, dirección y origen de la selección. No duplicar fuentes de verdad entre input y lista de relaciones. Cambiar plantilla/dirección invalida resultados pendientes de la selección anterior; una respuesta obsoleta no reemplaza la actual. Un fallo al ver detalle no elimina relaciones ya seleccionadas. El mapper público del alta conserva sus campos y formato vigentes.

## 9. Reglas de validación y negocio

No buscar con menos de dos caracteres, más de 60 o sin plantilla/dirección válidas. % y _ son literales, no comodines de usuario. El backend valida configuración y cardinalidad: no reemplazar la plantilla ante 404/500 ni descartar items para ocultar un 409. El contexto opcional null es legítimo; una columna ausente es configuración/esquema incompatible.

## 10. Estados de UI recomendados

| Estado | Presentación / acción |
|---|---|
| Inicial o sin plantilla. | Sin consulta; selector disponible conforme permisos existentes. |
| Texto inválido. | Mensaje inline y búsqueda deshabilitada. |
| Consultando. | Indicador de carga; conservar selección confirmada. |
| Éxito. | Lista con consecutivo y contexto; seleccionar y ver detalle según flujo existente. |
| Vacío 200. | Mostrar ausencia de coincidencias; no error técnico. |
| hasMore true. | Sugerir refinar el fragmento; no inventar paginación. |
| Error de validación recuperable. | Mensaje junto al campo y permitir corregir. |
| Identidad/configuración bloqueante. | Informar error, conservar selección previa y ofrecer referencia de soporte. |
| Error técnico / dependencia. | Mensaje seguro, correlación y reintento explícito. |
| Sin autenticación/permisos. | Aplicar manejo central existente de 401/403. |
| Cancelado / respuesta obsoleta. | Ignorar actualización de la lista; no borrar selección confirmada. |
| Cargando detalle / detalle fallido. | Estado propio del panel/modal; relaciones conservadas. |

No hay estado asíncrono de larga duración ni feature flag propio. Los botones y mensajes se conectan al formulario/lista/panel existentes; este documento no introduce otro wizard o interfaz.

## 11. Manejo de errores

Todos los sufijos funcionales siguientes llevan el prefijo `RADICADOS_AUTOCOMPLETE_`.

| Codigo HTTP | Codigo Funcional | Escenario | Mensaje UI Sugerido | Accion UI |
|---|---|---|---|---|
| 400 | SOLICITUD_INVALIDA | Body/JSON no válido. | Solicitud inválida. | Revisar contrato del transporte. |
| 400 | PLANTILLA_INVALIDA | ID fuera de rango o tipo inválido. | Selecciona una plantilla válida. | Corregir selección. |
| 400 | TEXTO_INVALIDO | Longitud/tipo inválido. | Escribe entre 2 y 60 caracteres. | Corregir input. |
| 400 | TIPO_INVALIDO | Dirección incompatible. | Revisa la dirección seleccionada. | Corregir dirección. |
| 400 | LIMITE_INVALIDO | Null/rango/tipo inválido. | No se pudo consultar con ese límite. | Corregir request. |
| 400 | CONTEXTO_INVALIDO | Claims/actor no acreditados. | No se pudo validar el contexto. | Revalidar sesión mediante flujo central. |
| 404 | PLANTILLA_NO_ENCONTRADA | ID seguro inexistente. | La plantilla ya no está disponible. | Recargar selección; sin fallback automático. |
| 409 | IDENTIDAD_INCONSISTENTE | Referencias ambiguas. | No fue posible identificar un radicado único. | Bloquear esa selección y reportar correlación. |
| 500 | CONFIGURACION_INVALIDA | Plantilla/esquema incoherentes. | La configuración impide consultar. | Soporte; no presentar vacío. |
| 500 | CONSULTA_FALLIDA | Fallo de lectura no clasificado. | No fue posible consultar los radicados. | Reintento explícito/soporte. |
| 503 | DEPENDENCIA_NO_DISPONIBLE | Indisponibilidad acreditada. | El servicio no está disponible temporalmente. | Reintento explícito; sin inventar espera. |
| 401/403 | Seguridad existente. | Autenticación/permisos. | Mensaje central existente. | No exigir JSON ni envelope. |

La matriz sugiere textos UI; el contrato ejecutado conserva su `message` funcional y `errors[].UserMessage` seguro. El diagnóstico de Network está en `meta.Metadata` (Stage/Operation/TechnicalCode/TechnicalDetail) y `meta.RequestId`, también en Production. No se promete Console automática ni se muestra SQL/stack. El catálogo nuevo no se aplica por inferencia a errores del GET de detalle existente.

## 12. Ejemplos end to end

Seleccionar plantilla → escribir fragmento → POST con selección vigente → conservar item completo → GET explícito con su consecutivo/plantilla/tipo. El flujo real entrante fue observado y comparado con SQL; el recorrido visual React sigue sin ejecutar. El éxito HTTP saliente y su detalle ya están aprobados; permanece pendiente un segundo contexto real autorizado.

Éxito **real sanitizado**, no datos de muestra inventados:

```json
{
  "success": true,
  "message": "Consulta de radicados realizada.",
  "data": {
    "items": [
      {
        "idRadicado": 1049,
        "idPlantilla": 67,
        "radicado": "[consecutivo omitido]",
        "label": "[consecutivo omitido]",
        "tipo": "entrante",
        "asunto": "[dato documental omitido]",
        "remitente": "[dato documental omitido]",
        "fechaRadicacion": "2026-11-12"
      }
    ],
    "hasMore": false
  },
  "meta": {
    "Total": 1,
    "Page": 1,
    "PageSize": 10,
    "Status": "ok",
    "RequestId": "0HNQ5FFQG1583:00000001",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": null
  },
  "errors": []
}
```

Fallo **real sanitizado** de configuración saliente (HTTP 500), capturado antes del ajuste autorizado; no describe el estado actual de la marca:

```json
{
  "success": false,
  "message": "La configuración de la plantilla no permite realizar la búsqueda.",
  "data": null,
  "meta": {
    "Total": 0,
    "Page": 0,
    "PageSize": 0,
    "Status": "error",
    "RequestId": "0HNQ5FFQG158G:00000001",
    "ResponseVersion": "1.0",
    "RetryAfterMs": null,
    "Metadata": {
      "Stage": "consulta",
      "Operation": "ConsultarSugerenciasRadicados",
      "TechnicalCode": "PLANTILLA_MARCA_INCOHERENTE",
      "TechnicalDetail": "La única plantilla activa no está marcada como predeterminada."
    }
  },
  "errors": [
    {
      "Type": "Technical",
      "Code": "RADICADOS_AUTOCOMPLETE_CONFIGURACION_INVALIDA",
      "Message": "La configuración de la plantilla no permite realizar la búsqueda.",
      "UserMessage": "La configuración de la plantilla no permite realizar la búsqueda.",
      "Field": null
    }
  ]
}
```

Ejemplo **ilustrativo** de éxito vacío, sin atribuir este requestId a una captura:

```json
{"success":true,"message":"Consulta de radicados realizada.","data":{"items":[],"hasMore":false},"meta":{"Total":0,"Page":1,"PageSize":10,"Status":"ok","RequestId":"ejemplo-ilustrativo","ResponseVersion":"1.0","RetryAfterMs":null,"Metadata":null},"errors":[]}
```

Las [muestras nuevas de éxito entrante/saliente](Evidencias/muestras-http-entrada-salida-sanitizadas.json) y las [capturas históricas](Evidencias/muestras-http-sanitizadas.json) enlazan sus fuentes privadas mediante hash. El [reporte real actual](Evidencias/e2e-real-entrada-salida.json) conserva el conjunto ejecutado y sus límites; el [reporte inicial](Evidencias/e2e-real-actual.json) permanece sin reescritura.

## 13. Tipos y helper frontend de referencia

Ejemplo documental de integración con el transporte existente; no instala ni modifica código React. El adaptador debe conservar HTTP status y admitir cuerpo vacío para seguridad. La ruta es relativa a la base/proxy ya configurado.

```typescript
type TipoRadicado = "entrante" | "saliente";
type SolicitudSugerencias = {
  idPlantilla: number; texto: string; tipo: TipoRadicado; limite?: number;
};
type SugerenciaRadicado = {
  idRadicado: number; idPlantilla: number; radicado: string; label: string;
  tipo: TipoRadicado; asunto: string | null; remitente: string | null;
  fechaRadicacion: string | null;
};
type ErrorFuncional = {
  Type: string; Code: string; Message: string; UserMessage: string;
  Field: string | null;
};
type AppResponses<T> = {
  success: boolean; message: string; data: T | null; errors: ErrorFuncional[];
  meta: {
    Total: number; Page: number; PageSize: number; Status: string;
    RequestId: string; ResponseVersion: string; RetryAfterMs: number | null;
    Metadata: Record<string, unknown> | null;
  };
};
type Resultado = AppResponses<{items: SugerenciaRadicado[]; hasMore: boolean}>;
type Transporte = <T>(ruta: string, body: unknown, signal: AbortSignal) =>
  Promise<{status: number; body: T | null}>;

async function consultarSugerencias(
  post: Transporte, solicitud: SolicitudSugerencias, signal: AbortSignal,
) {
  return post<Resultado>("/api/radicacion/radicados/autocomplete", solicitud, signal);
}
function proyectarLista(resultado: {status: number; body: Resultado | null}) {
  if (resultado.status === 401 || resultado.status === 403)
    return {estado: "seguridad" as const};
  if (!resultado.body?.success || !resultado.body.data)
    return {estado: "error" as const, error: resultado.body?.errors[0],
      requestId: resultado.body?.meta.RequestId};
  return {estado: resultado.body.data.items.length ? "resultados" : "vacio",
    items: resultado.body.data.items, hasMore: resultado.body.data.hasMore};
}
```

El control de solicitudes obsoletas/debounce y la cancelación corresponden al hook/servicio existente de React según su prompt propio. No convertir una cancelación en borrado de relaciones ni ocultar errores HTTP devolviendo items vacíos.

## 14. Checklist de integración y debug

- Comprobar body/tipos/rangos desde la selección vigente y ausencia de consultas a filtros de Consulta Previa al escribir.
- Verificar ambos IDs, consecutivo completo, dirección y fecha civil; tratar null de contexto sin inventar contenido.
- Ignorar resultados de una selección anterior y conservar relaciones ante fallo de detalle.
- Diferenciar vacío 200, 401/403, 409, 500 y 503; decidir por HTTP/Code y correlacionar mediante RequestId.
- Conservar transporte/mapper actuales y comprobar payload de alta sin duplicar campos.
- Ejecutar por separado la integración visual React antes de certificarla; este ticket no la ejecutó.

## 15. Compatibilidad y restricciones

No se introducen cambios incompatibles en las APIs existentes; se agrega endpoint/DTO propio y binding local. No cambiar el conversor global de Axios ni el casing de AppMeta/AppError. No duplicar estado de selección ni persistir contenido documental/tokens/búsquedas en diagnósticos locales. Backend calcula label, contexto, fecha civil, hasMore y metadatos: no enviarlos en el request. El alta existente conserva su mapper público.

Sólo MySQL local tiene evidencia real; la [aceptación](07-Pruebas.md) es parcial. Esta documentación técnica habilita un traspaso independiente, no autoriza cambios de React ni acredita disponibilidad del endpoint en un entorno no publicado.
