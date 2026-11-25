# Fuentes de acceso, restricciones y relaciones — SCRUM-500

Estado vigente: componentes de autorización 4.40/4.41 implementados y comprobados en evidencia 94. La matriz conserva las decisiones del refinamiento y las fuentes de contexto; no equivale a aceptación HTTP ni a una modificación de bases de negocio.

## Esquema y alcance inspeccionados

Se consultaron los alias DA y WF de la configuración del coordinador. No se imprimieron credenciales ni se consultaron nombres de personas, contenido documental, certificados, llaves privadas o tokens. Los resultados contienen metadatos y recuentos agregados.

- [14-esquema-politica-firmas-expediente.json](Evidencias/14-esquema-politica-firmas-expediente.json): 16 tablas documentales, 469 columnas, índices y relaciones; 6 tablas base de Workflow y 139 columnas. Incluye perfiles, configuración, gabinete, inventario, índice, expediente y certificados.
- [15-politicas-estados-relaciones-readonly.json](Evidencias/15-politicas-estados-relaciones-readonly.json): políticas, estados, cardinalidades, auditoría y estructura de 40 gabinetes registrados. Se capturaron las columnas relacionadas con clasificación/firma, sin leer archivos.
- [16-relaciones-ausencia-expediente-readonly.json](Evidencias/16-relaciones-ausencia-expediente-readonly.json): ausencia de vínculos, integridad de índices, esquema de versiones y tablas de apoyo al acceso Workflow.
- [17-firmas-versiones-readonly.json](Evidencias/17-firmas-versiones-readonly.json): estados agregados de versiones y correlación de certificados con versión activa/histórica.
- [19-indices-auditoria-gabinetes-readonly.json](Evidencias/19-indices-auditoria-gabinetes-readonly.json): 10 entradas de índice de auditoría/versiones, 119 de gabinetes y 16 relaciones de apoyo Workflow; complementa los metadatos sin leer filas documentales.

Las tablas documentales inspeccionadas y los 40 gabinetes registrados observados usan InnoDB. El inventario no certifica la configuración de otros ambientes ni un aislamiento SQL/XML distribuido. La API debe validar los metadatos del gabinete acreditado antes de construir sus consultas dinámicas; una allowlist no sustituye comprobar columnas y tipos requeridos.

Se verificaron independientemente los tres campos aplicados por el usuario: UTIL_RA_UPDATE_TIPOLOGIA y UTIL_PR_UPDATE_TIPOLOGIA en DA, UTIL_WF_UPDATE_TIPOLOGIA en WF; todos int(11), NOT NULL, DEFAULT 0. No se actualizaron asignaciones ni se volvieron a ejecutar ALTER.

## Implementación comprobada de acceso

[94](Evidencias/94-checkpoint-autorizacion-wf-ra.json) y [10-Avance-Implementacion.md](10-Avance-Implementacion.md) identifican los símbolos y hashes actuales. `AutorizacionActualizacionTipologiaService.ResolverActorAutorizado` usa el consumidor JWT existente. `AutorizarDocumentoAsync` contrasta hints y llama al lector documental con el radicado/gabinete canónicos. `ContextoActualizacionTipologiaRepository.ResolverContextoWorkflowAsync` y `ResolverContextoRadicacionAsync` acreditan las relaciones bajo transacciones recibidas.

Se reutilizan sin modificar la infraestructura SQL y el lector documental. Las consultas propias conservan las relaciones observadas en los resolutores/bandejas históricos, admitiendo ambos estados de selección y sin importar requisitos de conector/terminación. Se verifican motores transaccionales y la permanencia real de bloqueos mediante otro participante. Las fuentes históricas siguientes son contexto, no dependencias nuevas de cambios en esos componentes.

## Matriz de acceso por contexto

| Control | Workflow | Radicación |
|---|---|---|
| Identidad y alias | usuarioid/defaulalias y defaulaliaswf autenticados; resolver identidad Workflow con los servicios existentes | usuarioid/defaulalias e IdUsuarioRadicador autenticados; no sustituir ID de radicador por ID de gestión |
| Capacidad nueva | wf.documentos.cambiar-tipologia | ra.documentos.cambiar-tipologia |
| Contexto canónico | Resolver ruta desde la tarea; validar hint positivo contra la ruta real; comprobar actividad y estado operativo | Resolver radicado, trámite y dirección desde ra_rad_estados_modulo_radicacion y configuración real; distinguir inexistencia, falta de acceso y multiplicidad |
| Acceso al recurso | Comprobar propietario efectivo y relación del documento con tarea/radicado; una coincidencia de tarea no autoriza a otro actor | Comprobar relación con id_usuario_radicado del actor y relación del documento con el radicado acreditado; no autorizar por conocer su número |
| Gabinete/documento | Resolver gabinete en configuración Workflow y contrastarlo en system1; validar el ID del documento y su relación ENLASE acreditada | Resolver gabinete desde el contexto; contrastar system1 y la relación documental del radicado; no confiar en el nombre enviado sin comprobarlo |
| Separación | No cambiar automáticamente a Radicación por el resultado del catálogo | No cambiar a Workflow porque existan IDs de tarea/ruta |
| Revalidación | Releer estado, propietario y relación antes de persistir; bloquear cambios de dueño o contexto | Releer identidad canónica, acceso y relación antes de persistir |

Fuentes inspeccionadas:

- DocuArchi.Api/Controllers/GestorDocumental/ContextoDocumental/ContextoDocumentalRadicadoController.cs: extrae IdUsuarioRadicador, usuarioid y alias de claims.
- MiApp.Repository/Repositorio/GestorDocumental/ContextoDocumental/IContextoDocumentalRepository.cs: ResolveRadicacionAsync filtra por actor y distingue Forbidden/NotFound; ResolveWorkflowTaskAsync y ResolveWorkflowCabinetAsync trazan contexto y gabinete.
- MiApp.Services/Service/GestorDocumental/ContextoDocumental/ContextoDocumentalService.cs: resolutores actuales y controles de ruta, actividad y asignación.
- MiApp.Services/Service/Workflow/Terminar/WorkflowPreviewAuthorizationService.cs: identidad Workflow canónica del usuario de gestión.
- MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTerminationPreparationTaskRepository.cs: FindActiveAsync y FindSelectedActiveAsync conservan cardinalidad.
- MiApp.Services/Service/Workflow/Terminar/ConsultarTransicionesDisponiblesService.cs: EffectiveOwner rechaza contradicción entre Id_Usuario e ID_USUARIO_WORKFLOW_FLUJO_TRABAJO y considera el propietario efectivo del flujo.

Límite de reutilización importante: ResolveWorkflowTaskAsync exige FECHA_SELECCION IS NULL, mientras que WorkflowSelectedTaskQuery exige IS NOT NULL para tareas seleccionadas. No invocar ciegamente el lector de bandeja como autorización de toda actualización ni importar reglas de conector/terminación. Reutilizar identidad, lectura de estado activo y regla de propietario efectivo; distinguir tareas seleccionadas/no seleccionadas sin perder los controles de recurso. La API no concede acceso por mera pertenencia a grupo ni toma el propietario del cliente.

## Obligatoriedad y null

Fuente: RA_DIG_CONFIG_DIGITALIZACION.OBLIGA_LISTA_CHEQUEO, filtrada por trámite y dirección acreditados. Se observaron 49 configuraciones: 18 con 0, 31 con 1; ninguna multiplicidad por trámite/dirección en la lectura realizada. Su PK no demuestra que una nueva configuración nunca pueda producir multiplicidad.

| Lectura | Tratamiento requerido |
|---|---|
| Una configuración con 0 | Permitir null si pasan acceso, firmas, expediente y demás restricciones; quitar solo ID/descripción de tipología |
| Una configuración con 1 | Rechazar null sin mutación |
| Sin configuración, varias o valor distinto de 0/1 | No convertir en false; rechazar sin escribir y conservar diagnóstico de configuración |
| Consulta fallida | Propagar causa controlada según ERR-01..08; no tratar el fallo como política permisiva |

No usar OBLIGATORIO del ítem como sustituto de OBLIGA_LISTA_CHEQUEO ni validar terminación Workflow para hacer esta escritura. Al asignar una tipología se toman UNICO/OBLIGATORIO de la regla individual resuelta, no de un Any() aplicado a varias reglas.

## Firmas y versiones

Fuentes: ESTADO_FIRMA_DIGITAL del gabinete/inventario y ra_cert_registro_certificado_archivo, con catálogo ra_cert_certificado y relación a ra_ver_version_documento cuando existe.

- En producción se observaron 15.646 registros con estado digital 0 y 253 con 1. El legado escribe 1 al registrar firma y utiliza 0 para no firmado; valores ausentes, null o no reconocidos no autorizan.
- Hay 303 registros de certificado, todos con ID positivo y entrada de catálogo. De ellos, 54 refieren a una versión: 12 activa y 42 histórica, sin referencias inexistentes ni diferencias de documento/gabinete en esos vínculos. No hay multiplicidad de versiones activas en los datos consultados.
- Un certificado ligado solamente a una versión histórica no demuestra por sí solo que el archivo actual esté firmado. Correlacionar versión, documento y gabinete; si no se puede acreditar la versión actual, aplicar D-08 y rechazar.
- Firma digital 1 o certificado acreditado para el documento/versión actual bloquean. Un estado digital 0 no anula una firma electrónica vigente.
- Solo se considera no firmado si las fuentes requeridas se leen correctamente y acreditan ese estado. Consulta fallida, metadatos ausentes, referencias contradictorias o versión indeterminada impiden escribir.
- No se identificó una marca de retiro de firma del documento en ra_cert_registro_certificado_archivo. Estado_archivo_copia describe la copia; estado_revocado del certificado no equivale a retirar la firma del archivo. No inventar una excepción por esos campos.

El servicio FirmaElectronicaDocumentoService consulta el último registro y devuelve un indicador, pero su DTO no conserva id_registro_version; no usar ese booleano aislado como prueba suficiente del archivo actual. Reutilizar/extender el recorrido de lectura con identidad de versión explícita sin cambiar el GET existente ni perder compatibilidad.

Existen seis gabinetes con TRD/inventario habilitados sin columna ESTADO_FIRMA_DIGITAL; ninguno figura como nombre_gabinete_workflow en los trámites consultados. No agregar columnas automáticamente ni suponer 0: para un gabinete que llegue a la API debe existir una fuente de firma verificable o se rechaza por estado no acreditado. Esta observación no prueba todas las correspondencias dinámicas de rutas Workflow.

## Expediente y relaciones

Decisión D-14 del usuario: son obligatorios el registro del documento en el gabinete y su inventario único válido en registro_producion_documental, relacionados con la misma identidad acreditada. Si falta cualquiera, se bloquea el cambio, incluida retirada mediante null o misma asignación. No se crea inventario/documento ni se actualiza únicamente la representación restante. Revalidar existencia y relación antes de persistir; cero filas no demuestra éxito.

El legado cambia ESTADO_EXPEDIENTE=1 al abrir y trata los demás destinos como cierre; los servicios modernos inspeccionados también exigen 1 para disponibilidad. En la base consultada, los 516 expedientes observados están en 1. No se infiere la inexistencia de cerrados en otros ambientes ni se asigna una semántica inventada a cualquier otro entero.

| Fuente/resultado | Tratamiento requerido |
|---|---|
| Expediente relacionado existente con estado 1 | Continuar las restantes validaciones |
| Estado distinto de 1, null o no acreditado | Bloquear; no convertir desconocido en abierto |
| ID de expediente positivo sin fila | Relación inconsistente; rechazar sin mutaciones |
| Varios expedientes asociados | Comprobar todos; bloquear si cualquiera es no disponible y coordinar todas sus representaciones afectadas |
| Ningún expediente en vínculo directo ni índice | D-15: no bloquear por esa ausencia si existen documento/inventario válidos y pasan las demás restricciones; sin crear expediente/índice/XML |

La búsqueda debe unir las asociaciones directas de registro_producion_documental.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE y las de ra_cert_indice_expediente; no tomar solo la primera o descartar un vínculo directo porque haya índice. Se observaron 6.030 índices sin referencias rotas, cero pares inventario/expediente repetidos y cero registros con varios expedientes por índice. Las claves no garantizan esos recuentos para futuras escrituras.

Hay 15.899 registros de inventario; 3.209 no tienen expediente directo y tampoco tienen asociación por índice. No se observaron varios inventarios para una misma clave documento/gabinete. Las relaciones deben comprobarse igualmente durante cada actualización.

## P-05 resuelta — D-15: inventario válido sin expediente

El usuario confirmó que no debe bloquearse el cambio si no hay expediente relacionado. Se permite continuar la actualización de gabinete e inventario, con la auditoría correspondiente al cambio, cuando existen el documento y su inventario único válido y no hay ninguna asociación a expediente, siempre que pasen las demás restricciones. No se crea expediente, índice ni inventario implícito y no se intenta escribir XML de expediente. La auditoría de misma asignación conserva el cierre contractual pendiente en P-04.

D-14 bloquea ante ausencia de documento o inventario; D-15 establece que el expediente es opcional. Una asociación rota o un expediente cerrado no equivalen a ausencia legítima. Revalidar vínculos antes de persistir: si aparece una asociación, comprobar sus restricciones y coordinar las representaciones afectadas conforme al protocolo de concurrencia. El agregado de 3.209 inventarios sin expediente no acredita que cada registro de documento exista en su gabinete.

## Validación posterior

Las matrices requieren pruebas de interfaces, HTTP serializado, autorización independiente por módulo, causa/sanitización/Production, revalidación y concurrencia. Los recuentos y fuentes no constituyen esas pruebas ni acreditan fidelidad completa. Mantener LEG-01..08, ERR-01..08 y DOC-01..08 en cada traspaso y registrar commits/hashes revisados al implementar.
