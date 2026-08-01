# Funciones

## TercerosPlantillaValidacionService.CrearAsync

Nombre: `CrearAsync`

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Repo: `MiApp.Services`

Namespace: modulo de services de radicacion/plantilla validacion.

Clase: `TercerosPlantillaValidacionService`

Firma: metodo asincrono existente que retorna `Task<AppResponses<TerceroOperacionResponseDto>>`.

Responsabilidad: crear un tercero dinamico despues de validar permisos, metadata, campos obligatorios, tipos y reglas configurables de duplicidad/homonimia.

Parametros:

| Parametro | Uso |
|---|---|
| `TerceroGuardarRequestDto request` | Contiene `IdScript`, `Campos` y confirmacion opcional de homonimia. |
| `string alias` | Alias de base obtenido del claim `defaulalias`. |
| `string requestId` | Trazabilidad de la peticion. |
| Usuario autenticado | Usado por auditoria/logs existentes del modulo. |

Retorno: `AppResponses<TerceroOperacionResponseDto>` con registro creado, detalle de homonimia o error funcional.

Errores/excepciones:

| Codigo | Condicion |
|---|---|
| `TERCEROS_DUPLICIDAD_DETECTADA` | Regla fuerte `BLOQUEAR` coincide. |
| `TERCEROS_HOMONIMIA_REQUIERE_REVISION` | Nombre empresarial equivalente requiere revision y no viene confirmacion valida. |
| `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` | Se envio confirmacion pero no corresponde a la regla detectada. |
| `TERCEROS_HOMONIMIA_CONFIRMADA` | Operacion exitosa despues de revision explicita. |

Validaciones: la confirmacion de homonimia solo se acepta para reglas `HOMONIMIA` o `PERMITIR_CON_CONFIRMACION`; no puede saltar reglas `BLOQUEAR`.

Dependencias: metadata dinamica, persistencia existente de plantilla, `ITercerosDuplicidadValidacionService`, ErrorCatalog.

Observabilidad: registra eventos de deteccion, confirmacion invalida y confirmacion aceptada con requestId, usuario, idScript, idPlantillaValidacion, codigoRegla y cantidad de candidatos.

Pruebas que la cubren: `TercerosPlantillaValidacionServiceTests` y E2E `scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js`.

Notas de compatibilidad: requests existentes sin confirmacion conservan comportamiento, excepto que una homonimia configurada ahora retorna revision en vez de crear silenciosamente.

## TercerosPlantillaValidacionService.ActualizarAsync

Nombre: `ActualizarAsync`

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Repo: `MiApp.Services`

Namespace: modulo de services de radicacion/plantilla validacion.

Clase: `TercerosPlantillaValidacionService`

Firma: metodo asincrono existente que retorna `Task<AppResponses<TerceroOperacionResponseDto>>`.

Responsabilidad: actualizar un tercero dinamico aplicando el mismo flujo de homonimia que creacion.

Parametros:

| Parametro | Uso |
|---|---|
| `int idRegistro` | Registro que se edita y que debe excluirse como candidato propio. |
| `TerceroActualizarRequestDto request` | Valores parciales o completos y confirmacion opcional de homonimia. |
| `string alias` | Alias de base obtenido del claim. |
| `string requestId` | Trazabilidad. |

Retorno: `AppResponses<TerceroOperacionResponseDto>` con registro actualizado o detalle funcional.

Errores/excepciones: mismos codigos de `CrearAsync`.

Validaciones: mezcla valores actuales y enviados cuando aplica; excluye el mismo registro para evitar falso positivo; bloquea duplicidad fuerte aunque venga confirmacion.

Dependencias: lectura del registro actual, metadata dinamica, `ITercerosDuplicidadValidacionService`.

Observabilidad: mismos eventos que creacion.

Pruebas que la cubren: tests focales existentes de actualizacion y cobertura indirecta del flujo comun de evaluacion.

Notas de compatibilidad: conserva contrato `PUT /api/PlantillaRadicado/terceros/{idRegistro}`.

## TercerosPlantillaValidacionService.EvaluarDuplicidadAsync

Nombre: `EvaluarDuplicidadAsync`

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`

Repo: `MiApp.Services`

Namespace: modulo de services de radicacion/plantilla validacion.

Clase: `TercerosPlantillaValidacionService`

Firma: helper privado que retorna outcome interno de evaluacion.

Responsabilidad: traducir el resultado del motor de duplicidad a decisiones de use case: bloquear, requerir revision, rechazar confirmacion invalida o permitir persistencia.

Parametros: request de confirmacion, resultado de duplicidad, idScript, requestId y datos de contexto.

Retorno: outcome interno con `Response` cuando debe detenerse la operacion o bandera de homonimia confirmada cuando puede continuar.

Errores/excepciones: produce respuestas catalogadas; no genera errores publicos con detalle tecnico crudo.

Validaciones: compara `CodigoConfirmacionHomonimia` y `Homonimia.CodigoRegla` contra la regla detectada; exige `Homonimia.CandidatosRevisados` y valida que el conjunto revisado coincida con candidatos detectados.

Dependencias: ErrorCatalog y resultado de `ITercerosDuplicidadValidacionService`.

Observabilidad: centraliza logs de decision funcional.

Pruebas que la cubren: `Crear_ConHomonimiaSinConfirmacion_RetornaRevisionYNoPersiste`, `Crear_ConHomonimiaConfirmada_PermitePersistir`, `Crear_ConHomonimiaConfirmadaSinCandidatos_RetornaConfirmacionInvalidaYNoPersiste`, `Crear_ConHomonimiaConfirmadaConCandidatoNoDetectado_RetornaConfirmacionInvalidaYNoPersiste`, `Crear_ConDuplicidadFuerteYConfirmacionHomonimia_Bloquea`.

Notas de compatibilidad: mantiene `Duplicidad` como propiedad compatible y agrega `Homonimia` como alias semantico.

## TercerosDuplicidadValidacionService.EvaluarAsync

Nombre: `EvaluarAsync`

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs`

Repo: `MiApp.Services`

Namespace: modulo de services de radicacion/plantilla validacion.

Clase: `TercerosDuplicidadValidacionService`

Firma: metodo asincrono existente de evaluacion de reglas configurables.

Responsabilidad: cargar reglas, buscar candidatos y comparar campos normalizados.

Parametros: idPlantillaValidacion, tabla dinamica validada, primary key, metadata de campos, valores a evaluar, idRegistro excluido en edicion.

Retorno: resultado sin duplicidad, duplicidad fuerte o homonimia revisable con candidatos.

Errores/excepciones: errores de repository son manejados por el flujo superior.

Validaciones: identifica reglas `tipo_regla = HOMONIMIA` o `accion = PERMITIR_CON_CONFIRMACION` y retorna codigo de revision; conserva `BLOQUEAR` como duplicidad fuerte.

Dependencias: `ITercerosDuplicidadReglasRepository`.

Observabilidad: no registra SQL ni valores sensibles completos.

Pruebas que la cubren: `TercerosDuplicidadValidacionServiceTests`.

Notas de compatibilidad: reglas anteriores que no sean confirmables mantienen su codigo anterior.

## TercerosDuplicidadValidacionService.NormalizeEnterpriseName

Nombre: normalizador interno de nombre empresarial.

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosDuplicidadValidacionService.cs`

Repo: `MiApp.Services`

Namespace: modulo de services de radicacion/plantilla validacion.

Clase: `TercerosDuplicidadValidacionService`

Firma: helper interno invocado por el normalizador `NOMBRE_SIN_SUFIJO_JURIDICO`.

Responsabilidad: convertir nombres empresariales equivalentes a una base comparable.

Parametros: valor textual del campo configurado como nombre de tercero.

Retorno: texto normalizado sin sufijos juridicos.

Errores/excepciones: no debe lanzar por nulos; texto vacio se normaliza a vacio.

Validaciones: remueve diacriticos, puntuacion, espacios redundantes y sufijos `SA`, `SAS`, `LTDA`, `LTD`, `ESP`, `INC`, `CIA`, `COMPANIA`, `EMPRESA`; tambien secuencias tokenizadas `S A`, `S A S`, `E S P`.

Dependencias: utilidades internas de normalizacion basica.

Observabilidad: no aplica.

Pruebas que la cubren: caso `NOMBRE_SIN_SUFIJO_JURIDICO` para `EMSA S.A.` y E2E con `TAX META S. A.`, `Claro Colombia S A`, `PROVENTO S.A.S`.

Notas de compatibilidad: el cambio corrige el caso en que `S.A.` se convertia en tokens separados y no se removia.

## TercerosDuplicidadReglasRepository.ObtenerReglasActivasAsync

Nombre: `ObtenerReglasActivasAsync`

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs`

Repo: `MiApp.Repository`

Namespace: repositorio de radicacion/plantilla validacion.

Clase: `TercerosDuplicidadReglasRepository`

Firma: metodo asincrono existente que retorna reglas activas por plantilla.

Responsabilidad: leer reglas de duplicidad y homonimia configuradas.

Parametros: id de plantilla validacion y alias de conexion resuelto por backend.

Retorno: reglas activas con campos y `TipoRegla`.

Errores/excepciones: errores de infraestructura quedan dentro del manejo existente de repository/service.

Validaciones: solo usa metadata validada; no acepta tabla, columna ni SQL desde frontend.

Dependencias: `DapperCrudEngine`, `QueryOptions`.

Observabilidad: sin SQL sensible en respuesta publica.

Pruebas que la cubren: E2E real valida que la regla `HOMONIMIA_NOMBRE_EMPRESARIAL` se lea activa con `tipo_regla = HOMONIMIA`.

Notas de compatibilidad: agrega una columna al SELECT sin cambiar interfaz publica HTTP.

## TercerosPlantillaValidacionErrorCatalog

Nombre: `TercerosPlantillaValidacionErrorCatalog`

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/Errors/TercerosPlantillaValidacionErrorCatalog.cs`

Repo: `MiApp.Services`

Namespace: errores de plantilla validacion.

Clase: catalogo existente.

Firma: constantes/descriptores.

Responsabilidad: declarar codigos funcionales de homonimia.

Parametros: codigo funcional solicitado por el use case.

Retorno: descriptor con mensaje tecnico seguro, `UserMessage`, HTTP status y metaStatus.

Errores/excepciones: no aplica.

Validaciones: no incluir SQL, connection strings, rutas fisicas, tokens ni stack traces en mensajes publicos.

Dependencias: factory de respuestas existente.

Observabilidad: permite registrar errorCode y metaStatus.

Pruebas que la cubren: tests focales que verifican codigos retornados por crear/actualizar.

Notas de compatibilidad: no elimina codigos existentes.
