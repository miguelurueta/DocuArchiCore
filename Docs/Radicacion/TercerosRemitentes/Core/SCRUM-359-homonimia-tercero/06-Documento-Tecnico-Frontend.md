# Documento Tecnico Frontend

## 1. Objetivo Frontend

Integrar el flujo de revision de homonimia empresarial en crear y editar terceros/remitentes. Cuando backend retorne `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, la UI debe mostrar candidatos, permitir revisar y reenviar confirmacion explicita si el usuario decide registrar el tercero nuevo.

## 2. Alcance Funcional Para UI

| Incluido | No incluido |
|---|---|
| Detectar respuesta 409 de homonimia. | Cambiar reglas de negocio en frontend. |
| Mostrar candidatos devueltos por backend. | Aceptar tabla/campo desde UI. |
| Reenviar confirmacion con codigo de regla. | Saltar duplicidad fuerte. |
| Mantener estado del formulario mientras se revisa. | Persistir candidatos localmente de forma permanente. |

## 3. Seguridad Y Permisos

- Reutilizar permisos existentes de crear/editar tercero.
- Enviar Bearer token como en el flujo actual.
- No guardar tokens, SQL, connection strings, requestId ni valores sensibles en almacenamiento local.
- Mostrar `UserMessage`; no mostrar stack traces ni mensajes tecnicos.

## 4. Tabla De Flujo Frontend

| Paso | Estado UI | Accion Frontend | Respuesta Backend | Siguiente Estado |
|---:|---|---|---|---|
| 1 | Edicion formulario | Enviar `idScript` + `campos` | `200 OK` | Cerrar modal/seleccionar tercero |
| 2 | Edicion formulario | Enviar `idScript` + `campos` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` | Modal/lista de candidatos |
| 3 | Revision | Usuario revisa candidatos | Sin llamada | Habilitar confirmar o seleccionar existente |
| 4 | Confirmacion | Reenviar con `confirmarHomonimia=true` | `200 TERCEROS_HOMONIMIA_CONFIRMADA` | Cerrar modal/seleccionar creado |
| 5 | Confirmacion | Reenviar con datos inconsistentes | `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` | Mantener revision |
| 6 | Edicion formulario | Detectar duplicidad fuerte | `409 TERCEROS_DUPLICIDAD_DETECTADA` | Bloquear creacion/edicion |

## 5. Contratos Por Endpoint

| Endpoint | Metodo | Uso UI | Success | Revision |
|---|---|---|---|---|
| `api/PlantillaRadicado/terceros` | `POST` | Crear tercero/remitente | `200 AppResponses<TerceroOperacionResponseDto>` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| `api/PlantillaRadicado/terceros/{idRegistro}` | `PUT` | Editar tercero/remitente | `200 AppResponses<TerceroOperacionResponseDto>` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |

Request de confirmacion:

```json
{
  "idScript": 794,
  "confirmarHomonimia": true,
  "codigoConfirmacionHomonimia": "HOMONIMIA_NOMBRE_EMPRESARIAL",
  "homonimia": {
    "confirmada": true,
    "codigoRegla": "HOMONIMIA_NOMBRE_EMPRESARIAL",
    "candidatosRevisados": [152]
  },
  "campos": {
    "Nombre_Remitente": "TAX META",
    "IDENTIFICACION": "999123456"
  }
}
```

## 6. Tabla General De Campos

| Campo | Tipo | Obligatorio | Origen | Uso |
|---|---|---|---|---|
| `idScript` | number | Si | Flujo actual | Resolver plantilla. |
| `campos` | object | Si | Formulario dinamico | Valores a crear/editar. |
| `confirmarHomonimia` | boolean | No | UI revision | Indica decision explicita. |
| `codigoConfirmacionHomonimia` | string | No | Response previo | Debe coincidir con regla detectada. |
| `homonimia.confirmada` | boolean | No | UI revision | Refuerza confirmacion. |
| `homonimia.codigoRegla` | string | No | Response previo | Codigo de regla revisada. |
| `homonimia.candidatosRevisados` | number[] | No | UI revision | IDs de candidatos mostrados/revisados. |

## 7. Relacion Entre Pasos

La segunda llamada de confirmacion debe reutilizar los valores actuales del formulario. Si el usuario cambia el nombre, identificacion u otro campo despues de recibir candidatos, frontend debe tratarlo como una nueva evaluacion y enviar primero sin confirmacion.

## 8. Valores Que Frontend Debe Conservar

- Payload original de `campos`.
- `codigoRegla` recibido.
- IDs de candidatos devueltos.
- Texto visible de candidatos para comparacion.
- Estado de si el usuario reviso la lista.

No conservar de forma persistente: token, requestId, errores tecnicos, SQL, rutas fisicas o informacion sensible no visible.

## 9. Reglas De Validacion Y Negocio

- Homonimia no es duplicidad fuerte.
- Duplicidad fuerte no debe mostrar boton de "crear de todos modos".
- El boton de confirmar solo se habilita despues de mostrar candidatos.
- Si backend responde confirmacion invalida, la UI debe volver al estado de revision.
- Si el usuario selecciona un candidato existente, no debe reenviar confirmacion; debe usar el registro seleccionado segun el flujo actual.

## 10. Estados De UI Recomendados

| Estado | Descripcion |
|---|---|
| `idle` | Formulario sin envio activo. |
| `saving` | Creando/editando. |
| `homonymyReview` | Backend pide revision. |
| `confirmingHomonymy` | Reenvio con confirmacion. |
| `duplicateBlocked` | Duplicidad fuerte. |
| `saved` | Operacion exitosa. |
| `error` | Error tecnico o funcional no recuperable. |

## 11. Manejo De Errores

- Priorizar `errors[0].userMessage`.
- Fallback a `message` si no hay `UserMessage`.
- Usar `meta.status` como discriminador funcional.
- No mostrar `code=` embebido, SQL, excepciones, rutas ni requestId al usuario final.
- El requestId puede quedar disponible solo para soporte/debug tecnico.

## 12. Ejemplos End To End

Caso real validado por E2E:

| Base real | Variante | Backend |
|---|---|---|
| `TAX META S. A.` | `TAX META` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| `Claro Colombia S A` | `CLARO COLOMBIA` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| `PROVENTO S.A.S` | `PROVENTO S.A.` | `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` |
| `TAX META S. A.` | `TAX META` confirmado | `200 TERCEROS_HOMONIMIA_CONFIRMADA` |

## 13. Tipos/Helpers Frontend

Tipos recomendados:

```ts
type TerceroHomonimiaConfirmacion = {
  confirmada: boolean;
  codigoRegla: string;
  candidatosRevisados: number[];
};

type TerceroHomonimiaState = {
  status: 'idle' | 'homonymyReview' | 'confirmingHomonymy' | 'duplicateBlocked';
  codigoRegla?: string;
  candidatos?: Array<{ idRegistro: number; texto?: string; valores?: Record<string, unknown> }>;
};
```

Helper recomendado: `isHomonimiaReview(response)` que revise `meta.status === 'TERCEROS_HOMONIMIA_REQUIERE_REVISION'`.

## 14. Checklist De Integracion Y Debug

- Verificar que 409 de homonimia no se trate como error tecnico global.
- Verificar que 409 de duplicidad fuerte si bloquee.
- Confirmar que `codigoConfirmacionHomonimia` viene del response previo.
- Confirmar que `candidatosRevisados` usa IDs reales devueltos por backend.
- Probar crear y editar.
- Probar cambio de nombre despues de recibir candidatos.
- Probar reintento ante `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.

## 15. Compatibilidad Y Restricciones

- Los formularios actuales pueden seguir enviando solo `idScript` y `campos`.
- Clientes que no implementen el flujo recibiran 409 y no persistiran homonimias.
- No exponer nombres de tabla/campo como configuracion editable en UI.
- No cachear candidatos entre formularios distintos.
- No convertir homonimia en confirmacion automatica.
