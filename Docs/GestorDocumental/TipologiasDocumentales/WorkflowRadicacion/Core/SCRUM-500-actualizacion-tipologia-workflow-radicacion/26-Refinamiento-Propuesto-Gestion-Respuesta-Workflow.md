# Refinamiento propuesto: Gestión Respuesta como modo de Workflow

Estado: **exploración conservada como propuesta para un ticket dependiente; sin implementación ni contrato nuevo aprobado**. Tras revisar la opción de ampliar el alcance, se continúa el flujo vigente de SCRUM-500 con WF/RA y se mantiene esta base separada. No se ha creado un issue Jira dependiente ni se ha incorporado su implementación a las tareas actuales. El frontend explorado es `D:/imagenesda/React/DocuArchiCore.react/src`. Este documento no modifica [06](06-Contrato-HTTP.md), las decisiones aprobadas, las tareas completadas ni sus resultados históricos; 254 conserva el hash de la versión exploratoria anterior.

## Hallazgo y alcance

El frontend ya identifica el recorrido mediante `sourceModule: WORKFLOW` y `queryIntent.workflowAccessMode: GESTION_RESPUESTA`. `GestionRespuestaDocumentosProvider` mantiene tarea/ruta/radicado/respuesta/gabinete; `GestionRespuestaDocumentosWorkbenchSharedAdapter` construye el contexto y el mapper de consultas envía `ResolutionSource: WORKFLOW`, `SourceModule: WORKFLOW` y `WorkflowAccessMode: GESTION_RESPUESTA`.

El catálogo GET tiene estrategia `GESTION_RESPUESTA`. El PATCH de SCRUM-500 mantiene únicamente `Contexto: WORKFLOW | RADICACION`; no recibe un modo de acceso. Su resolutor WF exige estado de módulo 0, salvo excepción de actividad ENLASE para estado 1. El lector documental de Gestión Respuesta, en cambio, exige módulo 1, tarea operativa, selección nula y asignación directa. No basta sustituir el nombre del contexto en el cliente ni habilitar estado 1 para todas las solicitudes WF.

La extensión propuesta conserva el módulo WORKFLOW, su permiso `wf.documentos.cambiar-tipologia` y el núcleo propio de clasificación, restricciones, escritura, auditoría y recuperación. No propone cambiar almacenamiento, añadir tablas/campos de base de datos o conceder permisos. La implementación y una nueva E2E real mantienen sus propios pasos; no heredan aceptación de los casos existentes.

## Contrato candidato, todavía no vigente

Conservar la ruta PATCH `/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}` y los campos actuales. Incorporar, si se aprueba, `WorkflowAccessMode` como selector adicional exclusivamente para `Contexto=WORKFLOW`:

| Petición | Comportamiento propuesto |
|---|---|
| WF sin modo o con null | Conservar la política actual de escritura WF; no introducir requisitos nuevos sobre selección o propietario por omisión del campo |
| WF con WORKFLOW_INBOX | Misma política de escritura WF existente; el nombre no importa automáticamente todas las condiciones del lector de Inbox |
| WF con GESTION_RESPUESTA | Política específica GR acreditada en servidor, descrita abajo |
| Modo vacío, desconocido o tipo JSON incorrecto | 400 / TIPDOC-UPD-REQUEST-INVALID, sin mutaciones |
| RADICACION con un modo no nulo | 400 / TIPDOC-UPD-REQUEST-INVALID, sin convertirla en WF |

Los valores de texto se normalizarían con los mismos criterios de espacios extremos/mayúsculas del DTO actual. La ausencia del campo debe conservar la serialización histórica; los duplicados, incluidas variantes de mayúsculas, seguirían rechazándose. `SourceModule` seguiría siendo información del contexto frontend: el adaptador lo traduce a `Contexto`; no se propone recibir dos discriminadores contradictorios en el PATCH.

Ejemplo ficticio del contrato candidato; **el endpoint actual rechaza el campo nuevo**:

```json
{
  "Contexto": "WORKFLOW",
  "WorkflowAccessMode": "GESTION_RESPUESTA",
  "NombreGabinete": "gabinete_ejemplo",
  "IdTareaWf": 901,
  "IdRutaWf": 12,
  "Radicado": "RAD-EJEMPLO",
  "IdTipologiaDocumental": 45
}
```

Se mantienen la presencia obligatoria de IdTipologiaDocumental y su semántica positivo/null, las identidades y aliases obtenidos del JWT y la clasificación procedente de la regla real del trámite/dirección. El modo no elige libremente una conexión, usuario, regla o variante de persistencia.

## Autorización candidata para Gestión Respuesta

1. Exigir la capacidad WF existente y acreditar relación Gestión–usuario WF, ruta/grupo activos y actividad actual, mediante las conexiones/transacciones propias del módulo nuevo.
2. Resolver tarea y radicado/gabinete desde el servidor; los hints de ruta/radicado/gabinete deben coincidir. Mantener los rechazos de ausencia, multiplicidad y referencias contradictorias.
3. Para GR exigir tarea en estado 0, actividad de Radicación en estado 0, FechaFin nula, FechaSeleccion nula y `DAT.estado_modulo_radicado=1`, conforme a la política operativa del lector existente.
4. Exigir asignación **directa** al usuario WF para GR. El PATCH actual puede usar IdUsuarioFlujo como propietario efectivo; eso no equivale a la asignación directa que exige la lectura GR. No trasladar ese fallback al modo GR ni alterar el comportamiento WF previo.
5. Resolver documento e inventario existentes y vinculados al gabinete/radicado acreditados. Conservar todas las restricciones de firma, expediente, regla, unicidad y retirada bajo revalidación transaccional.

`UsuarioTieneAccesoRespuestaRadicadoAsync`, del repositorio de anexos, valida un usuario positivo pero su SELECT filtra solo el ID de respuesta. Por sí solo demuestra existencia de respuesta; no debe utilizarse como autorización suficiente para la escritura propuesta. Esto no declara ausentes otras comprobaciones de los consumidores de ese repositorio.

## Identidades documentales y frontend

| Elemento | Identidad aplicable y límite |
|---|---|
| Listado central de documentos | ID canónico del documento almacenado, gabinete y contexto WF/GR. Un RowId de presentación no sustituye al ID del gabinete |
| Anexo de respuesta almacenado | IdImagen y Gabinete remiten al almacenamiento; IdRespuestaRadicado identifica la respuesta. Si se incorpora una acción propia del riel de anexos, definir y comprobar en servidor su relación respuesta–anexo–tarea |
| Editor HTML | RAD_GESTION_RESPUESTA, entityId de respuesta y documentId del editor pertenecen a otro contrato. No acreditan por sí solos un registro del gabinete/inventario elegible |

El primer punto de integración identificado es el DocumentalWorkbench compartido. La acción debe tomar el documento canónico de la fila y el modo del contexto, cargar el catálogo GET de Gestión Respuesta, enviar el PATCH candidato y refrescar la clasificación persistida. `codigoImpl=gestion_correspondencia` es el contexto de permisos del visor; no sustituye el permiso JWT de actualización. La exploración no convierte la modificación del borrador del editor ni el almacenamiento de anexos en parte de esta API.

## Impacto técnico y compatibilidad

| Área | Cambio que habría que diseñar/implementar |
|---|---|
| MiApp.DTOs, petición/conversor existentes | Campo opcional, normalización, validación por contexto y compatibilidad de JSON anterior |
| MiApp.Services, autorización propia | Acreditar y propagar el modo a la lectura transaccional, conservando permiso WF y validación de llamadas internas |
| MiApp.Repository, contexto propio | Política explícita GR de estado/selección/propietario directo; política WF actual intacta |
| Modelos internos propios | Solo si hace falta transportar el modo acreditado; no constituye un modelo nuevo de tabla |
| Auditoría/recuperación propias | Conservar Contexto=WORKFLOW y la lectura de los registros históricos. Revisar si se transporta el modo en evidencia adicional sin invalidar auditorías, manifiestos o certificados previos; no cambiar formatos durables por inferencia |
| Frontend React señalado por el usuario | Adaptación de contexto a la petición y acción de UI, normalización de respuesta/error y refresco de la tabla; implementación pendiente de alcance |

No se requiere un Controller o ruta nuevos para esta alternativa. Mantener los caminos confirmados de SCRUM-500. Antes de cualquier edición deben identificarse los consumidores, las firmas afectadas y las reglas de revalidación/recuperación que transportan el actor/contexto. Si se cambia una interfaz propia, actualizar todos sus consumidores y pruebas de manera coordinada.

## Verificación propuesta y trazabilidad

| Tarea candidata | Área / origen | Verificación mínima |
|---|---|---|
| GR-01 [S] Formalizar contrato y compatibilidad | Diseño/spec/06; RQ-01/RQ-04/RQ-07 | Casos sin modo anteriores, modo explícito, null, duplicados, tipos, contexto incompatible y propiedades ajenas |
| GR-02 [M] Acreditar modo en servidor | Services/Repository/modelos propios; RQ-04/RQ-05 | GR válido con módulo 1; rechazo de módulo 0/2, tarea seleccionada/finalizada/ajena/de grupo, ruta/actividad/gabinete/radicado contradictorios; WF previo conservado |
| GR-03 [M] Comprobar persistencia y recuperación | Integraciones propias; RQ-02/RQ-03/RQ-06 | Selección/no-op/null, otra serie/subserie, inventario ausente, firma/expediente, SQL/índices/XML existentes y auditorías; lectura de material histórico |
| GR-04 [M] Conectar consumidor frontend | Contexto/Workbench/servicio propios del frontend | ID canónico, permiso/contexto, selección y refresco; Code/UserMessage/RequestId y conflictos sin reintento automático de PATCH |
| GR-05 [M] Ejecutar aceptación real y revisiones | E2E supervisada y LEG/ERR/DOC | Caso GR real acordado, una petición por escenario y SQL/XML independiente; revisiones vigentes por fuentes/commits antes de publicar |

Estas filas son un desglose candidato; no se añaden checkboxes al plan activo ni se reabren tareas históricas antes de decidir el alcance. Las pruebas enumeradas no están ejecutadas por esta exploración y sus resultados no se inventan.

Aplican [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) por cambio aditivo al contrato, [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) a los miembros C# afectados y [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) a la documentación/revisión local. Los traspasos a hermanos deben enlazar explícitamente estas normas, identificar el contrato y consumidores, mantener diagnóstico sanitizado/correlacionado en Production y aportar pruebas HTTP serializadas de compatibilidad, causa, sanitización y correlación. La revisión semántica debe quedar ligada a fuentes y commits revisados; una compilación o prompt-review no cierra estos requisitos. Sin trabajos adicionales de CI ni modificaciones de almacenamiento.
