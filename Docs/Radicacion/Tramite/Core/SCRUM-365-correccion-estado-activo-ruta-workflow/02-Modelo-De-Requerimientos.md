# Modelo de requerimientos

## Objetivo

Separar la ruta efectiva de ejecución Workflow de la ruta configurada en el tipo documental.

## Actores

- Usuario autenticado de Radicación.
- Frontend consumidor del contexto de reentrada.
- Servicios internos de Radicación y Workflow.

## Precondiciones

- El usuario tiene `defaulalias` y `usuarioid` válidos.
- Para resolver una tarea positiva, el JWT debe incluir `defaulaliaswf` válido.

## Postcondiciones

- La consulta no crea tareas ni cambia estados.
- La respuesta contiene rutas separadas o `null` de forma controlada.

## Reglas

| Condición | `data.IdRutaWorkflow` | `ContextoDocumental.IdRutaWorkflowConfigurada` |
|---|---|---|
| Tarea activa con ruta válida | Ruta de `INICIO_TAREAS_WORKFLOW` | Valor positivo de `tipo_doc_entrante.id_ruta`, si existe. |
| Tarea activa sin ruta | `null` | Se informa como metadato, si existe. |
| Sin tarea o tarea `0` | `null` | Se informa como metadato, si existe. |
| Sin estado activo | `ContextoDocumental = null` | `ContextoDocumental = null`. |

## Restricciones

- El alias de Gestión Documental es `defaulalias`; el de Workflow es exclusivamente
  `defaulaliaswf` y ambos proceden de claims del servidor.
- El cliente no puede enviar ruta, usuario ni alias por query ni body.
- La ruta configurada nunca reemplaza una ruta efectiva no resuelta.
- Radicación depende de una capacidad neutral de Workflow y no del repositorio de Tipologías.
- Cero y valores negativos se normalizan a `null`.

## Flujo

1. Consultar el estado activo con el alias documental.
2. Conservar `tipo_doc_entrante.id_ruta` como metadato configurado.
3. Cuando hay tarea positiva, consultar su ruta con el alias Workflow.
4. Retornar `null` si la ruta efectiva no existe; nunca usar la configurada como fallback.

## Criterios de aceptación

- La ruta efectiva se retorna en la raíz junto a `IdTareaWorkflow`; la configurada permanece como metadato documental.
- El alias anidado de la ruta efectiva se conserva únicamente por compatibilidad temporal y replica el valor raíz.
- Sin tarea, la ruta efectiva es `null` y la configurada puede existir.
- Sin ruta efectiva, no se retorna cero ni se modifica el estado de la tarea.

## Fuera De Alcance

- Crear o tomar tareas Workflow.
- Cambiar estado de Radicación.
- Modificar rutas configuradas o datos de las tablas.
