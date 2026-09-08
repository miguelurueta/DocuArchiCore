# PROMPT BE-17 - Edicion parcial y validacion selectiva de reglas de tercero

## ROL ESPERADO

Actua como arquitecto senior .NET y desarrollador backend de DocuArchiCore. Debes ajustar el flujo de edicion de terceros/remitentes para que las reglas configurables de duplicidad y homonimia se evaluen solo cuando cambian campos participantes de cada regla, respetando Controller -> Service -> Repository, `AppResponses<T>`, seguridad por claims/permisos, `DapperCrudEngine`, `QueryOptions`, ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, sanitizacion de errores, Swagger/OpenAPI, extension method modular de DI, pruebas unitarias, E2E real y documentacion enterprise.

## CONTEXTO

En edicion de terceros, el sistema puede recibir un payload parcial o un payload completo desde frontend. El backend no debe asumir que todos los campos enviados fueron modificados. Debe cargar el estado actual del tercero, comparar valores actuales contra valores nuevos y ejecutar solo las reglas cuyos campos participantes realmente cambiaron.

Caso motivador:

- El tercero actual tiene nombre, identificacion y correo.
- El usuario solo cambia `correo_electronico`.
- Si el correo no participa en reglas de duplicidad/homonimia, no se debe disparar homonimia por nombre ni duplicidad por identificacion.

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
- No hardcodear nombres de campos como `Nombre_Remitente`, `IDENTIFICACION` o `correo_electronico`.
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
- No permitir que una edicion parcial dispare falsos positivos por campos que no cambiaron.
- No permitir que una edicion parcial omita reglas cuando cambia un campo participante.
- No confiar en el frontend para indicar que campo cambio; el backend debe comparar contra base de datos.
- Todo registro nuevo de DI debe hacerse mediante extension method modular.
- Program.cs debe limitarse a una llamada de alto nivel al extension method del modulo.
- Prohibido agregar `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directos en `Program.cs` para este modulo.

## OBJETIVO

Modificar el flujo de `ActualizarAsync` de terceros/remitentes para:

1. Cargar el registro actual desde base de datos antes de evaluar reglas.
2. Construir un mapa de valores efectivos de edicion.
3. Comparar valor actual vs valor nuevo por campo usando normalizacion compatible con metadata.
4. Obtener `camposModificados`.
5. Evaluar una regla de duplicidad/homonimia solo si al menos uno de sus campos configurados esta en `camposModificados`.
6. Excluir siempre el mismo `idRegistro` como candidato.
7. Persistir solo si las reglas aplicables pasan o si la homonimia aplicable fue confirmada validamente.

## POLITICA FUNCIONAL

### Edicion parcial sin cambio en campos de regla

Si el usuario edita un campo que no participa en reglas configuradas:

- no ejecutar duplicidad fuerte por campos no modificados
- no ejecutar homonimia por nombre si el nombre no cambio
- no requerir confirmacion de homonimia
- permitir guardar el cambio si pasa las validaciones propias del campo editado

### Edicion con cambio en campo participante

Si cambia al menos un campo participante de una regla:

- ejecutar la regla correspondiente
- excluir el registro actual como candidato
- bloquear duplicidad fuerte cuando aplique
- pedir confirmacion cuando aplique homonimia revisable

### Payload completo enviado por frontend

Si frontend envia todos los campos pero solo uno cambio:

- backend debe comparar contra el registro actual
- no debe considerar todos los campos como modificados
- no debe disparar reglas por campos iguales

### Regla compuesta

Si una regla tiene varios campos:

- debe evaluarse si cambia al menos uno de sus campos participantes
- debe usar los valores efectivos de todos los campos requeridos por la regla
- si falta un campo requerido en payload parcial, usar el valor actual de base de datos

## CAMBIOS BACKEND ESPERADOS

### Service

Modificar `TercerosPlantillaValidacionService.ActualizarAsync` o el use case equivalente:

1. Resolver metadata de plantilla/campos como hoy.
2. Cargar registro actual por `idRegistro`.
3. Fusionar payload parcial con valores actuales para obtener `valoresEfectivos`.
4. Detectar cambios reales campo a campo.
5. Pasar `camposModificados` y `valoresEfectivos` al motor de duplicidad/homonimia.
6. Si no hay campos modificados, responder exito idempotente o aplicar la politica existente de "sin cambios".

### Motor de duplicidad/homonimia

El resultado de `camposModificados` tambien gobierna el mantenimiento del indice:

- si no cambia ningun campo participante, no consultar ni escribir el indice
- si cambia un campo participante, evaluar la regla con valores efectivos completos y, si permite persistir, recalcular/upsert dentro de la transaccion
- si el valor efectivo queda null, vacio o no normalizable, desactivar la fila del indice dentro de la transaccion
- si se reactiva el registro, tratar sus campos indexados como aplicables, recalcular y validar aunque el payload no cambie el nombre
- una edicion idempotente no debe crear filas duplicadas ni alterar la version del indice

Modificar `TercerosDuplicidadValidacionService` o componente equivalente para aceptar contexto de edicion:

```text
idRegistroActual
camposModificados
valoresActuales
valoresEfectivos
modoOperacion = EDICION
```

Regla de decision:

```text
aplicaReglaEnEdicion = regla.EvaluarEdicion
  && regla.Campos.Any(campo => camposModificados.Contains(campo.IdCampoPlantilla))
```

Para reglas compuestas, la evaluacion se ejecuta con `valoresEfectivos`, no solo con los campos modificados.

### Repository

Si se requiere nueva consulta del estado actual:

- crear metodo repository en `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/`
- usar `DapperCrudEngine` y `QueryOptions`
- validar tabla/campos contra metadata
- parametrizar valores
- no construir respuesta HTTP

## CONTRATO API

No se requiere cambiar el contrato publico si el request actual de edicion ya soporta payload parcial o completo.

Si se modifica el contrato:

- mantener `[ApiController]`
- mantener `[Authorize]`
- mantener `AppResponses<T>`
- documentar Swagger/OpenAPI
- documentar en `05-Contratos-Api.md`
- mantener `requestId`, `Code` y `UserMessage` en errores/metadata
- usar `ErrorCatalog`, `ErrorDescriptor`, `ErrorResponseFactory` y sanitizacion

## INYECCION DE DEPENDENCIAS

Todo registro nuevo de DI debe hacerse mediante extension method modular:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
DocuArchi.Api/Infrastructure/DependencyInjection/TercerosPlantillaValidacionServiceCollectionExtensions.cs
```

Program.cs debe limitarse a una llamada de alto nivel:

```csharp
builder.Services.Add<Modulo>(builder.Configuration);
builder.Services.AddTercerosPlantillaValidacion(builder.Configuration);
```

Prohibido agregar `AddScoped`, `AddTransient`, `AddSingleton` o `AddHostedService` directos en `Program.cs` para este modulo.

## VALIDACIONES DE NEGOCIO

- Cambiar solo correo no debe disparar homonimia por nombre.
- Cambiar solo correo no debe disparar duplicidad por identificacion si identificacion no cambio.
- Cambiar nombre debe evaluar homonimia empresarial.
- Cambiar identificacion debe evaluar duplicidad fuerte.
- Cambiar un campo participante de una regla compuesta debe evaluar la regla usando valores efectivos completos.
- Editar el mismo registro debe excluirlo como candidato.
- Confirmacion de homonimia solo es requerida si la regla de homonimia aplicable fue evaluada y detecto candidatos.

## OBSERVABILIDAD

Agregar o reutilizar logs estructurados:

- `terceros_edicion_campos_modificados_detected`
- `terceros_edicion_reglas_filtradas`
- `terceros_edicion_regla_evaluada`
- `terceros_edicion_regla_omitida_sin_cambio`

Campos requeridos:

- `requestId`
- `usuarioId`
- `idScript`
- `idPlantillaValidacion`
- `idRegistro`
- `codigoRegla`
- `camposModificadosCount`
- `reglasEvaluadasCount`
- `reglasOmitidasCount`
- `durationMs`
- `errorCode`
- `metaStatus`

No registrar valores sensibles completos, contenido documental, SQL sensible, tokens, passwords, connection strings ni rutas fisicas.

## PRUEBAS OBLIGATORIAS

Agregar o actualizar pruebas focales en `tests/TramiteDiasVencimiento.Tests/`:

1. Editar solo correo sin reglas asociadas permite persistir y no invoca homonimia por nombre.
2. Editar solo correo no invoca duplicidad por identificacion si la identificacion no cambio.
3. Editar nombre empresarial equivalente retorna `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
4. Editar nombre con confirmacion valida permite persistir.
5. Editar identificacion duplicada bloquea aunque no cambie nombre.
6. Editar regla compuesta evalua si cambia uno de sus campos participantes.
7. Payload completo con valores iguales no dispara reglas por campos no modificados.
8. El registro actual se excluye como candidato.

Ejecutar y reportar:

- build del backend impactado
- pruebas unitarias
- pruebas focales de servicio/repositorio
- contract tests si cambia API/DTO/JSON
- DI tests si toca composicion
- E2E real en `Tools/e2e-agent/` o justificacion formal si no se puede ejecutar

## E2E REAL OBLIGATORIO

Crear o actualizar E2E live en `Tools/e2e-agent/`:

1. Crear o localizar tercero descartable.
2. Editar solo correo.
3. Verificar que responde exito sin `TERCEROS_HOMONIMIA_REQUIERE_REVISION`.
4. Editar nombre a una variante homonima.
5. Verificar que retorna candidatos y requiere revision.
6. Confirmar homonimia con candidatos validos.
7. Limpiar registros creados.
8. Guardar evidencia JSON sanitizada.

## DOCUMENTACION TECNICA

Actualizar documentacion existente y crear/actualizar:

Ruta obligatoria de documentacion tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/
```

Archivos minimos:

- `01-Resumen.md`
- `02-Cambios-Tecnicos.md`
- `02-Modelo-De-Requerimientos.md`
- `03-Cambios-Tecnicos.md`
- `04-Funciones.md`
- `05-Pruebas.md`
- `05-Contratos-Api.md`
- `06-Documento-Tecnico-Frontend.md`
- `07-Pruebas.md`
- `08-Observabilidad.md`
- `09-Riesgos-Y-Compatibilidad.md`
- `Diagramas/01-Casos-De-Uso.md`
- `Diagramas/02-Secuencia.md`
- `Diagramas/03-Estados.md`
- `Diagramas/04-Clases.md`

Tambien ubicar y actualizar documentacion existente relacionada con terceros/remitentes, edicion de tercero, SCRUM-357 y SCRUM-359. Si no se encuentra la ruta vigente, solicitarla antes de cerrar.

Documentar funciones nuevas o modificadas con parametros, retorno, errores y efectos transaccionales.

## CRITERIOS DE ACEPTACION

- Edicion parcial detecta campos realmente modificados comparando contra base de datos.
- Reglas de duplicidad/homonimia se evaluan solo si cambia un campo participante.
- Reglas compuestas usan valores efectivos completos.
- Cambiar solo correo no dispara homonimia por nombre ni duplicidad por identificacion.
- Cambiar nombre si dispara homonimia cuando hay candidato equivalente.
- Cambiar identificacion si dispara duplicidad fuerte cuando corresponde.
- El registro actual se excluye como candidato.
- No se rompe compatibilidad con payload completo del frontend.
- Errores publicos son sanitizados y mantienen `requestId`, `Code` y `UserMessage`.
- Pruebas unitarias/focales y E2E real quedan ejecutadas o justificadas formalmente.

## ENTREGABLE FINAL

Entregar:

- cambios de codigo por capa
- documentacion tecnica actualizada
- evidencia de build y pruebas
- evidencia E2E real o justificacion formal
- riesgos residuales
- confirmacion de que no hay validaciones innecesarias cuando solo cambia un campo no participante
