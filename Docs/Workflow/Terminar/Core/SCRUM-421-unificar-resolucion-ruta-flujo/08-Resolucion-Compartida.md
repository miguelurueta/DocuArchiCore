# Resolución compartida de SCRUM-421

```mermaid
flowchart TD
  GET[GET transiciones] --> Preview[ConsultarTransicionesDisponiblesService]
  POST[POST terminaciones] --> Preparation[WorkflowTerminationPreparationResolver]
  Preview --> Canonical[TransitionConnectorResolver.ResolveSelectionAsync]
  Preparation --> Canonical
  Canonical --> Identity[Identidad actual y tarea seleccionada]
  Identity --> Consistency[Estado coincide con DAT_ADIC_TAR y actividad de flujo]
  Consistency --> Source{FlowId}
  Source -->|0| Route[Ruta: ruta, actividad, grupo y destino]
  Source -->|positivo| Flow[Flujo: flujo, actividad, usuario y destino]
  Route --> Normalize[Validar, deduplicar y ordenar nombre ordinal e ID]
  Flow --> Normalize
  Normalize --> PreviewDTO[GET: proyección informativa sin escrituras]
  Normalize --> Selection[POST: exigir ID vigente y requisitos actuales]
  Selection --> Engine[Motor existente: revalidación, transacción e idempotencia]
```

El resultado distingue éxito vacío de configuración inválida. Los fallos no incluyen conectores utilizables. `ResolveAsync` conserva la interfaz de colección y delega a la operación detallada; el motor mantiene su revalidación. Los adaptadores antiguos de repositorio delegan en la misma consulta parametrizada y no mantienen otra política.

Los modelos internos conservan constructores existentes. Se agregan `StateId`/`RouteName` al contexto, nombre destino y usuario fuente normalizado al conector. Este último permite distinguir duplicados globales (NULL/0) de duplicados limitados al usuario efectivo. `FlowId` en las proyecciones de evidencia es nullable para no transformar NULL en Ruta=0; una prueba de materialización Dapper verifica esa distinción.

`GetRouteConnectorsAsync` recibe el grupo efectivo obtenido en servidor. `FindFlowActivityAsync` comprueba el ID de registro, FK del flujo y actividad Workflow. Ningún identificador de tabla procede de campos HTTP: el nombre de ruta persistido pasa por allowlist, conservando el prefijo fijo.

La DI modular existente resuelve ambos consumidores y sus dependencias, verificada por `WorkflowTerminarDependencyInjectionTests`. No requiere modificar Program.cs ni crear un PR vacío en API/DTOs.
