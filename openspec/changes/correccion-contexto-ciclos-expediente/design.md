## Context

La motivación está en `proposal.md`. El DTO compartido `CicloArchivoDto` ya contiene cinco propiedades obligatorias, pero `ExpedienteCatalogService.ListCyclesAsync` sólo asigna ID y nombre. Tanto `ExpedienteCreateModelService` como `ExpedienteEditModelService` consumen ese resultado global antes de disponer el contexto de los instrumentos visibles.

El legado confirma la semántica real: primero resuelve `idTipoInstrumento` desde `ra_registro_instrumento_archivistico.id_tipo_instrumento` y después consulta `ra_de_tipos_ciclos_archivo` mediante `estado_ciclo_archivo = idTipoInstrumento`. La columna `estado_ciclo_archivo` actúa aquí como discriminador de tipo, no como un booleano de actividad. La tabla de ciclos no contiene `idInstrumento`.

## Context Reference

Este cambio se rige por `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`.

Dependencias multirrepositorio:

- `DocuArchi.Api` expone las rutas existentes y conserva `AppResponses<T>`.
- `MiApp.Services` compone los modelos agregados y será propietario del enriquecimiento contextual.
- `MiApp.Repository` ya dispone de consulta de ciclos por tipo; cualquier ajuste conservará interfaces y `QueryOptions` parametrizado.
- `MiApp.DTOs` contiene `CicloArchivoDto`; no se cambia el wire shape.
- `DocuArchiCore` coordina OpenSpec, documentación y pruebas integradas.

Restricciones aplicables: interfaces para componentes comprobables, separación Controller/Service/Repository, DI explícita si aparece un componente nuevo, errores sanitizados con `Code`, `UserMessage` y `requestId`, pruebas unitarias, de contrato e integración, y ausencia de SQL concatenado o alias empresarial proveniente del cliente.

## Goals / Non-Goals

**Goals:**

- Producir ciclos completos y coherentes para cada instrumento autorizado.
- Resolver como máximo una vez los ciclos de cada tipo distinto y reutilizarlos para los instrumentos del mismo tipo.
- Mantener compatibilidad de rutas, envolturas y nombres JSON.
- Proteger la precarga de edición frente a la confusión legacy entre `idCiclo` e `idTipoInstrumento`.

**Non-Goals:**

- Cambiar el esquema de MySQL o migrar datos.
- Modificar el repositorio legado `DocuArchiNet`.
- Cambiar la lógica de series, subseries o retención.
- Crear rutas nuevas o modificar `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos`.
- Redefinir en este cambio el endpoint genérico `GET /api/archivo/ciclos`.

## Decisions

### 1. Composición contextual después de resolver instrumentos visibles

Los modelos agregados resolverán primero `instrumentosIniciales`. Un servicio de composición recibirá exclusivamente esos instrumentos ya autorizados, agrupará por `idTipoInstrumento` y obtendrá los ciclos de cada tipo distinto. Después proyectará el producto controlado instrumento-ciclos-de-su-tipo a `CicloArchivoDto`.

Esto evita inventar `idInstrumento`, preserva el alcance y reduce la consulta a una por tipo —normalmente TRD y TVD— en lugar de una por instrumento.

Alternativa descartada: ejecutar `IInstrumentoArchivisticoCicloService.ListCyclesAsync` por cada instrumento. Sería correcta funcionalmente, pero repetiría resolución de alcance y consultas, introduciendo un patrón N+1.

### 2. Identidad contextual compuesta

Un ciclo pertenece al tipo de instrumento y puede aparecer para varios instrumentos del mismo tipo. Por ello `idCiclo` no es único dentro del arreglo agregado; la identidad será `(idInstrumento, idCiclo)`. El orden será determinista por `idInstrumento` y luego `idCiclo` para estabilizar pruebas y consumidores.

Alternativa descartada: devolver cada ciclo una sola vez con un instrumento arbitrario. Ese resultado mentiría sobre el contexto y haría que el frontend ocultara opciones válidas para otros instrumentos.

### 3. Fuente autoritativa de cada propiedad

- `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento`: instrumento visible retornado por el servicio de instrumentos.
- `idCiclo` y `nombreCiclo`: fila de `ra_de_tipos_ciclos_archivo` filtrada por el tipo.

No se resolverán ciclos por nombre y no se derivará `idCiclo` desde `idTipoInstrumento`. Si una fuente produce identificadores no positivos, el modelo agregado fallará de forma sanitizada en vez de publicar un HTTP 200 inválido.

### 4. Edición conserva la selección persistida

El compositor generará el mismo contexto para creación y edición. En edición se verificará que la pareja persistida `(expediente.idInstrumento, expediente.idCiclo)` esté presente cuando el instrumento sea autorizado y el ciclo sea compatible. Una inconsistencia se tratará con el mecanismo funcional del edit-model, nunca reemplazando silenciosamente el ciclo por el tipo.

### 5. Compatibilidad del contrato

No se agregan ni eliminan propiedades JSON. El cambio endurece valores que ya eran declarados por `CicloArchivoDto`, por lo que es una corrección de contrato y no una nueva versión de API. Se actualizará la documentación que describía los ceros como comportamiento aceptado.

## Risks / Trade-offs

- [Aumento del número de elementos al repetir ciclos por instrumento] → documentar la identidad compuesta y limitar la composición a instrumentos visibles; la cardinalidad esperada es pequeña y controlada.
- [Consultas adicionales por tipos distintos] → agrupar por tipo y consultar una sola vez cada tipo.
- [Instrumento persistido inactivo o fuera de alcance durante edición] → no ampliar alcance; devolver error funcional o estado de solo lectura según el contrato de edición y probar explícitamente la rama.
- [Consumidores que usan `idCiclo` como clave única] → actualizar la guía frontend para utilizar `(idInstrumento, idCiclo)` y agregar regresión contractual.
- [Semántica engañosa de `estado_ciclo_archivo`] → modelarla internamente como `IdTipoInstrumento` y prohibir tratarla como booleano en este flujo.

## Migration Plan

1. Publicar cambios compatibles en Repository/Services/DTOs según corresponda y compilar los proyectos satélite juntos.
2. Ejecutar pruebas unitarias, de contrato e integración con casos TRD, TVD, múltiples instrumentos, lista vacía y ciclo 4.
3. Desplegar el backend sin migración de datos.
4. Verificar ambos endpoints y confirmar que todos los ciclos cumplen el contrato positivo.
5. Actualizar la documentación frontend para usar la pareja contextual como clave.

Rollback: revertir los commits de los repositorios satélite; no existe rollback de base de datos porque no se modifica el esquema ni los datos.
