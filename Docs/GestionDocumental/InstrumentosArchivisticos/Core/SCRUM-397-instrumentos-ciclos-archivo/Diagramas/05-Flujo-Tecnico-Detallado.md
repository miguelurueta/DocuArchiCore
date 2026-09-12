# SCRUM-397 — Flujo técnico detallado

## Estado y convención

Diseño base aprobado antes de la implementación. Este archivo **no es todavía evidencia del código final**.

- `[CODE]`: símbolo ya existente y verificado en el repositorio.
- `[PLAN]`: símbolo propuesto que debe confirmarse contra la implementación compilada.
- `[EXT]`: actor o sistema externo; no se resuelve contra ensamblados.
- `[CONCEPT]`: decisión o resultado conceptual; no se resuelve contra ensamblados.

La tarea 8.6 exige actualizar el diagrama al finalizar y la tarea 8.7 exige validar sus referencias mediante metadatos compilados.

## Flujo aprobado

```text
┌──────────────────────────────────────────────────────────────────────────────┐
│ [EXT] Cliente autenticado                                                    │
│ GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos                  │
│ Envía: idInstrumento:int + Authorization                                    │
│ No envía: idTipoInstrumento, alias, área ni organigrama                     │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] InstrumentosArchivisticosController                                  │
│ [PLAN] ListCycles(int idInstrumento)                                         │
│ [PLAN] Task<ActionResult<AppResponses<List<CicloArchivoDto>>>>               │
│                                                                              │
│ [Authorize]; obtiene alias y requestId del contexto autenticado.             │
│ No contiene SQL ni accede directamente al repository.                       │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ [CONCEPT] ¿Autenticado?     │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────────────► 401 Unauthorized
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [PLAN] IInstrumentoArchivisticoCicloService                                 │
│ [PLAN] InstrumentoArchivisticoCicloService                                  │
│ [PLAN] ListCyclesAsync(int idInstrumento, string alias, string requestId)    │
│ [PLAN] Task<AppResponses<List<CicloArchivoDto>>>                             │
│                                                                              │
│ Valida ID, orquesta instrumento/tipo, mapea DTO y sanitiza errores.          │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿idInstrumento > 0?         │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────────────► 400 Bad Request
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [PLAN] IInstrumentoArchivisticoCicloRepository                              │
│ [PLAN] InstrumentoArchivisticoCicloRepository                               │
│                                                                              │
│ Operación 1, firma por confirmar:                                            │
│ resolver instrumento y tipo usando idInstrumento:int y defaultAlias:string. │
│                                                                              │
│ [CODE] DapperCrudEngine + QueryOptions + parámetros.                         │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿Instrumento encontrado?    │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────────────► 404 Not Found
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ Backend conserva idInstrumento e idTipoInstrumento resuelto.                │
│ El tipo usado como filtro nunca procede del cliente.                        │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿Tipo resuelto?             │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────► Error funcional por       │
                                    │              confirmar contra catálogo
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [PLAN] InstrumentoArchivisticoCicloRepository — listar ciclos               │
│                                                                              │
│ Regla legacy verificada:                                                     │
│ SELECT Id_tipos_ciclo_archivo, Nombre_Tipo_ciclo_archivo                    │
│ FROM ra_de_tipos_ciclos_archivo                                              │
│ WHERE estado_ciclo_archivo = @idTipoInstrumento                              │
│                                                                              │
│ Filtro por tipo resuelto; no por idInstrumento directo ni por rol/área.      │
│ La nueva consulta debe ser parametrizada. No agrega el ítem vacío visual.    │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                        ┌────────────────────────┐
                        │ Tipo del instrumento  │
                        └───────────┬────────────┘
                           TRD      │      TVD
                   ┌────────────────┴────────────────┐
                   ▼                                 ▼
          Filtrar por tipo TRD              Filtrar por tipo TVD
                   └────────────────┬────────────────┘
                                    ▼
                     ┌──────────────────────────────┐
                     │ ¿Consulta exitosa?          │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────────────► 500 sanitizado
                                    ▼
                        ┌────────────────────────┐
                        │ ¿Existen filas?       │
                        └───────────┬────────────┘
                            SÍ      │      NO
                  ┌─────────────────┴──────────────────┐
                  ▼                                    ▼
       Mapear ciclos reales                  200 OK + Data=[]
                  │
                  ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [PLAN] CicloArchivoDto                                                       │
│ IdCiclo, NombreCiclo, IdInstrumento, IdTipoInstrumento, TipoInstrumento      │
│ Activo: pendiente de una fuente inequívoca; prohibido inventar constante.    │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         200 OK + ciclos reales
```

## Decisión pendiente: `Activo`

El legacy verificado no devuelve un booleano independiente. Usa `estado_ciclo_archivo` como discriminador del tipo del instrumento. Antes de cerrar el DTO se debe inspeccionar el esquema/metadata actual:

```text
¿Existe una fuente inequívoca de actividad?
    ├── Sí → mapearla y probarla.
    └── No → ajustar el DTO antes de implementar; no fabricar `Activo`.
```

## Salidas contractuales de diseño

| Condición | Resultado previsto |
|---|---|
| Sin autenticación | `401 Unauthorized` |
| `idInstrumento <= 0` | `400 Bad Request` |
| Instrumento inexistente en la empresa autenticada | `404 Not Found` |
| Instrumento válido cuyo tipo no tiene ciclos | `200 OK` con colección vacía |
| Instrumento válido con ciclos | `200 OK` con ciclos reales del tipo |
| Fallo inesperado de infraestructura | `500 Internal Server Error` sanitizado |

No se representa una bifurcación manager/restringido porque el código legacy y el alcance aprobado no demuestran una política de ciclos dependiente del rol. Toda decisión adicional deberá estar respaldada por implementación y pruebas antes de incorporarse a la versión final.

## Fuente legacy verificada

- Repositorio: `DocuArchiNet`.
- Archivo: `Gestion/ClassGaExpediente.vb`.
- Método: `Lista_ciclo_archivo_instrumento(ByVal id_tipo_instrumento As Integer, ByVal drop_list As DropDownList, ByRef update As UpdatePanel) As String`.
- Regla: consulta `ra_de_tipos_ciclos_archivo` filtrando `estado_ciclo_archivo` con el tipo recibido.
