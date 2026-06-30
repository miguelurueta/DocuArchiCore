# Cambios Tecnicos

## Services

`ContextoTipologiaResolverService` resuelve `idRutaWf` efectivo antes de consultar configuracion o tablas dinamicas.

Flujo:

1. Si `idTipoTramite > 0`, conserva el flujo directo y no consulta ruta por tarea.
2. Si `contexto=WORKFLOW` e `idTareaWf > 0`, consulta ruta efectiva en repository.
3. Si no hay ruta positiva, retorna `TIPDOC-WF-ROUTE-NOT-RESOLVED`.
4. Si el request trae `idRutaWf > 0` y no coincide, retorna `TIPDOC-WF-ROUTE-MISMATCH`.
5. Con la ruta efectiva, continua el flujo SCRUM-304: `configuracion_listado_ruta`, `rutas_workflow`, `dat_adic_tar{ruta}`, `tipo_doc_entrante`.

## Repository

Funcion agregada:

```csharp
Task<int?> SolicitaIdRutaWorkflowPorTareaAsync(
    long idTareaWf,
    string defaultDbAlias,
    string requestId);
```

Tabla:

```text
INICIO_TAREAS_WORKFLOW
```

Consulta logica:

```text
SELECT Rutas_Workflow_id_Ruta AS IdRutaWf
FROM INICIO_TAREAS_WORKFLOW
WHERE ID_TAREA = @idTareaWf
LIMIT 1
```

Implementacion obligatoria:

- `IDapperCrudEngine.GetAllAsync<T>()`.
- `QueryOptions.TableName = "INICIO_TAREAS_WORKFLOW"`.
- `QueryOptions.Filters["ID_TAREA"] = idTareaWf`.
- Sin SQL concatenado con valores de usuario.

## Errores

| Codigo | Campo | HTTP | Condicion |
|---|---|---:|---|
| `TIPDOC-WF-ROUTE-NOT-RESOLVED` | `idTareaWf` | 400 | La tarea no resuelve ruta workflow positiva |
| `TIPDOC-WF-ROUTE-MISMATCH` | `idRutaWf` | 400 | La ruta enviada no coincide con la ruta real de la tarea |

