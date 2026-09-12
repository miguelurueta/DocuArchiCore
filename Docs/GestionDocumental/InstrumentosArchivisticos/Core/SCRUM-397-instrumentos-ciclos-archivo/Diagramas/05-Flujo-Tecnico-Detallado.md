# SCRUM-397 — Flujo técnico detallado

## Estado y convención

Diagrama actualizado contra la implementación compilada.

- `[CODE]`: símbolo ya existente y verificado en el repositorio.
- `[EXT]`: actor o sistema externo; no se resuelve contra ensamblados.
- `[CONCEPT]`: decisión o resultado conceptual; no se resuelve contra ensamblados.

Las referencias finales se validan mediante metadatos compilados.

```mermaid
flowchart LR
  U["EXT: Cliente autenticado"] --> C["CODE: InstrumentosArchivisticosController"]
  C --> S["CODE: InstrumentoArchivisticoCicloService"]
  S --> R["CODE: InstrumentoArchivisticoCicloRepository"]
  R --> Q["CODE: IDapperCrudEngine"]
  Q --> DB["EXT: MySQL empresarial"]
  DB --> DTO["CODE: CicloArchivoDto"]
  DTO --> RESP["CONCEPT: AppResponses 200/400/401/404/500"]
```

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
│ [CODE] ListCycles(int idInstrumento)                                         │
│ [CODE] Task<ActionResult<AppResponses<List<CicloArchivoDto>>>>               │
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
│ [CODE] IInstrumentoArchivisticoCicloService                                 │
│ [CODE] InstrumentoArchivisticoCicloService                                  │
│ [CODE] ListCyclesAsync(int idInstrumento, string alias, string requestId)    │
│ [CODE] Task<AppResponses<List<CicloArchivoDto>>>                             │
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
│ [CODE] IInstrumentoArchivisticoCicloRepository                              │
│ [CODE] InstrumentoArchivisticoCicloRepository                               │
│                                                                              │
│ GetInstrumentAsync(int idInstrumento, string defaultAlias)                  │
│ Task<InstrumentoArchivisticoCicloContextRow?>                                │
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
                     │ ¿Instrumento resuelto?      │
                     └──────────────┬───────────────┘
                              SÍ    │    NO ───────────────► 404 Not Found
                                    ▼
┌──────────────────────────────────────────────────────────────────────────────┐
│ [CODE] InstrumentoArchivisticoCicloRepository — listar ciclos               │
│ ListCyclesAsync(int idTipoInstrumento, string defaultAlias)                 │
│ Task<IReadOnlyList<InstrumentoArchivisticoCicloRow>>                        │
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
│ [CODE] CicloArchivoDto                                                       │
│ IdCiclo, NombreCiclo, IdInstrumento, IdTipoInstrumento, TipoInstrumento      │
│ Sin propiedad Activo: el esquema real no contiene una fuente booleana.       │
└───────────────────────────────────┬──────────────────────────────────────────┘
                                    ▼
                         200 OK + ciclos reales
```

## Decisión resuelta: `Activo`

El legacy no devuelve un booleano independiente y el esquema real confirma únicamente tres columnas. `estado_ciclo_archivo` es un entero que contiene actualmente 1, 2 y 3, y el legacy lo compara con `id_tipo_instrumento`. Por tanto el DTO no incluye `Activo`:

```text
Esquema sin fuente booleana
    └── Excluir `Activo`; no fabricar constantes ni reinterpretar el entero.
```

## Salidas contractuales implementadas

CODE-REF: DocuArchi.Api.Controllers.GestorDocumental.InstrumentosArchivisticos.InstrumentosArchivisticosController.ListCycles(System.Int32) : System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.ActionResult<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.CicloArchivoDto>>>>

CODE-REF: MiApp.Services.Service.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloService.ListCyclesAsync(System.Int32,System.String,System.String) : System.Threading.Tasks.Task<MiApp.DTOs.DTOs.Utilidades.AppResponses<System.Collections.Generic.List<MiApp.DTOs.DTOs.GestorDocumental.InstrumentosArchivisticos.CicloArchivoDto>>>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRepository.GetInstrumentAsync(System.Int32,System.String) : System.Threading.Tasks.Task<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloContextRow?>

CODE-REF: MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRepository.ListCyclesAsync(System.Int32,System.String) : System.Threading.Tasks.Task<System.Collections.Generic.IReadOnlyList<MiApp.Repository.Repositorio.GestorDocumental.InstrumentosArchivisticos.InstrumentoArchivisticoCicloRow>>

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
