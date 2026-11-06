# Implementación y E2E de radicación relacionada — RQ-27

Antecedentes: [plan30](30-Plan-Radicacion-Relacionada-Y-E2E-Real.md) y [referencia legacy0116](31-Referencia-Legacy-Relacionado-0116.md). Este documento corresponde al mismo SCRUM-485; conserva las evidencias anteriores y distingue resultado funcional, comparación y aceptación manual.

## Comportamiento implementado

El POST existente `POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1`, con autorización y aliases autenticados existentes, admite selección por consecutivo. No se añadió endpoint, tabla, DTO público ni dependencia DI. El repositorio ya registrado implementa la capacidad adicional `IConsultaRadicadosRelacionados`.

| Entrada | Resultado canónico antes de consultar configuración |
|---|---|
| Sin referencias y modalidad distinta de3 | Conserva alta normal/expediente y configuración anterior. |
| Modalidad3 sin referencias válidas | Rechazo `RADICACION_RELACION_REQUIRED`, sin escrituras. |
| Referencias existentes con IDs omitidos | Consulta índice general y documento real del alias DA; completa plantilla/documento. |
| IDs positivos que no corresponden al consecutivo | Rechazo `RADICACION_RELACION_INCONSISTENT`, sin corregir silenciosamente el dato. |
| Lista válida con TipoPlantillaRadicado1,2 o3 | Fija3/RELACIONADO en la copia canónica; conserva TipoRadicado interna/externa y util_tipo_modulo_envio. |
| Referencias repetidas | Una referencia canónica por documento hijo. |
| Lista nula u objetos totalmente vacíos sin modalidad3 | Se conservan como ausencia compatible; IDs negativos no vacíos se rechazan. |

No se modifica el request original. La validación ocurre antes de parámetros, consumo del consecutivo y escrituras. Los errores de expediente mantienen su recorrido anterior. No se hereda automáticamente el expediente del radicado hijo ni se introducen reglas nuevas de cierre del documento relacionado.

Q04 vuelve a contrastar las referencias dentro de la transacción DA, bloquea registro general/documento y exige las seis columnas del vínculo. Escribe el **consecutivo completo del nuevo padre**, ID de plantilla/documento padre y datos canónicos de cada hijo. Conserva la clave única y el rollback: si falla Q04 se revierten documento, relaciones y contador, sin crear Workflow posterior. DA y Workflow mantienen transacciones separadas.

## Archivos y funciones

Rutas relativas a cada repositorio; firmas, tipos y retornos en [inventario vigente](04-Funciones.md), secuencia exacta en [diagrama02](Diagramas/02-Secuencia.md) y caso UC-10 en [modelo de requerimientos](02-Modelo-De-Requerimientos.md).

| Repositorio / archivo | Función o capacidad | Propósito |
|---|---|---|
| MiApp.Repository / `Repositorio/Radicador/Tramite/ConsultaRadicadosRelacionados.cs` | `ConsultarIdentidadRadicadoRelacionadoAsync` | Lee identidad única mediante índice general y tabla documental real; no asume RAD_GESTION para todos los documentos. Conserva causa y limpieza. |
| Mismo archivo | `ConsultarIdentidadRelacionadaEnConexionAsync`, `ResolverColumnaRelacionada`, `RechazarIdentidadRelacionada` | Consulta con columnas compatibles constantes, valida nombre de tabla backend, distingue ausencia/ambigüedad/incoherencia y permite bloqueo en Q04. |
| MiApp.Repository / `Repositorio/Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs` | `InsertarRelacionesRadicadosAsync` | Nombre descriptivo del privado antes llamado `ExecuteQ04InsertRelacionesAsync`; revalida referencias y persiste seis columnas con padre completo. |
| Mismo archivo | `RegistrarRadicacionEntranteConDiagnosticoAsync` | Entrega `consecutivoRadicadoTexto` a Q04 en lugar del contador numérico. Clase parcial para la capacidad de lectura. |
| MiApp.Services / `Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs` | `ValidarRadicadosRelacionadosAntesDelAltaAsync`, `CrearFalloRadicadosRelacionados` | Resuelve lista canónica, fija modalidad3 y devuelve rechazo seguro/correlacionado sin escrituras. |
| MiApp.Services / `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `RegistrarRadicacionEntranteAsync`, `CanonicalizarSolicitudRadicacion` | Integra prevalidación y copia segura; el privado antes llamado `CanonicalizarRequest` recibe nombre español y XML. |
| MiApp.Services / `Service/Radicacion/Tramite/Errors/RadicadosRelacionadosRadicacionErrors.cs` | `CrearRespuestaFalloRadicadosRelacionados` | Catálogo controlado de rechazo y diagnóstico Production, reutilizando clasificación de proveedor existente. |

Normas aplicables y traspaso a hermanos: [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Revisión por miembro/fuente/prueba en `architecture-review.json`, sin declarar commits o publicación no realizados. No se modificó lógica React, carga documental ni terminación.

## Contrato de errores

La ruta y forma `AppResponses<RegistrarRadicacionEntranteResponseDto>` se conservan: éxito200 y rechazos400 del controller actual. Nuevos motivos bajo `RADICACION_RELACION_`: REQUIRED, INVALID, NOT_FOUND, AMBIGUOUS, INCONSISTENT, DEPENDENCY_UNAVAILABLE y QUERY_FAILED. `message` sigue siendo funcional y `errors` incluye Code/UserMessage/Field/Type.

El diagnóstico público incluye Stage, Operation, TechnicalCode y TechnicalDetail controlados, además de RequestId. Causas desconocidas o resultados fallidos sin excepción declaran falta de mayor precisión. Causa interna en `DatabaseOperationDiagnostics`; errores de limpieza y logging se mantienen separados. El evento seguro contiene RequestId, etapa, operación, código, estado, duración y actor, sin SQL, rutas, tokens ni contenido documental. El fallo SQL transaccional de Q04 mantiene `RAD_TXN_Q04` y diagnóstico existente; no se migran otras APIs.

## Evidencia de pruebas

Las dos pruebas SQL iniciales fallaron antes del parche: referencias inexistentes aceptadas y error al guardar selección sin IDs. Después pasaron. Pruebas nuevas en `RadicadosRelacionadosSqlTests.cs` y `RadicadosRelacionadosServiceTests.cs`, dentro de `tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite`.

Se verificaron por separado: IDs omitidos, identidad cruzada, repetidos, varios hijos, ambigüedad, tipo3 antes de configuración, request original intacto y rollback real de Q04. Las pruebas HTTP usan Kestrel Production y dobles de persistencia explícitos; observan causa conocida/desconocida/ausente, error secundario, sanitización antes de truncado y correlación. Las pruebas SQL usan esquemas propios sobre MySQL local y los eliminan al finalizar; no Docker.

Regresión ejecutada: **297 aprobadas,15 omitidas por requisitos de entorno**, ninguna fallida. Las ejecuciones locales complementarias verifican **6 pruebas SQL de relacionados y27 casos anteriores**; conservar contadores y omisiones de cada reporte sin sumarlos como cobertura única. El caso adicional SQL1146 se ejecutó en la suite local después de esa regresión; el rollback Q04 se verificó con modalidad2 para observar que no se inicia Workflow. El comando y TRX vigentes quedan en Evidencias. No se promete ausencia universal de regresiones.

## E2E real y controles del arnés

Arnés: `node Tools/e2e-agent/run-scrum485-related-registration.cjs --live --current-test-db`. Autenticación real Luz Gestión141/radicador27/Workflow137, entorno Production, base actual y repositorios reales. Referencia: **2600576700116**, relacionado con **2600576700082**, documento hijo975. El usuario confirmó que después de la captura seleccionó **TUTELAS3**; se usan los datos persistidos, incluida fecha documental2026-10-29 y vencimiento2026-11-04.

Dos solicitudes negativas reales devolvieron400 con `RADICACION_RELACION_NOT_FOUND` y `RADICACION_RELACION_INCONSISTENT`, conservando los contadores y registros. Una primera solicitud positiva fue rechazada por PLACA requerida, sin consumo: contador116, último documento1009, una relación y ningún estado activo. La referencia legacy tiene PLACA vacía; la E2E moderna usa el valor válido del fixture moderno previamente probado, como diferencia explícita e independiente de interna/externa. TipoRadicado INTERNA2 también procede del fixture moderno anterior y se declara separado del NO DEFINIDO/0 legacy.

### Fixture0117: relación correcta, entrada no comparable

El arnés creó **2600496700117**, documento1010, estado290 asignado0, relación2 y tarea1104. Confirmó vínculo con hijo975/2600576700082, solicitud de respuesta vinculada a1104/ruta9 y Workflow propietario137/actividad91/marcador1/selección tipada. La auditoría posterior comprobó un incremento del contador y referencias0116/0082/0114/0115 intactas.

La comparación detectó un error del arnés al reconstruir remitente/destinatario. Las columnas físicas históricas son inversas a sus nombres: `Destinatario_Externo_id_Dest_Ext` contiene responsable interno195; `Remit_Dest_Interno_id_Remit_Dest_Int` contiene remitente externo190. El arnés envió destinatario190 y remitente195. La aplicación procesó esa entrada; no atribuir este resultado a la corrección Q04 ni cambiar el backend para ocultarlo.

**0117 no acredita una comparación con entradas idénticas.** El arnés se corrigió para enviar destinatario195 y remitente190. El usuario autorizó expresamente enviar únicamente ese fixture erróneo a pendiente y ejecutar el caso correcto. La API existente devolvió200 y cambió solo el estado290 de0 a1; documento1010, relación2, tarea1104 y contadores permanecieron intactos. No se alteró su consecutivo ni se extendió esa autorización a otros activos.

Las evidencias iniciales se conservan con su estado real, incluido el rechazo por PLACA y el error de reconstrucción del arnés; no se reescriben como PASS.

### Caso corregido0118: E2E real aprobada con diferencias explícitas

La ejecución corregida creó **2600576700118**, documento**1011**, estado DA**291**, tarea Workflow**1105** y relación**3**. El nuevo registro quedó **asignado0**. El fixture0117 permanece pendiente1. El envío a pendiente y la nueva alta usaron autenticación real y las APIs existentes; no se modificaron filas por SQL.

| Comprobación | Resultado |
|---|---|
| Nuevo padre | Plantilla67 / documento1011 / consecutivo completo2600576700118 |
| Hijo relacionado | Plantilla67 / documento975 / consecutivo2600576700082 |
| Modalidad documental | Tipo_radicado_plantilla3, relacionado |
| Trámite y fechas del formulario | TUTELAS3, fecha documental2026-10-29, vencimiento2026-11-04, folios1 |
| Identidades semánticas de entrada | Remitente externo190 / destinatario interno195 |
| Columnas físicas y área | Coinciden con legacy0116: Destinatario_Externo195, Remit_Dest_Interno190, área57 |
| Workflow | Propietario137, actividad91, ruta9, marcador1 y selección operativa moderna; sin flujo |
| Respuesta y auditoría | Una solicitud vinculada a tarea1105/ruta9 y su auditoría coherente |
| Contadores | En esta ejecución117→118, un incremento; la preparación pendiente no consumió consecutivos |
| Referencias | Hashes de0116/0082/0114/0115 y tareas protegidas coincidentes antes/después |

El arnés aprobó **37 comprobaciones**, incluyendo dos rechazos reales400 sin escrituras y el alta200. Comparó nueve grupos de tablas con una fila por grupo. La auditoría complementaria revisó **178 columnas**: **130 iguales y48 diferencias clasificadas, sin diferencias sin explicar**. No se exige igualdad literal de IDs, consecutivos o fechas operativas entre altas distintas.

Las diferencias explícitas incluyen: IDs/consecutivos del nuevo padre; ID hijo0 legacy frente a975 resuelto; vínculo Workflow confirmado; estado legacy ya pendiente frente al nuevo asignado; selección/duración inicial moderna; actor Gestión141 en su campo; espacios recortados del responsable; NULL/cadena vacía en ausencia de error; IP y texto de auditoría del propio registro; y fecha operativa de la nueva alta. PLACA y TipoRadicado conservan las diferencias de fixture declaradas antes de ejecutar. Ausencia de flujo0/NULL mantiene la representación ya documentada en consumidores revisados.

Evidencias: [E2E real0118](Evidencias/e2e-real-relacionados-0118-rq27.json), [comparación de178 columnas](Evidencias/comparacion-columnas-0116-0118-rq27.json), [liberación autorizada del0117](Evidencias/liberacion-autorizada-0117-rq27.json) y [estados finales](Evidencias/estados-finales-0117-0118-rq27.json). Las instantáneas completas permanecen privadas; la evidencia pública contiene resultados, IDs y diferencias controladas.

La aceptación automática de29.13 está completada. **29.14 queda cerrada por aprobación del usuario**, cuyo mensaje posterior al resultado fue «aprobado». Se registra la aceptación del resultado presentado del2600576700118 relacionado con2600576700082, tarea1105 y relación3. El usuario no especificó módulo ni observación de pantalla; no se atribuye una comprobación UI detallada, carga documental ni terminación. Evidencia: [aprobación del usuario](Evidencias/aceptacion-usuario-relacionado-0118-rq27.json). Los cinco pendientes globales del SCRUM se conservan.

## Traspaso a React

El contrato público conserva `radicadoRelacionados` con consecutivo e IDs opcionales por cero; backend completa y contrasta identidades. Una lista válida determina TipoPlantillaRadicado3 antes de leer configuración, conservando TipoRadicado interna/externa aunque el mapper anterior reutilice ese valor en ambos objetos. Relacionado3 sin selección devuelve REQUIRED. React debe mostrar el mensaje funcional y conservar RequestId/diagnóstico del rechazo. La separación visual de nuevo/anexo/relacionado y la revisión de su mapper se documentan como consumo; no se afirma una prueba UI ni se editó ese repo.

La convención de columnas físicas aplica al reconstruir fixtures desde tablas antiguas; el frontend debe seguir enviando el remitente externo y el destinatario interno en sus objetos semánticos actuales, sin invertirlos por el nombre histórico de las columnas.

## Límites

DA/WF conservan transacciones separadas; no hay nueva cola, barrido de recuperación ni idempotencia global del POST. Un POST exitoso crea un radicado: nunca repetirlo para verificar el existente. No se alteran requisitos documentales para hacer pasar la prueba ni se modifican históricos. Validación documental solo local, con cuatro diagramas requeridos y correspondencia estructural de516 símbolos/26 archivos y diez casos; esto no prueba por sí solo todos los comportamientos ni completa los pendientes globales.
