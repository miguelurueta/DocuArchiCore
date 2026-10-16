# PROMPT-14-BE-CORRECCION-DEFAULTS-DEPENDENCIAS-CREACION

## Objetivo

Corregir quirúrgicamente las APIs backend existentes que participan en la creación de expedientes, alineando `create-model`, los catálogos dependientes y el POST con las relaciones reales entre organigrama, área, instrumento, ciclo, serie y subserie.

No reconstruir capacidades ya implementadas ni crear rutas duplicadas.

## Contexto obligatorio

Leer completamente antes de modificar código:

```text
Docs/Architecture/Expediente/Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md
Docs/Architecture/Expediente/Exploracion/FLUJO-TECNICO-CREACION-EXPEDIENTE.md
```

Inspeccionar el código as-built en:

```text
MiApp.DTOs
MiApp.Repository
MiApp.Services
DocuArchi.Api
DocuArchiCore
```

Las APIs, controllers, services, repositories, seguridad, retención, transacción, log e índice XML ya existen. Implementar solamente las diferencias confirmadas por la exploración.

## APIs en alcance

| API existente | Corrección requerida |
|---|---|
| `GET /api/gestion-expedientes/create-model` | Defaults completos, deterministas y compatibles; retirar `idResponsable` del default |
| `GET /api/estructura-organica/areas?organigramaId={id}` | Preservar y verificar el alcance efectivo de áreas según el tipo de usuario |
| `GET /api/instrumentos-archivisticos` | Permitir contexto por organigrama para devolver instrumentos seleccionables en creación |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series` | Recibir `areaId` y filtrar por instrumento + área + alcance |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` | Validar instrumento + serie antes de listar subseries |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` | Garantizar ciclos compatibles con el tipo del instrumento |
| `POST /api/gestion-expedientes` | Aplicar las mismas relaciones y corregir la semántica del responsable |

## Matriz de trazabilidad obligatoria

Usar esta matriz como índice normativo. Antes de modificar cada API, leer completamente la sección de exploración indicada. La fila solo resume la regla y no sustituye el contenido de la exploración.

| API | Sección exacta de `Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md` | Regla obligatoria | Evidencia E2E mínima |
|---|---|---|---|
| `GET /api/gestion-expedientes/create-model` | **Contrato objetivo de defaults**, **Política propuesta para los defaults** y **Coherencia requerida para instrumentos** | Entregar defaults deterministas, presentes en sus catálogos y compatibles; excluir `idResponsable` | Defaults pertenecen a las colecciones; área de pertenencia válida es el default; combinación aceptada por el POST |
| `GET /api/estructura-organica/areas?organigramaId={id}` | **Alcance de áreas permitidas** | Usuario restringido ve área principal + permitidas dentro del organigrama; manager global ve áreas activas del organigrama | Inclusión del área principal y permitidas; exclusión de área no autorizada y de otro organigrama |
| `GET /api/instrumentos-archivisticos` | **Contradicción entre instrumentos globales y creación** y **Coherencia requerida para instrumentos** | Para creación, incluir solo instrumentos activos, compatibles con organigrama/área y con series seleccionables | Incluir instrumento utilizable; excluir instrumento de otro organigrama, organigrama inactivo o sin series |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}` | **Modelo relacional real** y **Alcance de áreas permitidas** | Serie pertenece simultáneamente al instrumento y al área autorizada | Incluir serie válida; excluir serie de otra área; rechazar área no autorizada |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` | **Dependencia y validación de subseries** | La serie pertenece al instrumento y a un área autorizada; listar solo subseries del instrumento + serie | Caso válido; serie ajena al instrumento; serie en área no autorizada |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` | **Dependencia y validación de ciclos** | Resolver instrumento → `idTipoInstrumento` → ciclos compatibles | Instrumento TRD, instrumento TVD e instrumento inexistente/no visible |
| `POST /api/gestion-expedientes` | **POST como barrera final de integridad** y **Conclusión sobre responsable** | Revalidar toda la jerarquía; separar creador de responsable; preservar transacción existente | `201` válido; `400/403/404/422`; responsable ausente/textual; persistencia, log, consecutivo e índice XML |

Ninguna fila puede considerarse completada sin implementación verificada, prueba E2E individual y evidencia reproducible. El entregable final debe conservar esta misma correspondencia API → exploración → regla → E2E.

## Objetivo específico de documentación por API

Las APIs corregidas ya fueron implementadas por prompts anteriores. Antes de cambiar una API, localizar su documentación as-built y tratarla como documentación propietaria: debe actualizarse en el mismo cambio, no reemplazarse por documentación paralela.

| API | Prompt de implementación propietario | Documentación técnica existente que debe actualizarse | Archivo frontend fuente que debe copiarse a la documentación de SCRUM-420 |
|---|---|---|---|
| `GET /api/gestion-expedientes/create-model` | `PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/` | `SCRUM-400-catalogos-expediente/06-Documento-Tecnico-Frontend.md` |
| `GET /api/estructura-organica/areas?organigramaId={id}` | `PROMPT-07-BE-CREATE-MODEL-CATALOGOS-EXPEDIENTE.md` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-400-catalogos-expediente/` | `SCRUM-400-catalogos-expediente/06-Documento-Tecnico-Frontend.md` |
| `GET /api/instrumentos-archivisticos` | `PROMPT-02-BE-INSTRUMENTOS-ARCHIVISTICOS-LISTADO-DETALLE.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-395-instrumentos-archivisticos-listado-detalle/` | `SCRUM-395-instrumentos-archivisticos-listado-detalle/06-Documento-Tecnico-Frontend.md` |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}` | `PROMPT-03-BE-INSTRUMENTOS-SERIES-POR-AREA.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-396-instrumentos-series/` | `SCRUM-396-instrumentos-series/06-Documento-Tecnico-Frontend.md` |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` | `PROMPT-11-BE-SUBSERIES-Y-CIERRE-CONTRATO-FRONTEND.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-412-instrumentos-subseries/` | `SCRUM-412-instrumentos-subseries/06-Documento-Tecnico-Frontend.md` |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` | `PROMPT-04-BE-INSTRUMENTOS-CICLOS-ARCHIVO.md` | `Docs/GestionDocumental/InstrumentosArchivisticos/Core/SCRUM-397-instrumentos-ciclos-archivo/` | `SCRUM-397-instrumentos-ciclos-archivo/03-Contrato-Api-Frontend.md` |
| `POST /api/gestion-expedientes` | `PROMPT-08-BE-CREAR-EXPEDIENTE.md` | `Docs/GestorDocumental/Expedientes/Core/SCRUM-401-crear-expediente/` | `SCRUM-401-crear-expediente/06-Documento-Tecnico-Frontend.md` |

`PROMPT-10-BE-CONTRATOS-OBSERVABILIDAD-PRUEBAS.md` se conserva como estándar transversal de contrato, errores, observabilidad y documentación; no reemplaza al prompt propietario de cada API.

Para cada fila se debe:

1. leer el prompt propietario y su documentación técnica completa;
2. actualizar en la carpeta original `01-Resumen.md`, cambios técnicos, funciones, contrato API, pruebas, riesgos y diagramas que hayan quedado afectados;
3. actualizar el archivo frontend original con la firma final, parámetros, jerarquía de selección, códigos HTTP, ejemplos y reglas de invalidación;
4. registrar en la documentación de SCRUM-420 un vínculo hacia la fuente original actualizada;
5. copiar el archivo frontend fuente a la carpeta consolidada definida más adelante, preservando trazabilidad de origen.

## Correcciones obligatorias

### 1. Contexto inicial

Separar las responsabilidades de:

```text
AuthorizationScope
InitialExpedienteContext
```

Resolver el contexto inicial desde el área principal real del usuario y su organigrama. Validar estado activo y alcance autorizado.

No usar `AuthorizedAreaIds.FirstOrDefault()` como área principal. Para un manager global, `GLOBAL` no significa que el organigrama y el área inicial deban ser `null`.

El organigrama activo único puede utilizarse como fallback solamente cuando no exista contexto personal y la unicidad esté demostrada.

#### Alcance efectivo de áreas

Implementar o preservar esta regla obligatoria:

```text
Usuario restringido:
áreas visibles = áreas activas del organigrama
               ∩ (área principal + áreas explícitamente permitidas)

Manager global:
áreas visibles = áreas activas del organigrama seleccionado
```

Fuentes de autorización:

```text
remit_dest_interno.Areas_Dep_Radicacion_id_Areas_Dep
ra_area_departamento_permitida_usuario_gestion
areas_depart_radicacion.Registro_Organigrama_Id_Organigrama
```

El área de pertenencia registrada para el usuario es el default prioritario. Debe incluirse en `areasIniciales` y asignarse a `defaults.idArea` cuando:

- esté activa;
- pertenezca al organigrama seleccionado;
- forme parte del alcance efectivo del usuario.

Si incumple alguna condición, `defaults.idArea` debe ser `null`. No sustituirla por el menor ID, la primera área permitida ni otra selección arbitraria.

El área principal válida no elimina las demás áreas permitidas. El frontend no puede ampliar este conjunto. Controller, Service, Repository y `POST /api/gestion-expedientes` deben validar nuevamente el área efectiva.

Las series y los instrumentos seleccionables para creación deben derivarse exclusivamente de áreas pertenecientes a este conjunto autorizado.

### 2. Defaults de `create-model`

El contrato debe poder retornar:

```text
idOrganigrama
idArea
idInstrumento
idCiclo
idTipoExpediente
idTipoUnidadDocumental
idFondo
idUnidadConservacion
fechaExtremaInicial
```

Eliminar `idResponsable` exclusivamente de `defaults`.

Cada default debe:

- existir en una colección de la misma respuesta;
- estar activo cuando corresponda;
- pertenecer al alcance autorizado;
- ser compatible con los demás defaults;
- formar una combinación aceptada por `POST /api/gestion-expedientes`.

No seleccionar por ID fijo, nombre, posición, orden de base de datos ni `FirstOrDefault()` sin unicidad demostrada. Si existen varios candidatos sin configuración o regla explícita, devolver `null`.

### 3. Instrumentos seleccionables

Conservar la consulta global para consumidores que la necesiten. En el contexto de creación, devolver solamente instrumentos que:

- estén activos;
- pertenezcan al organigrama seleccionado;
- sean visibles para el usuario;
- sean compatibles con el área;
- tengan al menos una serie seleccionable.

No mostrar como seleccionable un instrumento perteneciente a un organigrama inactivo o no disponible en el formulario.

### 4. Series por área

Corregir el contrato existente:

```http
GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}
```

Validar en Controller, Service y Repository:

```text
idInstrumento válido
idArea válida
área autorizada
instrumento compatible con el organigrama
serie.idInstrumento = idInstrumento
serie.idArea = idArea
```

El filtro de área no puede quedar exclusivamente en el frontend.

### 5. Subseries

Aplicar la regla documentada en `Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md`, sección **Dependencia y validación de subseries**.

Antes de listar subseries, demostrar que:

- el instrumento existe y es visible;
- la serie pertenece al instrumento solicitado;
- el área de la serie forma parte del alcance efectivo del usuario.

Después, listar subseries mediante:

```text
idInstrumento + idSerie
```

La consulta debe retornar exclusivamente registros donde:

```text
subserie.idInstrumento = idInstrumento solicitado
AND subserie.idSerie = idSerie solicitado
```

No aceptar una subserie validada únicamente por `idSerie + idSubSerie`. Si la serie pertenece a otro instrumento o queda fuera del alcance, responder como serie no encontrada dentro del contexto solicitado, sin devolver subseries ni revelar información ajena.

En los lookups de creación y edición, validar la tupla completa:

```text
idInstrumento + idSerie + idSubSerie
```

### 6. Ciclos

Aplicar la regla documentada en `Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md`, sección **Dependencia y validación de ciclos**.

Conservar la resolución contextual:

```text
instrumento → idTipoInstrumento → ciclos compatibles
```

Antes de consultar ciclos, verificar que el instrumento exista, esté activo y sea visible dentro del alcance. Después, usar exclusivamente su `idTipoInstrumento` para consultar los ciclos.

No interpretar `estado_ciclo_archivo = 1` como estado booleano activo; en el esquema vigente funciona como discriminador del tipo de instrumento.

No hardcodear IDs ni nombres de ciclos. Garantizar al menos:

```text
TRD → ciclo compatible con TRD
TVD → ciclo compatible con TVD
```

Un instrumento inexistente o no visible debe responder como no encontrado y no debe exponer ciclos. `POST /api/gestion-expedientes` debe volver a validar la compatibilidad entre instrumento y ciclo.

### 7. Integridad del `POST /api/gestion-expedientes`

Aplicar la regla documentada en `Exploracion/DEFAULTS-CREATE-MODEL-RESPONSABLE.md`, sección **POST como barrera final de integridad**.

El POST no puede confiar en el estado del frontend ni en consultas previas. Antes de iniciar la transacción debe revalidar:

```text
organigrama activo
área perteneciente al organigrama y al alcance efectivo
instrumento activo, visible y perteneciente al organigrama
serie perteneciente al instrumento y al área
subserie perteneciente a la serie y al instrumento
ciclo compatible con el tipo del instrumento
unidad válida cuando el tipo de expediente la requiere
```

Resultados mínimos:

```text
combinación válida                 → 201
área fuera del alcance             → 403
referencia inexistente/no visible  → 404
clasificación incompatible         → 422
request inválido                   → 400
```

Ejecutar estas validaciones antes de adquirir el consecutivo y escribir. Conservar sin regresiones la transacción, el bloqueo `FOR UPDATE`, el expediente, el log, el índice XML, el rollback y la compensación.

### 8. Responsable

El usuario autenticado sigue siendo el creador persistido en `ID_USUARIO_GESTION`; no debe convertirse automáticamente en responsable.

Eliminar la asignación automática de `idResponsable` en `create-model`.

El contrato canónico debe aceptar:

```text
nombreResponsable: string nullable
identificacionResponsable: string nullable
```

Normalizar mediante `Trim`. Si se mantiene temporalmente `idResponsable`:

- solo ID: resolver y persistir snapshot textual;
- solo textos: persistir los textos;
- ID y textos: rechazar por ambigüedad;
- ninguno: persistir `NULL`.

No agregar una FK de responsable a `expediente_archivo`.

### 9. Unidad de conservación

- Si el tipo de expediente la requiere, validar una unidad activa.
- Aplicar default solamente cuando exista una opción inequívoca.
- Si no la requiere, el default y el valor persistido pueden ser `null`.

### 10. Compatibilidad

Preservar:

- rutas existentes;
- autorización y permisos;
- aislamiento por tenant y alias;
- cálculo de retención;
- transacción y consecutivo;
- log de expediente;
- índice XML, rollback y compensación;
- `RequestId` y observabilidad sanitizada;
- lectura de expedientes históricos.

No modificar datos históricos ni esquema físico en este cambio.

## Documentación técnica obligatoria de SCRUM-420

Crear o actualizar la documentación consolidada en:

```text
Docs/GestorDocumental/Expedientes/Core/SCRUM-420-correccion-defaults-dependencias-creacion/
```

Contenido mínimo:

```text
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

Copiar dentro de `Referencias-Frontend/` los archivos técnicos frontend de cada API, sin perder su procedencia:

```text
01-SCRUM-400-CreateModel-Areas-Frontend.md
02-SCRUM-395-Instrumentos-Frontend.md
03-SCRUM-396-Series-Por-Area-Frontend.md
04-SCRUM-412-Subseries-Frontend.md
05-SCRUM-397-Ciclos-Frontend.md
06-SCRUM-401-Crear-Expediente-Frontend.md
```

Reglas de copia:

- La copia se obtiene del archivo fuente señalado en la matriz anterior después de actualizarlo.
- `create-model` y áreas comparten el archivo fuente SCRUM-400; se copia una sola vez y debe documentar ambas APIs.
- Cada copia debe iniciar con una nota de procedencia que indique ruta fuente, prompt propietario, fecha de actualización y API cubierta.
- No mover ni eliminar el archivo original.
- No copiar documentación desactualizada antes de aplicar la corrección.
- Si una ruta fuente no existe, detener el cierre y reportar el faltante; no inventar una fuente alternativa.

`06-Documento-Tecnico-Frontend.md` de SCRUM-420 debe consolidar el recorrido completo de las siete APIs y enlazar cada copia de `Referencias-Frontend/`. `10-Matriz-Trazabilidad-Apis.md` debe reproducir la relación:

```text
API
→ prompt propietario
→ documentación fuente actualizada
→ archivo frontend copiado
→ cambio implementado
→ prueba E2E
→ evidencia
```

La documentación técnica y las copias frontend son parte del criterio de cierre, no una actividad opcional posterior.

## Pruebas obligatorias

- Manager global con contexto inicial válido.
- Manager global puede listar todas las áreas activas del organigrama seleccionado, pero no áreas de otro organigrama.
- Usuario restringido recibe su área principal y sus áreas explícitamente permitidas.
- `defaults.idArea` corresponde exactamente al área de pertenencia cuando cumple las reglas de estado, organigrama y autorización.
- Área de pertenencia inválida produce `defaults.idArea = null`, sin fallback arbitrario a otra área permitida.
- Usuario restringido no puede listar ni utilizar un área no permitida.
- Un área permitida de otro organigrama no aparece en el organigrama seleccionado.
- Fallback de organigrama único.
- Múltiples candidatos sin default arbitrario.
- Todo default pertenece a las colecciones retornadas.
- Instrumento de otro organigrama o de organigrama inactivo.
- Instrumento sin series seleccionables.
- Serie de otra área.
- Subserie de otra serie o instrumento.
- Serie válida perteneciente a un área autorizada retorna únicamente sus subseries compatibles.
- Serie perteneciente a otro instrumento responde sin datos y con el error funcional esperado.
- Serie perteneciente a un área no autorizada no expone subseries.
- Ciclo incompatible con TRD/TVD.
- Unidad requerida y no requerida.
- `create-model` sin `idResponsable`.
- Creación sin responsable y con responsable textual.
- Compatibilidad temporal con `idResponsable`.
- Rechazo de ID y textos simultáneos.
- Regresión de registros históricos.
- Contrato JSON e integración.

### E2E obligatorio para cada API actualizada

Toda API cuyo contrato, filtro, validación o comportamiento sea modificado por este prompt debe tener una prueba E2E real e individual contra MySQL. No es suficiente cubrirla indirectamente desde otra prueba ni mediante mocks.

| API actualizada | Evidencia E2E obligatoria |
|---|---|
| `GET /api/gestion-expedientes/create-model` | Defaults completos y compatibles; `defaults.idArea` corresponde al área de pertenencia válida y queda `null` cuando esta incumple la regla |
| `GET /api/estructura-organica/areas?organigramaId={id}` | Usuario restringido ve área principal + permitidas; manager global ve áreas activas del organigrama; áreas no autorizadas u otro organigrama quedan excluidas |
| `GET /api/instrumentos-archivisticos` | Filtro de organigrama y exclusión de instrumentos no seleccionables |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}` | Inclusión de series válidas y rechazo/exclusión de series de otra área |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/series/{idSerie}/subseries` | Subseries compatibles; rechazo E2E de serie ajena al instrumento y de serie ubicada en un área no autorizada |
| `GET /api/instrumentos-archivisticos/{idInstrumento}/ciclos` | Instrumento TRD retorna solo ciclos TRD; instrumento TVD retorna solo ciclos TVD; instrumento inexistente/no visible no expone ciclos |
| `POST /api/gestion-expedientes` | Creación 201 con combinación válida; 403 para área fuera del alcance; 404 para referencia inexistente/no visible; 422 para serie, subserie o ciclo incompatibles; verificación de responsable opcional |

Además de las pruebas individuales, ejecutar un E2E encadenado que recorra las siete APIs en el orden real del formulario y termine creando el expediente.

Cada evidencia debe registrar como mínimo:

- ruta y parámetros utilizados;
- código HTTP;
- código funcional y `RequestId`;
- fragmento relevante de la respuesta;
- aserciones realizadas;
- para el POST, verificación de `expediente_archivo`, consecutivo, log e índice XML;
- limpieza o compensación del dato de prueba.

Si una API actualizada no tiene E2E real ejecutado y aprobado, el prompt no puede marcarse como completado. Una prueba basada únicamente en mocks no satisface este criterio.

## Orden multi-repositorio

```text
MiApp.DTOs
→ MiApp.Repository
→ MiApp.Services
→ DocuArchi.Api
→ DocuArchiCore
```

Ejecutar build y pruebas después de cada actualización de dependencia.

## Restricciones críticas

- No crear APIs duplicadas.
- No reimplementar capacidades existentes.
- No debilitar el scope para admitir combinaciones inválidas.
- No codificar IDs, nombres ni posiciones.
- No corregir datos históricos automáticamente.
- No mezclar cambios de frontend en este prompt.
- No crear documentación paralela sin actualizar primero la documentación propietaria de cada API.
- No cerrar el cambio si falta una copia frontend o si difiere del contrato final implementado.

## Criterio de aceptación

Una respuesta exitosa de `create-model` no contiene defaults ni opciones seleccionables que el POST rechace por incompatibilidad entre organigrama, área, instrumento, ciclo, serie o subserie.

Todas las APIs actualizadas cuentan con prueba E2E real individual aprobada y existe evidencia adicional del recorrido encadenado hasta `POST /api/gestion-expedientes`.

La documentación original de cada API está actualizada y la documentación de SCRUM-420 contiene las seis copias frontend trazables, consistentes con el contrato final y vinculadas con sus pruebas E2E.

## Entregable final

Reportar:

- archivos modificados;
- regla corregida por archivo;
- contrato final de las APIs afectadas;
- pruebas ejecutadas y resultados;
- matriz API actualizada → prueba E2E → resultado → evidencia;
- evidencia del E2E encadenado;
- matriz API → prompt propietario → documentación actualizada → copia frontend;
- inventario de archivos técnicos originales actualizados;
- inventario de copias creadas en `Referencias-Frontend/`;
- riesgos o decisiones pendientes.
