## Context

SCRUM-429 corrige `GET /api/gestion-expedientes/{idExpediente}`. Recorrido vigente: `DetalleExpedientesController.Get` → `ExpedienteService.GetByIdAsync` → `ExpedienteRepository.GetByIdAsync` → `ExpedienteDetailRow` → `ExpedienteDetalleDto`. El DTO tiene 31 propiedades; doce faltan en la lectura/mapping y el tipo usa una columna distinta de la FK. El refinamiento y su evidencia SQL agregada se documentan en refinement.md.

Estado: diseño propuesto para revisión, artefactos actualizados por solicitud del usuario; no hay código implementado ni aceptación runtime. Reglas base: `openspec/context/OPSXJ_BACKEND_RULES.md`, AGENTS y revisión backend. Este FIX conserva el retorno DTO ya existente de Repository como deuda heredada: no añade una capa pública nueva, AutoMapper ni una migración de arquitectura.

## Goals / Non-Goals

Completar los valores persistidos, mantener null legítimos, aclarar relación/tipo/versión y entregar diagnóstico seguro de las lecturas afectadas. Reutilizar infraestructura, interfaces y DI del módulo. No cambiar POST/PUT, búsqueda, reglas de seleccionar, permisos, retención calculada, esquema productivo, XML, React ni otras APIs. Las reglas de edición solo se tocan al reutilizar utilidades puras, con regresión explícita.

## Decisions

| ID | Requisito | Decisión verificable |
|---|---|---|
| D-01 | RQ-01 | Completar conjuntamente Columns, ExpedienteDetailRow y mapper del GET. Matriz de 31 propiedades en refinement.md; completar doce omisiones sin ampliar el JSON. |
| D-02 | RQ-02 | Preservar los null de origen y los valores textuales; no convertir a cero, hoy o primera opción. EstadoPublico se lee de la columna NOT NULL; conservar cero y otros enteros persistidos. Si un esquema divergente admite null ahí, bloquear la aceptación y registrar incompatibilidad, sin cambiar el DTO a nullable por conveniencia. |
| D-03 | RQ-03 | Leer IdTipoExpediente de RA_TIP_EXPE_ID_TIPO_EXPEDIENTE, FK real del catálogo y fuente de edición/escritura. No fallback a TIPO_EXPEDIENTE. Fixture con ambas columnas distintas y fixture RA null. La muestra tiene 278 diferencias; comprobar consumidor y seleccionar. |
| D-04 | RQ-04 | Reutilizar una utilidad pura de QueryOptions/resolución de organigrama entre detalle y GetForEditAsync, sin nueva DI. Query parametrizada por Codigo_Area; seleccionar DISTINCT IDs positivos antes de limitar a dos y aceptar solo uno distinto. Cero candidatos o ambigüedad → null; query fallida → fallo técnico. En esquema real Codigo_Area es PK; ambigüedad se cubre defensivamente en pruebas aisladas. |
| D-05 | RQ-05 | Mover la implementación binaria del codec a una utilidad de persistencia en Repository y conservar ExpedienteRowVersionCodec de Services como fachada compatible. Un solo algoritmo: ticks big-endian/base64url, misma precisión y sin conversión de zona. Repository completa RowVersion con fecha_registro o null; edit-model conserva su rechazo si la fecha falta. |
| D-06 | RQ-06 | Mantener filtro ID y alias del claim, [Authorize], solo lectura y firmas públicas. No escribir fecha_registro ni recalcular retención. No usar caso de uso de escritura/HTTP de edit-model. Las utilidades puras no requieren interfaz/DI; los servicios/repositorios I/O mantienen sus interfaces existentes. No modificar Program.cs. |
| D-07 | RQ-07 | Aplicar ERR-01..08 en este GET. Conservar message OK en éxito y EXPEDIENTE_ID_INVALID / NOT_FOUND / READ_FAILED en fallos, así como HTTP 200/400/404 y 401 de autenticación. El fallo técnico de lectura conserva HTTP 400 por compatibilidad; Metadata aditiva y log seguro aportan contexto. |
| D-08 | RQ-08 | Reutilizar suites, login/JWT, cliente HTTP, mysqlQuery y patrón de API/Docker existentes. Exigir prueba SQL real + HTTP serializado + E2E con API completa, no solo DTOs fabricados; comprobar las 31 propiedades y ausencia de escrituras. |
| D-09 | RQ-09 | Carpeta propia SCRUM-429 con documentos 01–10, diagramas y evidencias. Actualización focal del manual SCRUM-394 y referencias SCRUM-402; no copiar evidencias históricas como ejecuciones nuevas. |
| D-10 | RQ-10 | PRs compatibles Repository → Services → API → Core #723, con bases/SHA verificadas y reconstrucción completa final. DTOs trazabilidad sin diff; Models/Abstractions/React sin PR vacío. Ninguna aprobación ni prueba se marca ejecutada antes de obtener evidencia. |

## Rutas y responsabilidades confirmadas

| Repo | Archivos previstos | Trabajo |
|---|---|---|
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs` | Proyección completa, fila privada/mapping, versión y causa de lectura. |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteOrganizationReadSupport.cs` (nuevo), `ExpedienteWriteRepository.cs` | Opciones/fila/regla puras compartidas de organigrama; incorporar en ambas lecturas, preservando errores de edición. |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteRowVersionTokenCodec.cs` (nuevo) | Única implementación del codec sin referencia a Services. |
| MiApp.Repository | `Repositorio/GestorDocumental/Expedientes/ExpedienteDetailReadException.cs` (nuevo) | Contexto interno de consulta/relación/mapping y causa, nunca DTO. Reutilizar QueryResult.Cause ya disponible y clasificador estructurado existente. |
| MiApp.Services | `Service/GestorDocumental/Expedientes/ExpedienteRowVersionCodec.cs` | Fachada compatible al codec reubicado; no duplicar algoritmo. |
| MiApp.Services | `Service/GestorDocumental/Expedientes/ExpedienteService.cs`, `ExpedienteDetailDiagnostic.cs` (nuevo) | Solo GetByIdAsync: contexto, Metadata y log seguro; conservar helpers/contratos de Search/Validate/Autocomplete. Proyección diagnóstica pura, sin DI/proveedor MySQL en Services. |
| DocuArchi.Api | `Controllers/GestorDocumental/Expedientes/DetalleExpedientesController.cs` | OpenAPI del GET: 200/400/404/401 y diagnóstico. Preservar resolución de status/ruta/firma; DI solo se verifica. |
| MiApp.DTOs | `DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` | Contrato existente de 31 propiedades; no cambiar tipos, nullable o JsonPropertyName. Pruebas de serialización desde Core. |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests/ExpedienteDetail*.cs`, `ExpedientesApiTests.cs`; `Tools/e2e-agent/test/scrum394ExpedientesSeleccion.live.e2e.test.js`, `scrum402EditarExpediente.live.e2e.test.js` y fixture/runner focal SCRUM-429 si son necesarios | Extender pruebas reales y contratos, no crear infraestructura paralela. |

Las nuevas clases propuestas quedan bajo el componente actual y no son controladores, DTOs ni modelos de tabla nuevos. Las rutas del prompt y código vigente fijan el destino; no hace falta pedir otra ubicación al usuario. Si se descubre una nueva necesidad de modelo/DI, revisar diseño antes de implementarla.

## Datos, nulabilidad y compatibilidad

La matriz de refinement.md es la especificación de fuentes por propiedad. `idUnidadConservacion` lee TIPO_UNIDAD_ID_TIPO (tipo de unidad), no UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION. `nombreExpediente` y `codigoUnico` mantienen CODIGO_UNICO; alias no se utiliza como identificador. Retenciones se leen de fecha_ret_gestion/central sin cálculo nuevo. Fechas conservan el formato serializado configurado y precisión del almacenamiento; no se fuerza UTC.

Si fecha_registro existe, el token de detalle debe coincidir exactamente con edit-model del mismo registro sin cambios. Si falta, detalle devuelve null y no habilita edición ni fabrica una fecha. Los ID nullable no reciben cero por ausencia. Un valor histórico inválido para el consumidor se registra como hallazgo de calidad de datos y bloquea esa aceptación hasta definir tratamiento compatible; no se transforma silenciosamente ni se modifica SQL productivo para hacerlo pasar.

React usa `parseDetalle`/`adaptExpedienteDetalleResponse`; admite campos opcionales null como ausencia y exige estadoPublico entero. Información usa el detalle y edición usa edit-model separado. Ejecutar funciones reales contra HTTP capturado sin cambiar React; no afirmar prueba de navegador. `ValidateAsync` consume GetByIdAsync, pero decide seleccionable por EstadoExpediente: mantener esa semántica y la respuesta pública actual cuando el detalle falla.

## Contrato de errores — ERR-01 a ERR-08

Scope previsto: `existing_api_errors`, limitado al GET. `errors[].Code`, `UserMessage`, RequestId y significado de message se conservan. No migrar el resto de métodos de ExpedienteService. `EXPEDIENTE_READ_FAILED` mantiene HTTP 400; no anunciar HTTP 500 como existente.

| Etapa / operación | TechnicalCode propuesto | Descripción segura |
|---|---|---|
| read / read-expediente | EXPEDIENTE_DETAIL_QUERY_FAILED | No fue posible consultar los datos del expediente. |
| relation / resolve-organization | EXPEDIENTE_DETAIL_ORGANIZATION_FAILED | No fue posible resolver la relación de organigrama. |
| mapping / map-detail | EXPEDIENTE_DETAIL_MAPPING_FAILED | No fue posible construir el detalle del expediente. |
| Contexto conocido disponible | EXPEDIENTE_DETAIL_TECHNICAL_FAILURE | No fue posible completar la lectura del expediente. |

Son códigos de diseño, no salidas capturadas. Preservar causas internas de throw y Success=false; si no existe Cause pero sí ErrorMessage, conservar ese detalle únicamente en la cadena interna, sin descartarlo ni exponerlo como texto libre. Clasificar proveedor por número usando infraestructura existente y proyectar a vocabulario controlado antes de truncar a 300. Nunca enviar Exception, ex.Message/ex.ToString, SQL, rutas, alias, credenciales ni datos personales/documentales a respuesta o logger. Log con RequestId, Stage, Operation, TechnicalCode, ErrorCode, MetaStatus, DurationMs y UsuarioId solo si resuelto sin cambiar la autorización. Metadata únicamente para fallos técnicos y contexto real disponible, no para not-found/ID inválido. Al tratarse de lectura, rollback/compensación son no aplicables; no crear escrituras para probarlos.

ERR-06 exige comprobar HTTP en Production sin Console; el detalle en consola React no se promete. ERR-07 exige normalizador React actual y status/code/casing reales. ERR-08 exige HTTP serializado, causa conocida/desconocida, resultado fallido sin excepción, sanitización antes del límite, correlación y ausencia de escrituras. `architecture-review.json.apiErrorReview` se completará con ocho entradas y hashes reales después de pruebas; no se crea una aprobación ficticia durante planificación. Traspasos satélite deben enlazar la norma del coordinador y la evidencia requerida porque AGENTS no se hereda.

## Verificación y reutilización

Inventario ejecutado: 502 hallazgos, 22 runners live. Seleccionados: SCRUM-394 (GET/selección real), SCRUM-402 (edit-model/edición y aserción obsoleta del GET), SCRUM-427 (comparación de campos SQL/HTTP), y SCRUM-426 (patrón de API completa/JWT/MySQL desechable y HTTP Production sin Console). Reutilizar `config`, `auth`, `httpClient`, `mysqlQuery.ps1`, Testcontainers y fixtures existentes. No habilitar indiscriminadamente suites que escriben en el origen.

1. Unidad/contrato: QueryOptions, alias/ID, 31 propiedades, null/0/texto, selección de tipo, relación única/ausente/ambigua y tokens compatibles/fecha ausente.
2. MySQL real desechable con esquema representativo: lectura de expediente y relación; tipos distintos, todos los campos poblados, null legítimos, precisión datetime y fallos de proveedor inducidos solo allí. El origen solo admite metadatos/SELECT; no tocar el expediente del incidente.
3. HTTP Production con MVC/serializador real y logger capturable sin Console: 200/400/404/401, error contextual, sanitización y mismo RequestId; los dobles de persistencia de ese host se etiquetan.
4. E2E completo: login real autorizado, JWT validado por API completa, SQL real, comparación propiedad por propiedad y snapshots antes/después de datos, fecha_registro, auditoría y XML. Errores de esquema solo en contenedor. Un skip/bloqueo no equivale a PASS; no usar el fallo de XML de creación como impedimento artificial para probar este GET.
5. Regresión: búsqueda/selección, edit-model, versión y permisos de edición, POST/PUT y semántica de error de métodos no tocados. Actualizar solo la aserción de SCRUM-402 que exigía rowVersion/idOrganigrama ausentes; reemplazarla por fuentes correctas y comparación con edit-model, sin quitar el resto de sus aserciones.

No se han ejecutado build, pruebas funcionales, E2E ni despliegue de SCRUM-429. Las consultas de esquema son evidencia de exploración, no aceptación de implementación.

## Riesgos / Rollout

La corrección de tipo cambia valores de 278 registros de la muestra; conservar el ID del catálogo y probar selección sin introducir ACL. 101 fechas de registro ausentes requieren null de lectura y rechazo de edición conservado. La utilidad compartida exige regresión de edit-model y fachada de codec; sin cambio de token. GET actual no muestra política explícita por área/propietario: registrar deuda, no afirmar cobertura ni resolverla silenciosamente. Si SQL de otro despliegue difiere del esquema inspeccionado, detener aceptación y registrar la divergencia.

Integrar en orden Repository → Services → API → Core; reversión inversa. No hay migración SQL ni operación de datos para desplegar/revertir este FIX. Distinguir versión local, mergeada y desplegada.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore #723

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Repository | implementation | repo_build | none | SQL real, proyección y utilidades compatibles |
| 2 | MiApp.Services | implementation | repo_build | MiApp.Repository | Codec compatible, contrato y diagnóstico GET |
| 3 | DocuArchi.Api | implementation | repo_build | MiApp.Repository, MiApp.Services | HTTP/OpenAPI y DI sin cambios accidentales |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Repository, MiApp.Services, DocuArchi.Api | Matriz completa, E2E real, ERR-01..08 y documentación |
