# Documento Tecnico Frontend - SCRUM-353

## 1. Proposito y limite del caso de uso

Implementar en React la accion **Copiar datos del radicado** desde una fila de Consulta Previa hacia el formulario de radicacion que ya esta abierto.

El endpoint prepara una **previsualizacion tipada** de valores compatibles; no guarda, no modifica el formulario remoto y no representa una transaccion de dos pasos. La aplicacion al borrador es responsabilidad exclusiva del frontend y la persistencia solo sucede cuando el usuario ejecuta el flujo normal de radicacion.

Este documento complementa el contrato normativo de [05-Contratos-Api.md](05-Contratos-Api.md). Ante una discrepancia, prevalece el contrato API y se debe reportar antes de implementar una interpretacion nueva.

## Actualizacion SCRUM-391

El contrato puede incluir la propiedad aditiva `referencia`. Si existe, el cliente escribe en el mismo borrador el valor visible en `nombreCampoDestino` y el ID en `referencia.nombreCampoIdDestino`. Ambos valores son un par atómico: si el adaptador no puede resolver o validar ambos destinos, no aplica ninguno. Si `referencia` no existe, no crea ni infiere un ID. El cliente no reenvía `referencia` ni usa `camposDestinoActuales` para fabricarla.

La lista permitida es cerrada y la valida tanto API como adaptador:

| `nombreCanonico` | `referencia.rol` | `referencia.tipo` | `referencia.nombreCampoIdDestino` |
|---|---|---|---|
| `remitente` | `remitente` | `tercero_externo` | `Destinatario_Externo_id_Dest_Ext` |
| `destinatario` | `destinatario` | `remitente_interno` | `Remit_Dest_Interno_id_Remit_Dest_Int` |

`referencia.id` es técnico: no se presenta como texto de negocio, no se manda a telemetría y no se acepta para canónicos distintos de esta lista. Un ID nulo, cero, no positivo, con rol/tipo/campo destino inconsistente o no verificable se trata como una respuesta no aplicable para ese campo; no degrada el lote a una escritura parcial.

| Paso | Entrada | Regla | Resultado |
|---|---|---|---|
| Preparar | `POST copiar-datos` | conservar request existente | preview con campos |
| Evaluar | campo con `referencia` | usar sólo pares permitidos emitidos por API | valor visible e ID técnico preparados |
| Confirmar | usuario acepta sobrescritura | aplicar de forma atómica al borrador | no persiste el origen |
| Omitir | no hay `referencia` | no inferir ID | aplicar sólo valor visible según SCRUM-353 |

### Incluye

- Invocar la accion `copiar_datos_radicado` expuesta por AppTable (SCRUM-351).
- Preparar el request con el contexto de la fila y el estado actual del formulario destino.
- Mostrar una previsualizacion, advertencias y conflictos de sobrescritura.
- Aplicar al estado local del formulario solamente despues de la confirmacion requerida.
- Conservar trazabilidad minima para soporte sin exponer datos personales.

### No incluye

- Crear, actualizar o guardar radicados desde este endpoint.
- Repetir la consulta despues de confirmar: la aceptacion aplica el payload recibido localmente.
- Inventar campos, convertir HTML/WebForms, ni usar ids DOM legacy.
- Copiar archivos, controles, objetos complejos o campos que no esten soportados por el adaptador del formulario.

## 2. Dependencias y punto de entrada

| Dependencia | Se obtiene de | Uso obligatorio |
|---|---|---|
| Fila seleccionada | `DynamicUiTableDto` / SCRUM-351 | `radicado`, `idPlantilla`, `tipo`. No reconstruirlos desde texto visible. |
| Formulario activo | Contexto de radicacion | `idPlantillaDestino`, `tipoDestino`, valores actuales y funcion para actualizar el borrador. |
| Metadata de plantilla destino | Estructura de Consulta Previa (SCRUM-350), si esta disponible en pantalla | Validar que el campo canonico sigue registrado antes de escribirlo. |
| Sesion | Cliente HTTP comun | Envia Bearer JWT; los claims no se incluyen en el body. |
| AppTable | `menuActions` / evento de accion | El identificador de entrada es `copiar_datos_radicado`. |

La accion solo se habilita cuando existen el `radicado` y `idPlantilla` de origen, y el formulario destino tiene `idPlantillaDestino` y `tipoDestino` validos. Si falta alguno, mostrar una explicacion funcional y no hacer la llamada.

## 3. Arquitectura propuesta en frontend

El componente de tabla, el modal y el formulario no deben acoplarse entre si mediante referencias DOM. Centralizar la integracion en un caso de uso, por ejemplo `useCopiarDatosRadicado`, con estas responsabilidades:

| Pieza | Responsabilidad | No debe hacer |
|---|---|---|
| `ConsultaPreviaTable` | Emite la seleccion de la fila y abre el flujo. | Construir el payload ni escribir el formulario. |
| `CopiarDatosApi` | Ejecuta `POST /copiar-datos` y normaliza `AppResponses<T>`. | Conocer componentes o controles. |
| `useCopiarDatosRadicado` | Captura el snapshot, coordina estados, descarta respuestas obsoletas y construye el modelo de vista. | Persistir el radicado. |
| `CopiarDatosPreviewDialog` | Muestra resumen, conflictos, no mapeados, error y acciones confirmar/cancelar. | Llamar `setValue` directamente. |
| `RadicacionFormCopyAdapter` | Traduce un campo canónico a la API real del formulario y aplica un lote atómico en memoria. | Aceptar nombres de origen o campos no registrados. |

El adaptador protege al formulario dinámico de variaciones de nombres físicos y de la biblioteca de formularios. Su única llave pública debe ser `nombreCanonico`; `nombreCampoDestino` puede usarse internamente solo si la metadata del formulario lo resuelve de forma explícita.

El flujo es `idle → loadingPreview → reviewPreview → awaitingOverwriteConfirmation → applyingDraft → ready`. Una respuesta `400`/`404`/`409`/`500` retorna a `reviewPreview` con error sanitizado; nunca inventa ni conserva un ID técnico no emitido. El cliente usa el contrato `AppResponses` y su `requestId`, muestra el mensaje de negocio disponible y conserva el borrador previo. Para error, reintento o cancelación no aplica parcialmente el par valor/ID ni reenvía valores internos al backend.

## Valores Que Frontend Debe Conservar

- `nombreCampoDestino`, `valor`, `estrategia` y `sobrescribeValorExistente` existentes.
- `referencia.rol`, `referencia.tipo`, `referencia.id` y `referencia.nombreCampoIdDestino` sólo cuando la API los entrega.
- El borrador anterior hasta la confirmación y el `requestId` para trazabilidad.
## 4. Flujo y maquina de estados

```mermaid
stateDiagram-v2
  [*] --> idle
  idle --> preparing: usuario selecciona Copiar datos
  preparing --> previewReady: 200 con campos
  preparing --> error: 400/401/404/409/500 o red
  previewReady --> awaitingConfirmation: hay sobrescrituras
  previewReady --> applying: no hay sobrescrituras y usuario confirma
  awaitingConfirmation --> applying: confirma
  awaitingConfirmation --> idle: cancela
  applying --> applied: adaptador aplica el lote local
  applying --> error: fallo local validable
  applied --> idle: usuario continua editando/radicando
  error --> idle: cerrar, corregir o reintentar manualmente
```

| Paso | Accion de UI | Regla de integridad |
|---|---|---|
| 1. Iniciar | Capturar fila origen y snapshot del formulario destino; deshabilitar solo esa accion. | No limpiar ni modificar el formulario. |
| 2. Preparar | Enviar el snapshot como `camposDestinoActuales`. | Una respuesta solo es valida para el mismo origen y snapshot. |
| 3. Previsualizar | Construir filas de resultado y advertencias a partir de `data`. | Nunca aplicar valores al recibir `200`. |
| 4. Confirmar | Si `requiereConfirmacionSobrescritura=true`, exigir una confirmacion explicita. | El boton principal debe describir cuantos campos se reemplazaran. |
| 5. Aplicar | Convertir solo campos permitidos en un lote de estado local. | Si el formulario cambio desde el snapshot, cancelar y solicitar una nueva previsualizacion. |
| 6. Continuar | Cerrar el dialogo y mostrar resumen no sensible. | No marcar el radicado como guardado ni disparar submit. |
Mientras el dialogo esta abierto, se recomienda bloquear la edicion de los campos candidatos. Si el producto permite editar el formulario en paralelo, comparar el snapshot antes de aplicar; ante cualquier diferencia en los campos candidatos, descartar la previsualizacion y volver a prepararla. Esto evita aceptar un conflicto calculado sobre valores ya obsoletos.

## 5. Contrato HTTP y tipos TypeScript

**Endpoint:** `POST /api/radicacion/consulta-previa/copiar-datos`
**Headers:** `Authorization: Bearer <token>`, `Content-Type: application/json`, `Accept: application/json`

```ts
type TipoRadicado = 'entrante' | 'saliente';
type ModoCopia = 'remplaza' | 'agrega';
type ValorCopiable = string | number | boolean | null;

type AppResponse<T> = {
  success: boolean;
  message: string;
  data: T | null;
  errors: Array<{
    code?: string;
    userMessage?: string;
    message?: string;
    field?: string;
  }>;
  meta?: {
    status?: string;
    requestId?: string;
    responseVersion?: string;
  };
};

type CopiarDatosRequest = {
  radicadoOrigen: string;
  idPlantillaOrigen: number;
  idPlantillaDestino: number;
  tipoDestino: TipoRadicado;
  modo: ModoCopia;
  camposDestinoActuales?: Record<string, ValorCopiable> | null;
};

type ReferenciaCampoCopiable = {
  rol: 'remitente' | 'destinatario';
  tipo: 'tercero_externo' | 'remitente_interno';
  id: number;
  nombreCampoIdDestino:
    | 'Destinatario_Externo_id_Dest_Ext'
    | 'Remit_Dest_Interno_id_Remit_Dest_Int';
};

type CampoCopiable = {
  nombreCampoOrigen: string;
  nombreCampoDestino: string;
  nombreCanonico: string;
  etiqueta: string;
  valor: ValorCopiable;
  estrategia: 'copiar' | 'sugerir' | 'ignorar';
  sobrescribeValorExistente: boolean;
  referencia?: ReferenciaCampoCopiable;
};

type CampoNoMapeado = {
  nombreCampoOrigen: string;
  nombreCanonico?: string | null;
  etiqueta: string;
  motivo: string;
};

type CopiarDatosResponse = {
  radicadoOrigen: string;
  idPlantillaOrigen: number;
  idPlantillaDestino: number;
  tipoDestino: TipoRadicado;
  modo: ModoCopia;
  campos: CampoCopiable[];
  camposNoMapeados: CampoNoMapeado[];
  requiereConfirmacionSobrescritura: boolean;
  requestId: string;
};
```

El API garantiza que `campos` y `camposNoMapeados` son arrays; el cliente debe conservar esa tolerancia ante un contrato defectuoso (`Array.isArray`) y tratar un array faltante como respuesta no aplicable, nunca como una lista para copiar.

### Construccion del request

| Propiedad | Fuente correcta | Regla |
|---|---|---|
| `radicadoOrigen` | `row.values.radicado` | Es identificador de negocio; no usar etiqueta ni valor formateado. |
| `idPlantillaOrigen` | `row.values.idPlantilla` | Debe ser entero positivo. |
| `idPlantillaDestino` | Contexto del formulario activo | No se toma de la fila. |
| `tipoDestino` | Contexto del formulario activo | Solo `entrante` o `saliente`. El contrato no tiene `tipoOrigen`. |
| `modo` | Seleccion explicita de UX | Enviar exactamente `remplaza` o `agrega` (ortografia contractual). |
| `camposDestinoActuales` | Snapshot del adaptador | Llaves canónicas, no nombres físicos ni labels. |

El snapshot debe incluir `null` para un campo conocido sin valor y omitir valores `undefined`. No enviar `Date`, `File`, arrays, objetos de select ni estado completo del formulario: esos valores deben convertirse mediante el adaptador a `ValorCopiable` o excluirse de la comparación.

```ts
const request: CopiarDatosRequest = {
  radicadoOrigen: String(row.values.radicado),
  idPlantillaOrigen: Number(row.values.idPlantilla),
  idPlantillaDestino: formContext.idPlantilla,
  tipoDestino: formContext.tipo,
  modo,
  camposDestinoActuales: formCopyAdapter.getCanonicalSnapshot(),
};

const result = await copiarDatosApi.preparar(request, { signal });
if (!result.success || !result.data) throw toFunctionalError(result);
```

Usar `AbortController` o el mecanismo equivalente del cliente HTTP al cerrar el dialogo, cambiar de fila, desmontar la pantalla o iniciar otra preparacion. La respuesta debe ignorarse si no coincide con el identificador local de la solicitud activa.

## 6. Reglas de mapeo y aplicacion al borrador

### Identificadores y lista permitida

1. `nombreCanonico` es la llave estable para comparar, detectar conflictos y resolver el control destino.
2. `nombreCampoOrigen` es informativo; nunca se usa para escribir en el formulario destino.
3. `nombreCampoDestino` no sustituye al canónico. Solo puede ser un detalle de diagnóstico o una resolución interna respaldada por metadata del formulario.
4. Aplicar un campo solo si el adaptador reconoce el canónico y el valor es de un tipo soportado.
5. Ignorar de forma segura campos duplicados, desconocidos, vacíos o con un valor no representable; incluirlos en el resumen de no aplicados localmente.

### Referencias técnicas SCRUM-391

El adaptador debe verificar la tupla completa `(nombreCanonico, rol, tipo, nombreCampoIdDestino)` contra la tabla permitida antes de construir el patch. Para una referencia válida, el patch contiene exactamente dos escrituras: el valor visible en `nombreCampoDestino` y el ID en `referencia.nombreCampoIdDestino`. Ninguna de ellas puede ejecutarse de forma aislada.

Si el campo no trae `referencia`, se conserva el comportamiento SCRUM-353: se prepara y aplica únicamente el valor visible, siempre que el campo sea compatible. Si la respuesta trae una referencia inválida o el formulario no registra el control técnico destino, se omite el par completo, se conserva el borrador y se muestra un aviso técnico no sensible. El frontend nunca consulta, reconstruye, transforma ni adivina IDs de destinatario o remitente.

La API ya excluye los canónicos operativos `radicado`, `codigoBarras`, `fechaRadicacion`, `idRadicado`, `idPlantilla`, `tipo`, `idExpedienteActual`, `idEstadoRadicado`, `idTarea` y `acciones`. El adaptador debe mantener una denegación defensiva equivalente; una regresión del backend no puede sobrescribirlos desde el navegador.

### Conflictos

`sobrescribeValorExistente` aplica a una fila. `requiereConfirmacionSobrescritura` agrega el resultado a nivel de operación. Mostrar ambas capas:

| Situacion | UX requerida | Aplicacion |
|---|---|---|
| Sin conflictos | Resumen de campos a copiar; confirmar/cancelar antes de modificar el borrador. | Aplicar al confirmar. |
| Uno o más conflictos | Modal con etiqueta, valor actual y valor propuesto para los campos marcados. | No aplicar hasta la confirmacion explicita. |
| No mapeados | Aviso no bloqueante con `etiqueta` y `motivo`. | No inventar un control ni copiarlo. |
| Campo no soportado localmente | Aviso tecnico no sensible en UI/telemetria. | Omitirlo sin afectar los demas. |

Para evitar exponer datos personales, el resumen puede mostrar valores solo dentro del modal autenticado y no debe enviarlos a analytics, consola ni herramientas de error. Para booleanos y `null`, mostrar una etiqueta localizada (`Sí/No`, `Sin valor`) en lugar de serializarlos sin contexto.

### Semantica pendiente de confirmar

El contrato valida los literales `modo` y `estrategia`, pero la documentación de backend no define todavía una política campo a campo para `agrega`, `remplaza`, `sugerir` e `ignorar`. Por tanto, antes de liberar una UI que aplique valores se debe acordar y registrar con Producto/Backend lo siguiente:

- Si `agrega` solo llena campos vacíos, concatena valores o tiene otro comportamiento.
- Si `sugerir` se aplica al confirmar, queda desmarcado por defecto o requiere selección individual.
- Si `ignorar` nunca debe llegar en `campos` o solo se muestra como diagnóstico.

Hasta que exista esa decisión, el frontend debe preservar y visualizar `estrategia`, pero no inferir una regla nueva. La implementación mínima segura es filtrar `estrategia === 'ignorar'` de la aplicación y requerir confirmación humana para el resto; no debe presentarse como semántica definitiva de negocio.

## 7. Modelo de vista del dialogo

El modal o panel lateral debe ser accesible, controlado por estado y no depender del DOM de la grilla. Contenido mínimo:

| Zona | Contenido |
|---|---|
| Encabezado | “Copiar datos del radicado {radicadoOrigen}” y plantilla destino. |
| Resumen | Cantidad de campos preparados, conflictos y no mapeados. |
| Cambios | Tabla: `etiqueta`, valor actual, valor propuesto, estrategia y marca de sobrescritura. |
| Advertencias | Lista expandible de `camposNoMapeados` con `etiqueta` y `motivo`. |
| Acciones | `Cancelar` y `Aplicar al formulario`; este último está inactivo mientras se prepara o si falta confirmación. |
| Soporte | `requestId` disponible para copiar, sin mostrar detalles técnicos. |

Requisitos de interacción:

- Mover foco al título al abrir y restaurarlo al disparador al cerrar.
- El dialogo tiene nombre accesible y no puede cerrarse accidentalmente mientras aplica; permitir cancelar antes de aplicar y abortar la solicitud mientras está en `preparing`.
- El estado de carga y los errores se anuncian mediante una región `aria-live`.
- No usar el color como única señal de sobrescritura; incluir texto e icono con etiqueta accesible.
- Si la tabla tiene muchos campos, conservar encabezados y permitir navegar por teclado sin perder las acciones de confirmar/cancelar.

## 8. Errores, reintentos y trazabilidad

Mostrar `errors[0].userMessage`, si existe; en su ausencia usar `message` sanitizado. Los códigos funcionales permiten adaptar el mensaje y la recuperación sin interpretar excepciones.

| HTTP / codigo | Estado UI | Accion de usuario | Reintento |
|---|---|---|---|
| `400` / `CONSULTA_PREVIA_COPIAR_*_INVALIDO` | Validación | Corregir contexto/formulario y volver a iniciar. | Manual. |
| `400` / `...CLAIM_REQUIRED` o `401` | Sesión | Renovar o iniciar sesión; preservar el formulario sin aplicar nada. | Solo tras autenticar. |
| `404` / `...RADICADO_ORIGEN_NOT_FOUND` | Origen no disponible | Cerrar previsualización y refrescar la grilla. | No automático. |
| `409` / `...SIN_CAMPOS_COMPATIBLES` | Sin compatibilidad | Informar que la plantilla destino no tiene campos copiables. | No automático. |
| `500` / repository o unexpected | Error técnico sanitizado | Conservar borrador y mostrar `requestId`. | Manual, nunca en bucle. |
| Red, timeout o cancelación | Error transitorio / cancelado | Permitir reintento explícito; cancelación no debe mostrar alarma. | Manual. |

Extraer el identificador de trazabilidad como `data.requestId ?? meta?.requestId`. Guardar solo ese id, el código funcional, status, duración y contadores agregados. Nunca registrar token, body completo, radicado sin anonimizar, valores copiados ni `camposDestinoActuales`.

## 9. Seguridad y privacidad

- El Bearer token se obtiene del cliente de sesión existente; no persistirlo ni incluir claims en el request.
- Mantener la respuesta y el snapshot únicamente en memoria mientras el diálogo está activo; purgarlos al cancelar, aplicar, cambiar de pantalla o recibir error.
- Deshabilitar doble clic y solicitudes simultáneas para la misma operación.
- No serializar la previsualización en query strings, `localStorage`, `sessionStorage`, historial, logs, analytics, Redux persistido ni mensajes de error.
- Confiar en la validación de backend: ocultar una acción por UX no reemplaza autorización.
- No procesar HTML, scripts, SQL ni identificadores WebForms aunque aparezcan inesperadamente en una respuesta.

## 10. Pseudocodigo del caso de uso

```ts
async function prepararYAplicarCopia(row: ConsultaPreviaRow, modo: ModoCopia) {
  const operationId = crypto.randomUUID();
  const snapshot = formCopyAdapter.getCanonicalSnapshot();
  setState({ kind: 'preparing', operationId });

  const response = await copiarDatosApi.preparar({
    radicadoOrigen: requiredString(row.values.radicado),
    idPlantillaOrigen: requiredPositiveNumber(row.values.idPlantilla),
    idPlantillaDestino: formContext.idPlantilla,
    tipoDestino: formContext.tipo,
    modo,
    camposDestinoActuales: snapshot,
  });

  if (!isCurrentOperation(operationId)) return;
  if (!response.success || !response.data) {
    setState({ kind: 'error', error: toFunctionalError(response) });
    return;
  }

  setState({ kind: 'previewReady', operationId, snapshot, preview: response.data });
}

function confirmarAplicacion() {
  const state = getState();
  if (state.kind !== 'previewReady') return;
  if (!formCopyAdapter.matchesSnapshot(state.snapshot)) {
    setState({ kind: 'error', error: previewExpiredError });
    return;
  }

  const lote = formCopyAdapter.toPatch(state.preview.campos);
  formCopyAdapter.applyPatch(lote); // Solo estado local; no submit ni POST de radicacion.
  setState({ kind: 'applied', appliedCount: lote.length, requestId: state.preview.requestId });
}
```

`toPatch` debe devolver una estructura previamente validada y `applyPatch` debe actualizar el formulario en una única operación lógica, preservando las reglas de validación, dirty state y cálculos derivados del formulario existente. Para una referencia SCRUM-391, la validación y construcción del par visible/ID ocurre antes de añadir cualquiera de sus operaciones al lote. Si el framework no soporta lote, suspender renderizados intermedios o usar su API oficial de actualización agrupada.

## 11. Pruebas frontend requeridas

| Nivel | Escenario | Aserción principal |
|---|---|---|
| Unitario: request | Construye request desde fila, contexto y snapshot. | Solo envía llaves canónicas y valores serializables. |
| Unitario: adaptador | Campo reconocido, desconocido, operativo y duplicado. | Solo el reconocido y permitido entra al patch. |
| Unitario: referencia | `remitente` y `destinatario` con la tupla permitida. | El patch contiene valor visible e ID técnico correctos en una misma operación lógica. |
| Unitario: referencia inválida | ID cero, tupla no permitida o control técnico ausente. | No se aplica ninguna mitad del par y el borrador permanece intacto. |
| Unitario: conflicto | Backend marca uno o más campos. | No se invoca `applyPatch` hasta confirmar. |
| Unitario: snapshot | Usuario cambia un campo mientras ve el modal. | Se invalida preview y no se escriben valores obsoletos. |
| Unitario: errores | `400`, `401`, `404`, `409`, `500` y red. | Mensaje sanitizado, borrador intacto y política de reintento correcta. |
| Componente | Carga, resumen, no mapeados, dialogo accesible y foco. | Acciones y anuncios accesibles correctos. |
| Integración | `200` con campos y sin conflicto. | El patch se aplica localmente y no se llama a guardar. |
| Integración | `200` con `requiereConfirmacionSobrescritura=true`. | Se muestran valor actual/propuesto y confirmación obligatoria. |
| Contrato | Fixture de `05-Contratos-Api.md`, arrays vacíos, campos inesperados y `referencia` opcional. | No rompe, no infiere IDs y solo acepta la lista permitida. |
| E2E UI | Selección de fila → preview → aceptar → radicación normal posterior. | La copia modifica el borrador; la persistencia ocurre solo en el submit normal. |

Usar fixtures sin datos personales reales. El E2E live focal ejecutado el 31-08-2026 aprobó (1/1, 0 fallos) la respuesta `200`, ambos pares de referencia permitidos, 14 campos mapeados, 3 no mapeados, confirmación de sobrescritura y la ausencia de mutación del origen. También verificó `400` para modo y plantilla destino inválidos, `404` para origen inexistente y `401` sin token. No se fijan radicados, plantillas ni IDs de esa ejecución como dependencia de UI. El negativo JWT sin `defaulalias` queda pendiente de un fixture autenticado específico (`bloqueado_sin_jwt_fixture`).

## 12. Checklist de entrega frontend

- [ ] La acción recibe `radicado`, `idPlantilla` y `tipo` desde la fila real de AppTable.
- [ ] El destino se toma del contexto del formulario abierto, no de la fila origen.
- [ ] Se envía `camposDestinoActuales` por canónico y no se envía estado sensible no soportado.
- [ ] Existe protección contra respuestas obsoletas y doble ejecución.
- [ ] El modal muestra campos, conflictos, no mapeados y `requestId` sin exponer telemetría sensible.
- [ ] Ningún valor se aplica antes de la confirmación de usuario; los conflictos siempre requieren confirmación.
- [ ] El adaptador deniega campos operativos, desconocidos y no serializables.
- [ ] El adaptador valida la tupla permitida de `referencia` y aplica valor visible e ID técnico como un único par atómico.
- [ ] Una referencia ausente conserva la copia visible; una inválida, incompleta o no resoluble no escribe ningún ID.
- [ ] Aplicar la copia no ejecuta submit, navegación, recarga ni endpoint de persistencia.
- [ ] Se definió y aprobó la semántica de `modo` y `estrategia` antes de habilitarla para usuarios finales.
- [ ] Pruebas unitarias, de componente e integración cubren la matriz de la sección 11.

## 13. Compatibilidad

La integración es incremental y no cambia los contratos de estructura, query ni detalle. No consumir ni generar `CheckBox_val_remplaza`, `CheckBox_val_agrega`, `Button_Asignar_nuevo_radicado`, `Hidden_selecion_radicado`, `UpdatePanel`, `FindControl` o `__doPostBack`; el contrato moderno es JSON tipado envuelto en `AppResponses<T>`.

## 14. Cancelación y limitación conocida

El frontend debe cancelar o descartar la previsualización con `AbortController` al cerrar el diálogo, cambiar de fila o iniciar una operación nueva. En el backend, la lectura de tercero externo y del origen propaga `CancellationToken`; la consulta legacy de usuario interno aún no lo acepta. El servicio verifica la cancelación antes y después de esa llamada para evitar aplicar una respuesta obsoleta. Esta limitación no cambia el contrato ni autoriza al frontend a reintentar automáticamente; debe eliminarse cuando la API legacy acepte `CancellationToken`.
