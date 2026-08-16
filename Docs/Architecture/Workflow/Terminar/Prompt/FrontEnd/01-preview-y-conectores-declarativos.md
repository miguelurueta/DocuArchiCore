# Prompt FE-01 — Preview y conectores declarativos

## Rol

Actúa como desarrollador frontend senior React/TypeScript. Implementa el primer corte de solo lectura de `Workflow / Terminar` dentro de `DocuArchiCore.react` como un **módulo reutilizable de dominio**, sin acoplarlo a un consumidor concreto. Inspecciona las convenciones de React Query, componentes compartidos y la utilidad de errores antes de modificar código.

## Dependencias

- Backend Prompt 01 implementado: `GET /api/workflow/tareas/{idTarea}/transiciones`.
- Backend Prompt 02 implementado o contrato final de `ResolvedTransitionConnector` disponible.
- Sin estos contratos, no crear mocks ni una lista fija de transiciones.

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
  idTareaWf: number | undefined;
  onConnectorSelect?: (connector: ResolvedTransitionConnector) => void;
};
```

El componente reutilizable no conoce rutas de React Router, Radicación, `CapDocument`, `RadicacionDocumentosPanel`, gabinete, documentos, bandejas ni detalles de layout. El consumidor es dueño de navegación, encabezado, ubicación visual y de reaccionar al `onConnectorSelect`; el módulo es dueño del preview, sus estados y de una tabla de conectores declarativos construida con el `AppTable` compartido.

### Contrato obligatorio de `AppTable`

`AppTreeTable` es un wrapper para datos jerárquicos documentales y no aplica a los conectores planos de Workflow. La lista debe importar y usar `src/app/Components/UI/AppTable/AppTable` directamente, con su contrato real `rows`, `columns`, `getRowId`, selección y callbacks.

El adaptador define una fila tipada, por ejemplo `type WorkflowTransitionTableRow = AppTableRow & { id: string; nombre: string; tipo: TransitionKind }`, con `id: String(idConector)` como identificador interno estable y sólo los campos seguros que las columnas van a renderizar. Debe retornar `rows`, `columns: ColDef<WorkflowTransitionTableRow>[]` y un lookup inmutable `rowId -> ResolvedTransitionConnector` para recuperar el objeto contractual al seleccionar. No usar `idActividadDestino`, ruta, alias, permisos ni datos internos como ID de fila, ni exponerlos en columnas.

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

`selectConnector` resuelve el conector desde el lookup, valida `permitida === true` y emite `onConnectorSelect`. Es el único disparador semántico de selección: `AppTable` entrega clic de celda, modo cards y la tecla `Enter` a `onCellClicked` cuando `rowClickAffordance` está activo. No registrar además `onRowClicked` para la misma selección, pues un clic de grid puede disparar ambos callbacks.

No usar `AppTableQueryWrapper`, `onActionTriggered`, `AppTableActionCellRenderer` ni los adaptadores `mapAppGrid*`: pertenecen al contrato Dynamic UI y no al contrato de preview `ResolvedTransitionConnector`. Tampoco agregar una columna de acción simulada para terminar; FE-01 sólo selecciona el conector.

## Alcance

1. Crear contratos TypeScript en el módulo reutilizable para `WorkflowTransitionPreview`, `ResolvedTransitionConnector`, `TransitionKind`, `ConnectorRuleSet`, violaciones seguras y la envoltura `AppResponses` existente. `WorkflowTransitionPreview` incluye el `tokenVersion` opaco retornado por BE-01; el módulo lo conserva sin interpretarlo para el comando posterior y lo invalida al cambiar/refrescar preview.
2. Crear un servicio de dominio, por ejemplo `workflowTerminarPreview.service.ts`, que use exclusivamente `clienteApi` para invocar el endpoint de preview.
3. Crear un hook React Query, por ejemplo `useWorkflowTransitionPreview`, con una query key estable que incluya sólo el `idTareaWf`; habilitarlo únicamente para IDs positivos.
4. Crear un adaptador puro que convierta `ResolvedTransitionConnector[]` en `WorkflowTransitionTableRow[]`, `ColDef<WorkflowTransitionTableRow>[]` y el lookup inmutable de conector por ID de fila. Las columnas presentan únicamente datos seguros del contrato: nombre, tipo, destino seguro, prioridad cuando exista y resumen de requisitos. `id` contiene `String(idConector)` y se entrega a `getRowId`; no depender del fallback de serialización de `AppTable`.
5. Crear un componente reutilizable que use el `AppTable` compartido para la lista de conectores. Debe recibir el ID y callbacks, configurar `rowSelection="single"`, `suppressRowClickSelection={false}`, `rowClickAffordance`, tooltip y un único `onCellClicked` que soporte clic, cards y `Enter` sin duplicar selección. La acción sólo emite conectores permitidos.
6. Mantener la tabla como renderer visual final; no crear una tabla HTML, MUI DataGrid, AG Grid directo ni una implementación paralela. No usar la infraestructura Dynamic UI ni `AppTableQueryWrapper`: el preview es una lista finita sin contrato de paginación/consulta Dynamic UI.
7. Integrar ese componente como una región de `CapDocument` o de su panel documental, usando `idTareaWorkflow` de `RadicacionDocumentosContext`. Mantener las reglas existentes que sólo habilitan Documentos cuando Radicación tiene un trámite documental activo y no alterar la ruta `RADICACION_ROUTES.documentos(idEstadoRadicado)`.
8. Reemplazar cualquier propuesta de botones fijos de terminar/enviar por la selección desde `AppTable`, usando los conectores retornados por el API: nombre, destino seguro, tipo y requisitos declarativos.
9. Tratar lista vacía como estado funcional: el panel presenta fuera de `AppTable` el mensaje de dominio “No hay transiciones disponibles”, sin inferir una finalización. No depender sólo del overlay genérico “Sin registros” del componente compartido.
10. Presentar carga, error y recarga accesibles. Pasar `loading` a `AppTable` para su skeleton/velo nativo; el error y el botón de recarga viven en el panel de Workflow, ya que `AppTable` no recibe props de error/reintento. Para errores reutilizar `getUserVisibleAppResponseMessage`, `getAppResponseErrorCode` y `getAppResponseRequestId`.

## Restricciones críticas

- El ID de URL sólo identifica la tarea candidata. React no usa `idRutaWf`, datos de fila, nombre de actividad, destinatario ni valores locales para construir conectores.
- No exponer ni persistir alias, usuario, claims, SQL, rutas internas, flags ni datos de infraestructura.
- `permitida=false`, conectores ausentes o tipos desconocidos no son habilitables desde la UI.
- `Final`, `Automatico` y `Reasignacion` pueden mostrarse con su etiqueta declarativa, pero el corte no crea acción de escritura para ellos.
- No modificar `Clienteaxios.ts`, no crear un cliente HTTP paralelo y no llamar Axios desde un componente.
- No sustituir `RadicacionDocumentosPanel`, `AppTreeTable`, el workbench documental ni el shell/rutas de Radicación. `AppTable` sólo es el renderer de la lista de transiciones.
- No copiar al nuevo módulo las opciones `tableLayoutMode`, `tableDomLayout`, árbol, expansión, visor, contador o selección múltiple propias de `AppTreeTable`/Documentos. Son contratos separados del workbench documental.
- No importar tipos, contextos, hooks, servicios, rutas ni componentes de `radicacion` o `documentalWorkbench` dentro de `src/modules/Workflow/Terminar/`.
- No asumir que toda tarea tiene radicado, respuesta, gabinete, anexos o editor. Esos datos pertenecen a cada consumidor y a los prompts posteriores.
- No usar `AppTable` para inferir permisos, filtrar conectores por cuenta propia ni disparar una mutación. La tabla sólo representa el preview autorizado y emite la selección al consumidor.
- No usar simultáneamente `onRowClicked` y `onCellClicked` para la misma selección; la interacción primaria queda centralizada en `onCellClicked` por el comportamiento accesible de `AppTable`.

## Estados esperados

```text
id inválido       -> no consultar; el consumidor conserva el estado documental actual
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
- Integración: `CapDocument` o su región de Documentos consume el módulo únicamente mediante su API pública, sin duplicar servicio, hook, tipos ni lógica de estados.
- Regresión de ruta: el módulo recibe el `idTareaWorkflow` correcto desde `RadicacionDocumentosContext` y no altera la ruta ni las condiciones de disponibilidad de Documentos.

## Criterios de aceptación

- El preview visible coincide con la respuesta autorizada más reciente del API.
- No se realizan escrituras ni se ejecuta el motor legacy.
- No hay lista de conectores, ruta o destino codificados en React.
- La lista de transiciones usa el `AppTable` compartido mediante adaptadores del módulo reutilizable.
- Radicación/Documentos es un consumidor del módulo; no puede ser una dependencia del módulo reutilizable.
- Errores muestran mensaje funcional y correlación segura, nunca el payload técnico crudo.
- Las pruebas focales y el build quedan reportados.
