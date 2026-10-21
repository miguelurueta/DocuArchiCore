# Prompt FE-01 — Preview y conectores declarativos

## Rol

Actúa como desarrollador frontend senior React/TypeScript. Implementa el primer corte de solo lectura de `Workflow / Terminar` dentro de `DocuArchiCore.react` como un **módulo reutilizable de dominio**, sin acoplarlo a un consumidor concreto. Inspecciona las convenciones de React Query, componentes compartidos y la utilidad de errores antes de modificar código.

## Dependencias

- Leer el [orden y contrato transversal](README.md). Este corte construye el núcleo;
  la activación en Radicación y sus pruebas completas corresponden a FE-RT-01.

- Backend Prompt 01 implementado: `GET /api/workflow/tareas/{idTarea}/transiciones`.
- Contrato HTTP público de `WorkflowTransitionPreviewDto` y sus conectores verificado
  en DTO, mapeo, serialización y OpenAPI. La existencia del modelo interno
  `ResolvedTransitionConnector` o de un DTO homónimo no demuestra que el GET lo publique.
- Sin ese contrato público, bloquear el consumo operativo; no crear listas fijas ni
  mocks que sustituyan el backend. Los fixtures de pruebas no acreditan disponibilidad.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Consulta una API existente sin modificar su contrato. Aplicar el
contrato transversal del README y la [norma ERR-01…ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md):
conservar Code, UserMessage, RequestId, significado de message y HTTP status; verificar
compatibilidad del parser y presentación sanitizada con respuestas serializadas reales.
Las pruebas de cliente no certifican propagación de causa, correlación ni Production
del backend; exigir su evidencia y registrar brechas sin ampliar este corte a APIs.

## Objetivo

Crear una capacidad reutilizable que, dado un `idTareaWf`, obtenga el preview autorizado y presente sus conectores dinámicos. El primer consumidor será **Radicación / Documentos**, en `RadicacionPostRegistroPage → CapDocument → RadicacionDocumentosPanel`, mediante el `idTareaWorkflow` que entrega el contexto documental. La capacidad debe poder usarse después desde otras bandejas o workbenches sin copiar servicios, tipos, hooks ni reglas de presentación.

El corte no ejecuta terminación, no crea formularios de datos funcionales y no llama endpoints legacy.

## Arquitectura reutilizable obligatoria

Ubicar la capacidad en un módulo de dominio, por ejemplo:

```text
src/modules/Workflow/Terminar/
  types/       contratos TypeScript y normalizadores
  services/    frontera HTTP de preview
  hooks/       query React Query y estado derivado
  adapters/    mapeo de conectores de dominio a filas/columnas AppTable
  components/  tabla AppTable y panel presentacional de transiciones
  index.ts     API pública mínima del módulo
```

Los nombres finales deben ajustarse al estilo real del repositorio, pero se debe preservar esta separación. El módulo exporta una API estable, por ejemplo:

```ts
type WorkflowTransitionPreviewProps = {
  idTareaWorkflow: number | null | undefined;
  enabled?: boolean; // activación explícita del consumidor, sin semántica de Radicación
  onConnectorSelect?: (selection: WorkflowPreviewSelection) => void;
  onPreviewInvalidated?: () => void;
};

type WorkflowPreviewSelection = {
  idTareaWorkflow: number;
  tokenVersion: number; // Int64 del contrato; validar entero seguro, no interpretar
  connector: WorkflowPreviewConnector; // modelo normalizado del DTO público
};
```

El componente reutilizable no conoce rutas de React Router, Radicación, `CapDocument`, `RadicacionDocumentosPanel`, gabinete, documentos, bandejas ni detalles de layout. El consumidor es dueño de navegación, encabezado, ubicación visual y de reaccionar al `onConnectorSelect`; el módulo es dueño del preview, sus estados y de una tabla de conectores declarativos construida con el `AppTable` compartido.

El nombre de prop puede ajustarse a las convenciones comprobadas, pero representa
exclusivamente una tarea Workflow. El núcleo recibe identidad y callbacks; consulta,
valida, muestra y comunica selección. No recibe `idEstadoRadicado`, política de
Radicación, contextos documentales ni handlers que ejecuten un POST automáticamente al
seleccionar. Tampoco importa hooks de mutación de terminación ni genera llaves idempotentes.
Puede reutilizar `clienteApi`, React Query, errores y primitivas de UI compartidos.

La política de Radicación gobierna sólo ese consumidor. Otra bandeja puede activar el
mismo preview con su tarea y condiciones de entrada, sin consultar Radicación. `enabled`
no concede permisos: el backend autoriza siempre. Al desactivar, cambiar identidad,
refrescar o invalidar el preview, limpiar selección/token y notificar al consumidor;
ignorar respuestas tardías y no emitir selecciones del preview anterior.

### Contrato público comprobado y límites

Inspeccionar `MiApp.DTOs/DTOs/Workflow/Terminar/WorkflowTransitionPreviewDtos.cs`,
`ConsultarTransicionesDisponiblesService.cs`, su mapeo y el controlador del GET. En el
checkout revisado, el preview publica `IdTarea`, `EstadoTarea`, `TokenVersion`,
`RutaEfectiva` y `Transiciones`; cada transición contiene `IdConector`,
`ConnectorSource`, `Nombre`, `Destino.NombreActividad`, `Permitida` y `Requisitos`
(`Codigo`, `Descripcion`, `Procedencia`). Verificar de nuevo antes de implementar.

Definir `WorkflowPreviewConnector` como normalización explícita de esos datos públicos,
sin inventar campos internos. Comprobar casing con la configuración real del host:
el preview no usa los mismos atributos JSON que el DTO del POST. Validar envoltura,
identidad, enteros seguros, token y estructura antes de permitir selección.

El GET inspeccionado no publica tipo Normal/Final, prioridad, `ConnectorRuleSet` ni
estados satisfecho/pendiente por requisito. No construirlos desde nombre, destino o
constantes. `Permitida` autoriza selección en el preview, no demuestra que las reglas
del comando estén satisfechas. Mostrar sólo requisitos informativos disponibles.
La clasificación Normal/Final la resuelve el backend al ejecutar: FE-03 confirma la
transición sin anticiparla y FE-04 presenta el resultado Final. Su ausencia en preview
no bloquea ese recorrido ni exige ampliar el GET. La evaluación detallada de requisitos
de FE-02 sigue siendo una brecha separada; no inventarla. No modificar backend aquí.

### Contrato obligatorio de `AppTable`

`AppTreeTable` es un wrapper para datos jerárquicos documentales y no aplica a los conectores planos de Workflow. La lista debe importar y usar `src/app/Components/UI/AppTable/AppTable` directamente, con su contrato real `rows`, `columns`, `getRowId`, selección y callbacks.

El adaptador define una fila tipada, por ejemplo `type WorkflowTransitionTableRow = AppTableRow & { id: string; nombre: string; origen: string; destino: string }`, con `id: String(idConector)` como identificador interno estable y sólo campos seguros disponibles en el contrato público. Debe retornar `rows`, `columns: ColDef<WorkflowTransitionTableRow>[]` y un lookup inmutable `rowId -> WorkflowPreviewConnector`. No usar actividad, ruta, alias o permisos como ID de fila ni exponer datos internos en columnas. No agregar una columna Normal/Final mientras el API no publique esa clasificación.

La tabla debe recibir como mínimo:

```tsx
<AppTable
  rows={rows}
  columns={columns}
  loading={isLoading}
  getRowId={(row) => row.id}
  rowSelection="single"
  suppressRowClickSelection={false}
  rowClickAffordance
  rowClickTooltip="Seleccionar transición"
  onCellClicked={({ row }) => selectConnector(row)}
/>
```

`selectConnector` resuelve el conector desde el lookup, valida `permitida === true` y emite `onConnectorSelect` con conector, tarea y token del mismo preview vigente. Es el único disparador semántico de selección: `AppTable` entrega clic de celda, modo cards y la tecla `Enter` a `onCellClicked` cuando `rowClickAffordance` está activo. No registrar además `onRowClicked` para la misma selección, pues un clic de grid puede disparar ambos callbacks.

No usar `AppTableQueryWrapper`, `onActionTriggered`, `AppTableActionCellRenderer` ni los adaptadores `mapAppGrid*`: pertenecen a Dynamic UI y no al DTO público de preview. Tampoco agregar una columna de acción para terminar; FE-01 sólo selecciona el conector.

## Alcance

1. Crear tipos wire, parser runtime y modelos normalizados únicamente para el DTO público de preview, conectores, requisitos informativos y envoltura `AppResponses` existente. Conservar `tokenVersion` sin interpretarlo; invalidarlo con la selección al cambiar/refrescar preview. No modelar como recibidos tipos, reglas o evaluaciones ausentes del GET.
2. Crear un servicio de dominio, por ejemplo `workflowTerminarPreview.service.ts`, que use exclusivamente `clienteApi` para invocar el endpoint de preview.
3. Crear un hook React Query, por ejemplo `useWorkflowTransitionPreview`, con query key de dominio estable por tarea; habilitarlo sólo con activación del consumidor e ID entero seguro positivo. Reutilizar el aislamiento/limpieza de caché de sesión existente, sin introducir identidades de Radicación.
4. Crear un adaptador puro desde `WorkflowPreviewConnector[]` hacia filas, columnas y lookup. Presentar nombre, origen Ruta/Flujo, destino seguro y requisitos informativos; no inferir tipo o prioridad. Entregar `String(idConector)` a `getRowId`, sin depender del fallback de serialización.
5. Crear un componente reutilizable que use el `AppTable` compartido para la lista de conectores. Debe recibir el ID y callbacks, configurar `rowSelection="single"`, `suppressRowClickSelection={false}`, `rowClickAffordance`, tooltip y un único `onCellClicked` que soporte clic, cards y `Enter` sin duplicar selección. La acción sólo emite conectores permitidos.
6. Mantener la tabla como renderer visual final; no crear una tabla HTML, MUI DataGrid, AG Grid directo ni una implementación paralela. No usar la infraestructura Dynamic UI ni `AppTableQueryWrapper`: el preview es una lista finita sin contrato de paginación/consulta Dynamic UI.
7. Preparar la API pública para componer el selector en `CapDocument` o su región documental. No activarlo todavía desde Radicación: FE-RT-01 debe consultar primero política, validar `WorkflowConnectorSelection` y la identidad, y montar/activar la query sólo al abrir esa acción. Una tarea positiva por sí sola no dispara preview. Conservar la ruta y las guardias documentales para su función, sin extenderlas al cierre independiente de Radicación.
8. Reemplazar propuestas de botones fijos de transición Workflow por selección desde `AppTable`, usando los conectores del API. Esta regla no elimina `Terminar radicado` de FE-RT-13 ni exige un conector para destino gestionado; ambos se componen según política fuera de este selector.
9. Tratar lista vacía como estado funcional: el panel presenta fuera de `AppTable` el mensaje de dominio “No hay transiciones disponibles”, sin inferir una finalización. No depender sólo del overlay genérico “Sin registros” del componente compartido.
10. Presentar carga, error y recarga accesibles. Pasar `loading` a `AppTable` para su skeleton/velo nativo; el error y el botón de recarga viven en el panel de Workflow, ya que `AppTable` no recibe props de error/reintento. Para errores reutilizar `getUserVisibleAppResponseMessage`, `getAppResponseErrorCode` y `getAppResponseRequestId`.

## Restricciones críticas

- El ID de URL sólo identifica la tarea candidata. React no usa `idRutaWf`, datos de fila, nombre de actividad, destinatario ni valores locales para construir conectores.
- No exponer ni persistir alias, usuario, claims, SQL, rutas internas, flags ni datos de infraestructura.
- `permitida=false`, conectores ausentes, identidad contradictoria o contrato inválido
  no permiten selección. La ausencia de tipo no se rellena; seleccionar sigue sin
  ejecutar el comando, cuya confirmación y validación pertenecen a FE-03.
- No presentar etiquetas Normal/Final/Automatico/Reasignacion como datos del GET actual.
  Una ampliación futura exige contrato público verificado y revisión independiente.
- No modificar `Clienteaxios.ts`, no crear un cliente HTTP paralelo y no llamar Axios desde un componente.
- No sustituir `RadicacionDocumentosPanel`, `AppTreeTable`, el workbench documental ni el shell/rutas de Radicación. `AppTable` sólo es el renderer de la lista de transiciones.
- No copiar al nuevo módulo las opciones `tableLayoutMode`, `tableDomLayout`, árbol, expansión, visor, contador o selección múltiple propias de `AppTreeTable`/Documentos. Son contratos separados del workbench documental.
- No importar tipos, contextos, hooks, servicios, rutas ni componentes de `radicacion` o `documentalWorkbench` dentro de `src/modules/Workflow/Terminar/`.
- No asumir que toda tarea tiene radicado, respuesta, gabinete, anexos o editor. Esos datos pertenecen a cada consumidor y a los prompts posteriores.
- No usar `AppTable` para inferir permisos, filtrar conectores por cuenta propia ni disparar una mutación. La tabla sólo representa el preview autorizado y emite la selección al consumidor.
- No usar simultáneamente `onRowClicked` y `onCellClicked` para la misma selección; la interacción primaria queda centralizada en `onCellClicked` por el comportamiento accesible de `AppTable`.

## Estados esperados

```text
desactivado/ID inválido -> no consultar; limpiar selección y notificar al consumidor
preview cargando  -> skeleton/estado de carga de la región de transiciones
preview autorizado-> AppTable de conectores permitidos
sin conectores    -> estado vacío funcional
403/404/500       -> UserMessage seguro + Code/requestId de soporte
```

## Pruebas requeridas

- Servicio: path, ID válido y mapeo de envoltura `AppResponses`.
- Hook: no consulta con ID inválido, carga, lista vacía, refetch y error sanitizado.
- Adaptador: mapea conectores a filas/columnas de `AppTable` sin perder el `idConector` opaco; cada fila tiene `id: String(idConector)`, se resuelve mediante lookup inmutable y no expone datos no contractuales.
- Componente reutilizable: renderiza conectores con `AppTable`, no botones hardcodeados, tabla paralela, `AppTreeTable`, `AppTableQueryWrapper` ni adaptadores Dynamic UI; no habilita conector no permitido, no crea mutaciones HTTP ni depende de correspondencia.
- Interacción: clic de celda, modo cards y `Enter` seleccionan sólo el conector permitido a través del único callback `onCellClicked` y emiten `onConnectorSelect` con el objeto contractual correcto. La selección visual se mantiene única.
- Estados: `loading` llega a `AppTable`; vacío funcional, error sanitizado y recarga se renderizan en el panel de Workflow y no dependen de los overlays genéricos de la tabla.
- Contrato de composición: montar el mismo núcleo desde dos consumidores de prueba
  independientes, uno sin providers/rutas de Radicación; ambos reciben selección con
  tarea/token correctos y ninguno ejecuta un POST por seleccionar.
- Desactivar, cambiar tarea o invalidar preview limpia selección/token y descarta
  respuestas tardías; no comunica selección anterior al consumidor nuevo.
- Parser: rechaza DTO malformado, IDs/tokens inseguros y tarea distinta; acepta el
  contrato público real sin exigir tipo, prioridad o reglas no publicadas. Verificar
  que requisitos informativos no se marcan como satisfechos por `permitida=true`.
- Integración y regresión de ruta, a ejecutar con FE-RT-01: sólo política válida y
  acción de selección abierta activan preview; se conserva identidad, ruta y Documentos.
  Antes de ese corte registrar estas pruebas de consumidor como pendientes.

## Criterios de aceptación

- El preview visible coincide con la respuesta autorizada más reciente del API.
- No se realizan escrituras ni se ejecuta el motor legacy.
- No hay lista de conectores, ruta o destino codificados en React.
- La lista de transiciones usa el `AppTable` compartido mediante adaptadores del módulo reutilizable.
- Radicación/Documentos es un consumidor del módulo; no puede ser una dependencia del módulo reutilizable.
- El núcleo se usa desde otro consumidor sin Radicación y emite selección, nunca un
  comando. Consume el DTO público validado y documenta las brechas de los cortes posteriores.
- Errores muestran mensaje funcional y correlación segura, nunca el payload técnico crudo.
- Las pruebas focales y el build quedan reportados.
