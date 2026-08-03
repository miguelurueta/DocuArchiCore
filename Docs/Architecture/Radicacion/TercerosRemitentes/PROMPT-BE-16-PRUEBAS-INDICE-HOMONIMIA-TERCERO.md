# PROMPT BE-16 - Pruebas reales y regresion del indice de homonimia empresarial

## ROL ESPERADO

Actua como QA automation engineer y backend developer senior. Debes crear pruebas automatizadas que demuestren que la regla de homonimia empresarial no depende de muestreo en memoria y que el usuario solo puede confirmar homonimia despues de revisar candidatos validos.

## CONTEXTO

Este prompt valida la implementacion del indice `ra_tercero_homonimia_indice` para la regla de homonimia empresarial de terceros remitentes. Debe probar el contrato API, la consistencia transaccional, el backfill historico y el flujo real E2E.

Rutas fisicas canonicas obligatorias:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/
tests/TramiteDiasVencimiento.Tests/
Tools/e2e-agent/
```

## RESTRICCIONES CRITICAS

- No usar mocks para reemplazar las pruebas E2E reales solicitadas.
- No dejar datos basura en base de datos.
- No imprimir ni guardar tokens, passwords, connection strings, contenido documental o SQL sensible.
- No registrar `ex.Message` crudo hacia frontend ni en evidencia publica.
- No ex.Message crudo hacia frontend.
- Los errores API deben incluir `requestId`, `Code` y `UserMessage`.
- Si se toca controller, mantener `[ApiController]`, `[Authorize]` y `AppResponses<T>`.
- Los controladores no deben consultar repositorios ni SQL directamente.
- No ejecutar SQL ni acceder a repositories desde controller.
- Debe delegar a service/use case.
- Los repositorios deben usar `DapperCrudEngine` y `QueryOptions`.
- Las pruebas deben validar estado final en base de datos cuando se pruebe atomicidad.
- No hardcodear empresas como unica condicion de negocio; los nombres de prueba son datos, no regla.

## Rutas canonicas esperadas

- Tests backend: `tests/TramiteDiasVencimiento.Tests/`
- E2E/reportes: `Tools/e2e-agent/reports/terceros-homonimia-indice-live/`
- Controller API si se modifica: `DocuArchi.Api/Controllers/Radicacion/PlantillaValidacion/`
- Services: `MiApp.Services/Service/Radicacion/PlantillaValidacion/`
- Repository: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/`
- SQL arquitectura: `Docs/Architecture/Radicacion/TercerosRemitentes/Sql/`

## DOCUMENTACION TECNICA

Actualizar documentacion existente y crear/actualizar:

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

Tambien ubicar y actualizar documentacion existente relacionada con SCRUM-357/SCRUM-359. Documentar funciones nuevas o modificadas con parametros, retorno, errores y efectos transaccionales.

## Objetivo

Probar la fortaleza de la regla `HOMONIMIA_NOMBRE_EMPRESARIAL` usando el indice `ra_tercero_homonimia_indice`.

Las pruebas deben entregar evidencia al final:

- candidatos usados
- nombre base
- nombre variante
- resultado esperado
- codigo de respuesta
- codigo funcional
- ids creados
- limpieza ejecutada

## Pruebas unitarias requeridas

Agregar pruebas para el servicio de duplicidad/homonimia:

1. Cuando existe indice y hay candidato con la misma llave normalizada, retorna homonimia.
2. Cuando no existe candidato con la misma llave normalizada, retorna ok.
3. Cuando el registro actual se edita, excluye su propio `id_registro`.
4. Cuando el indice no esta disponible para una regla activa de homonimia, retorna error controlado y no permite persistir.
5. Cuando `Homonimia.CandidatosRevisados` viene null o vacio, retorna `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
6. Cuando `Homonimia.CandidatosRevisados` trae un candidato no detectado, retorna `400 TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`.
7. Cuando `Homonimia.CandidatosRevisados` coincide con los candidatos detectados, permite persistir.

## Prueba de regresion obligatoria

Crear una prueba que reproduzca el falso negativo de la estrategia anterior:

1. Simular o insertar mas de 1000 registros no coincidentes.
2. Ubicar el candidato homonimo real despues de esos registros segun el orden que usaba la busqueda anterior.
3. Confirmar que la busqueda por indice lo encuentra igualmente porque consulta:

```sql
WHERE valor_normalizado = @valorNormalizado
```

La prueba debe fallar si el flujo vuelve a depender de `CandidateLimit = 1000` antes de normalizar/comparar.

## Pruebas de repositorio requeridas

Validar que el repositorio:

- filtra por `plantilla_validacion_id_plantilla_validacion`
- filtra por `id_campo_plantilla`
- filtra por `codigo_regla`
- filtra por `valor_normalizado`
- filtra por `activo = 1`
- excluye `id_registro` cuando aplica
- aplica `LIMIT` despues del filtro por llave
- no concatena valores de usuario en SQL

## Pruebas de mantenimiento del indice

Crear pruebas para:

- creacion de tercero: inserta fila de indice
- edicion de nombre: actualiza `valor_normalizado`
- edicion sin cambio relevante: conserva una sola fila vigente
- eliminacion/desactivacion: marca indice como inactivo
- reconstruccion/backfill: es idempotente

## Pruebas de atomicidad requeridas

Agregar pruebas transaccionales para garantizar consistencia entre la tabla dinamica del tercero y `ra_tercero_homonimia_indice`:

1. Si falla el upsert del indice durante creacion, el tercero no queda creado.
2. Si falla la actualizacion del indice durante edicion, el tercero conserva sus valores anteriores.
3. Si falla la desactivacion del indice durante eliminacion/desactivacion, el tercero no queda eliminado/desactivado.
4. Si falla la validacion de homonimia antes de persistir, no se modifica ni el tercero ni el indice.

Estas pruebas deben verificar estado final en base de datos, no solo codigos de respuesta.

## Pruebas de backfill historico

El backfill historico debe probarse por lotes:

- procesa un lote y confirma commit del lote
- si un lote falla, los lotes previos quedan consistentes
- reintentar el proceso no duplica filas por la llave unica
- registros eliminados o sin valor normalizable quedan inactivos
- la evidencia final reporta filas leidas, filas insertadas, filas actualizadas, filas inactivadas y errores

## Pruebas adicionales de ciclo de vida y concurrencia

- reactivar recalcula, revalida y activa el indice atomicamente
- cambiar el nombre a null, vacio o no normalizable desactiva la fila previa
- activar regla sin backfill verificado falla de forma controlada
- cambiar normalizador o metadata obliga a versionar/reconstruir antes de leer
- confirmacion con conjunto vacio, parcial, extra o duplicado retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`
- si los candidatos cambian entre revision y confirmacion, retorna una nueva revision y no persiste
- dos creaciones/actualizaciones concurrentes con la misma llave no omiten la revision
- repositorio del tercero e indice comparten conexion y transaccion reales en las pruebas de rollback
- reconciliacion detecta y repara faltantes, huerfanos, inactivos incorrectos y valores desactualizados
- backfill/reconcile concurrente de la misma regla queda rechazado o serializado
- un volumen de coincidencias superior al limite no permite confirmacion parcial
- endpoint operativo, si existe, exige permiso administrativo y no expone datos sensibles
- rollback de lectura indexada conserva el mantenimiento del indice

## E2E real requerido

Crear o actualizar pruebas E2E reales contra API y base de datos de prueba.

Flujo minimo:

1. Seleccionar o crear un tercero base empresarial con sufijo juridico o sigla, por ejemplo:
   - `TAX META S.A.`
   - `EMSA S.A.`
   - `PROVENTO S.A.S`
2. Asegurar que el indice tenga la fila normalizada.
3. Intentar crear variante sin sufijo o con sufijo equivalente.
4. Esperar respuesta de homonimia:
   - HTTP `409` o codigo funcional equivalente del contrato vigente.
   - candidato detectado con id real.
5. Reintentar con confirmacion y `Homonimia.CandidatosRevisados`.
6. Esperar persistencia exitosa y codigo `TERCEROS_HOMONIMIA_CONFIRMADA`.
7. Limpiar los registros creados por la prueba y sus filas de indice.

## Evidencia final requerida

Generar un archivo JSON de resumen en la carpeta de reportes E2E, por ejemplo:

`Tools/e2e-agent/reports/terceros-homonimia-indice-live/summary.json`

El JSON debe incluir:

- ambiente
- fecha/hora
- idScript
- idPlantillaValidacion
- codigoRegla
- candidatos reales consultados
- payload resumido
- resultado sin confirmacion
- resultado con confirmacion
- ids creados
- estado de limpieza

No incluir secretos, tokens, connection strings ni passwords.

## Contrato API y Swagger

Si las pruebas requieren ajustar endpoints o respuestas:

- mantener contrato `AppResponses<T>`
- conservar `[ApiController]` y `[Authorize]`
- ruta fisica canonica del controller: `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`
- Toda API nueva debe ubicarse en `DocuArchi.Api/Controllers/<Dominio>/<Componente>/`.
- documentar en Swagger/OpenAPI
- documentar request/response/error en `05-Contratos-Api.md`
- documentar impacto frontend en `06-Documento-Tecnico-Frontend.md`
- usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion de errores
- Sanitizacion de mensaje tecnico.
- Sanitizacion de errores tecnicos.

## Observabilidad requerida

La evidencia y logs de pruebas deben poder correlacionarse con:

- `requestId`
- `usuarioId`
- `durationMs`
- `errorCode`
- `metaStatus`

## PRUEBAS OBLIGATORIAS

Ejecutar y reportar:

- build del backend impactado
- pruebas unitarias
- pruebas focales de servicio/repositorio
- pruebas de atomicidad
- pruebas de backfill por lotes
- E2E real con API y base de datos de prueba
- E2E real en `Tools/e2e-agent/` o justificacion formal si no se puede ejecutar

## Criterios de aceptacion

- Las pruebas demuestran que el homonimo no se pierde aunque existan mas de 1000 registros no coincidentes.
- La evidencia final muestra candidatos reales con nombres empresariales que incluyan `S.A.`, `S.A.S`, siglas o sufijos equivalentes.
- La confirmacion sin candidatos falla.
- La confirmacion con candidato invalido falla.
- La confirmacion con candidato valido persiste.
- La limpieza deja la base sin registros basura de la prueba.
- Las operaciones online son atomicas entre tercero e indice.
- El backfill historico es idempotente y por lotes.

## ENTREGABLE FINAL

Entregar:

- lista de pruebas ejecutadas
- comandos ejecutados
- resultado de build
- resultado unit/focal/E2E
- archivo JSON de evidencia
- ids creados y limpieza realizada
- documentacion tecnica actualizada
- riesgos residuales
