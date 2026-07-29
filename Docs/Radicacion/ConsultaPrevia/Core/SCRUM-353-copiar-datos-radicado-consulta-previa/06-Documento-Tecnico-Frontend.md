# Documento Tecnico Frontend

Objetivo: permitir que React copie datos de un radicado consultado al formulario activo despues de confirmacion del usuario.

## Seguridad

Requiere JWT Bearer vigente. El token debe incluir claims `defaulalias` y `usuarioid`. Frontend no debe persistir localmente el response completo si contiene datos personales del radicado.

## Tabla De Flujo

Flujo recomendado:

| Paso | UI | API | Resultado |
|---|---|---|---|
| 1 | Usuario abre menu de acciones en AppTable | Ya viene de SCRUM-351 | Accion `copiar_datos_radicado`. |
| 2 | UI solicita preparacion | `POST /api/radicacion/consulta-previa/copiar-datos` | Payload de campos copiables. |
| 3 | UI muestra confirmacion si aplica | No aplica | Usa `requiereConfirmacionSobrescritura`. |
| 4 | UI aplica valores al formulario local | No aplica | No hay guardado automatico. |
| 5 | Usuario radica con flujo normal | API de radicacion existente | Persistencia ocurre solo en flujo normal. |

Campos clave:

| Campo response | Uso UI |
|---|---|
| `campos[].nombreCampoDestino` | Identificador de campo destino si el formulario trabaja con nombre fisico. |
| `campos[].nombreCanonico` | Identificador estable recomendado para mapping UI. |
| `campos[].valor` | Valor sugerido para aplicar. |
| `campos[].sobrescribeValorExistente` | Resaltar conflicto de sobrescritura. |
| `camposNoMapeados[]` | Mostrar advertencia no bloqueante. |
| `requiereConfirmacionSobrescritura` | Abrir modal de confirmacion. |

Reglas UI:

- No aplicar automaticamente si `requiereConfirmacionSobrescritura=true` sin confirmacion del usuario.
- No persistir localmente tokens ni payloads sensibles.
- No esperar HTML, botones ocultos ni scripts desde backend.
- Tratar `campos` y `camposNoMapeados` como arrays siempre.
- Si `409`, mostrar que no existen campos compatibles para la plantilla destino.

## Valores Que Frontend Debe Conservar

- `radicadoOrigen` para trazabilidad visual.
- `idPlantillaOrigen`, `idPlantillaDestino` y `tipoDestino`.
- `requestId` para soporte.
- `camposDestinoActuales` antes de invocar la API si necesita detectar sobrescritura.

## Estados UI

| Estado | Comportamiento |
|---|---|
| Loading | Deshabilitar accion de copiar mientras responde API. |
| Success sin sobrescritura | Aplicar valores al formulario local si el usuario confirma la accion inicial. |
| Success con sobrescritura | Mostrar modal de comparacion antes de aplicar. |
| No compatibles | Mostrar mensaje de plantilla no compatible. |
| Error validacion | Mostrar mensaje funcional y conservar formulario actual. |
| Unauthorized | Redirigir o solicitar nueva sesion. |

## Manejo De Errores

| HTTP | Accion UI |
|---|---|
| 400 | Mostrar validacion funcional. |
| 401 | Solicitar autenticacion. |
| 404 | Informar que el radicado origen ya no existe o no coincide con plantilla/tipo. |
| 409 | Informar que no hay campos compatibles. |
| 500 | Mostrar error tecnico sanitizado con `requestId`. |

## Checklist

- Confirmar que `camposDestinoActuales` use nombres canonicos cuando sea posible.
- Confirmar modal cuando `requiereConfirmacionSobrescritura=true`.
- Confirmar que no se guarde radicado hasta el flujo normal de radicacion.
- Registrar `requestId` en errores de soporte.
- Ignorar cualquier campo desconocido del response.

Tipo TypeScript sugerido:

```ts
type CopiarDatosRequest = {
  radicadoOrigen: string;
  idPlantillaOrigen: number;
  idPlantillaDestino: number;
  tipoDestino: 'entrante' | 'saliente';
  modo: 'remplaza' | 'agrega';
  camposDestinoActuales?: Record<string, string | number | boolean | null> | null;
};
```
