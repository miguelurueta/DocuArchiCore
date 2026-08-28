# Documento Tecnico Frontend - SCRUM-352

## 1. Proposito y limite del caso de uso

Implementar en React la vista vertical de detalle de un radicado seleccionado en la grilla de Consulta Previa (SCRUM-351). La vista permite inspeccionar los campos visibles de la plantilla y conocer qué acciones pueden ofrecerse al usuario.

Este endpoint es estrictamente de lectura. No descarga documentos, no ejecuta copiar datos, no anexa expedientes, no relaciona radicados y no modifica el formulario ni el radicado. Las acciones posteriores se ejecutan solamente mediante sus propios casos de uso y endpoints.

Este documento complementa el contrato normativo de [05-Contratos-Api.md](05-Contratos-Api.md). Si existe una diferencia, prevalece el contrato API y debe notificarse antes de implementar una interpretación nueva.

### Incluye

- Abrir el panel o diálogo de detalle desde la acción AppTable `detalle_radicado`.
- Construir la solicitud con los identificadores operativos de la fila seleccionada.
- Mostrar los campos visibles en el orden definido por la plantilla.
- Formatear valores de forma segura a partir de `tipoDato`.
- Exponer las capacidades informativas de `accionesDisponibles` sin ejecutar acciones desde este flujo.
- Manejar carga, errores, cancelación, accesibilidad y trazabilidad.

### No incluye

- Crear campos que no estén en `data.campos`.
- Mostrar documentos, binarios, controles WebForms, HTML o scripts recibidos del backend.
- Persistir, actualizar o radicar información.
- Interpretar `accionesDisponibles` como una autorización final o una orden de ejecutar una acción.

## 2. Dependencias y punto de entrada

| Dependencia | Fuente | Uso |
|---|---|---|
| Fila seleccionada | `DynamicUiTableDto` de SCRUM-351 | Provee `radicado`, `idPlantilla` y `tipo` para la consulta. |
| AppTable | `menuActions` / evento de fila | Dispara `detalle_radicado`; no se depende de referencias DOM. |
| Cliente HTTP común | Infraestructura de sesión | Añade Bearer JWT, cancelación y normalización de errores. |
| Panel o diálogo de detalle | UI de Radicación | Renderiza el modelo de vista y restaura el foco al cerrar. |
| Casos de uso posteriores | SCRUM-353 y SCRUM-354 | Consumen el contexto seleccionado únicamente si su capacidad está habilitada. |

La acción se habilita únicamente cuando la fila contiene un `radicado` no vacío, un `idPlantilla` entero positivo y `tipo` igual a `entrante` o `saliente`. `idRadicado` puede conservarse para otros flujos, pero **no** se envía a este endpoint.

## 3. Contrato HTTP y tipos TypeScript

**Método:** `GET`

**Ruta:** `/api/radicacion/consulta-previa/{radicado}/detalle?idPlantilla={idPlantilla}&tipo={tipo}`
**Headers:** `Authorization: Bearer <token>`, `Accept: application/json`

`idPlantilla` y `tipo` son parámetros obligatorios de query. Omitirlos o enviar valores fuera de contrato genera `400`.

```ts
type TipoRadicado = 'entrante' | 'saliente';
type TipoDatoDetalle = 'text' | 'date' | 'number' | 'boolean';
type ValorDetalle = string | number | boolean | null;

type ApiError = {
  code?: string;
  userMessage?: string;
  message?: string;
  field?: string;
};

type AppResponse<T> = {
  success: boolean;
  message: string;
  data: T | null;
  errors: ApiError[];
  meta?: {
    status?: string;
    requestId?: string;
    responseVersion?: string;
  };
};

type ConsultaPreviaRadicadoDetalleCampoDto = {
  nombreCampo: string;
  nombreCanonico: string;
  etiqueta: string;
  valor: ValorDetalle;
  tipoDato: TipoDatoDetalle;
  orden: number;
  destacado: boolean;
  visible: boolean;
};

type ConsultaPreviaRadicadoAccionesDto = {
  puedeVerDocumentos: boolean;
  puedeCopiarDatos: boolean;
  puedeAnexarExpediente: boolean;
  puedeRelacionar: boolean;
};

type ConsultaPreviaRadicadoDetalleDto = {
  radicado: string;
  idRadicado?: number | null;
  idPlantilla: number;
  tipo: TipoRadicado;
  nombrePlantilla: string;
  campos: ConsultaPreviaRadicadoDetalleCampoDto[];
  accionesDisponibles: ConsultaPreviaRadicadoAccionesDto;
  requestId: string;
};
```

El contrato garantiza que `campos` es un array de campos visibles; aun así, el cliente debe validar `Array.isArray` y filtrar defensivamente `visible !== true`. Si la respuesta no contiene un array válido, se trata como error de contrato y no como una lista vacía exitosa.

## 4. Construcción segura de la solicitud

Tomar los valores de `row.values`, no de una celda formateada, etiqueta de la tabla ni estado WebForms. La URL debe codificar el radicado y construir query params con la API del navegador.

```ts
function buildDetalleUrl(row: ConsultaPreviaRow): string {
  const radicado = requiredString(row.values.radicado);
  const idPlantilla = requiredPositiveInteger(row.values.idPlantilla);
  const tipo = requiredTipoRadicado(row.values.tipo);
  const query = new URLSearchParams({ idPlantilla: String(idPlantilla), tipo });

  return `/api/radicacion/consulta-previa/${encodeURIComponent(radicado)}/detalle?${query}`;
}

async function consultarDetalle(row: ConsultaPreviaRow, signal: AbortSignal) {
  const response = await httpClient.get<AppResponse<ConsultaPreviaRadicadoDetalleDto>>(
    buildDetalleUrl(row),
    { signal },
  );

  if (!response.data.success || !response.data.data) {
    throw toFunctionalError(response.data);
  }

  return response.data.data;
}
```

Usar `AbortController` o el mecanismo equivalente cuando el panel se cierre, la fila cambie, la pantalla se desmonte o el usuario inicie otra consulta. Asociar cada solicitud a un `operationId`; una respuesta que no corresponde a la fila y operación actuales se ignora. No mostrar la respuesta anterior mientras se carga el detalle de una nueva fila.

## 5. Arquitectura de frontend propuesta

| Pieza | Responsabilidad | No debe hacer |
|---|---|---|
| `ConsultaPreviaTable` | Emite la fila al seleccionar `detalle_radicado`. | Construir URL, almacenar respuesta ni renderizar el detalle. |
| `ConsultaPreviaDetalleApi` | Ejecuta el GET y normaliza `AppResponse<T>`. | Conocer componentes, routing o acciones de negocio. |
| `useConsultaPreviaDetalle` | Coordina operación activa, cancelación, estados y modelo de vista. | Mutar radicados o solicitar documentos. |
| `ConsultaPreviaDetallePanel` | Presenta encabezado, campos, capacidades y mensajes. | Llamar otros endpoints directamente. |
| `DetalleValueFormatter` | Formatea `valor` según `tipoDato` y locale. | Cambiar el valor ni inferir nuevos tipos de datos. |

El panel recibe un modelo de vista inmutable. El estado remoto no debe persistirse en `localStorage`, URL, caché compartida no protegida, analytics ni Redux persistido, pues los campos pueden contener datos personales.

## 6. Reglas deterministas de renderizado

### Orden y destacados

1. Filtrar de forma defensiva solo `visible === true`.
2. Ordenar por `orden` ascendente.
3. Ante empate, conservar el orden recibido para evitar saltos visuales.
4. `destacado` **no altera el orden**: aplica únicamente una variante visual, icono o estilo accesible dentro de la posición que corresponde a `orden`.
5. No crear filas vacías para campos frecuentes ni operativos que no lleguen en la respuesta.

Esta regla evita la contradicción de mostrar primero los destacados y, a la vez, respetar el orden de plantilla.

### Llaves, etiquetas y formato de valor

| Propiedad | Uso UI | Restricción |
|---|---|---|
| `nombreCanonico` | Llave estable de React y telemetría agregada. | No es etiqueta ni nombre de control del DOM. |
| `nombreCampo` | Diagnóstico técnico controlado. | No usarlo para crear controles o consultas. |
| `etiqueta` | Texto visible del campo. | Renderizar como texto, nunca como HTML. |
| `valor` | Dato del detalle. | Mostrarlo solo dentro del panel autenticado; no loguearlo. |
| `tipoDato` | Selecciona el formateador. | No crea un control editable ni ejecuta conversiones destructivas. |
| `orden` | Posición visual. | Orden ascendente estable. |
| `destacado` | Tratamiento visual accesible. | No cambia orden ni permisos. |
| `visible` | Defensa de renderizado. | Todo valor distinto de `true` se omite. |

Reglas de formato:

- `text`: mostrar texto tal como llega, con reemplazo visible para `null` (`Sin valor`).
- `number`: usar `Intl.NumberFormat`; no convertir cadenas a número si el backend las declaró como `text`.
- `date`: usar un formateador de fecha acordado por producto. Si el valor no es una fecha válida, mostrarlo como texto y registrar solo un evento técnico agregado.
- `boolean`: mostrar etiqueta localizada (`Sí`/`No`), no `true`/`false` crudos.
- Todo contenido se renderiza escapado por React; no usar `dangerouslySetInnerHTML`.

## 7. Modelo de vista y estados UI

El panel lateral es la presentación recomendada para mantener la grilla disponible; un diálogo modal es válido si se respetan los mismos estados y requisitos de foco.

| Estado | Condición | Comportamiento |
|---|---|---|
| `idle` | No hay fila seleccionada. | Panel cerrado; no conserva respuesta anterior. |
| `loading` | GET en curso. | Mostrar esqueleto y deshabilitar la acción solo para la fila/operación actual. |
| `success` | `200`, `success=true` y `data` válida con campos. | Mostrar encabezado, campos ordenados y capacidades. |
| `empty` | Respuesta válida con `campos=[]`. | Mostrar “No hay campos visibles para esta plantilla”; no es un error. |
| `validation-error` | `400` con código funcional. | Mostrar `userMessage` y conservar grilla. |
| `unauthorized` | `401` o claim requerido. | Renovar/iniciar sesión sin revelar datos del panel. |
| `not-found` | `404`. | Informar que el radicado ya no está disponible y ofrecer refrescar la grilla. |
| `technical-error` | `500`, red o timeout. | No exponer detalle técnico; mostrar `requestId` si existe y reintento manual. |
| `cancelled` | Usuario cierra o cambia de fila. | No mostrar error ni reutilizar datos cancelados. |

Contenido mínimo del panel:

| Zona | Contenido |
|---|---|
| Encabezado | Radicado, `nombrePlantilla`, tipo y acción cerrar. |
| Resumen | Número de campos visibles; cantidad de destacados si aporta valor de UX. |
| Detalle | Lista o tabla de `etiqueta` y valor formateado, en orden de plantilla. |
| Capacidades | Acciones que el flujo posterior puede ofrecer, según `accionesDisponibles`. |
| Soporte | `requestId` disponible para copiar, sin mostrar errores internos. |

## 8. Capacidades y acciones posteriores

`accionesDisponibles` informa capacidades del radicado; no sustituye la autorización de cada endpoint ni inicia una solicitud automáticamente.

| Flag | Comportamiento de UI | Límite |
|---|---|---|
| `puedeVerDocumentos` | Puede mostrar el disparador de documentos si existe el flujo documental habilitado. | Este detalle no entrega documentos ni URLs de descarga. |
| `puedeCopiarDatos` | Puede ofrecer la navegación al caso de uso SCRUM-353. | La copia requiere su propio preview y confirmación. |
| `puedeAnexarExpediente` | Puede ofrecer el flujo SCRUM-354. | No anexar desde este GET. |
| `puedeRelacionar` | Puede ofrecer el flujo SCRUM-354. | No relacionar desde este GET. |

Cuando una bandera es `false`, ocultar o deshabilitar la acción conforme al sistema de diseño e incluir una explicación accesible si se muestra deshabilitada. Cada acción posterior debe volver a validar contexto, sesión y permisos en backend; la bandera no se puede guardar ni reutilizar para otro radicado.

## 9. Errores, trazabilidad y reintentos

Tomar el mensaje funcional de `errors[0].userMessage`; si no existe, usar `message` sanitizado. Extraer trazabilidad de `data.requestId ?? meta?.requestId`.

| HTTP / código | Estado UI | Recuperación |
|---|---|---|
| `400` / `CONSULTA_PREVIA_DETALLE_RADICADO_INVALIDO` | Validación de contexto. | Cerrar panel, revisar la fila y refrescar consulta si es necesario. |
| `400` / `...ID_PLANTILLA_INVALIDO` o `...TIPO_INVALIDO` | Contexto de fila inválido. | No reintentar automáticamente; revisar integración de SCRUM-351. |
| `400` / `...CLAIM_REQUIRED` o `401` | Sesión inválida. | Renovar/iniciar sesión y permitir reintento explícito. |
| `404` / `...NOT_FOUND` | Radicado no disponible. | Cerrar panel y ofrecer refrescar la grilla. |
| `500` / `...REPOSITORY_ERROR` o `...UNEXPECTED` | Error técnico sanitizado. | Mantener la grilla, mostrar `requestId` y permitir reintento manual. |
| Red, timeout o cancelación | Transitorio/cancelado. | Solo reintento manual; una cancelación no muestra alerta. |

Registrar exclusivamente telemetría agregada: código funcional, HTTP status, duración, `requestId`, resultado de la operación y contadores de campos/destacados. No registrar Bearer token, payload completo, radicado sin anonimizar, valores, nombres personales, SQL, rutas físicas ni stack traces.

## 10. Seguridad, privacidad y accesibilidad

- El token se obtiene del cliente de sesión existente y nunca se persiste ni se envía como campo del request.
- El detalle vive solo en memoria mientras el panel está abierto; purgarlo al cerrar, navegar, cambiar de fila o recibir error.
- No serializar valores en URL, historial, query string, `localStorage`, `sessionStorage`, logs de consola, analytics o reportes de errores.
- No procesar HTML, scripts, SQL, rutas físicas ni identificadores WebForms aunque aparezcan inesperadamente en la respuesta.
- Mover foco al título al abrir y restaurarlo al disparador al cerrar. En un diálogo modal, mantener el foco contenido.
- Anunciar carga, error y contenido vacío mediante una región `aria-live`; las filas destacadas deben incluir texto o etiqueta accesible, no solo color.
- Permitir navegación por teclado en toda la lista y asegurar que etiquetas/valores tengan semántica de lista de descripción o tabla accesible.

## 11. Pseudocódigo del caso de uso

```ts
async function abrirDetalle(row: ConsultaPreviaRow) {
  const operationId = crypto.randomUUID();
  abortActiveRequest();
  setState({ kind: 'loading', operationId, row });

  try {
    const detalle = await consultarDetalle(row, activeAbortController.signal);
    if (!isCurrentOperation(operationId)) return;

    const campos = Array.isArray(detalle.campos)
      ? detalle.campos
          .map((campo, index) => ({ campo, index }))
          .filter(({ campo }) => campo.visible === true)
          .sort((a, b) => a.campo.orden - b.campo.orden || a.index - b.index)
          .map(({ campo }) => campo)
      : null;

    if (!campos) {
      setState({ kind: 'technical-error', error: contractError });
      return;
    }

    setState({ kind: campos.length ? 'success' : 'empty', detalle: { ...detalle, campos } });
  } catch (error) {
    if (isAbortError(error) || !isCurrentOperation(operationId)) return;
    setState(toDetalleErrorState(error));
  }
}
```

No llamar SCRUM-353/SCRUM-354 desde `abrirDetalle`. Los controles de capacidades solo emiten un evento de navegación o delegan al caso de uso correspondiente.

## 12. Pruebas frontend requeridas

| Nivel | Escenario | Aserción |
|---|---|---|
| Unitario: URL | Radicado con caracteres reservados, plantilla y tipo válidos. | Ruta codificada y query obligatoria correcta. |
| Unitario: validación | Fila sin radicado, plantilla no positiva o tipo inválido. | No se hace GET y se presenta error funcional. |
| Unitario: orden | Destacados mezclados y campos con mismo `orden`. | Orden ascendente estable; destacado no reordena. |
| Unitario: formato | `text`, `number`, `date`, `boolean` y `null`. | Valor localizado y sin conversión destructiva. |
| Unitario: defensa | Campo `visible=false`, array faltante o campo inesperado. | No se renderiza el oculto; contrato defectuoso no se aplica como éxito. |
| Componente | Carga, vacío, error, foco, teclado y anuncios accesibles. | Panel accesible y sin contenido previo obsoleto. |
| Integración | `200` con acciones disponibles. | Renderiza campos y las flags no disparan solicitudes. |
| Integración | Cierre, cambio de fila y doble apertura. | La solicitud se aborta/ignora y no se muestra una respuesta ajena. |
| Contrato | Fixtures de `05-Contratos-Api.md` y errores catalogados. | Se consumen `errors[].userMessage` y `requestId`. |
| E2E UI | Fila real → detalle → cierre/refresco. | No hay mutación ni acceso a documentos desde el endpoint. |

Usar fixtures sin datos personales. La evidencia E2E backend actual verificó una respuesta real con plantilla `67`, tipo `entrante`, 17 campos, 6 destacados y ausencia de un campo oculto; esos datos sirven como referencia de contrato, no como dependencia fija de la interfaz.

## 13. Checklist de entrega frontend

- [ ] La URL contiene `radicado` codificado, `idPlantilla` y `tipo` de la fila real.
- [ ] El cliente usa el wrapper `AppResponse<ConsultaPreviaRadicadoDetalleDto>` y los tipos completos.
- [ ] Las respuestas obsoletas se abortan o ignoran al cambiar de fila/cerrar panel.
- [ ] Los campos se filtran por `visible`, se ordenan por `orden` y `destacado` no cambia ese orden.
- [ ] Los valores se formatean por `tipoDato` y siempre se renderizan como texto seguro.
- [ ] Las flags de capacidad no ejecutan acciones ni reemplazan autorización backend.
- [ ] Los errores usan mensaje sanitizado y `requestId`; nunca exponen payload ni datos técnicos.
- [ ] El detalle no se persiste en navegador, telemetría ni logs.
- [ ] Se cubre la matriz de pruebas de la sección 12.
- [ ] No se consume ni genera `GridView`, `UpdatePanel`, `Hidden`, `FindControl`, `__doPostBack`, HTML WebForms ni SQL.

## 14. Compatibilidad

La integración es incremental: añade la vista de detalle sin modificar los contratos de estructura (SCRUM-350) ni query/AppTable (SCRUM-351). El JSON moderno se transporta en `AppResponses<T>` y conserva la ausencia intencional de documentos y de artefactos WebForms legacy.
