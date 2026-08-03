# PROMPT BE-15 - Indice de homonimia empresarial para terceros remitentes

## ROL ESPERADO

Actua como arquitecto y desarrollador backend senior de DocuArchiCore. Debes implementar una mejora de rendimiento y confiabilidad para la regla configurable de homonimia empresarial de terceros remitentes, manteniendo la arquitectura generica por plantilla/campo/regla.

## CONTEXTO

Este prompt complementa la regla de homonimia empresarial definida para terceros remitentes. La mejora cambia la estrategia de busqueda de candidatos para usar un indice normalizado en base de datos, sin cambiar el contrato funcional de creacion/edicion.

Rutas fisicas canonicas obligatorias:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/
MiApp.Models/Models/Radicacion/PlantillaValidacion/
MiApp.Services/Service/Radicacion/PlantillaValidacion/
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
tests/TramiteDiasVencimiento.Tests/
Tools/e2e-agent/
```

## RESTRICCIONES CRITICAS

- No hardcodear nombres de tablas dinamicas como `destinatario_externo`.
- No hardcodear nombres de campos como `Nombre_Remitente`.
- No hardcodear empresas como `TAX META`, `EMSA` o `PROVENTO`.
- No construir SQL con valores recibidos del frontend.
- Validar todos los identificadores dinamicos contra metadata antes de usarlos.
- Los repositorios deben usar `DapperCrudEngine` y `QueryOptions`.
- Los controladores no deben acceder a SQL ni repositorios directamente; deben delegar en service/use case.
- No ejecutar SQL ni acceder a repositories desde controller.
- Debe delegar a service/use case.
- Si se crea o modifica algun endpoint, el controller debe mantener `[ApiController]`, `[Authorize]` y contrato `AppResponses<T>`.
- Los errores API deben usar `ErrorCatalog`, `ErrorDescriptor` y `ErrorResponseFactory`.
- Los errores hacia frontend deben incluir `requestId`, `Code` y `UserMessage`.
- Prohibido devolver `ex.Message` crudo al frontend.
- No ex.Message crudo hacia frontend.
- Sanitizar errores tecnicos.
- Sanitizacion de mensaje tecnico.
- Sanitizacion de errores tecnicos.
- Prohibido registrar tokens, passwords, connection strings, contenido documental o SQL sensible.
- No aceptar estados parciales entre tercero e indice.

## Rutas canonicas esperadas

- Controller API: `DocuArchi.Api/Controllers/Radicacion/PlantillaValidacion/`
- Services: `MiApp.Services/Service/Radicacion/PlantillaValidacion/`
- Repository: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/`
- Models: `MiApp.Models/Models/Radicacion/PlantillaValidacion/`
- DTOs si aplica: `MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/`
- Tests backend: `tests/TramiteDiasVencimiento.Tests/`
- SQL arquitectura: `Docs/Architecture/Radicacion/TercerosRemitentes/Sql/`

## DOCUMENTACION TECNICA

Actualizar documentacion existente y crear la carpeta tecnica de esta mejora si no existe:

`Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-indice-homonimia-tercero/`

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-indice-homonimia-tercero/
```

Archivos minimos:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `05-Pruebas.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Tambien ubicar y actualizar documentacion existente relacionada con SCRUM-357/SCRUM-359. Si la ruta no existe, solicitarla antes de cerrar.

Documentar funciones nuevas o modificadas con parametros, retorno, errores y efectos transaccionales.

## Objetivo

Mover la busqueda de candidatos homonimos lo mas cerca posible de la base de datos usando una tabla indice normalizada consultable:

`ra_tercero_homonimia_indice`

La regla `HOMONIMIA_NOMBRE_EMPRESARIAL` no debe depender funcionalmente de traer los primeros `1000` registros genericos y normalizarlos en memoria. La busqueda debe hacerse por igualdad sobre una llave normalizada calculada con el mismo normalizador de la regla.

## Contexto funcional

Existe una regla de homonimia empresarial que permite registrar un tercero si el usuario revisa y confirma los candidatos detectados.

Ejemplos esperados:

- `TAX META S.A.` y `TAX META` deben ser homonimos.
- `EMSA S.A.` y `EMSA` deben ser homonimos.
- `PROVENTO S.A.S` y `PROVENTO S.A.` deben ser homonimos.

La regla debe aplicar a cualquier nombre empresarial, no a nombres fijos.

## Problema a corregir

La estrategia anterior puede hacer esto:

1. Consultar registros con campo no vacio.
2. Limitar a `CandidateLimit = 1000`.
3. Normalizar/comparar en memoria.

Ese enfoque puede generar falsos negativos si el candidato homonimo real queda fuera de los primeros 1000 registros.

## Politica requerida

Para reglas de homonimia empresarial:

1. Resolver la regla desde configuracion, no desde codigo hardcodeado.
2. Calcular `valor_normalizado` con el normalizador configurado.
3. Consultar candidatos por igualdad sobre `valor_normalizado`.
4. Limitar solo despues de filtrar por llave normalizada.
5. Hidratar los datos visibles del candidato usando metadata validada.
6. No permitir guardado silencioso si la validacion de duplicidad/homonimia no esta disponible.

Consulta esperada:

```sql
WHERE plantilla_validacion_id_plantilla_validacion = @idPlantilla
  AND id_campo_plantilla = @idCampo
  AND codigo_regla = @codigoRegla
  AND valor_normalizado = @valorNormalizado
  AND activo = 1
  AND id_registro <> @idRegistroActual
LIMIT @maxCandidatesToReturn
```

## Tabla indice

Usar la tabla definida en:

`Docs/Architecture/Radicacion/TercerosRemitentes/Sql/002-ra-tercero-homonimia-indice-mysql51.sql`

La tabla debe guardar una fila vigente por:

- plantilla de validacion
- campo de plantilla
- regla
- registro dinamico

El backend debe hacer upsert de esa fila cuando se crea o edita un tercero, y debe desactivarla cuando el tercero se elimina o queda inactivo.

## Componentes backend sugeridos

Crear modelos en `MiApp.Models`:

- `TerceroHomonimiaIndiceEntry`
- `TerceroHomonimiaIndiceLookupRequest`
- `TerceroHomonimiaIndiceLookupResult`

Crear repositorio en `MiApp.Repository`:

- `ITercerosHomonimiaIndiceRepository`
- `TercerosHomonimiaIndiceRepository`

Metodos minimos:

- `BuscarPorValorNormalizadoAsync(...)`
- `UpsertAsync(...)`
- `DesactivarAsync(...)`
- `BuscarPorRegistroAsync(...)`

Crear servicio en `MiApp.Services`:

- `ITercerosHomonimiaIndiceService`
- `TercerosHomonimiaIndiceService`

Responsabilidades:

- resolver las reglas activas de homonimia
- calcular la llave normalizada con el mismo normalizador del motor de duplicidad
- consultar el indice
- mantener el indice despues de crear/editar/eliminar
- exponer una operacion interna de reconstruccion/backfill idempotente

Registrar dependencias en el extension method existente de servicios de terceros/plantilla. No registrar manualmente en controladores.

Si se expone un endpoint operativo para backfill o diagnostico:

- usar controller canonico bajo `DocuArchi.Api/Controllers/Radicacion/PlantillaValidacion/`
- ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- Toda API nueva debe ubicarse en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- mantener `[ApiController]`
- mantener `[Authorize]`
- responder con `AppResponses<T>`
- documentar en Swagger/OpenAPI
- documentar contrato en `05-Contratos-Api.md`
- no exponer valores normalizados completos si pueden ser sensibles

## Integracion con el motor de duplicidad

Modificar el flujo de `TercerosDuplicidadValidacionService` para que, cuando la regla sea de homonimia empresarial indexada, use el indice en vez de `BuscarCandidatosAsync` generico.

No hardcodear:

- `destinatario_externo`
- `Nombre_Remitente`
- nombres de columnas concretas
- ids concretos de plantilla o script

La regla debe seguir viniendo de:

- `ra_tercero_regla_duplicidad`
- `ra_tercero_regla_duplicidad_campo`
- metadata de plantilla/campos

## Confirmacion de homonimia

Mantener validacion estricta:

- Si `Homonimia.CandidatosRevisados` viene null o vacio, responder `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
- Si se envia un candidato que no pertenece a los candidatos detectados, responder `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
- Si los candidatos revisados corresponden a los detectados, permitir persistir y responder `TERCEROS_HOMONIMIA_CONFIRMADA`.
- "Corresponden" significa igualdad exacta de conjuntos: mismos ids, sin faltantes, extras ni duplicados.
- Recalcular candidatos al confirmar. Si cambiaron, retornar otra vez `TERCEROS_HOMONIMIA_REQUIERE_REVISION` y no persistir.
- Asociar la revision a un token/hash opaco calculado por backend sobre regla, contexto e ids ordenados; el frontend solo lo conserva y reenvia.
- Si los candidatos coincidentes superan el maximo retornable, no aceptar confirmacion parcial: paginar la revision completa o bloquear con error controlado.

## Mantenimiento del indice

## Atomicidad transaccional

Las operaciones online de usuario deben ser atomicas entre la tabla dinamica del tercero y `ra_tercero_homonimia_indice`.

Crear, editar y eliminar/desactivar deben ejecutarse dentro de la misma transaccion de base de datos:

- Si se crea el tercero pero falla el upsert del indice, hacer rollback completo.
- Si se edita el tercero pero falla la actualizacion del indice, hacer rollback completo.
- Si se elimina/desactiva el tercero pero falla la desactivacion del indice, hacer rollback completo.
- Si falla la validacion de homonimia antes de persistir, no modificar ninguna tabla.

No aceptar estados parciales donde el tercero queda persistido y el indice queda desactualizado.

En creacion:

1. Persistir tercero.
2. Calcular llave normalizada para reglas activas.
3. Insertar/actualizar fila de indice.

En edicion:

1. Validar homonimia contra el indice excluyendo el registro actual.
2. Persistir cambios.
3. Recalcular y actualizar la fila de indice.

En eliminacion o desactivacion:

1. Desactivar la fila de indice asociada al registro.

En reconstruccion:

1. Leer registros reales por plantilla/campo configurado.
2. Calcular llave normalizada en backend.
3. Upsert idempotente.
4. Marcar como inactivos los registros que ya no existan o no tengan valor normalizable.

La reconstruccion historica no debe ejecutarse como una sola transaccion gigante. Debe procesarse por lotes:

1. Leer un lote.
2. Calcular normalizados.
3. Hacer upsert/desactivacion del lote.
4. Commit del lote.
5. Registrar avance y evidencia.

El backfill debe ser idempotente para poder reintentarse sin duplicar filas ni corromper el indice.

Antes de activar la regla indexada en produccion, debe existir una carga historica inicial exitosa o la regla debe permanecer desactivada. Si la regla esta activa y el indice requerido no esta disponible, crear/editar debe responder error controlado y no persistir.

## Ciclo de vida, configuracion y consistencia

- Reactivar un tercero exige recalcular su llave, validar homonimia y reactivar el indice en la misma transaccion.
- Si el valor participante queda null, vacio o no normalizable, desactivar la fila vigente del indice.
- Activar una regla exige backfill completo y verificado antes de habilitar su lectura.
- Desactivar una regla debe desactivar o excluir inequivocamente todas sus filas indexadas.
- Cambiar campo, metadata o normalizador exige versionar la llave o reconstruir las filas afectadas antes de leer con la nueva configuracion.
- Extraer un unico servicio de normalizacion compartido por validacion, mantenimiento online y backfill; se prohibe duplicar algoritmos entre componentes.
- Incorporar reconciliacion idempotente que detecte y repare terceros activos sin indice, indices huerfanos, filas inactivas incorrectas y valores desactualizados.
- Publicar metricas sanitizadas de esas inconsistencias y del ultimo backfill/reconcile exitoso.

## Transaccion y concurrencia

El service/use case es propietario de una unidad de trabajo explicita. El repositorio del
tercero y el repositorio del indice deben recibir y reutilizar la misma conexion y transaccion;
no se acepta atomicidad simulada mediante dos llamadas que abren conexiones independientes.

Antes del commit se debe revalidar la llave normalizada con el aislamiento o bloqueo soportado
por la base. Dos solicitudes concurrentes equivalentes no pueden persistir sin que al menos la
posterior observe el candidato vigente y complete el flujo de revision. Agregar proteccion para
que solo un backfill o reconciliacion de la misma regla/contexto se ejecute simultaneamente.

## Despliegue y rollback

1. Crear tabla y contratos de indice sin activar su lectura.
2. Desplegar mantenimiento transaccional en crear, editar, eliminar/desactivar y reactivar.
3. Ejecutar backfill por lotes con checkpoints, conteos y reintentos.
4. Reconciliar tabla real contra indice y exigir cero inconsistencias criticas.
5. Activar lectura indexada por regla mediante configuracion reversible.
6. En rollback, desactivar la lectura indexada sin detener la escritura/mantenimiento del indice.

Si se expone backfill o reconciliacion por API, exigir permiso administrativo especifico,
auditoria, idempotencia, exclusion de ejecuciones concurrentes y respuestas sanitizadas.

## Observabilidad

Agregar logs estructurados sin exponer datos sensibles completos:

- `terceros_homonimia_index_lookup`
- `terceros_homonimia_index_upsert`
- `terceros_homonimia_index_deactivate`
- `terceros_homonimia_index_backfill`

Campos sugeridos:

- `requestId`
- `usuarioId`
- `idScript`
- `idPlantillaValidacion`
- `idCampoPlantilla`
- `codigoRegla`
- `valorHash`
- `candidateCount`
- `elapsedMs`
- `durationMs`
- `errorCode`
- `metaStatus`

Evitar loguear el nombre empresarial completo si puede considerarse dato sensible.

Prohibido loguear tokens, passwords, connection strings, contenido documental o SQL sensible.

## PRUEBAS OBLIGATORIAS

Ejecutar y dejar evidencia de:

- build del backend impactado
- pruebas unitarias del servicio de duplicidad/homonimia
- pruebas focales de repositorio del indice
- pruebas transaccionales crear/editar/eliminar
- prueba de regresion donde el candidato queda despues de los primeros 1000 de la estrategia anterior
- E2E real de creacion/confirmacion/limpieza
- E2E real en `Tools/e2e-agent/` o justificacion formal si no se puede ejecutar

## Criterios de aceptacion

- La busqueda de homonimia empresarial se hace por igualdad sobre `valor_normalizado`.
- `CandidateLimit = 1000` no es una proteccion funcional para homonimia.
- El limite de candidatos solo limita la cantidad retornada despues de filtrar por llave.
- La implementacion sigue siendo generica por regla/campo/plantilla.
- No hay SQL dinamico construido con valores recibidos del frontend.
- Los identificadores dinamicos se validan contra metadata antes de usarse.
- El indice se actualiza en crear, editar y eliminar/desactivar.
- Crear, editar y eliminar/desactivar son atomicos entre tercero e indice.
- El backfill historico se ejecuta por lotes, con commits parciales e idempotencia.
- La regla indexada no se activa sin carga historica inicial o mecanismo equivalente validado.
- Si el servicio de duplicidad/homonimia requerido no esta disponible, crear/editar responde error controlado y no persiste.
- Las pruebas cubren el caso donde el homonimo quedaria fuera de los primeros 1000 registros en la estrategia anterior.

## ENTREGABLE FINAL

Entregar:

- cambios de codigo por capa
- script SQL aplicado o pendiente de aplicar
- evidencia de build y pruebas
- evidencia de E2E real
- documentacion tecnica actualizada
- riesgos residuales y pasos de despliegue/backfill
