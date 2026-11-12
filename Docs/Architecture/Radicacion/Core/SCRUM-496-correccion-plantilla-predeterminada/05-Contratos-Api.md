# Contratos HTTP SCRUM-496

Los cuatro controladores permanecen intactos frente a los commits base. No se cambian verbos, rutas, parámetros públicos, DTOs ni casing. Program.cs conserva PropertyNamingPolicy=null; el envelope sigue usando success/message/data/meta/errors y los DTOs conservan sus nombres declarados. Todos los endpoints declaran [Authorize] a nivel de controlador y usan el JWT vigente.

El baseline ejecuta los commits anteriores reconstruidos después de implementar, identificados en implementation-checkouts.json; no se presenta como captura temporal anterior. Se compilaron los seis repos base y se invocaron la API anterior Release y la actual Debug con login real y copias equivalentes de filas sintéticas propias.

| Verbo y ruta | Entrada/binding | data dentro de AppResponses | Claims/contexto | Baseline y actual |
|---|---|---|---|---|
| GET `/api/PlantillaRadicado/plantilla-default` | Sin body | `PlantillaRadicacionDefaultDto` | defaulalias | HTTP 200, success=true; par default |
| GET `/api/PlantillaRadicado/listaPlantilla` | Sin body | `List<Class_config_general_service>` | defaulalias | HTTP 200, success=true; par structure |
| POST `/api/PlantillaRadicado/solicitaAutoCompleteTokenRadicado` | ParameterAutoComplete | `List<rowTomSelect>` | defaulalias | HTTP 200, success=true; par token |
| GET `/api/tramite/tramites/solicitaFechaLimiteRespuesta?idTipoTramite=9001&fechaBase=2026-11-01` | idTipoTramite + fechaBase opcional por query | `FechaLimiteRespuestaDto` | defaulalias | HTTP 200, success=true; par date |
| POST `/api/radicacion/registrar-entrante?tipoModuloRadicacion=1` | RegistrarRadicacionEntranteRequestDto + tipoModuloRadicacion=1 por query | `RegistrarRadicacionEntranteResponseDto` | defaulalias, usuarioid | HTTP 200, success=true; par register |
| GET `/api/radicacion/pendientes/estado-activo` | Sin body | `RadicacionPendienteEstadoActivoDto` | defaulalias, usuarioid | HTTP 200, success=true; par active |
| POST `/api/radicacion/pendientes/20004/enviar-pendiente` | EnviarRadicadoPendienteRequestDto opcional + ID por ruta | `EnviarRadicadoPendienteResponseDto` | defaulalias, usuarioid | HTTP 200, success=true; par send |
| GET `/api/radicacion/pendientes/contador` | Sin body | `RadicacionPendientesContadorDto` | defaulalias, usuarioid | HTTP 200, success=true; par counter |
| GET `/api/tramite/tramites/apListaRadicadosPendientes` | Sin body | `DynamicUiTableDto` | defaulalias, usuarioid | HTTP 200, success=true; par list_get |
| POST `/api/tramite/tramites/apListaRadicadosPendientes` | DynamicUiTableQueryRequestDto opcional | `DynamicUiTableDto` | defaulalias, usuarioid | HTTP 200, success=true; par list_post |
| POST `/api/radicacion/pendientes/20004/tomar` | TomarRadicadoPendienteRequestDto opcional + ID por ruta | `TomarRadicadoPendienteResponseDto` | defaulalias, usuarioid; defaulaliaswf para Workflow aplicable | HTTP 200, success=true; par take |

## Evidencia de compatibilidad

[Captura estricta](Evidencias/comparacion-http-version-anterior.json) conserva 22 respuestas y su primer resultado fallido: solo difirió $.data.MetadataOperativa.DurationMs de tomar. [Revisión compatible](Evidencias/comparacion-http-compatible.json) verifica ambos valores de duración finitos/no negativos y compara nuevamente normalizando únicamente ese campo y RequestId. Los once pares pasan; no se descartan otros valores ni se afirma rendimiento equivalente entre Release/Debug.

Los comandos reales de captura fueron node .tmp/scrum496-preparar-comparacion.cjs, node .tmp/scrum496-comparar-http.cjs y node .tmp/scrum496-validar-comparacion.cjs. Sus equivalentes conservados en Tools/e2e-agent/src/scrum496PrepareComparison.cjs, scrum496CompareContracts.cjs y scrum496ValidateContractComparison.cjs agregan guardas opt-in y usan imports relativos persistentes; no se presenta esa variante como ya ejecutada. RUN_SCRUM496_CONTRACT_COMPARISON=1 habilita una repetición con perfiles nuevos y conciliados.

Los requests completos están en los runners y las respuestas seguras en los JSON. El alta envía ASUNTO, remitente/destinatario sintéticos, trámite 9001, modalidad EXTERNA/NUEVO y Campos; un IdPlantilla JSON 9999 no altera la selección backend 9001 porque su propiedad tiene [JsonIgnore]. El contador no recibe usuario del cliente. El alias del autocomplete enviado en body es reemplazado por el claim.

## Ausencia y errores

Autocomplete sin coincidencias conserva HTTP 200, success=true, message="Sin resultados", data=null en el repositorio real. Los hosts con datos simulados también verifican lista vacía válida; no se exige convertir null a []. Fecha con cero días conserva éxito sin fecha. Ausencia de activo conserva un DTO con TieneActivoEstado0=false e IDs nulos. Listado GET sin coincidencias conserva data=null; POST conserva tabla vacía con Pagination.Total=0.

El listado actual y el baseline mantienen Rows[].Id/RowId vacíos; el ID documental observado está en Rows[].Values.id_estado_radicado. SCRUM-496 conserva ese comportamiento y prueba las identidades por el valor persistido, sin corregir el contrato de tabla histórico.

Un fallo de selección deja success=false con Code/UserMessage y meta.RequestId; meta.Metadata contiene Stage, Operation, TechnicalCode y TechnicalDetail controlados. Los códigos/mensajes por consumidor se conservan en [02-Cambios-Tecnicos.md](02-Cambios-Tecnicos.md). Los fallos del selector se observaron con HTTP 400 en los once pares; JWT ausente produce 401. Tomar conserva 403 para propietario/plantilla prohibidos; enviar conserva 400. No se homogeneizan otros errores.

Token, fecha y listado dejan de ocultar el fallo del selector como éxito vacío. Este cambio esperado de error está separado del baseline válido; no se afirma que los errores previos sean idénticos. La causa desconocida usa descripción controlada y no inventa una excepción. Las secundarias de rollback/logging no sustituyen a la causa primaria.

El alcance ERR es el diagnóstico nuevo de selección, revalidación y pertenencia del trámite, incluyendo su propagación al alta. Los catches históricos de dependencias no afectadas no se declaran migrados ni certificados por este cambio. Ver las 72 pruebas de integración Production y las E2E reales documentadas en 05-Pruebas.md.

## Fronteras y validaciones

PlantillaRadicacionController valida defaulalias; el autocomplete conserva ParameterAutoComplete y asigna el alias del servidor. RadicacionController resuelve alias/usuarioid y delega la validación del alta; IdPlantilla se asigna internamente. TramiteController conserva query fechaBase y el listado GET/POST con request opcional. RadicacionPendientesController valida IDs/claims y mantiene la proyección específica de tomar. Binding/ModelState, JWT y serializador global permanecen intactos; nullabilidad de propiedades no equivale a obligatoriedad funcional.

Los DTOs son contexto de solo lectura en MiApp.DTOs/DTOs/Radicacion/Tramite/RegistrarRadicacionEntranteDtos.cs, PlatillaRadicado/PlantillaRadicacionDefaultDto.cs, DTOs/General/GeneralDtos.cs, DTOs/UI/MuiTable/DynamicUiTableDtos.cs y los DTOs existentes de pendientes/fecha. No se crea un PR vacío en ese repositorio.
