# Modelo de requerimientos

## Objetivo

Activar el gateway interno de la política de terminación para que una Radicación en modalidad
Workflow publique la URI de preview sólo después de revalidar identidad, tarea y pertenencia.

## Actores

- Usuario Gestión autenticado.
- Política de terminación de Radicación.
- Servicios read-only de autorización y preview Workflow.

## Precondiciones

- Feature de política habilitada y claims confiables válidos.
- Estado Radicación propio, abierto y configurado como módulo Workflow.
- `IdTareaWorkflow` positivo y tarea seleccionada activa.

## Postcondiciones

- En modo conector se devuelve la URI canónica de transiciones.
- En modo gestionado se delega al resolvedor compartido o se falla cerrado.
- No cambia ninguna fila de Radicación o Workflow.

## Reglas de negocio

1. La identidad Gestión–Workflow debe ser única.
2. La tarea debe estar activa y pertenecer al usuario Workflow efectivo.
3. La relación tarea–estado Radicación debe ser única y coincidir con el estado solicitado.
4. La política es un preview; el comando posterior siempre debe revalidar.

## Flujo principal

El controller conserva su contrato y delega al servicio. El servicio construye contexto backend,
el gateway autoriza, consulta tarea y relación Radicación, y entrega una resolución tipada. No se
materializan conectores ni se ejecuta terminación desde este GET.

## Flujos alternos

- Identidad, tarea, propietario o relación inválidos: falla cerrada tipada.
- Destino gestionado sin capacidad ejecutable: `WORKFLOW_MANAGED_DESTINATION_UNAVAILABLE`.
- Cancelación: se propaga sin traducirla a error técnico.

## Criterios de aceptación

- URI `/api/workflow/tareas/{idTarea}/transiciones` sólo después de autorización completa.
- DTO HTTP, wrapper, ruta y códigos existentes permanecen compatibles.
- No hay dependencias de escritura ni cambios en frontend, esquema o comandos Workflow.

## Dependencias

`IWorkflowPreviewAuthorizationService`, `IWorkflowTaskPreviewRepository`,
`IWorkflowRadicacionPreparationRepository` e `IWorkflowManagedDestinationResolver`.

## Fuera De Alcance

Terminar tareas, crear tareas, ejecutar conectores, cerrar Radicación, cambiar frontend, modificar
base de datos o implementar el destino gestionado faltante.
