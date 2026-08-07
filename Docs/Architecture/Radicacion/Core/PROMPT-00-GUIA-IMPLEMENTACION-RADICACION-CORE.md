# Guia tecnica de implementacion - Radicacion Core

## Proposito

Esta guia ordena los prompts backend de Radicacion Core y define para que sirve cada uno.

No es un prompt ejecutable. Es un mapa operativo para evitar duplicidad de alcance entre listado, estado activo, contador y mutaciones.

## Regla principal

Implementar un prompt por vez.

No mezclar consultas con mutaciones en el mismo PR, salvo que el Scrum lo exija explicitamente y se documente el riesgo.

## Orden recomendado

| Orden | Prompt | Tipo | Objetivo | Endpoint principal | Depende de | Desbloquea |
|---:|---|---|---|---|---|---|
| 1 | `PROMPT-01-BE-LISTADO-PENDIENTES-APPTABLE.md` | Ejecutable | Evolucionar el listado de pendientes para `AppTable`, agregar `tramite`, `id_tarea_workflow`, payload de accion y `Pagination.Total`. | `GET/POST /api/tramite/tramites/apListaRadicadosPendientes` | Endpoint moderno existente | `FE-05` modal de pendientes |
| 2 | `PROMPT-02-BE-ESTADO-ACTIVO-CONTEXTO-DOCUMENTAL.md` | Ejecutable | Detectar si el usuario tiene radicado activo `estado = 0` y devolver contexto documental de reentrada. | `GET /api/radicacion/pendientes/estado-activo` | Resolucion usuario radicador y plantilla default | `FE-06` inicio del modulo y guard de `Documentos` |
| 3 | `PROMPT-03-BE-CONTADOR-PENDIENTES.md` | Ejecutable | Entregar contador liviano para badge sin cargar la tabla completa. | `GET /api/radicacion/pendientes/contador` | Misma resolucion funcional del listado | `FE-05` y `FE-07` refresco de contador |
| 4 | `PROMPT-04-BE-ENVIAR-ACTIVO-A-PENDIENTE.md` | Ejecutable | Enviar un radicado activo a pendiente. Transicion estricta `estado 0 -> 1`. | `POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente` | `BE-02` para contexto activo y `BE-03` para refresco de contador | `FE-07` enviar tramite activo a pendiente |
| 5 | `PROMPT-05-BE-TOMAR-PENDIENTE-CONTEXTO-WORKFLOW.md` | Ejecutable | Tomar un radicado pendiente y dejarlo activo. Transicion estricta `estado 1 -> 0`, con workflow si falta `id_tarea_workflow`. | `POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar` | `BE-01` para payload de fila, `BE-02` para regla de activo, `BE-03` para contador | `FE-05` asignacion desde modal y activacion de `Documentos` |
| 6 | `PROMPT-06-BE-FUENTE-TIPO-MODULO-ENVIO-RADICACION.md` | Ejecutable | Corregir la fuente de decision para registrar `ra_rad_estados_modulo_radicacion`: `util_tipo_modulo_envio` de backend manda sobre `tipoModuloRadicacion` del front. | Sin endpoint nuevo | Registro de radicacion entrante y paridad legacy | Pruebas E2E de radicacion con regla canonica |
| 7 | `PROMPT-07-BE-CORRECCION-ESTADO-ACTIVO-RUTA-WORKFLOW.md` | Ejecutable | Corregir el contexto de `estado-activo` para diferenciar ruta Workflow efectiva y ruta configurada. | `GET /api/radicacion/pendientes/estado-activo` | BE-01B y BE-05 | Reentrada documental con ruta Workflow canonica |

## Detalle por prompt

### BE-01 - Listado de pendientes

Sirve para traer los registros que se muestran en el modal de pendientes.

Debe conservar el endpoint existente:

```txt
GET /api/tramite/tramites/apListaRadicadosPendientes
```

Y puede agregar variante `POST` para `AppTable` si se requiere paginacion server-side:

```txt
POST /api/tramite/tramites/apListaRadicadosPendientes
```

Debe retornar `AppResponses<DynamicUiTableDto>`.

Responsabilidades clave:

- listar solo `estado = 1`;
- incluir `id_estado_radicado`;
- incluir `id_tarea_workflow`;
- incluir `consecutivo_radicado`;
- incluir `remitente`;
- incluir `tramite`;
- incluir `fecha_registro`;
- declarar accion `asignacion-tarea`;
- transportar payload `id_estado_radicado`, `id_tarea_workflow`, `consecutivo_radicado`;
- entregar `Pagination.Total` cuando la tabla se carga.

No debe:

- tomar radicados;
- enviar a pendiente;
- activar `Documentos`;
- consultar estado activo;
- implementar contador liviano.

### BE-01B - Estado activo y contexto documental

Sirve para saber si el usuario ya tiene un tramite activo `estado = 0`.

Endpoint:

```txt
GET /api/radicacion/pendientes/estado-activo
```

Responsabilidades clave:

- consultar `ra_rad_estados_modulo_radicacion.estado = 0`;
- resolver usuario radicador desde `usuarioid`;
- resolver plantilla default;
- devolver `TieneActivoEstado0`;
- devolver contexto minimo para reentrar a `Documentos`;
- devolver `DestinoPostRegistro = "documentos"` solo cuando exista activo.

No debe:

- cambiar estados;
- crear workflow;
- listar pendientes;
- contar pendientes.

### BE-01C - Contador liviano

Sirve para pintar badges o indicadores sin cargar la tabla completa.

Endpoint:

```txt
GET /api/radicacion/pendientes/contador
```

Responsabilidades clave:

- contar solo `estado = 1`;
- usar `COUNT(*)` o mecanismo equivalente;
- retornar `TotalPendientes`;
- retornar `0` cuando no existan pendientes.

No debe:

- traer filas;
- construir `DynamicUiTableDto`;
- cambiar estados;
- activar `Documentos`.

Nota:

Si el modal/listado ya esta cargado, usar `DynamicUiTableDto.Pagination.Total` de BE-01. Usar BE-01C solo cuando se necesita el total sin abrir la tabla.

### API-04 - Enviar activo a pendiente

Sirve para sacar un tramite activo del panel documental y devolverlo a pendientes.

Endpoint:

```txt
POST /api/radicacion/pendientes/{idEstadoRadicado}/enviar-pendiente
```

Transicion:

```txt
estado 0 -> estado 1
```

Responsabilidades clave:

- validar `idEstadoRadicado`;
- validar pertenencia al usuario radicador;
- validar estado actual `0`;
- actualizar estrictamente a `estado = 1`;
- no exigir `id_tarea_workflow`;
- retornar `DestinoPostRegistro = "resumen"`;
- retornar `TieneTramiteDocumentalActivoEstado0 = false`.

No debe:

- crear workflow;
- borrar documentos;
- borrar gabinete;
- tomar radicados;
- activar `Documentos`.

### API-05 - Tomar pendiente

Sirve para asignar al usuario actual un radicado pendiente y activar el panel documental.

Endpoint:

```txt
POST /api/radicacion/pendientes/{idEstadoRadicado}/tomar
```

Transicion:

```txt
estado 1 -> estado 0
```

Responsabilidades clave:

- validar `idEstadoRadicado`;
- validar pertenencia al usuario radicador;
- validar estado actual `1`;
- bloquear si el usuario ya tiene otro activo `estado = 0`;
- si `id_tarea_workflow > 0`, actualizar estado;
- si `id_tarea_workflow = 0`, crear/relacionar workflow antes de actualizar estado;
- no dejar `estado = 0` si falla workflow;
- retornar `DestinoPostRegistro = "documentos"`;
- retornar contexto documental compatible con BE-01B.

No debe:

- listar pendientes;
- contar pendientes;
- enviar activo a pendiente;
- permitir que frontend cree workflow.

## Dependencias frontend

| Frontend | Depende de backend | Uso |
|---|---|---|
| `PROMPT-FE-05-Modal-Pendientes-AppTable-Asignacion-Radicado.md` | BE-01, BE-01C, API-05 | Mostrar modal, cargar tabla, mostrar contador y tomar pendiente. |
| `PROMPT-FE-06-Inicio-Modulo-Estado-Activo-Contexto-Documental.md` | BE-01B | Restaurar contexto activo al iniciar modulo. |
| `PROMPT-FE-07-Enviar-Tramite-Activo-A-Pendiente.md` | API-04, BE-01C | Enviar activo a pendiente, limpiar contexto y refrescar contador. |

## Matriz de responsabilidades

| Responsabilidad | BE-01 | BE-01B | BE-01C | API-04 | API-05 |
|---|---:|---:|---:|---:|---:|
| Traer registros pendientes | Si | No | No | No | No |
| Entregar `Pagination.Total` | Si | No | No | No | No |
| Contar pendientes sin filas | No | No | Si | No | No |
| Detectar activo `estado = 0` | No | Si | No | No | Si, solo para bloquear toma |
| Restaurar contexto documental | No | Si | No | No | Si, tras tomar exitoso |
| Cambiar `estado 0 -> 1` | No | No | No | Si | No |
| Cambiar `estado 1 -> 0` | No | No | No | No | Si |
| Crear/relacionar workflow | No | No | No | No | Si |
| Activar `Documentos` | No | Si, por activo existente | No | No | Si, tras estado `0` |
| Desactivar `Documentos` | No | No | No | Si | No |

## Reglas transversales

- Leer `defaulalias` desde claims.
- Leer `usuarioid` desde claims.
- Leer `defaulaliaswf` solo cuando workflow lo requiera.
- Resolver usuario radicador relacionado.
- Resolver plantilla default cuando aplique.
- Usar `AppResponses<T>`.
- Usar `QueryOptions`, Dapper parametrizado o repositorio parametrizado equivalente.
- SQL concatenado: prohibido.
- No consumir `.asmx`.
- No usar Session legacy.
- No aceptar usuario, alias o plantilla desde frontend si existen claims.
- No activar `Documentos` sin `estado = 0`.
- No invertir semantica `estado = 0` activo y `estado = 1` pendiente.

## Orden de PR recomendado

| PR | Prompt | Razon |
|---:|---|---|
| 1 | BE-01 | El frontend necesita filas y payload correcto antes de tomar pendientes. |
| 2 | BE-01B | El modulo debe saber si ya hay activo antes de permitir nuevas acciones. |
| 3 | BE-01C | El contador es independiente y de bajo riesgo. |
| 4 | API-04 | Mutacion simple para devolver activo a pendiente. |
| 5 | API-05 | Mutacion compleja con workflow, debe ir al final. |

## Criterio para no duplicar trabajo

Antes de implementar, validar:

```txt
1. Que el endpoint no este ya cubierto por otro prompt ejecutable.
2. Que el prompt elegido tenga una sola responsabilidad.
3. Que los tests correspondan a esa responsabilidad.
4. Que el frontend relacionado consuma ese endpoint.
5. Que no exista un prompt paraguas de mutaciones duplicando API-04/API-05.
```

## Resultado esperado

Al terminar la secuencia:

- el usuario puede ver pendientes en `AppTable`;
- el sistema conoce si hay un activo al iniciar;
- el frontend puede mostrar contador sin cargar tabla;
- el usuario puede enviar un activo a pendiente;
- el usuario puede tomar un pendiente;
- `Documentos` solo se habilita con `estado = 0`;
- no hay prompts duplicados para la misma responsabilidad.
