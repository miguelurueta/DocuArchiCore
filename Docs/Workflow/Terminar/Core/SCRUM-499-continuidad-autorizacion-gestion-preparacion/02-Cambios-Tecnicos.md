# Cambios técnicos

## Autoridad y secuencia

El builder anterior escribía al actor del alta como propietario y al destinatario como responsable. D-08 del usuario corrige las nuevas altas para inicializar ambos campos con el destinatario, conservando al autor en Q07; el ajuste está documentado en la carpeta propia de Radicación de SCRUM-499. La terminación gestionada calcula el destino desde el responsable. Preparación autoriza por ID_REMIT_DEST_INT y asignación, incluyendo registros previos cuyo propietario sea distinto; no interpreta ese campo como un histórico inmutable del alta ni lo repara desde GET.

PreparacionRespuestaService.Preparar conserva la firma pública existente y valida en este orden: request positivo y alias Gestión; permiso ra.gestion.respuesta; identidad Gestión activa/habilitada y empresa; área positiva/coincidente y responsable igual al actor; tarea/ruta/radicado consistentes; relación Gestión/Workflow y estado activo únicos; composición de datos. Nunca autoriza propietario OR responsable.

ValidarAsignacionWorkflowAsync usa el alias del claim defaulaliaswf, IWorkflowPreviewIdentityRepository.FindByManagementUserAsync y IWorkflowTaskPreviewRepository.FindActiveAsync. El segundo lector filtra FECHA_FIN nula y ESTADO_TAREA=0. La tarea/ruta y el usuario asignado deben coincidir. Los IDs Gestión y Workflow no son intercambiables. Una identidad Workflow consultada no acredita por sí sola estados adicionales no filtrados por ese lector.

Ausencia de responsable, alias, relación o asignación: denegación segura. Ambigüedad y cruces: conflicto solo después de acreditar acceso al objeto. Error técnico de lectura: 500 con causa y operación preservadas; cancelación del request se propaga. No se llama al GET de estructura ni a una reparación desde Preparación.

## Frontera y composición

PreparacionRespuestaController.Get incorpora el alias Workflow del servidor al actor interno. No añade query/body de usuario o destino. Conserva no-store, X-Request-Id y traducción del envelope a HTTP.

AddGestionCorrespondenciaRespuesta registra con TryAddScoped los dos lectores reutilizados; mantiene registros previos y funciona con ambos órdenes de módulos. No se registran servicios individuales en Program.cs. La API completa conserva el dialecto registrado por Workflow. No se añaden modelos, DTOs, tablas ni SQL de producción.

ComponerPreparacionAsync conserva política, aprobación, firmantes, correo y referencia; puede devolver 200 con bloqueos y puedeConfirmar=false. LeerOperacionConocidaAsync conserva causa/operación y no convierte cancelaciones en fallos de lectura. Se documentan parámetros/retornos y constructor; las firmas públicas históricas Preparar/Get/AddGestionCorrespondenciaRespuesta tienen justificación de compatibilidad individual en la revisión LEG.

## Diagnóstico

Se reutiliza PreparacionRespuestaErrorResponseFactory. Stage=preparacion y Operation son controlados; TechnicalCode solo se publica cuando la causa se clasifica. No se copian mensajes de proveedor. El log agrega reason controlada junto con stage, operation, errorCode, metaStatus, durationMs, usuarioId y requestId. El motivo no se publica en el envelope de denegación.

## Aislamiento del cambio

MiApp.Repository modifica el builder de alta y la proyección Contexto conforme a D-08; Models y DTOs permanecen como contexto reutilizado sin diff. La terminación, sus locks, auditoría, idempotencia y escrituras no cambian. Los cambios API previos en RadicationCompletionPolicyController/configuración local se conservan ajenos al diff de SCRUM-499. La revisión LEG se hizo sobre una copia limpia de la base con solo los dos archivos API propios superpuestos, con hashes idénticos a sus fuentes del checkout primario.

La E2E reutiliza auth/HTTP/MySQL/arranque existentes y añade únicamente el escenario de unión y preparación de recursos propios. El servidor disponible es MySQL 5.1: el fixture usa utf8 y tablas propias InnoDB; no exige Docker, copia usuarios históricos ni cambia bases compartidas. Los recursos sintéticos son previos al POST; no se altera propietario/responsable después para forzar acceso.

Construir/desplegar Services y API como conjunto verificado. Revertir ambos al conjunto anterior si es necesario; no hay migración de datos productivos. Esa reversión devuelve el defecto previo y no debe presentarse como corrección.

## Tareas 2.8 y 2.9 implementadas

Contexto conserva la propiedad IdPropietario pero su SQL la obtiene de ID_REMIT_DEST_INT. ComponerPreparacionAsync conserva los 13 campos y el orden de contexto de referencia v1 con una proyección explícita: IdPropietario=(int?)IdResponsable. No usa el propietario físico ni modifica el objeto recibido. La referencia anterior se conserva cuando los IDs ya coincidían; el prefijo/ResponseVersion, parámetros, JSON público, códigos y controles de acceso no cambian.
