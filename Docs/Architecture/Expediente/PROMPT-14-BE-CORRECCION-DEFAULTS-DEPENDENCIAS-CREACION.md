# PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION

## Objetivo

Corregir quirúrgicamente las APIs backend usadas al crear expedientes para que `create-model`, catálogos dependientes, autocomplete textual y POST respeten las relaciones reales entre organigrama, área, instrumento, ciclo, serie y subserie. Reutilizar capacidades existentes y crear únicamente la ruta de autocomplete cuya ausencia confirmó la exploración.

## Contexto obligatorio

Leer completos:

```text
Docs/Architecture/Expediente/Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md
Docs/Architecture/Expediente/Exploracion/FLUJO-TECNICO-CREACION-EXPEDIENTE.md
```

Inspeccionar el as-built en `MiApp.DTOs`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`. APIs, seguridad, retención, transacción, log e índice XML ya existen: implementar solo diferencias confirmadas por la exploración.

## Alcance y trazabilidad normativa

Antes de modificar cada API, leer la sección indicada. La fila resume, no sustituye, la exploración. Toda API modificada exige E2E real individual contra MySQL y evidencia reproducible; mocks o cobertura indirecta no cumplen.

| API | Sección de `DEFAULTS-CREATE-MODEL-RESPONSABLE.md` | Regla y E2E mínimo |
|---|---|---|
| `GET /api/gestion-expedientes/create-model` | **Contrato objetivo de defaults**, **Política propuesta para los defaults**, **Coherencia requerida para instrumentos** | Defaults deterministas, compatibles y presentes en sus colecciones; área de pertenencia válida como default; sin `idResponsable`; combinación aceptada por POST |
| `GET /api/estructura-organica/areas?organigramaId={id}` | **Alcance de áreas permitidas** | Restringido: área principal + permitidas del organigrama; global: áreas activas del organigrama; excluir no autorizadas y otro organigrama |
| `GET /api/instrumentos-archivisticos` | **Contradicción entre instrumentos globales y creación**, **Coherencia requerida para instrumentos** | En creación, solo activos, visibles, compatibles con organigrama/área y con series seleccionables; excluir otro organigrama, inactivo o sin series |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}` | **Modelo relacional real**, **Alcance de áreas permitidas** | Serie del instrumento y área autorizada; incluir válida, excluir otra área y rechazar área no autorizada |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` | **Dependencia y validación de subseries** | Serie del instrumento y área autorizada; solo subseries de instrumento + serie; rechazar serie ajena o fuera de alcance |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` | **Dependencia y validación de ciclos** | Resolver instrumento → tipo → ciclos; probar TRD, TVD e instrumento inexistente/no visible |
| `POST /api/gestion-expedientes/campos/autocomplete` | **Autocomplete de campos textuales genéricos** | Campo en allowlist, búsqueda parametrizada por prefijo, tenant/áreas autorizadas, límite/deduplicación y responsable emparejado; probar rechazo de campo y ausencia de PII en logs |
| `POST /api/gestion-expedientes` | **POST como barrera final de integridad**, **Conclusión sobre responsable** | Revalidar jerarquía, separar creador/responsable y preservar transacción; probar `201/400/403/404/422`, responsable ausente/textual y efectos persistidos |

## Correcciones obligatorias

### 1. Contexto y alcance

Separar `AuthorizationScope` de `InitialExpedienteContext`. Resolver contexto inicial desde el área principal real del usuario y su organigrama; validar estado y autorización. No usar `AuthorizedAreaIds.FirstOrDefault()` como área principal. `GLOBAL` no obliga a retornar organigrama/área inicial `null`. Solo usar organigrama activo único como fallback cuando no exista contexto personal y la unicidad esté demostrada.

```text
Restringido = áreas activas del organigrama ∩ (área principal + áreas explícitamente permitidas)
Global      = áreas activas del organigrama seleccionado
```

Fuentes: `remit_dest_interno.Areas_Dep_Radicacion_id_Areas_Dep`, `ra_area_departamento_permitida_usuario_gestion` y `areas_depart_radicacion.Registro_Organigrama_Id_Organigrama`.

El área de pertenencia es default prioritario y debe aparecer en `areasIniciales` y `defaults.idArea` solo si está activa, pertenece al organigrama y al alcance efectivo. Si falla, retornar `null`; nunca sustituir por menor ID, primera permitida u otra área. El área principal no elimina las demás permitidas. Frontend no amplía el conjunto; Controller, Service, Repository y POST lo revalidan. Instrumentos y series seleccionables se derivan únicamente de áreas autorizadas.

### 2. Defaults

`create-model` puede retornar:

```text
idOrganigrama, idArea, idInstrumento, idCiclo, idTipoExpediente,
idTipoUnidadDocumental, idFondo, idUnidadConservacion, fechaExtremaInicial
```

Eliminar `idResponsable` de todo el contrato y la implementación: `defaults`, requests, DTOs internos, Services, Repository, OpenAPI, ejemplos y pruebas. Se confirmó que ningún consumidor vigente lo utiliza; no crear compatibilidad, adaptador ni propiedad obsoleta. Cada default debe existir en su colección, estar activo cuando aplique, autorizado, ser compatible con los demás y formar una combinación aceptada por el POST. Para catálogos con atributo de actividad, usar configuración o unicidad compatible; varios candidatos sin regla explícita ⇒ `null`. Para catálogos sin atributo de actividad (`tipoUnidadDocumental` y ciclos compatibles), seleccionar el primer candidato bajo un orden backend explícito y estable. No usar ID fijo, nombre, menor ID ni el orden accidental de BD.

### 3. Instrumentos

Conservar la consulta global para otros consumidores. En creación, devolver solo instrumentos activos, visibles, del organigrama seleccionado, compatibles con el área y con al menos una serie seleccionable. No ofrecer instrumentos de organigramas inactivos o no disponibles en el formulario.

### 4. Series

Contrato existente:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}
```

Controller, Service y Repository validan instrumento, área, autorización, compatibilidad con organigrama y que `serie.idInstrumento = idInstrumento` y `serie.idArea = idArea`. El filtro no puede depender del frontend.

### 5. Subseries

Antes de listar: instrumento existente/visible, serie perteneciente al instrumento y área de la serie autorizada. Retornar solo registros con:

```text
subserie.idInstrumento = idInstrumento solicitado
AND subserie.idSerie = idSerie solicitado
```

Serie ajena o fuera de alcance ⇒ serie no encontrada en ese contexto, sin datos ni filtración de información. En creación/edición validar la tupla `idInstrumento + idSerie + idSubSerie`; nunca solo `idSerie + idSubSerie`.

### 6. Ciclos

Validar instrumento existente, activo y visible; resolver exclusivamente `instrumento → idTipoInstrumento → ciclos`. En el esquema actual `estado_ciclo_archivo = 1` discrimina tipo de instrumento, no un booleano activo. No hardcodear IDs/nombres. Garantizar TRD→ciclo TRD y TVD→ciclo TVD. Instrumento inexistente/no visible ⇒ no encontrado sin exponer ciclos. POST revalida instrumento+ciclo.

### 7. POST: barrera final

No confiar en el frontend ni consultas anteriores. Antes de transacción/consecutivo, validar:

```text
organigrama activo
área del organigrama y alcance efectivo
instrumento activo, visible y del organigrama
serie del instrumento y área
subserie de serie e instrumento
ciclo compatible con tipo de instrumento
unidad válida cuando el tipo de expediente la requiere
```

Resultados: válido `201`; request inválido `400`; área fuera de alcance `403`; referencia inexistente/no visible `404`; clasificación incompatible `422`. Conservar `FOR UPDATE`, transacción, expediente, log, índice XML, rollback y compensación.

### 8. Responsable

El autenticado es creador (`ID_USUARIO_GESTION`), no responsable automático. Contrato canónico:

```text
nombreResponsable: string nullable
identificacionResponsable: string nullable
```

Aplicar `Trim`; guardar los textos o `NULL`. `idResponsable` no se acepta, resuelve, persiste ni documenta. No agregar FK de responsable a `expediente_archivo`. Una relación futura requiere un contrato nuevo, inequívoco y versionado.

### 9. Autocomplete de campos textuales genéricos

Crear una sola ruta:

```http
POST /api/gestion-expedientes/campos/autocomplete
```

Request: `campo` cerrado, `texto` y `limite`. Allowlist inicial: `nombreExpediente→TEMA_EXPEDIENTE`, `aliasExpediente→ALEAS_EXPEDIENTE`, `nombreResponsable→NOMBRE_RESPONSABLE_EXPEDIENTE`, `identificacionResponsable→IDENFICACION_RESPONSABLE_EXPEDIENTE`. Nunca recibir tabla/columna ni reutilizar como contrato `solicitaAutoCompleteTokenExpedienteRadicado`.

Usar consulta parametrizada por prefijo con comodines escapados, mínimo dos caracteres, máximo 10–20 resultados distintos y orden determinista. Restringir por tenant y alcance efectivo de áreas. Para responsable retornar nombre e identificación de la misma fila. La selección es opcional y no impide texto libre o `null`. No registrar texto, nombre ni identificación. Campo no permitido o request inválido ⇒ `400`; acceso fuera de alcance ⇒ `403`; error controlado/sanitizado según estándar transversal.

### 10. Unidad de conservación

Si el tipo de expediente la requiere, exigir unidad activa; aplicar default solo con opción inequívoca. Si no la requiere, default y persistencia pueden ser `null`.

### 11. Compatibilidad transversal

Preservar rutas, permisos, tenant/alias, retención, transacción/consecutivo, log, índice XML/compensación, `RequestId`, observabilidad sanitizada e históricos. No cambiar esquema físico ni datos históricos.

## Documentación propietaria

Actualizar la documentación as-built de cada API en el mismo cambio, no crear documentación paralela:

| API | Prompt propietario | Carpeta fuente | Archivo frontend fuente |
|---|---|---|---|
| create-model y áreas | `PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/` | `06-Documento-Tecnico-Frontend.md` |
| instrumentos | `PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-instrumentos-archivisticos-listado-detalle/` | `06-Documento-Tecnico-Frontend.md` |
| series | `PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/` | `06-Documento-Tecnico-Frontend.md` |
| subseries | `PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-412-instrumentos-subseries/` | `06-Documento-Tecnico-Frontend.md` |
| ciclos | `PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-397-instrumentos-ciclos-archivo/` | `03-Contrato-Api-Frontend.md` |
| autocomplete textual | este `PROMPT-14` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/` | `06-Documento-Tecnico-Frontend.md` |
| POST | `PROMPT-08-BE-CREAR-EXPEDIENTE.md` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/` | `06-Documento-Tecnico-Frontend.md` |

`PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS.md` es estándar transversal, no reemplaza al propietario. Por fila: leer prompt/documentación; actualizar resumen, cambios, funciones, contrato, pruebas, riesgos, diagramas y archivo frontend con firma final, parámetros, jerarquía, errores, ejemplos e invalidaciones; enlazar la fuente desde SCRUM-420 y copiarla después de actualizarla.

## Documentación consolidada SCRUM-420

Crear/actualizar:

```text
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/
01-Resumen.md
02-Modelo-De-Requerimientos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
10-Matriz-Trazabilidad-Apis.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
Referencias-Frontend/
```

Copiar en `Referencias-Frontend/`:

```text
01-SCRUM-400-CreateModel-Areas-Frontend.md
02-SCRUM-395-Instrumentos-Frontend.md
03-SCRUM-396-Series-Por-Area-Frontend.md
04-SCRUM-412-Subseries-Frontend.md
05-SCRUM-397-Ciclos-Frontend.md
06-SCRUM-401-Crear-Expediente-Frontend.md
```

Cada copia lleva ruta fuente, prompt propietario, fecha y API. Create-model/áreas comparten SCRUM-400 y se copian una vez. El autocomplete nuevo se documenta directamente en SCRUM-420 y no genera una copia fuente ficticia. No mover originales ni copiar versiones previas. Fuente exigible ausente ⇒ detener cierre y reportar, sin inventar alternativa. `06` consolida las ocho APIs y enlaza copias. `10` registra `API → prompt → fuente actualizada → copia/no aplica justificado → cambio → E2E → evidencia`. Documentación y copias son criterio de cierre.

## Pruebas obligatorias

Cubrir: global con contexto válido y todas las áreas activas solo del organigrama; restringido con principal+permitidas y rechazo de no autorizadas/otro organigrama; área principal válida como default y área inválida→`null` sin fallback; organigrama activo único y múltiples candidatos activos con `null`; primer candidato compatible y orden estable para `tipoUnidadDocumental` y ciclos, que no exponen atributo de actividad; todo default dentro de su colección; instrumento de otro organigrama/inactivo/sin series; serie de otra área; subserie de otra serie/instrumento o área no autorizada; ciclos TRD/TVD incompatibles; unidad requerida/no requerida; ausencia total de `idResponsable`; creación sin responsable y con textos; autocomplete por cada campo permitido, responsable emparejado, campo inválido, prefijo corto, comodines literales, límite, deduplicación, alcance por áreas y logs/evidencias sin PII; históricos y contrato JSON.

### E2E por API y encadenado

Ejecutar una prueba real individual para cada fila de la matriz normativa y un E2E encadenado en el orden del formulario que use las ocho APIs —incluido autocomplete— y termine creando el expediente. Registrar ruta/parámetros sanitizados, HTTP, código funcional, `RequestId`, fragmento relevante, aserciones y limpieza. Para POST verificar `expediente_archivo`, consecutivo, log e índice XML. Sin E2E aprobado por API no se completa el prompt.

## Orden multi-repositorio

```text
MiApp.DTOs → MiApp.Repository → MiApp.Services → DocuArchi.Api → DocuArchiCore
```

Ejecutar build y pruebas tras actualizar cada dependencia.

## Restricciones

- No duplicar APIs/capacidades ni debilitar alcance; la única API nueva autorizada es el autocomplete textual confirmado por la exploración.
- No aceptar nombres de tabla/columna ni exponer PII en logs, errores o evidencia.
- No hardcodear IDs, nombres o posiciones.
- No corregir históricos automáticamente.
- No mezclar frontend.
- No crear documentación paralela antes de actualizar la propietaria.
- No cerrar con copias faltantes o distintas del contrato implementado.

## Criterio de aceptación

`create-model` no entrega defaults ni opciones que el POST rechace por incompatibilidad. Cada API modificada tiene E2E MySQL individual aprobado, el recorrido encadenado termina en `201`, y documentación propietaria/consolidada/copiada coincide con el contrato final.

## Entregable

Reportar archivos y regla por archivo; contratos finales; builds/pruebas; matriz API→E2E→resultado→evidencia; E2E encadenado; matriz API→prompt→documentación→copia; inventario de originales/copias; riesgos y decisiones pendientes.
